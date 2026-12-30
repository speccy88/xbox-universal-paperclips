// Run with node --test tests/engine-test.mjs. No browser, network, or dependencies.
import { test } from 'node:test'
import assert from 'node:assert/strict'
import * as g from '../dist/engine.js'

const frame = 1 / 60
function tick(s, scale) {
  const parts = s.link >= 0 ? 1 : Math.ceil(frame * scale / 0.25)
  for (let i = 0; i < parts; i++) g.step(s, frame * scale / parts, frame / parts)
}
const advance = (s, seconds, scale = 1) => {
  for (let i = 0; i < Math.round(seconds / frame); i++) tick(s, scale)
}
function check(s) {
  assert.ok(g.valid(s), 'A playable state must pass save validation')
  assert.equal(s.clips, s.sold + s.inv)
  assert.ok(s.manual <= s.clips && s.steel >= 0 && s.ore >= 0)
  for (const k of ['cash', 'clips', 'wire', 'sold', 'inv', 'manual']) {
    assert.ok(Number.isSafeInteger(s[k]) && s[k] >= 0, k + ' must remain a nonnegative integer')
  }
}

test('Opening requires manual production, sales settle in whole clips, and the first jig costs $5', () => {
  const s = g.fresh()
  advance(s, 60)
  assert.equal(s.clips, 0)
  assert.equal(s.cash, 0)
  assert.equal(g.hire(s, 0), false)
  assert.equal(g.build(s), false)
  assert.equal(g.stop(s), false)
  const wire = s.wire
  for (let i = 0; i < 20; i++) assert.equal(g.press(s), 1)
  assert.equal(s.wire, wire - 20)
  assert.equal(g.build(s), false, 'Work alone cannot pay for equipment')
  advance(s, 1)
  assert.equal(s.sold, 0)
  advance(s, 1)
  assert.equal(s.sold, 1)
  assert.equal(s.cash, 25)
  advance(s, 40)
  assert.equal(s.cash, 500)
  assert.ok(g.build(s))
  assert.equal(s.cash, 0)
  assert.equal(s.work, 0)
  assert.equal(g.press(s), 3)
  advance(s, 60)
  assert.equal(s.clips, 23)
  assert.equal(s.manual, 23)
  check(s)
})

test('Out of cash and wire, the player can recover scrap, make a sale and pay for wire', () => {
  const s = g.fresh()
  assert.equal(g.salvage(s), false)
  assert.equal(g.buyWire(s), false)
  s.price = 100
  for (let n = s.wire; n > 0; n--) g.press(s)
  advance(s, 10)
  assert.equal(s.wire, 0)
  assert.equal(s.cash, 0)
  assert.equal(g.press(s), 0)
  assert.ok(g.salvage(s))
  assert.ok(s.wire > 0)
  assert.equal(g.salvage(s), false)
  g.press(s)
  s.price = 25
  advance(s, 180)
  const before = s.wire
  const price = g.wireCost(s)
  assert.ok(g.buyWire(s))
  assert.equal(s.wire, before + g.bundle(s))
  assert.equal(s.cash + price, s.price * s.sold)
  assert.ok(g.build(s))
  assert.equal(s.cash + price + 500, s.price * s.sold)
  check(s)
})

test('Every project requires both sufficient work and sufficient funds', () => {
  const s = g.fresh()
  for (let i = 0; i < g.projects.length; i++) {
    const work = g.target(s), cost = g.cost(s)
    s.cash = cost
    s.work = work - 1
    assert.equal(g.build(s), false)
    s.work = work
    s.cash--
    assert.equal(g.build(s), false)
    s.cash++
    assert.ok(g.ready(s))
    assert.ok(g.build(s))
    assert.equal(s.cash, 0)
    assert.equal(s.work, 0)
    assert.equal(s.stage, i + 1)
    if (i === 1) { assert.equal(s.staff[0], 1); assert.equal(g.rate(s), 1) }
    if (i < 19) assert.ok(g.era(s) < 6, 'AI must follow robotics and controls')
    if (i === 19) assert.equal(s.aiPrice, false, 'Forecasting only advises the player')
    if (i === 20) assert.equal(s.aiPrice, true)
    check(s)
  }
  assert.equal(g.build(s), false)
})

