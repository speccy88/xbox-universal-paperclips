"""Read cumulative instrumentation from an already running read-only preview.
Presentation callback intervals and CPU submission are not GPU/scanout timings.
The endpoint is read only; scenes/lifecycle must be changed separately.
"""
import argparse,json,time,math
from datetime import datetime,timezone
from pathlib import Path
from xbox_portal import Portal
p=argparse.ArgumentParser();p.add_argument('--host',required=True);p.add_argument('--seconds',type=int,default=600);p.add_argument('--output',required=True);p.add_argument('--scene',required=True);p.add_argument('--version',default='2.3.5')
a=p.parse_args();portal=Portal(a.host);app=portal.installed()[0];rows=[]
def read():
    r=json.loads(portal.file(app,'ascent-performance.json'))
    age=(datetime.now(timezone.utc)-datetime.fromisoformat(r['utc'].replace('Z','+00:00'))).total_seconds()
    if r['scene']!=a.scene or r['version']!=a.version or not r['renderer_ready'] or age>25:raise RuntimeError('Stale or wrong scene/build/renderer')
    if rows and r['session']!=rows[0]['session']:raise RuntimeError('Game restarted during measurement')
    return r
first=read();rows.append(first);start=time.monotonic()
while time.monotonic()-start<a.seconds:
    time.sleep(min(15,max(.1,a.seconds-(time.monotonic()-start))))
    r=read()
    if r['utc']!=rows[-1]['utc']:rows.append(r)
last=rows[-1]
def distribution(key,step):
    h=[y-x for x,y in zip(first[key],last[key])];count=sum(h)
    if count<=0 or min(h)<0:raise RuntimeError('Insufficient or reset measurements')
    def percentile(q):
        total=0
        for index,value in enumerate(h):
            total+=value
            if total>=math.ceil(count*q):return round((index+1)*step,3)
    return {'count':count,'p50_upper_ms':percentile(.5),'p95_upper_ms':percentile(.95),'p99_upper_ms':percentile(.99),'overflow_samples':h[-1],'histogram':h,'bin_ms':step}
n=last['measured_intervals']-first['measured_intervals']
result={'device':'Xbox Series X, UWP Dev Mode','version':a.version,'configuration':last['configuration'],'scene':a.scene,'session':last['session'],'wall_seconds':round(time.monotonic()-start,2),'sample_seconds':(datetime.fromisoformat(last['utc'])-datetime.fromisoformat(first['utc'])).total_seconds(),'resolution':[last['render_width'],last['render_height']],'output':'SDR','low_quality':last['low_quality'],'assets':last['assets'],'instances':last['instances'],'memory_min_bytes':min(r['app_memory_bytes'] for r in rows),'memory_max_bytes':max(r['app_memory_bytes'] for r in rows),'app_budget_bytes':last['app_memory_limit_bytes'],'presentation_interval_mean_ms':round((last['interval_total_ms']-first['interval_total_ms'])/n,3),'intervals_over_33ms':last['intervals_over_33ms']-first['intervals_over_33ms'],'presentation_intervals':distribution('interval_histogram_1ms',1),'cpu_submit':distribution('submit_histogram_quarter_ms',.25),'limits':'Callback intervals and CPU submission, not GPU timestamps or display scanout. Preview fixture, no physical input.'}
dest=Path(a.output);dest.mkdir(parents=True,exist_ok=True)
(dest/f'{a.scene}-samples.jsonl').write_text('\n'.join(json.dumps(r) for r in rows),encoding='utf-8')
(dest/f'{a.scene}-sustained.json').write_text(json.dumps(result,indent=2),encoding='utf-8')
print(json.dumps({k:v for k,v in result.items() if k not in ('presentation_intervals','cpu_submit')},indent=2))
