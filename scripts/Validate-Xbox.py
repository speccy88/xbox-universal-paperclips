"""Run a packaged Debug validation scene, capture it, and retrieve its telemetry.
Does not create/replace campaign saves. Repeated use closes this game, so save any
real campaign first. Physical input and sound remain manual acceptance checks.
"""
import argparse, hashlib, json, time
from pathlib import Path
from urllib.error import HTTPError
from xbox_portal import Portal

parser=argparse.ArgumentParser()
parser.add_argument('--host',required=True)
parser.add_argument('--version',default='2.2.5.0')
parser.add_argument('--scene',choices=['direct-start','direct-start-fr','direct-auto','direct-workshop','direct-workshop-fr','direct-controls','small','medium','endgame','opening','opening-fr','workbench','workbench-fr','medium-fr','workshop','workshop-fr','technology','technology-fr','active-work','active-work-fr','customers','customers-fr','medium-docked','medium-low','medium-opaque','desktop-controls','plans','plans-fr','diagnosis','diagnosis-fr','people','people-fr','staff-policy','staff-policy-fr','repair-policy','operations-controls','advice','advice-fr','erosion','ending-controls','exceptions','persistence-write','persistence-reopen'],required=True)
parser.add_argument('--output',default='artifacts/xbox-validation')
args=parser.parse_args()
p=Portal(args.host)
def installed_version(app):
    v=app['Version'];return '.'.join(str(v[k]) for k in ['Major','Minor','Build','Revision'])
app=None
for attempt in range(15):
    matches=[a for a in p.installed() if installed_version(a)==args.version]
    if len(matches)==1:app=matches[0];break
    time.sleep(2)
if not app:raise RuntimeError('Expected version not registered; scene was not requested')
processes=p.get('/api/resourcemanager/processes').get('Processes',[])
if any(x.get('ImageName','').lower()=='universalpaperclipsxbox.exe' for x in processes):
    p.app('suspend',app);time.sleep(2);p.app('close',app)
# A real session may legitimately flush its latest save during suspension.
# Compare the closed game's saved state with the read-only scene's result.
before={}
for name in ['save.json','save.backup.json','ascent-v1.json','ascent-v1.backup.json']:
    try:before[name]=hashlib.sha256(p.file(app,name)).hexdigest()
    except HTTPError as error:
        if error.code!=404:raise
p.request_scene(app,args.scene);p.app('launch',app)
time.sleep(22)
telemetry=json.loads(p.file(app,'ascent-performance.json'))
if telemetry['scene']!=args.scene or telemetry['version']!=args.version.removesuffix('.0'):
    raise RuntimeError('Scene/telemetry version mismatch')
output=Path(args.output);output.mkdir(parents=True,exist_ok=True)
(output/f'xbox-{args.scene}.png').write_bytes(p.request('/ext/screenshot?download=true&hdr=false')[1])
(output/f'xbox-{args.scene}-performance.json').write_text(json.dumps(telemetry,indent=2),encoding='utf-8')
unchanged={name:hashlib.sha256(p.file(app,name)).hexdigest()==value for name,value in before.items()}
(output/f'xbox-{args.scene}-save-protection.json').write_text(json.dumps({'existing_files_unchanged':unchanged},indent=2),encoding='utf-8')
if not all(unchanged.values()):raise RuntimeError('An existing save changed during validation; inspect backup and timing before continuing')
print(json.dumps(telemetry,indent=2));print('Existing save files unchanged:',all(unchanged.values()))