test('Staff roles unlock in sequence and charge the quoted cost up to their caps', () => {
  const s = g.fresh()
  for (let i = 0; i < g.roles.length; i++) {
    s.stage = g.needs[i] - 1
    s.cash = 1e9
    assert.equal(g.hire(s, i), false)
    s.stage++
    s.cash = g.hireCost(s, i) - 1
    assert.equal(g.hire(s, i), false)
    for (let n = 1; n <= 8; n++) {
      s.cash = g.hireCost(s, i)
      assert.ok(g.hire(s, i))
      assert.equal(s.staff[i], n)
      assert.equal(s.cash, 0)
    }
    s.cash = 1e9
    assert.equal(g.hire(s, i), false)
  }
  const bare = Object.assign(g.fresh(), {stage:s.stage})
  assert.ok(g.output(s) > g.output(bare))
  assert.ok(g.capacity(s) > g.capacity(bare))
  advance(s, 3)
  advance(bare, 3)
  assert.ok(s.health > bare.health)
  assert.ok(s.work > s.clips)
  check(s)
})

test('Stopping the line preserves hand tools. Automatic ordering resumes an empty line', () => {
  const s = Object.assign(g.fresh(), {stage:5, wire:0})
  s.cash = g.wireCost(s)
  advance(s, 1)
  assert.ok(s.clips > 0)
  assert.equal(s.wire + s.clips, g.bundle(s))
  assert.equal(s.cash, s.sold * s.price)
  assert.ok(g.stop(s))
  const clips = s.clips
  advance(s, 5)
  assert.equal(s.clips, clips)
  assert.ok(g.press(s))
  assert.ok(g.stop(s))
  assert.ok(g.rate(s) > 0)
  check(s)
})

for (const [i, name] of g.products.entries()) {
  test(name.split('|')[0] + ' contract completes at a running line and pays exactly once', () => {
    const s = g.fresh()
    assert.equal(g.accept(s, i), false)
    // Start with an empty steel buffer and the drawing mill running for all steel contracts.
    s.stage = i === 0 ? 2 : Math.max(8, g.quotes(s)[i].required)
    s.reorder = false
    s.wire = g.bundle(s)
    s.staff[0] = 5
    const order = g.quotes(s)[i]
    assert.ok(g.accept(s, i))
    assert.equal(g.accept(s, 0), false)
    for (let second = 0; second < 600 && s.order; second++) advance(s, 1)
    assert.ok(!s.order, 'Completed ' + s.order?.done + ' of ' + order.amount + ' in 600 seconds')
    advance(s, 10)
    assert.equal(s.jobs, 1)
    assert.equal(s.cash, order.pay + s.price * s.sold)
    assert.equal(s.work, order.boost + s.clips)
    check(s)
  })
}

test('Late local stops postpone dispatch briefly, then operational controls are revoked', () => {
  const s = Object.assign(g.fresh(), {stage:g.projects.length, plants:12, link:0, cash:1e10})
  advance(s, 1)
  for (let i = 0; i < 2; i++) {
    assert.ok(g.stop(s))
    const link = s.link, clips = s.clips
    assert.equal(g.stop(s), false)
    advance(s, 11)
    assert.equal(s.link, link)
    assert.ok(s.clips > clips, 'The other plants continue producing')
    advance(s, 2)
  }
  assert.equal(g.stop(s), false)
  advance(s, 88)
  assert.equal(g.press(s), 0)
  assert.equal(g.buyWire(s), false)
  assert.equal(g.hire(s, 0), false)
  assert.equal(g.accept(s, 0), false)
  assert.ok(s.claims > 0)
  check(s)
})

test('Saving an unfilled contract and resuming it does not change the simulation', () => {
  const s = Object.assign(g.fresh(), {stage:2})
  g.accept(s, 0)
  advance(s, 12.5)
  const copy = JSON.parse(JSON.stringify(s))
  check(copy)
  advance(s, 60)
  advance(copy, 60)
  assert.deepEqual(copy, s)
  assert.equal(s.jobs, 1)
  assert.equal(g.valid({...s, inv:s.inv + 1}), false)
})

