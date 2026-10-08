"""Measure suspend/resume in an already running, explicitly read-only scene.
No game save is loaded, created or replaced. Output distinguishes wall time
from simulation time; it is a device lifecycle test, not physical input QA.
"""
import argparse, hashlib, json, time
from urllib.error import HTTPError
from datetime import datetime, timezone
from pathlib import Path
from xbox_portal import Portal

parser = argparse.ArgumentParser()
parser.add_argument('--host', required=True)
parser.add_argument('--output', default='artifacts/xbox-validation')
parser.add_argument('--suspend-seconds',type=int,default=18)
args = parser.parse_args()
p = Portal(args.host)
apps = p.installed()
if len(apps) != 1:
    raise RuntimeError('Expected one matching game registration')
app = apps[0]
def optional_file(name):
    try:return p.file(app,name)
    except HTTPError as error:
        if error.code!=404:raise
        return b''
before_error=optional_file('last-error.txt')
def process():
    return next(x for x in p.get('/api/resourcemanager/processes')['Processes'] if x.get('PackageFullName') == app['PackageFullName'] and x.get('ImageName','').lower()=='universalpaperclipsxbox.exe')
before_process = process()
before = json.loads(p.file(app, 'ascent-performance.json'))
if before['scene'] not in ('small', 'medium', 'endgame'):
    raise RuntimeError('Start a read-only validation scene first')
sample_age = (datetime.now(timezone.utc) - datetime.fromisoformat(before['utc'].replace('Z', '+00:00'))).total_seconds()
if not before_process['IsRunning'] or sample_age > 20:
    raise RuntimeError('Scene telemetry is stale or game is not running; prepare a fresh validation scene')
start = time.monotonic()
suspend_status, _ = p.app('suspend', app)
time.sleep(args.suspend_seconds)
suspended = json.loads(p.file(app, 'ascent-performance.json'))
suspended_process=process()
# XboxAppLauncher's "Launch/Resume" UI uses activation. The generic state=resume
# endpoint returned 500 / Element not found on this console; do not call it again.
resume_status, _ = p.app('launch', app)
resume_wall = time.monotonic()
time.sleep(22)
after = json.loads(p.file(app, 'ascent-performance.json'))
after_process = process()
after_error=optional_file('last-error.txt')
lifecycle=optional_file('ascent-lifecycle.txt')
wall_seconds = (datetime.fromisoformat(after['utc'].replace('Z', '+00:00')) - datetime.fromisoformat(before['utc'].replace('Z', '+00:00'))).total_seconds()
continuous = before_process['ProcessId'] == after_process['ProcessId'] and before.get('session') == after.get('session')
# Counters from different processes/scenes have no common elapsed-time origin.
simulation_seconds = (after['ticks'] - before['ticks']) * .25 if continuous else None
result = {
    'version': after['version'], 'scene': after['scene'],
    'suspend_http_status': suspend_status, 'resume_http_status': resume_status,
    'resume_method': 'application activation (Xbox Launch/Resume)',
    'same_process_after_resume': before_process['ProcessId'] == after_process['ProcessId'],
    'same_page_session_after_resume':before.get('session')==after.get('session'),
    'before_process_id':before_process['ProcessId'],'after_process_id':after_process['ProcessId'],
    'process_at_end_of_suspend':suspended_process,
    'managed_error_log_changed':before_error!=after_error,
    'managed_error_log_sha256':hashlib.sha256(after_error).hexdigest(),
    'baseline_sample_age_seconds': round(sample_age, 3),
    'requested_suspension_seconds': round(resume_wall - start, 3),
    'telemetry_unchanged_during_suspension': suspended == before,
    'sample_wall_seconds': round(wall_seconds, 3),
    'sample_simulation_seconds': simulation_seconds,
    'wall_seconds_not_simulated': round(wall_seconds - simulation_seconds, 3) if continuous else None,
    'timing_comparison_valid':continuous,
    'before': before, 'after': after
}
output = Path(args.output); output.mkdir(parents=True, exist_ok=True)
(output / 'xbox-lifecycle.json').write_text(json.dumps(result, indent=2), encoding='utf-8')
if lifecycle:(output/'xbox-lifecycle-events.txt').write_bytes(lifecycle)
print(json.dumps(result, indent=2))
if not continuous or suspend_status != 200 or resume_status != 200 or suspended != before or wall_seconds - simulation_seconds < args.suspend_seconds-1 or after['ticks'] <= before['ticks']:
    raise RuntimeError('Lifecycle acceptance failed; inspect recorded measurements')
