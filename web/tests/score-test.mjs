import test from 'node:test'
import assert from 'node:assert/strict'
import {loopBar,cueForEra,createScore} from '../dist/score.js'
import {era} from '../dist/engine.js'
import {readFileSync} from 'node:fs'

test('Factory preview and upgrades reach the same four cues',()=>{
 assert.deepEqual([0,6,7,15,16,20,22].map(stage=>cueForEra(era({stage}))),[0,0,1,1,2,2,3])
})
function fixture(){
 const bytes=readFileSync(new URL('../dist/clip.wav',import.meta.url))
 const offset=bytes.indexOf('data')+8
 const audio=new Float32Array(4250)
 for(let i=0;i<audio.length;i++)audio[i]=bytes.readInt16LE(offset+2*(i%Math.floor((bytes.length-offset)/2)))/32768
 return {length:audio.length,sampleRate:100,numberOfChannels:1,getChannelData:()=>audio}
}
test('Loop wraps to the contiguous tail and finishes the overlap on the original audio',()=>{
 const buffer=fixture(),x=buffer.getChannelData(),copy=x.slice()
 assert.equal(loopBar(buffer),40)
 assert.equal(x[0],copy[4000])
 assert.equal(x[249],copy[249])
 assert.deepEqual(x.slice(250),copy.slice(250))
 assert.throws(()=>loopBar(buffer,43))
})
test('Delayed decoding cannot replace a newer era, muting and resuming retain the playhead',async t=>{
 const voices=[],gains=[]
 globalThis.AudioContext=class{
  state='running';currentTime=10
  createGain(){
   const gain={cancelScheduledValues(){},setTargetAtTime(v){this.value=v}}
   gains.push(gain)
   return {gain,connect(){}}
  }
  createBufferSource(){
   const source={connect(){},start(){voices.push(this)},stop(t){this.until=t}}
   return source
  }
  async decodeAudioData(){return fixture()}
 }
 t.after(()=>delete globalThis.AudioContext)
 const score=createScore(),tick=()=>new Promise(resolve=>setImmediate(resolve))
 let release
 const normal={arrayBuffer:async()=>1}
 score.update(0,true)
 score.load([normal,{arrayBuffer:()=>new Promise(r=>release=r)},normal,normal])
 await tick()
 assert.equal(voices[0].loop,true)
 assert.equal(voices[0].loopEnd,40)
 score.update(2,true);score.update(5,true)
 await tick();release();await tick()
 assert.equal(voices.length,2)
 assert.ok(voices[0].until>10)
 score.update(5,false)
 assert.equal(gains[0].value,0)
 score.update(5,true)
 assert.ok(gains[0].value>0)
 assert.equal(voices.length,2)
})

test('Bundled score fetches on first interaction, caches decodes and keeps the audio clock phase',async t=>{
 const voices=[],requests=[],gains=[]
 let now=10
 globalThis.AudioContext=class{
  state='running';get currentTime(){return now}
  createGain(){const gain={value:0,cancelScheduledValues(){},setTargetAtTime(v){this.value=v}};gains.push(gain);return {gain,connect(){}}}
  createBufferSource(){return {connect(){},start(when,offset){this.when=when;this.offset=offset;voices.push(this)},stop(when){this.stopped=when}}}
  async decodeAudioData(){return fixture()}
 }
 t.after(()=>delete globalThis.AudioContext)
 const {SCORE_TRACKS}=await import('../dist/score.js')
 const score=createScore(()=>assert.fail('Sound should decode'),{fetch:async url=>{requests.push(url);return {ok:true,arrayBuffer:async()=>new ArrayBuffer(1)}}})
 const tick=()=>new Promise(resolve=>setImmediate(resolve))
 score.update(0,true);assert.deepEqual(requests,[],'no download before trusted interaction')
 score.unlock();await tick();assert.deepEqual(requests,[SCORE_TRACKS[0]]);assert.equal(voices[0].offset,0)
 now=15;score.update(2,true);await tick();assert.equal(voices[1].offset,5);assert.ok(voices[0].stopped>now+2)
 now=20;score.update(5,true);await tick();assert.equal(voices[2].offset,10)
 score.update(7,true);await tick();assert.equal(voices[3].offset,10)
 score.update(0,true);await tick();assert.equal(requests.length,4,'decoded track is reused after returning to era')
 score.update(0,false);assert.equal(gains[0].value,0);score.update(0,true);assert.equal(voices.length,5)
})

test('Music may be disabled before the first gesture without fetching or creating a context',()=>{
 let allocations=0
 globalThis.AudioContext=class{constructor(){allocations++}}
 try{const score=createScore(()=>assert.fail());score.update(0,false);assert.equal(score.unlock(),false);assert.equal(allocations,0)}finally{delete globalThis.AudioContext}
})

test('The procedural grid is exactly 96 BPM, 16 bars plus a one-bar repeat',async()=>{
 const {renderCue,BPM,BEAT,BAR,PERIOD,HANDLE}=await import('../audio/compose.mjs')
 assert.equal(BPM,96);assert.equal(BEAT,.625);assert.equal(BAR,2.5);assert.equal(PERIOD,40);assert.equal(HANDLE,2.5)
 for(let c=0;c<4;c++){
  const b=renderCue(c,1000);assert.equal(b.length,42500)
  for(let k=0;k<2;k++){const x=b.getChannelData(k);assert.deepEqual(x.subarray(40000),x.subarray(0,2500));assert.ok(x.some(x=>Math.abs(x)>.01));assert.ok(x.every(Number.isFinite))}
 }
})