// No free resources, time jumps, direct progression changes or simulated clicks after dispatch.
for (const speed of [1, 5, 30, 120]) {
  test('Full playthrough at ×' + speed + ', including the automatic ending', t => {
    const s = g.fresh(), times = []
    const staff = [5, 2, 5, 2]
    let frames = 0
    for (; s.link < 0 && frames < 60 * 60 * 60 * 18 / speed; frames++) {
      if (frames % 20 === 0) {
        if (g.ready(s)) {
          assert.ok(g.build(s))
          times.push(frames * frame)
          check(s)
        } else if (s.stage < 5 || frames % 240 === 0) g.press(s)
        if (s.link >= 0) break
        if (!s.wire && s.cash < g.wireCost(s)) g.salvage(s)
        if (s.stage < 5 && s.wire < 100 && s.cash >= g.wireCost(s)) g.buyWire(s)
        if (s.stage >= 10) s.drive = 2
        if (s.stage >= 2 && !s.aiPrice) s.price = g.best(s)
        for (const i of [2, 0, 1, 3]) {
          if (s.staff[i] < staff[i] && s.cash >= (s.stage < 6 ? 4 : 1.5) * g.hireCost(s, i)) g.hire(s, i)
        }
      }
      tick(s, speed)
    }
    assert.equal(times.length, g.projects.length, 'Stalled before project ' + (s.stage + 1))
    assert.ok(times[19] > times[21] * 0.75, 'Most of the active game should precede AI')
    const manual = s.manual, clips = s.clips, plants = s.plants
    advance(s, 120, speed)
    assert.equal(s.manual, manual)
    assert.ok(s.clips > clips && s.plants > plants)
    assert.equal(s.staff.reduce((sum, n) => sum + n, 0), 0)
    assert.ok(s.feed.some(item => item.msg.includes('Neuralese')))
    assert.ok(s.link > 119 && s.link < 121, 'Ending follows elapsed real time')
    advance(s, 7, speed)
    assert.equal(s.phase, g.takeover.length - 1)
    assert.equal(s.feed[0].msg.split('|')[0], 'No human input needed anymore')
    advance(s, 20, speed)
    check(s)
    const ended = structuredClone(s)
    advance(s, 2, speed)
    assert.deepEqual(s, ended)
    const minutes = seconds => (seconds / 60).toFixed(1)
    t.diagnostic('First hire at ' + minutes(times[1]) + ' min, AI at ' + minutes(times[19]) +
      ' min, dispatch at ' + minutes(times[21]) + ' min, full fade at ' + minutes(times[21] + 146) + ' min')
  })
}

test('Wire drawing, spending and expansion are independent of frame rate',()=>{
  for(const initial of [
    {stage:8, steel:10000, wire:2000, staff:[8,2,0,0]},
    {stage:g.projects.length, plants:12, link:0}
  ]){
    function run(hz,speed=1){
      const s=Object.assign(g.fresh(),structuredClone(initial))
      const n=120*hz/(s.link<0?speed:1)
      for(let i=0;i<n;i++)g.step(s,speed/hz,1/hz)
      check(s)
      return s
    }
    const reference=run(60)
    for(const [hz,speed] of [[4,1],[15,1],[60,5],[60,30],[60,120],[120,1],[144,1]]){
      const result=run(hz,speed)
      assert.ok(Math.abs(result.tickPart-reference.tickPart)<1e-8)
      assert.deepEqual({...result,tickPart:0},{...reference,tickPart:0})
    }
    if(initial.stage===8){
      const fromMill=reference.wire+reference.clips-initial.wire-g.bundle(reference)
      assert.equal(fromMill,120*g.base(reference)*1.2)
      assert.equal(reference.cash,reference.sold*reference.price-g.wireCost(reference))
    }
  }
})

test('A steel contract can finish without wire, but only when the line is enabled',()=>{
  const s=Object.assign(g.fresh(),{stage:7,wire:0,reorder:false})
  const quote=g.quotes(s)[1]
  assert.ok(g.accept(s,1))
  assert.ok(g.stop(s))
  advance(s,10)
  assert.ok(s.steel>0)
  assert.equal(s.order.done,0)
  assert.ok(g.stop(s))
  advance(s,130)
  assert.equal(s.jobs,1)
  assert.equal(s.cash,quote.pay)
  assert.equal(s.clips,0)
  assert.equal(s.wire,0)
  assert.equal(s.order,null)
  check(s)
})

