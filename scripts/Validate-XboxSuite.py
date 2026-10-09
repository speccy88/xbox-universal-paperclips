"""Reproducible Release/Debug preview checks; physical input remains separate."""
import argparse,json,subprocess,sys
from pathlib import Path
from xbox_portal import Portal
p=argparse.ArgumentParser();p.add_argument('--host',required=True);p.add_argument('--output',default='docs/evidence/playtest-2.4.2');p.add_argument('--performance',action='store_true');p.add_argument('--opening-only',action='store_true');a=p.parse_args()
root=Path(__file__).resolve().parent;output=Path(a.output);output.mkdir(parents=True,exist_ok=True)
def scene(name):
    subprocess.run([sys.executable,str(root/'Validate-Xbox.py'),'--host',a.host,'--version','2.4.2.0','--scene',name,'--output',str(output)],check=True,stdout=subprocess.DEVNULL)
    print('Fresh Release scene, capture and save hashes:',name,flush=True)
def checks(names):
    portal=Portal(a.host);app=portal.installed()[0]
    for name in names:
        data=portal.file(app,'ascent-'+name+'-checks.json');r=json.loads(data)
        (output/('xbox-'+name+'-checks.json')).write_bytes(data)
        if r['version']!='2.4.2' or any(v is False for v in r.values()):raise RuntimeError('Failed '+name+' checks')
        print('Checks passed:',name,flush=True)
if not a.performance:
    for name in (['direct-controls','direct-start','direct-start-fr','direct-auto','direct-workshop','direct-workshop-fr','medium-docked'] if a.opening_only else ['direct-controls','direct-start','direct-start-fr','direct-auto','direct-workshop','direct-workshop-fr','persistence-write','persistence-reopen','desktop-controls','operations-controls','ending-controls','active-work','active-work-fr','medium-fr','medium-opaque','medium-docked','advice-fr']):
        scene(name)
        checks({'direct-controls':['direct'],'persistence-write':['storage','renderer'],'persistence-reopen':['relaunch'],'desktop-controls':['desktop'],'operations-controls':['operations'],'ending-controls':['ending']}.get(name,[]))
else:
    for name,seconds in [('small',120),('medium',180),('medium-low',120),('endgame',600)]:
        scene(name)
        subprocess.run([sys.executable,str(root/'Measure-Xbox.py'),'--host',a.host,'--scene',name,'--seconds',str(seconds),'--output',str(output)],check=True)
    subprocess.run([sys.executable,str(root/'Validate-XboxLifecycle.py'),'--host',a.host,'--output',str(output)],check=True,stdout=subprocess.DEVNULL)
    print('Console suspend/resume checks passed',flush=True)
