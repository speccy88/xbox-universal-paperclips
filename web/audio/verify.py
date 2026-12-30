#!/usr/bin/env python3
'''Inspect compressed soundtrack length, loudness and sample continuity after the player overlap. Requires FFmpeg and NumPy.'''
import json, subprocess, re, sys
from pathlib import Path
import numpy as np
root=Path(__file__).resolve().parents[1]/'dist'
results=[]
for p in sorted(root.glob('0[1-4]-*.mp3')):
    data=subprocess.check_output(['ffmpeg','-v','error','-i',str(p),'-f','f32le','-ac','2','-ar','44100','-'])
    x=np.frombuffer(data,dtype='<f4').reshape(-1,2).copy()
    period=40*44100; handle=round(2.5*44100)
    assert len(x)==period+handle,(p,len(x))
    w=(0.5-0.5*np.cos(np.pi*np.arange(handle)/(handle-1)))[:,None]
    x[:handle]=x[period:period+handle]*(1-w)+x[:handle]*w
    loop=x[:period]
    delta=float(np.max(np.abs(loop[0]-loop[-1])))
    derivative=np.max(np.abs(np.diff(loop,axis=0)),axis=1)
    q=float(np.quantile(derivative,0.99))
    assert delta<max(0.008,q*2),(p,delta,q)
    rms=np.sqrt(np.mean(loop.reshape(160,11025,2)**2,axis=(1,2)))
    min_rms=float(20*np.log10(np.min(rms)))
    assert min_rms>-60,(p,min_rms)
    log=subprocess.run(['ffmpeg','-hide_banner','-nostats','-i',str(p),'-af','loudnorm=I=-18:TP=-1.5:LRA=11:print_format=json','-f','null','-'],capture_output=True,text=True,check=True).stderr
    m=json.loads(re.search(r'\{\s*"input_i"[\s\S]*?\}',log).group())
    assert abs(float(m['input_i'])+18)<1.0 and float(m['input_tp'])<-1.5
    results.append(dict(file=p.name,bytes=p.stat().st_size,decoded_seconds=len(x)/44100,loop_seconds=40,bpm=96,lufs=float(m['input_i']),true_peak_dbtp=float(m['input_tp']),boundary_delta=delta,p99_sample_delta=q,min_quarter_second_rms_dbfs=min_rms))
    if len(sys.argv)>1:
        # Compact review clips: 1.7 seconds before + 1.7 after the actual loop.
        out=Path(sys.argv[1]);out.mkdir(parents=True,exist_ok=True)
        n=int(1.7*44100);clip=np.vstack((loop[-n:],loop[:n]))
        subprocess.run(['ffmpeg','-v','error','-y','-f','f32le','-ac','2','-ar','44100','-i','-','-c:a','pcm_s16le',str(out/(p.stem+'-boundary.wav'))],input=clip.tobytes(),check=True)
assert len(results)==4
print(json.dumps(results,indent=2))