test('A wire-limited mill preserves earlier log entries',()=>{
  const s=Object.assign(g.fresh(),{stage:8,staff:[8,2,0,0],wire:0,reorder:false})
  const opening=s.feed[0]
  advance(s,120)
  assert.ok(s.clips>4000)
  assert.equal(s.feed.at(-1),opening)
  assert.ok(s.feed.length<6)
  check(s)
})

test('An invalid save cannot crash the game or restore a malformed contract',()=>{
  const s=Object.assign(g.fresh(),{stage:7})
  assert.ok(g.accept(s,1))
  check(s)
  for(const bad of [
    {staff:'oops'},{feed:[]},{order:{}},{sold:-1,inv:1},{drive:7},{stage:g.projects.length},
    {phase:64},{feed:[null]},{stopped:'false'},{price:1.5},{drawPart:2},{tickPart:-1},
    {order:{...s.order,pay:1e15}},{order:{...s.order,p:'<b>X</b>'}},
    {order:{...s.order,done:s.order.amount}},{order:{...s.order,part:'4'}}
  ])assert.equal(g.valid({...s,...bad}),false,JSON.stringify(bad))
  s.stage=8
  check(s) // Contract still has its original quote after the upgrade.
  g.step(s,1/144)
  const copy=JSON.parse(JSON.stringify(s))
  advance(s,120)
  advance(copy,120)
  assert.deepEqual(copy,s)
  assert.equal(s.jobs,1)
  check(s)
})

test('Invalid staff and contract indices cannot corrupt funds or inventory',()=>{
  const s=Object.assign(g.fresh(),{stage:14,cash:10000000})
  const original=structuredClone(s)
  for(const i of [-1, 4, .5, NaN, 'length']){
    assert.equal(g.hire(s,i),false)
    assert.equal(g.accept(s,i),false)
  }
  assert.deepEqual(s,original)
})

test('Price advice allows for current availability and contracts',()=>{
  const s=Object.assign(g.fresh(),{stage:20})
  const price=g.best(s)
  g.accept(s,0)
  assert.ok(g.best(s)>=price)
  s.price=35
  g.stop(s)
  assert.equal(g.best(s),35)
  s.clips=s.inv=1000
  assert.ok(g.capacity(s,g.best(s))>0)
})

test('The first bulk order uses unsold clips and pays immediately on the twelfth press',()=>{
  const s=g.fresh()
  assert.deepEqual(g.bulkQuote(s),{stage:0,amount:12,pay:420,boost:0})
  assert.ok(g.canReserve(s))
  for(let n=0;n<5;n++)g.press(s)
  assert.ok(g.reserve(s))
  assert.equal(s.bulk,0)
  assert.equal(g.canReserve(s),false)
  assert.equal(g.reserve(s),false)
  advance(s,120,5)
  assert.equal(s.sold,0)
  assert.equal(s.inv,5)
  assert.equal(s.cash,0)
  for(let n=0;n<7;n++)g.press(s)
  assert.equal(s.inv,0)
  assert.equal(s.sold,12)
  assert.equal(s.cash,420)
  assert.equal(s.work,12)
  assert.equal(s.bulk,null)
  assert.equal(s.lastBulk,0)
  assert.equal(g.reserve(s),false)
  assert.equal(g.cancelBulk(s),false)
  g.press(s)
  advance(s,5)
  assert.equal(s.cash,445)
  assert.equal(s.jobs,0)
  check(s)
})

test('Bulk quotes follow the current stage, ship from existing stock and cannot be repeated',()=>{
  const s=g.fresh()
  for(let stage=0;stage<g.projects.length;stage++){
    const amount=stage===0?12:stage===1?24:g.base(s)*45
    const q={stage,amount,pay:amount*35,boost:stage<2?0:amount}
    assert.deepEqual(g.bulkQuote(s),q)
    s.inv+=q.amount+1;s.clips+=q.amount+1
    const {cash,work,sold,inv}=s
    assert.ok(g.reserve(s))
    assert.equal(s.bulk,null)
    assert.equal(s.lastBulk,stage)
    assert.equal(s.cash,cash+q.pay)
    assert.equal(s.work,work+q.boost)
    assert.equal(s.inv,inv-q.amount)
    assert.equal(s.sold,sold+q.amount)
    assert.equal(g.reserve(s),false)
    check(s)
    s.work=g.target(s);s.cash=g.cost(s)
    assert.ok(g.build(s))
  }
  assert.equal(g.canReserve(s),false)
  assert.equal(g.reserve(s),false)
  check(s)
})

