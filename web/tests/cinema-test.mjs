import {test} from 'node:test'
import assert from 'node:assert/strict'
import {readFileSync} from 'node:fs'
import {layout,shotAt} from '../dist/cinema.js'
import {stacks} from '../dist/skyline.js'
import {projects,takeover} from '../dist/engine.js'

test('The installed plant grows on a fixed plot and keeps its footprint between shots',()=>{
 let lastWidth=0,lastStackCount=0
 for(let stage=0;stage<=projects.length;stage++){
  const {x,y,w,h}=layout(stage)
  assert.ok(w>=lastWidth&&x>=0&&y>=0&&x+w<=768&&y+h<=512)
  assert.ok(stacks(stage).length>=lastStackCount)
  lastWidth=w;lastStackCount=stacks(stage).length
  if(stage<22){
   const first=shotAt(stage,-1,0).key
   if(stage>0)assert.notEqual(first,shotAt(stage-1,-1,0).key)
   if(stage>=2){
    assert.notEqual(first,shotAt(stage,-1,5.7).key)
    assert.equal(first,shotAt(stage,-1,11.3).key)
   }
  }
 }
 assert.equal(stacks(0).length,0)
 assert.equal(stacks(22).length,14)
})
test('Each timed dispatch has a second shot and the three articulated walkers appear',()=>{
 const all=new Set()
 for(let i=0;i<takeover.length-1;i++){
  const a=shotAt(22,i,0),b=shotAt(22,i,4.5)
  assert.notDeepEqual(a,b)
  for(const shot of [a,b])for(const walker of shot.actors)all.add(walker)
 }
 assert.deepEqual([...all].sort(),['cyborg','dog','spider'])
 for(const name of all){
  const bytes=readFileSync(new URL('../dist/'+name+'.gif',import.meta.url))
  assert.match(bytes.toString('ascii',0,6),/^GIF89a$/)
  const gce=Buffer.from([0x21,0xf9,4])
  let count=0
  for(let j=bytes.indexOf(gce);j>=0;j=bytes.indexOf(gce,j+3)){
   if(bytes[j+6]===0&&bytes.readUInt16LE(j+4)===5)count++
  }
  assert.equal(count,24)
 }
})

