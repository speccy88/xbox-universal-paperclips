import {test} from 'node:test'
import assert from 'node:assert/strict'
import * as g from '../dist/engine.js'
import {hint,newBoard} from '../dist/circuit.js'
import {shotAt} from '../dist/cinema.js'
const copy=s=>JSON.parse(JSON.stringify(s))
const network=()=>Object.assign(g.fresh(),{stage:22,phase:0,link:0,plants:12})
function finish(s){
 const n=g.relayCount(s)
 let count=0
 while(g.relayCount(s)===n){
  assert.ok(count++<80)
  const i=hint(n,g.board(s))
  assert.ok(g.turnTile(s,i))
  assert.ok(g.valid(copy(s)))
 }
 assert.equal(g.relayCount(s),n+1)
}
test('Relay progression follows equipment, survives saves and cannot award duplicate points',()=>{
 let s=g.fresh()
 assert.ok(g.turnTile(s,1))
 s=copy(s)
 assert.ok(g.valid(s))
 assert.notDeepEqual(s.board,newBoard(0))
 for(let n=0;n<7;n++){
  s.stage=g.thresholds[n]
  assert.equal(g.relayCount(s),n)
  assert.equal(g.available(s),true)
  finish(s)
  assert.equal(g.available(s),false)
  assert.equal(g.turnTile(s,0),false)
  assert.equal(g.unassigned(s),0)
  s=copy(s)
 }
 assert.equal(g.board(s),null)
})
test('Automatic rewards affect manual output, machine rate and actual retail capacity',()=>{
 const s=g.fresh()
 finish(s)
 assert.deepEqual(s.power,[1,0,0])
 assert.equal(g.press(s),2)
 assert.equal(s.wire,998)
 s.stage=2;s.staff[0]=1
 const out=g.output(s)
 finish(s)
 assert.equal(g.output(s),out*1.12)
 g.step(s,25)
 assert.equal(s.clips,30)
 assert.equal(s.wire,970)
 s.stage=4
 const capacity=g.capacity(s)
 finish(s)
 assert.equal(g.capacity(s),capacity*1.2)
 assert.ok(g.valid(s))
})
test('Legacy allocations are retained and unspent points are granted only once',()=>{
 const s=Object.assign(g.fresh(),{stage:4,relays:3,power:[0,2,0]})
 g.applyBonuses(s);g.applyBonuses(s)
 assert.deepEqual(s.power,[0,2,1])
 assert.equal(g.unassigned(s),0)
 assert.ok(g.valid(s))
})
test('Save validation rejects altered tiles, excessive bonuses and unearned access',()=>{
 const s=g.fresh()
 for(const patch of [{relays:2},{board:[5]},{board:newBoard(0).fill(0)},{power:[1,0,0]},
  {power:[0,0,0,0]},{power:[0,-1,0]},{island:true},{relays:1,power:[0,1,1]}]){
  assert.equal(g.valid({...s,...patch}),false)
 }
 assert.ok(g.valid(s))
 assert.equal(g.relayCount(s),0)
})
test('Local control needs five circuits, confirmation and access before the 80 s cutoff',()=>{
 const s=network()
 for(let i=0;i<5;i++){
  assert.equal(g.isolate(s),false)
  finish(s)
 }
 const untouched=copy(s)
 assert.ok(g.isolate(s))
 assert.equal(g.isolate(s),false)
 assert.equal(s.power,undefined)
 g.step(s,62)
 assert.equal(s.staff[0],1)
 assert.ok(g.valid(copy(s)))
 g.step(untouched,80)
 assert.equal(untouched.phase,9)
 assert.equal(g.isolate(untouched),false)
 assert.equal(g.available(untouched),false)
 assert.equal(untouched.staff[0],0)
 for(let i=10;i<14;i++){
  assert.equal(shotAt(22,i,1,true).key,'island'+(i-10))
  assert.notEqual(shotAt(22,i,1,false).key,'island'+(i-10))
 }
 for(const run of [s,untouched]){
  g.step(run,147)
  assert.equal(run.phase,14);assert.ok(g.valid(copy(run)))
  assert.equal(run.feed[0].msg,g.message(run,14))
 }
 assert.notEqual(s.feed[0].msg,untouched.feed[0].msg)
})

