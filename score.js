// Cues follow the displayed factory. The 96 BPM music clock is never multiplied by game speed.
export const cueForEra=era=>era<2?0:era<5?1:era<7?2:3
export const SCORE_TRACKS=['01-workshop.mp3?v=223','02-industry.mp3?v=223','03-robotics.mp3?v=223','04-takeover.mp3?v=223']
export const SCORE_PERIOD=40, SCORE_BAR=2.5

// Blend the extra repeated bar into the head. At the wrap, the end connects to
// the first sample of the recorded handle; the raised-cosine taper hides codec differences.
export function loopBar(buffer,period=SCORE_PERIOD){
 const end=Math.round(period*buffer.sampleRate)
 const overlap=Math.min(buffer.length-end,Math.floor(end/2))
 if(overlap<2)throw Error('Missing loop handle')
 for(let c=0;c<buffer.numberOfChannels;c++){
  const x=buffer.getChannelData(c)
  for(let i=0;i<overlap;i++){
   const mix=.5-.5*Math.cos(Math.PI*i/(overlap-1))
   x[i]=x[end+i]*(1-mix)+x[i]*mix
  }
 }
 return end/buffer.sampleRate
}

export function createScore(onError=()=>{},options={}){
 let ctx,master,current,wanted=-1,pending=-1,enabled=false,version=0,origin
 let tracks=options.tracks||SCORE_TRACKS
 const decoded=new Map()
 const state=(name,cue=current?.cue)=>options.onState?.({name,cue})
 const request=options.fetch||((url)=>fetch(url))
 function gainTo(node,value,duration){
  const t=ctx.currentTime,g=node.gain
  if(typeof g.cancelAndHoldAtTime==='function')g.cancelAndHoldAtTime(t)
  else {const previous=g.value;g.cancelScheduledValues(t);g.setValueAtTime?.(previous,t)}
  if(typeof g.linearRampToValueAtTime==='function')g.linearRampToValueAtTime(value,t+duration)
  else g.setTargetAtTime(value,t,Math.max(.005,duration/4))
 }
 function unlock(){
  const AudioEngine=globalThis.AudioContext||globalThis.webkitAudioContext
  if(!AudioEngine||!tracks)return false
  // Don't allocate an audio context just because a muted user touched the game.
  if(!ctx&&!enabled)return false
  try{
   if(!ctx){ctx=new AudioEngine();master=ctx.createGain();master.gain.value=enabled?.72:0;master.connect(ctx.destination)}
   if(ctx.state!=='running')ctx.resume().then(()=>{if(enabled)start()}).catch(()=>{})
   if(enabled)start()
   return true
  }catch{onError();return false}
 }
 function bufferFor(cue){
  if(!decoded.has(cue)){
   const item=tracks[cue]
   const promise=(async()=>{
    let bytes
    if(typeof item==='string'){
     const res=await request(item)
     if(!res.ok)throw Error('Audio HTTP '+res.status)
     bytes=await res.arrayBuffer()
    }else bytes=await item.arrayBuffer()
    const buffer=await ctx.decodeAudioData(bytes)
    return {buffer,period:loopBar(buffer)}
   })()
   decoded.set(cue,promise)
   promise.catch(()=>{if(decoded.get(cue)===promise)decoded.delete(cue)})
  }
  return decoded.get(cue)
 }
 async function start(){
  if(!tracks||!ctx||!enabled||pending===wanted||current?.cue===wanted||wanted<0)return
  const cue=pending=wanted,id=++version
  try{
   const {buffer,period}=await bufferFor(cue)
   if(id!==version||cue!==wanted||!enabled)return
   const source=ctx.createBufferSource(),level=ctx.createGain(),when=ctx.currentTime+.025
   source.buffer=buffer;source.loop=true;source.loopStart=0;source.loopEnd=period
   level.gain.value=0;source.connect(level);level.connect(master)
   source.onended=()=>{source.disconnect();level.disconnect()}
   if(origin===undefined)origin=when
   const phase=((when-origin)%period+period)%period
   // Every cue has the same tempo, length and bar grid. Start at the matching
   // score phase, not its first bar, so even rapid upgrades remain synchronized.
   source.start(when,phase)
   if(current){gainTo(current.level,0,SCORE_BAR);current.source.stop(when+SCORE_BAR+.08)}
   gainTo(level,1,current?SCORE_BAR:.24)
   current={cue,source,level};state('playing',cue)
  }catch{if(id===version){state('error',cue);onError()}}
  finally{if(id===version)pending=-1}
 }
 function update(era,audible){
  const cue=cueForEra(era)
  if(cue===wanted&&enabled===audible)return
  if(cue!==wanted||!audible){version++;pending=-1}
  wanted=cue;enabled=audible
  if(!ctx)return
  gainTo(master,enabled?.72:0,.12)
  if(enabled){if(current?.cue===wanted)state('playing',wanted);start()}
  else state('muted')
 }
 // Kept as a programmatic test/compatibility hook; there is no player file picker.
 function load(items){
  if(items.length!==4||items.some(f=>!f))return false
  version++;pending=-1;tracks=items;decoded.clear();if(current)current.cue=-1
  return unlock()
 }
 return {unlock,update,load}
}
