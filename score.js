// Cues follow the displayed factory, including previews. Music runs on the audio clock.
export const cueForEra=era=>era<2?0:era<5?1:era<7?2:3

// Overlap the repeated bar with the first. The last sample now leads directly
// into the first sample after the overlap, even if the tails carry reverb.
export function loopBar(buffer,period=40){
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

export function createScore(onError=()=>{}){
 let ctx,master,current,wanted=-1,pending=-1,enabled=false,version=0,files
 function unlock(){
  const AudioEngine=globalThis.AudioContext||globalThis.webkitAudioContext
  if(!AudioEngine||!files)return
  if(!ctx){
   ctx=new AudioEngine()
   master=ctx.createGain()
   master.gain.value=enabled ? .32 : 0
   master.connect(ctx.destination)
  }
  if(ctx.state!=='running')ctx.resume().catch(()=>{})
  if(enabled)start()
 }
 function fade(node,value,time){
  const t=ctx.currentTime
  node.gain.cancelScheduledValues(t)
  node.gain.setTargetAtTime(value,t,time)
 }
 async function start(){
  if(!files||!ctx||pending===wanted||current?.cue===wanted||wanted<0)return
  const cue=pending=wanted,id=++version
  try{
   const buffer=await ctx.decodeAudioData(await files[cue].arrayBuffer())
   if(id!==version||cue!==wanted||!enabled)return
   const source=ctx.createBufferSource(),level=ctx.createGain()
   source.buffer=buffer
   source.loop=true
   source.loopEnd=loopBar(buffer)
   level.gain.value=0
   source.connect(level)
   level.connect(master)
   source.onended=()=>{source.disconnect();level.disconnect()}
   source.start()
   if(current){
    fade(current.level,0,.85)
    current.source.stop(ctx.currentTime+6)
   }
   fade(level,1,current ? .85 : .25)
   current={cue,source,level}
  }catch{
   if(id===version){files=null;onError()}
  }finally{if(id===version)pending=-1}
 }
 function update(era,audible){
  const cue=cueForEra(era)
  if(cue===wanted&&enabled===audible)return
  if(cue!==wanted||!audible){version++;pending=-1}
  wanted=cue
  enabled=audible
  if(!ctx)return
  fade(master,enabled ? .32 : 0,.045)
  if(enabled)start()
 }
 function load(tracks){
  if(tracks.length!==4||tracks.some(f=>!f))return false
  version++;pending=-1
  files=tracks
  if(current)current.cue=-1
  unlock()
  return !!ctx
 }
 return {unlock,update,load}
}
