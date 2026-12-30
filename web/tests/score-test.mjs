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