test('Cancelling a bulk order restores retail sales without removing money, stock or progress',()=>{
  const s=g.fresh()
  for(let i=0;i<5;i++)g.press(s)
  advance(s,1)
  const before=structuredClone(s)
  assert.ok(g.reserve(s))
  advance(s,30)
  assert.ok(g.cancelBulk(s))
  for(const key of ['inv','sold','clips','wire','work','cash','jobs','salesPart','lastBulk'])assert.equal(s[key],before[key])
  assert.ok(g.canReserve(s))
  advance(s,1)
  assert.equal(s.sold,1)
  assert.equal(s.cash,25)
  assert.ok(g.reserve(s))
  check(s)
})

test('Accepted bulk orders retain the original quote after an upgrade and a save reload',()=>{
  const s=Object.assign(g.fresh(),{cash:500,work:20})
  assert.ok(g.reserve(s))
  g.press(s)
  assert.ok(g.build(s))
  assert.equal(s.stage,1)
  assert.deepEqual(g.bulkQuote(s),{stage:0,amount:12,pay:420,boost:0})
  const copy=JSON.parse(JSON.stringify(s))
  check(copy)
  for(let i=0;i<4;i++)g.press(copy)
  assert.equal(copy.inv,1)
  assert.equal(copy.cash,420)
  assert.equal(copy.lastBulk,0)
  assert.deepEqual(g.bulkQuote(copy),{stage:1,amount:24,pay:840,boost:0})
  assert.ok(g.canReserve(copy))
  check(copy)
})

test('Industrial contracts and bulk clip sales run independently on a shared line',()=>{
  const s=Object.assign(g.fresh(),{stage:2,price:100})
  const contract=g.quotes(s)[0],bulk=g.bulkQuote(s)
  assert.ok(g.accept(s,0))
  assert.ok(g.reserve(s))
  advance(s,70)
  assert.equal(s.jobs,1)
  assert.equal(s.lastBulk,2)
  assert.equal(s.bulk,null)
  assert.equal(s.order,null)
  assert.equal(s.cash,contract.pay+bulk.pay)
  assert.equal(s.work,s.clips+contract.boost+bulk.boost)
  assert.equal(s.wire+s.clips+contract.amount,1000)
  assert.equal(s.sold,bulk.amount)
  check(s)
})

test('Dispatch releases a pending reservation without selling stock or granting credit',()=>{
  const s=Object.assign(g.fresh(),{stage:21,plants:12,clips:5,inv:5})
  s.cash=g.cost(s);s.work=g.target(s)
  assert.ok(g.reserve(s))
  assert.ok(g.build(s))
  assert.equal(s.bulk,null)
  assert.equal(s.lastBulk,-1)
  assert.equal(s.inv,5)
  assert.equal(s.cash,0)
  assert.equal(s.work,0)
  assert.equal(g.canReserve(s),false)
  assert.equal(g.reserve(s),false)
  assert.equal(g.valid({...s,bulk:21}),false)
  check(s)
})

test('Legacy saves accept new reservations and malformed bulk state is rejected',()=>{
  const s=g.fresh()
  delete s.bulk;delete s.lastBulk
  check(s)
  assert.ok(g.canReserve(s))
  assert.ok(g.reserve(s))
  check(s)
  for(const invalid of [
    {bulk:-1},{bulk:'0'},{bulk:.5},{bulk:1},{lastBulk:0},{lastBulk:-2},{lastBulk:null},
    {lastBulk:1},{lastBulk:'0'},{inv:12,clips:12}
  ])assert.equal(g.valid({...s,...invalid}),false,JSON.stringify(invalid))
  for(let i=0;i<12;i++)g.press(s)
  assert.equal(s.lastBulk,0)
  check(s)
})
