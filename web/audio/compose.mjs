// Original, deterministic Paperclip Works score. No samples or external music.
// 96 BPM, D minor, 16 bars in 4/4. The extra bar is a repeat of bar 1.
// Versioned procedural DSP: sample-accurate synthesis, stereo pan and circular echoes.
export const BPM=96, BEAT=60/BPM, BAR=4*BEAT, PERIOD=16*BAR, HANDLE=BAR
export const NAMES=['01-workshop','02-industry','03-robotics','04-takeover']
const TAU=2*Math.PI, frequency=n=>440*2**((n-69)/12)
const melody=[[0,74,.7],[.75,77,.4],[1.5,79,.4],[2,81,.7],[3,77,.6],[4,76,.6],[5,74,.7],[6.5,72,.45],[7,74,.8]]
const chordNames=[[50,57,62,65],[46,53,58,62],[53,60,65,69],[48,55,60,64],[50,57,62,65],[46,53,58,62],[55,62,67,70],[45,52,61,64], [50,57,62,65],[46,53,58,62],[53,60,65,69],[48,55,60,64],[55,62,67,70],[46,53,58,62],[45,52,61,64],[50,57,62,65]]
function rng(seed){let s=seed>>>0;return()=>{s^=s<<13;s^=s>>>17;s^=s<<5;return (s>>>0)/4294967296}}
export function renderCue(cue,sr=44100){
 if(!Number.isInteger(cue)||cue<0||cue>3)throw RangeError('cue')
 const len=Math.round(PERIOD*sr), handle=Math.round(HANDLE*sr), L=new Float32Array(len),R=new Float32Array(len)
 const random=rng(3419+cue*239)
 let hit=0
 function add(beat,dur,n,amp,pan,kind){
  const start=Math.round(beat*BEAT*sr),seconds=dur*BEAT,count=Math.round(seconds*sr),f=frequency(n),p=pan*Math.PI/4+Math.PI/4,lg=Math.cos(p)*amp,rg=Math.sin(p)*amp,noise=rng(3341+cue*263+ ++hit*7919)
  let lp=0,prev=0
  for(let i=0;i<count;i++){
   const t=i/sr, u=t/Math.max(seconds,1e-6),x=TAU*f*t,white=noise()*2-1
   let v=0,e=0
   const attack=a=>Math.min(1,t/a), rel=r=>Math.min(1,(seconds-t)/r)
   switch(kind){
   case 'ep': e=attack(.008)*rel(.07)*Math.exp(-2.35*t);v=Math.sin(x+.7*Math.exp(-t*4)*Math.sin(x*2.001))+.14*Math.sin(x*2.01);break
   case 'marimba':e=attack(.002)*rel(.025)*Math.exp(-9*t);v=Math.sin(x)+.27*Math.sin(x*4.01)*Math.exp(-16*t)+.12*Math.sin(x*9.03)*Math.exp(-25*t);break
   case 'bell':e=attack(.004)*rel(.08)*Math.exp(-2.9*t);v=Math.sin(x+.35*Math.sin(2.763*x))+.26*Math.sin(2.01*x)*Math.exp(-t*5)+.18*Math.sin(4.14*x)*Math.exp(-t*12);break
   case 'bass':e=attack(.012)*rel(.05)*Math.exp(-1.25*t);v=.82*Math.sin(x)+.24*Math.sin(2*x)+.11*Math.sin(3*x)+.06*Math.sin(5*x);break
   case 'fm':e=attack(.012)*rel(.07)*Math.exp(-1.75*t);v=.68*Math.sin(x+(1.7+1.4*Math.exp(-t*3))*Math.sin(x*2.003))+.26*Math.sin(x*1.007)+.15*Math.sin(x*.5);break
   case 'pad':e=attack(.38)*rel(.45)*(.87+.13*Math.sin(TAU*.61*t));v=.4*Math.sin(x)+.22*Math.sin(x*1.003)+.22*Math.sin(x*.996)+.12*Math.sin(x*2+.2*Math.sin(TAU*.19*t));break
   case 'drone':e=attack(.6)*rel(.55)*(.74+.22*Math.sin(TAU*.32*t));v=.53*Math.sin(x+.35*Math.sin(TAU*.44*t))+.24*Math.sin(x*1.011)+.18*Math.sin(2*x*1.003)+.08*Math.sin(x*2.13);break
   case 'kick':e=attack(.003)*Math.exp(-t*11)*rel(.025);v=Math.sin(TAU*(48*t+4.8*(1-Math.exp(-t*22))))+.055*white*Math.exp(-t*50);break
   case 'heart':e=attack(.008)*Math.exp(-t*8)*rel(.025);v=Math.sin(TAU*(38*t+1.3*(1-Math.exp(-t*18))))+.26*Math.sin(TAU*76*t);break
   case 'hat':lp+=.12*(white-lp);e=attack(.001)*Math.exp(-t*35)*rel(.012);v=(white-lp)*.75;break
   case 'clank':lp+=.06*(white-lp);e=attack(.002)*Math.exp(-t*17)*rel(.015);v=.34*Math.sin(TAU*411*t)+.25*Math.sin(TAU*793*t)+.2*Math.sin(TAU*1183*t)+.3*(white-lp);break
   case 'snare':lp+=.25*(white-lp);e=attack(.002)*Math.exp(-t*17)*rel(.02);v=.7*(white-lp)+.26*Math.sin(TAU*161*t)*Math.exp(-t*25);break
   case 'hydraulic':lp+=.03*(white-lp);e=Math.sin(Math.PI*u)**2;v=(lp-prev)*7+.3*Math.sin(TAU*(36*t+2*t*t));prev=lp;break
   }
   const k=(start+i)%len, sample=v*e;L[k]+=sample*lg;R[k]+=sample*rg
  }
 }
 for(let b=0;b<16;b++){
  const a=b*4,ch=chordNames[b],root=ch[0]-12
  if(cue===0){
   for(const [j,n] of ch.entries())add(a+.035*j,3.75,n,.10,(j-1.5)*.28,'ep')
   for(const j of [0,2,3.25])add(a+j,.7,j===2?root+7:root+12,.17,-.05,'bass')
   for(let j=0;j<8;j++)add(a+j*.5,.41,ch[(j+2)%4]+12,.055,j%2?-.3:.3,'marimba')
   for(let j=0;j<8;j++)add(a+j*.5,.15,0,j%2?.018:.026,j%2?.6:-.6,'hat')
   add(a,.34,0,.11,0,'kick');add(a+2,.25,0,.06,0,'kick')
   if(b%2===0)for(const [t,n,d] of melody) add(a+t,d,n+(b%8===4? -2:0),.105,.15,'ep')
  }else if(cue===1){
   for(const [j,n] of ch.entries())add(a+.025*j,3.95,n,.075,(j-1.5)*.3,'pad')
   const pat=[0,0,7,0,12,7,0,3]
   for(let j=0;j<8;j++)add(a+j*.5,.43,root+pat[j],j%2?.13:.19,0,'bass')
   for(const j of [0,1.5,2,3.5])add(a+j,.36,0,.23,0,'kick')
   for(const j of [1,3])add(a+j,.36,0,.17,.16,'clank')
   for(let j=0;j<8;j++)add(a+j*.5+.25,.13,0,.038,j%2?.7:-.7,'hat')
   for(const j of [0,.75,2.5])add(a+j,.43,ch[2]+(j===.75?12:0),.09,-.25,'fm')
   if(b%4===2)add(a+3,.82,77,.10,.4,'bell')
  }else if(cue===2){
   for(const [j,n] of [root+12,ch[1],ch[2]+1,ch[3]].entries())add(a,4.9,n,.095,(j-1.5)*.34,'drone')
   for(const j of [0,.5,1.25,2,2.75,3.5])add(a+j,.42,root+(j===2.75?6:0),.20,0,'fm')
   for(const j of [0,1.25,2,3.5])add(a+j,.36,0,.24,0,'kick')
   for(const j of [1,3])add(a+j,.36,0,.13,-.2,'snare')
   for(let j=0;j<8;j++)add(a+j*.5+.25,.15,0,.042,j%2?.65:-.65,'clank')
   add(a+1.5,1.15,0,.10,.48,'hydraulic')
   if(b%2===0)for(const [t,n,d] of melody.slice(0,4))add(a+t,d*.8,n-(t===1.5?1:0),.10,.22,'fm')
  }else{
   const low=b%4===3?37:38
   for(const [j,n] of [low,low+12,low+13,low+18,low+24].entries())add(a,6,n,j<2?.16:.065,(j-2)*.24,'drone')
   for(const j of [0,.37,2,2.37])add(a+j,.61,0,j%2===0?.24:.18,0,'heart')
   add(a+.15,2.8,0,.17,-.45,'hydraulic');if(b%2)add(a+2.0,2.1,0,.11,.52,'hydraulic')
   const notes=[74,77,78,81,73,70,65,62]
   const phase=b%8;add(a+(phase%2?.75:.1),1.7,notes[phase]+12,.14,phase%2?.4:-.4,'bell')
   if(b%4===3)add(a+2.6,1.6,notes[(phase+1)%8]+12,.10,.1,'bell')
   if(b%4===1)add(a+1,.7,0,.08,-.6,'clank')
  }
 }
 // Cross-channel circular multitap echoes: the reverb tail is already present at the loop start.
 const taps=cue===0?[[.18,.13],[.375,.10],[.75,.07],[1.25,.045]]:cue===1?[[.12,.08],[.5,.12],[1,.05]]:cue===2?[[.17,.12],[.5,.14],[1,.08],[1.5,.06]]:[[.17,.12],[.375,.17],[.75,.15],[1.25,.12],[2,.08]]
 const dl=L.slice(),dr=R.slice();let peak=0
 for(let i=0;i<len;i++){
  let l=dl[i],r=dr[i]
  for(const [delay,g] of taps){const j=(i-Math.round(delay*BEAT*sr)+len)%len;l+=dr[j]*g;r+=dl[j]*g}
  L[i]=Math.tanh(l*.86);R[i]=Math.tanh(r*.86);peak=Math.max(peak,Math.abs(L[i]),Math.abs(R[i]))
 }
 // Keep headroom before perceptual mastering. Append the first full bar as an overlap handle.
 const scale=.84/Math.max(peak,.84),out=[new Float32Array(len+handle),new Float32Array(len+handle)]
 for(let c=0;c<2;c++){const x=c?R:L;for(let i=0;i<len+handle;i++)out[c][i]=x[i%len]*scale}
 return {sampleRate:sr,length:len+handle,numberOfChannels:2,getChannelData:c=>out[c]}
}
// Optional direct Web Audio use, from the same procedural score used for static assets.
export function createProceduralBuffer(context,cue){const rendered=renderCue(cue,context.sampleRate);const buffer=context.createBuffer(2,rendered.length,rendered.sampleRate);for(let c=0;c<2;c++)buffer.copyToChannel(rendered.getChannelData(c),c);return buffer}
