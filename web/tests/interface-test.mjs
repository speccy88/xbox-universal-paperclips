// Exercise the actual bundled handlers with a small in-memory document model.
// This is a logic test. CSS layout, rendering, touch hardware and audio are not emulated.
import {build} from '../bundle.mjs'
import {test} from 'node:test'
import assert from 'node:assert/strict'
import vm from 'node:vm'
import * as game from '../dist/engine.js'
import {sequences} from '../dist/commission.js'
const source=build(), script=source.match(/<script>([\s\S]+)<\/script>/)[1]
function run(w,h,lang=0,start,storage=new Map()){
 const handlers={},frames=[],targets={},log=[],gamepads=[],downloads=[]
 let ms=0,blob
 class Target{
  style={setProperty(){}};dataset={};classList={toggle(){}};innerHTML='';textContent='';hidden=false
  addEventListener(key,fn){handlers[key]=fn}
  getContext(){
   const canvas={drawImage(...args){log.push(args.slice(1,5))},createRadialGradient(){return {addColorStop(){}}}}
   canvas.createLinearGradient=canvas.createRadialGradient
   return new Proxy(canvas,{get:(ctx,key)=>ctx[key]??(()=>{})})
  }
  append(){}animate(){}remove(){}matches(){return false}contains(){return false}querySelector(){return null}
  closest(){return this}
  click(){if(this.download)downloads.push({name:this.download,blob})}
 }
 class Pic{naturalWidth=500}
 class Sound{play(){return Promise.resolve()}}
 const doc=new Target()
 for(const v of source.matchAll(/\bid="(\w+)"/g))targets[v[1]]=new Target()
 doc.documentElement=new Target();doc.body=new Target();doc.querySelector=()=>new Target();doc.querySelectorAll=()=>[]
 doc.getElementById=id=>targets[id];doc.createElement=()=>new Target()
 const key='paperclipworks.v1'
 if(start)storage.set(key,JSON.stringify(start))
 if(!storage.get(key+'.options'))storage.set(key+'.options',JSON.stringify({lang,speed:120}))
 const context=vm.createContext({document:doc,innerWidth:w,innerHeight:h,performance:{now:()=>ms},Blob,URL:{createObjectURL:b=>{blob=b;return 'blob:test'},revokeObjectURL(){}},navigator:{getGamepads:()=>gamepads},
  Image:Pic,Audio:Sound,requestAnimationFrame:fn=>frames.push(fn),addEventListener:(k,f)=>handlers[k]=f,
  clearTimeout(){},setTimeout(){},matchMedia:q=>({matches:q.includes('979px')?(w<=979||h<=650):q.includes('550px')?h<=550:false}),
  localStorage:{getItem:k=>storage.get(k),setItem:(k,v)=>storage.set(k,v),removeItem:k=>storage.delete(k)}})
 vm.runInContext(script,context)
 function tick(seconds=.25){
  const to=ms+1000*seconds
  while(ms<to){ms=Math.min(to,ms+250);const fns=frames.splice(0);for(const f of fns)f(ms)}
 }
 function button(action){const target=new Target();target.dataset.action=action;return target}
 function click(k){handlers.click({target:button(k),detail:0})}
 function pointer(action){
  const target=button(action)
  const event={target,isPrimary:true,pointerType:'mouse',button:0,pointerId:1}
  handlers.pointerdown(event)
  return (cancel=false)=>{
   handlers[cancel?'pointercancel':'pointerup'](event)
   handlers.lostpointercapture(event)
   if(!cancel)handlers.click({...event,detail:1})
  }
 }
 async function upload(text){
  click('import')
  const file=targets.importFile
  file.files=[new Blob([text],{type:'application/json'})]
  await file.onchange({target:file})
 }
 function state(){handlers.pagehide();return JSON.parse(storage.get(key))}
 return {targets,handlers,tick,click,state,storage,doc,log,gamepads,pointer,upload,downloads}
}
test('Offline build inlines scripts, art, audio and font',()=>{
 assert.equal(source.match(/<script/g).length,1)
 assert.ok(!source.includes('src="app.js"')&&!source.includes('href="style.css"'))
 for(const [key,count] of [['data:image/webp',10],['data:image/gif',3],['data:font/ttf',1],['data:audio/wav',5]])assert.equal(source.split(key).length-1,count)
 assert.ok(source.includes('height:100dvh')&&source.includes('overflow:hidden')&&!source.includes('overflow:auto'))
})
for(const [w,h,lang] of [[390,844,0],[844,390,0],[320,568,1],[932,430,1],[1440,900,0],[1280,720,1]]){
 test('Interface actions at '+w+'×'+h+' in '+(lang?'French':'English'),()=>{
  const u=run(w,h,lang),{targets:t,handlers:e,tick,click,state,doc}=u
  const mobile=w<980
  assert.equal(doc.documentElement.lang,lang?'fr':'en')
  assert.ok(t[mobile?'mobileStats':'production'].innerHTML.includes(lang?'Trombones':'Clips')||!mobile&&t.production.innerHTML.includes('Paperclips'))
  assert.equal(u.log[0][2],1536)
  tick(2);assert.equal(state().clips,0)
  for(let i=0;i<20;i++)click('press')
  tick(1)
  assert.equal(state().cash,500)
  if(mobile)click('up')
  click('build0')
  assert.equal(state().stage,1)
  for(let i=0;i<14;i++){e.keydown({code:'Space',preventDefault(){}});e.keyup({code:'Space'})}
  tick(1)
  if(mobile)click('up')
  click('build0')
  assert.equal(state().stage,2);assert.equal(u.log.at(-1)[2],768)
  tick(1)
  if(mobile)click('supply')
  if(mobile)click('page1')
  click('minus');assert.equal(state().price,24)
  click('plus');assert.equal(state().price,25)
  click('close')
  for(const action of ['ops','jobs','up','log','pause','settings','guide']){
   click(action);assert.ok(t.dialog.innerHTML.includes('dialogTitle'))
   assert.equal(t.shade.hidden,false);click('close');assert.equal(t.shade.hidden,true)
  }
  click('pause');const frozen=state();tick(1);assert.deepEqual(frozen,state())
  click('pause');tick(1);assert.ok(state().t>frozen.t)
  doc.hidden=true;tick(1);const hidden=state();tick(1);assert.deepEqual(state(),hidden)
  doc.hidden=false
  const reload=run(w,h,lang,null,u.storage);assert.deepEqual(reload.state(),state())
  click('settings');click('lang');assert.equal(doc.documentElement.lang,lang?'en':'fr')
  click('reset');click('confirmReset');assert.equal(state().clips,0)
 })
}
test('Optional commissioning panels accept input and the network completes its own sequence',()=>{
 for(const [id,seq] of Object.entries(sequences)){
  const n=Number(id)
  if(n===22)continue
  const s=Object.assign(game.fresh(),{stage:n,work:1e9,cash:1e11})
  const u=run(375,700,0,s)
  u.click('settings');u.click('puzzles');u.click('close')
  u.click('up');u.click('build0')
  assert.ok(u.targets.dialog.innerHTML.includes('step0'))
  u.click('step2');assert.equal(u.state().stage,n)
  seq.steps.forEach((_,i)=>u.click('step'+i));assert.equal(u.state().stage,n+1)
 }
 const s=Object.assign(game.fresh(),{stage:21,work:1e9,cash:1e11,plants:12})
 const u=run(375,740,0,s)
 u.click('up');u.click('build0');u.tick(12)
 assert.ok(u.targets.dialog.innerHTML.includes('confirmed'))
 u.tick(6);assert.ok(u.targets.shade.hidden)
 u.tick(75);assert.equal(u.targets.press.disabled,true)
 u.tick(35);assert.equal(u.targets.lastline.textContent,'No human input needed anymore')
 u.tick(20);assert.equal(u.targets.restart.hidden,false)
 assert.equal(u.state().phase,14)
 u.click('replay');assert.equal(u.state().stage,0)
})
test('Pointer clicks, long presses, cancelled touches and price repeats use elapsed time',()=>{
 const {pointer,tick,state}=run(1366,768)
 tick(2)
 const releaseTap=pointer('press')
 tick(.1);assert.equal(state().clips,0)
 releaseTap();tick(.75);assert.equal(state().clips,1)
 const releaseHold=pointer('press')
 tick(.33);assert.equal(state().clips,1)
 tick(.02);assert.equal(state().clips,2)
 tick(.5);const held=state().clips;assert.ok(held>2)
 releaseHold();tick(1);assert.equal(state().clips,held,'release click does not add a batch')
 const cancel=pointer('press')
 tick(.1);cancel(true);tick(1);assert.equal(state().clips,held)
 for(const [action,sign] of [['plus',1],['minus',-1]]){
  const start=state().price,release=pointer(action)
  tick(.8);const next=state().price
  assert.ok((next-start)*sign>1)
  release();tick(1);assert.equal(state().price,next)
 }
})
test('Space makes one batch on keydown, repeats independently of OS keys, then stops on keyup, blur, hide or pause',()=>{
 const {handlers:e,doc,tick,state,click}=run(390,844)
 const key={key:' ',code:'Space',preventDefault(){}}
 for(const stop of [()=>e.keyup(key),()=>e.blur(),()=>{
  doc.hidden=true;e.visibilitychange();tick(.1);doc.hidden=false;e.visibilitychange()
 },()=>{click('pause');click('pause')}]){
  const initial=state().clips
  e.keydown(key);tick(.1);e.keydown({...key,repeat:true})
  assert.equal(state().clips,initial+1)
  tick(.75);const next=state().clips
  assert.ok(next>initial+1)
  stop();tick(1);assert.equal(state().clips,next)
 }
})
test('Gamepad taps, hold and disconnect preserve button edges and pause behavior',()=>{
 const u=run(1366,768)
 const buttons=Array.from({length:16},()=>({pressed:false})),pad={buttons,axes:[0,0]}
 u.gamepads.push(pad)
 buttons[0].pressed=true;u.tick(.1);assert.equal(u.state().clips,1)
 buttons[0].pressed=false;u.tick(.5);assert.equal(u.state().clips,1)
 buttons[0].pressed=true;u.tick(.1);assert.equal(u.state().clips,2)
 u.tick(1);let n=u.state().clips;assert.ok(n>2)
 buttons[0].pressed=false;u.tick(1);assert.equal(u.state().clips,n)
 buttons[0].pressed=true;u.tick(.5);n=u.state().clips
 u.gamepads.pop();u.tick(1);assert.equal(u.state().clips,n)
 buttons[0].pressed=false;u.gamepads.push(pad)
 buttons[9].pressed=true;u.tick(.25);assert.ok(u.targets.dialog.innerHTML.includes('Game paused'))
})
for(const [w,h,lang] of [[1440,900,0],[390,844,1]]){
 const label=lang?'French phone':'English desktop'
 test('Bulk reservation, partial fill, reload, delivery and upgrade objective on '+label,()=>{
  const {click,tick,state,targets:t,storage}=run(w,h,lang)
  const q=game.bulkQuote(state())
  click('jobs')
  assert.ok(t.dialog.innerHTML.includes(lang?'Commande de trombones':'Paperclip order'))
  assert.match(t.dialog.innerHTML,/data-action="reserve"/)
  click('reserve')
  assert.equal(state().bulk,0,'stage zero is a valid pending reservation')
  assert.equal(t.orderStrip.hidden,false)
  assert.match(t.orderStrip.innerHTML,/0 \/ 12/)
  for(let i=0;i<6;i++)click('press')
  tick(1)
  assert.equal(state().sold,0);assert.equal(state().inv,6)
  assert.match(t.orderStrip.innerHTML,/6 \/ 12/)
  assert.match(t.orderStrip.innerHTML,/width:50\.0%/)
  assert.match(t[w<980?'mobileGoal':'objective'].innerHTML,/6 \/ 20/)
  if(w<980)click('market')
  assert.ok(t[w<980?'dialog':'market'].innerHTML.includes(lang?'En attente':'On hold'))
  if(w<980)click('close')
  const u=run(w,h,lang,null,storage)
  assert.deepEqual(u.state(),state())
  for(let i=6;i<q.amount;i++)u.click('press')
  const delivered=u.state()
  assert.equal(delivered.bulk,null);assert.equal(delivered.lastBulk,0)
  assert.equal(delivered.sold,q.amount);assert.equal(delivered.cash,q.pay)
  assert.equal(u.targets.orderStrip.hidden,true)
  assert.match(u.targets.notice.textContent,lang?/Commande livrée/:/Order delivered/)
  u.click('jobs')
  assert.doesNotMatch(u.targets.dialog.innerHTML,/data-action="reserve"/)
  u.click('close')
  for(let i=q.amount;i<20;i++)u.click('press')
  u.tick(1)
  assert.match(u.targets[w<980?'mobileGoal':'objective'].innerHTML,/data-action="build0"/)
  u.click('build0');u.click('jobs')
  assert.equal(u.state().stage,1)
  assert.match(u.targets.dialog.innerHTML,/data-action="reserve"/)
 })
 test('Live statistics, simulated rates and all upgrade pages on '+label,()=>{
  const {targets:t,tick,click,state}=run(w,h,lang,Object.assign(game.fresh(),{stage:2}))
  tick(2)
  if(w<980){click('supply');assert.match(t.dialog.innerHTML,/data-action="page2"/);click('page2')}
  else {assert.match(t.desktopNav.innerHTML,/data-action="metrics"/);click('metrics')}
  assert.match(t.dialog.innerHTML,lang?/Production auto/:/Automated output/)
  assert.match(t.dialog.innerHTML,/<polyline/)
  assert.match(t.dialog.innerHTML,/>1(?:[,.]0)?\/s</,'1 clip per simulation second at 120×')
  assert.match(t.dialog.innerHTML,/data-action="roadmap"/)
  assert.match(t.era.innerHTML,/data-action="roadmap"/)
  click('roadmap')
  const before=state()
  assert.ok(t.dialog.innerHTML.includes(game.projects[2][0].split('|')[lang]))
  assert.match(t.dialog.innerHTML,/roadRow current/)
  assert.match(t.dialog.innerHTML,/2 \/ 22/)
  for(const [i,era] of game.eras.entries()){
   if(i)click('page'+i)
   assert.ok(t.dialog.innerHTML.includes(era.split('|')[lang]))
   for(const [name,,,,,,group] of game.projects)if(group===i)assert.ok(t.dialog.innerHTML.includes(name.split('|')[lang]))
   tick(.25)
  }
  assert.deepEqual(state(),before,'reading the upgrade path pauses production')
  click('close');tick(.25);assert.ok(state().clips>before.clips)
 })
}
test('Cancelling a bulk order releases existing stock for ordinary sales',()=>{
 const {click,tick,state,targets:t}=run(390,844)
 click('jobs');click('reserve');click('press');click('press')
 click('jobs');assert.match(t.dialog.innerHTML,/data-action="unreserve"/)
 click('unreserve')
 assert.equal(t.orderStrip.hidden,true);assert.equal(state().bulk,null)
 assert.equal(state().inv,2);assert.equal(state().cash,0)
 tick(1);assert.equal(state().inv,0);assert.equal(state().cash,50)
 click('jobs');assert.match(t.dialog.innerHTML,/data-action="reserve"/)
})
test('Immediate bulk delivery pays only the agreed quantity and automated delivery grants project credit',()=>{
 const manual=run(1366,768)
 for(let n=0;n<14;n++)manual.click('press')
 manual.click('jobs');assert.match(manual.targets.dialog.innerHTML,/Deliver now/)
 manual.click('reserve');assert.equal(manual.state().inv,2)
 assert.equal(manual.state().cash,420);assert.equal(manual.state().sold,12)
 const u=run(390,844,0,Object.assign(game.fresh(),{stage:2})),q=game.bulkQuote(u.state())
 u.click('jobs');u.click('reserve');u.tick(.25)
 assert.equal(u.state().sold,0);assert.match(u.targets.orderStrip.innerHTML,/30 \/ 45/)
 u.tick(.25);assert.equal(u.state().lastBulk,2);assert.equal(u.targets.orderStrip.hidden,true)
 const after=u.state()
 assert.equal(after.work,after.clips+q.boost)
 assert.equal(after.cash,q.pay+(after.sold-q.amount)*after.price)
})
test('Export and import preserve pending work, require confirmation, and keep language local',async()=>{
 const original=run(1440,900)
 original.click('jobs');original.click('reserve');original.click('press')
 original.click('settings');original.click('page1');original.click('export')
 const [download]=original.downloads
 assert.match(download.name,/\.json$/)
 const contents=await download.blob.text(),expected=original.state()
 assert.deepEqual(JSON.parse(contents).state,expected)
 const {click,tick,targets:t,upload,state,doc}=run(390,844,1)
 click('settings');click('page1')
 const before=state()
 await upload(contents)
 assert.match(t.dialog.innerHTML,/data-action="confirmImport"/)
 assert.match(t.dialog.innerHTML,/Importer la partie/)
 tick(.5);assert.deepEqual(state(),before)
 click('backToSave');assert.deepEqual(state(),before)
 assert.match(t.dialog.innerHTML,/data-action="import"/)
 await upload(contents)
 click('confirmImport')
 assert.deepEqual(state(),expected);assert.equal(doc.documentElement.lang,'fr')
 assert.equal(t.shade.hidden,true);assert.equal(t.orderStrip.hidden,false)
 assert.match(t.orderStrip.innerHTML,/1 \/ 12/)
})
test('Rejected imports do not change the active workshop and old raw saves remain compatible',async()=>{
 const {click,upload,state,targets:t}=run(1366,768)
 click('press');click('settings');click('page1')
 const before=state()
 for(const content of ['{','x'.repeat(262145),JSON.stringify({...before,sold:5}),
    JSON.stringify({...before,feed:[{t:0,msg:'a'.repeat(513)}]})]){
  await upload(content)
  assert.match(t.notice.textContent,/Invalid save/)
  assert.doesNotMatch(t.dialog.innerHTML,/data-action="confirmImport"/)
  assert.deepEqual(state(),before)
 }
 const legacy=game.fresh()
 for(const key of ['lastBulk','bulk','tickPart','drawPart'])delete legacy[key]
 await upload(JSON.stringify(legacy))
 assert.match(t.dialog.innerHTML,/data-action="confirmImport"/)
 click('confirmImport');assert.equal(state().clips,0)
 click('jobs');click('reserve');assert.equal(state().bulk,0)
})
test('Price and demand keep updating during pointer capture on the market panel',()=>{
 const u=run(1366,768),market=u.targets.market,price={},capacity={}
 market.contains=v=>v?.dataset?.action==='plus'
 market.querySelector=k=>k==='.pricer b'?price:k==='.capacity b'?capacity:null
 const end=u.pointer('plus')
 u.tick(.55)
 assert.ok(u.state().price>25)
 assert.equal(price.textContent,'$'+(u.state().price/100).toFixed(2))
 assert.equal(capacity.textContent,game.capacity(u.state()).toLocaleString('en-CA',{maximumFractionDigits:2})+'/s')
 end();u.tick(.25)
 assert.ok(market.innerHTML.includes(price.textContent))
})
test('Every era and panel can render in both languages with late-stage quantities',()=>{
 for(const [w,h,lang] of [[320,568,1],[844,390,0],[1024,768,1],[1440,900,0]]){
  for(const stage of [0,1,2,4,7,8,10,12,16,19,20,21]){
   const s=Object.assign(game.fresh(),{stage,cash:735011200,clips:7856123,inv:8453,sold:7847670,wire:26550})
   assert.ok(game.valid(s))
   const {targets,click,tick,state}=run(w,h,lang,s)
   for(const [menu,n] of [['jobs',2],['ops',3],['supply',3],['settings',2],['up',1],['guide',7],['log',1]]){
    click(menu)
    for(let i=0;i<n;i++){
     if(i)click('page'+i)
     assert.ok(targets.dialog.innerHTML.includes('dialogTitle'))
     assert.doesNotMatch(targets.dialog.innerHTML,/undefined|NaN|\|/)
    }
    click('close')
   }
   tick(.25);assert.ok(game.valid(state()))
  }
 }
})
test('A log entry imported as plain text cannot inject markup into the workshop',async()=>{
 const u=run(1440,900),snapshot=game.fresh()
 snapshot.feed[0].msg='<b>Shipment</b> & stock|Livraison'
 u.click('settings');u.click('page1');await u.upload(JSON.stringify(snapshot));u.click('confirmImport')
 u.click('log')
 for(const el of [u.targets.log,u.targets.dialog]){
  assert.match(el.innerHTML,/&lt;b&gt;Shipment&lt;\/b&gt; &amp; stock/)
  assert.doesNotMatch(el.innerHTML,/<b>Shipment/)
 }
})

test('The preview can tour all installations and machines without advancing the save',()=>{
 for(const [w,h,lang] of [[390,844,0],[1366,768,1]]){
  const initial=Object.assign(game.fresh(),{stage:4,wire:50000})
  const {state,tick,targets:t,click}=run(w,h,lang,initial)
  if(w<980){click('supply');click('page2')}else click('metrics')
  assert.match(t.dialog.innerHTML,/data-action="film"/)
  const before=state()
  click('film')
  assert.equal(t.film.hidden,false)
  assert.equal(t.image.dataset.stage,0)
  tick(2.9)
  assert.equal(t.image.dataset.stage,1)
  click('filmPlay');tick(4)
  assert.equal(t.image.dataset.stage,1)
  click('filmPrev')
  assert.equal(t.image.dataset.stage,0)
  for(let i=1;i<36;i++){
   click('filmNext')
   assert.equal(t.image.dataset.stage,Math.min(22,i))
   assert.doesNotMatch(t.filmTitle.innerHTML,/undefined|NaN|\|/)
  }
  click('filmJump');assert.equal(t.image.dataset.stage,0)
  click('filmJump');assert.equal(t.image.dataset.room,'night1')
  click('filmPlay');tick(4.5)
  assert.equal(t.image.dataset.room,'night0')
  assert.deepEqual(state(),before)
  click('filmExit')
  assert.equal(t.film.hidden,true);assert.equal(t.image.dataset.stage,4)
  tick(.25);assert.ok(state().clips>before.clips)
 }
})
test('Preview survives a finished game and leaves its ending intact',()=>{
 const finished=Object.assign(game.fresh(),{stage:22,link:146,phase:14,plants:29})
 const u=run(390,844,0,finished)
 u.click('film')
 assert.equal(u.targets.ending.hidden,true)
 u.click('filmExit')
 assert.equal(u.targets.ending.hidden,false)
 assert.equal(u.state().phase,14)
})


test('A wiring puzzle pauses production, offers a hint, and applies its bonus automatically in both languages',()=>{
 for(const lang of [0,1]){
  const u=run(390,844,lang),{click,tick,state,targets:t}=u
  click('circuits')
  assert.ok(t.dialog.innerHTML.includes('tile1'))
  const start=state()
  tick(3);assert.deepEqual(state(),start)
  click('tip')
  assert.match(t.dialog.innerHTML,/data-action="tile1"[^>]*suggested/)
  click('tile1')
  const reloaded=run(390,844,lang,null,u.storage)
  assert.deepEqual(state(),reloaded.state())
  click('tile5')
  assert.equal(state().relays,1)
  assert.match(t.dialog.innerHTML,/cabinet connected/)
  assert.doesNotMatch(t.dialog.innerHTML,/Assign point|Attribuer le point/)
  assert.deepEqual(state().power,[1,0,0])
  click('close');click('press')
  assert.equal(state().clips,2)
  click('ops');assert.match(t.dialog.innerHTML,/data-action="circuits"/);click('circuits')
  assert.deepEqual(state().power,[1,0,0])
  assert.doesNotMatch(t.dialog.innerHTML,/NaN|undefined|\|/)
 }
})
test('Local control can be armed during dispatch and its ending survives reload',()=>{
 const start=Object.assign(game.fresh(),{stage:22,phase:2,link:18,plants:12,relays:5})
 const u=run(390,844,1,start)
 assert.equal(u.targets.orderStrip.dataset.action,'backup')
 u.click('backup')
 u.tick(12)
 assert.equal(u.state().link,18)
 u.click('armLocal')
 assert.equal(u.state().island,true)
 const z=run(390,844,1,null,u.storage)
 z.tick(72);assert.equal(z.targets.image.dataset.room,'island0')
 z.tick(29);assert.equal(z.targets.image.dataset.room,'island3')
 z.tick(9);assert.match(z.targets.lastline.textContent,/patrouille/)
 z.tick(20);z.click('replay')
 assert.equal(game.relayCount(z.state()),0)
 assert.equal(z.state().island,undefined)
})

test('All upgrades can be installed without a puzzle, including the optional commissioning stages',()=>{
 for(const n of Object.keys(sequences).map(Number).filter(i=>i<22)){
  const s=Object.assign(game.fresh(),{stage:n,work:1e9,cash:1e11})
  const u=run(390,844,0,s)
  assert.doesNotMatch(u.targets.mobileNav.innerHTML,/circuits/)
  u.click('up');u.click('build0')
  assert.equal(u.state().stage,n+1)
  assert.ok(u.targets.shade.hidden)
  const v=run(1366,768,1,s)
  v.click('settings');v.click('puzzles');v.click('close');v.click('build0')
  assert.match(v.targets.dialog.innerHTML,/skipInstall/)
  v.click('skipInstall');assert.equal(v.state().stage,n+1)
 }
})
test('The main button can buy or recover wire in one tap without opening a menu',()=>{
 for(const cash of [0,2600]){
  const u=run(390,844,0,Object.assign(game.fresh(),{wire:0,cash}))
  assert.equal(u.targets.press.dataset.action,'refill')
  u.click('refill')
  assert.ok(u.state().wire>0&&u.targets.shade.hidden)
  assert.equal(u.state().cash,cash?600:0)
  assert.equal(u.targets.press.dataset.action,'press')
  u.click('press');assert.equal(u.state().clips,1)
 }
})

test('Bundled soundtrack has four MP3 assets, no file picker, and separate persistent audio settings',()=>{
 assert.equal(source.split('data:audio/mpeg').length-1,4)
 assert.ok(!source.includes('id="musicFiles"'))
 const u=run(390,844,0)
 u.click('settings');assert.match(u.targets.dialog.innerHTML,/Sound effects/);assert.match(u.targets.dialog.innerHTML,/Music/)
 u.click('music');u.state();let prefs=JSON.parse(u.storage.get('paperclipworks.v1.options'));assert.equal(prefs.music,false);assert.equal(prefs.sound,true)
 u.click('audio');u.state();prefs=JSON.parse(u.storage.get('paperclipworks.v1.options'));assert.equal(prefs.music,false);assert.equal(prefs.sound,false)
 const v=run(390,844,0,null,u.storage);v.click('settings');v.click('music');v.state();prefs=JSON.parse(v.storage.get('paperclipworks.v1.options'));assert.equal(prefs.music,true);assert.equal(prefs.sound,false)
 const legacy=new Map([['paperclipworks.v1.options',JSON.stringify({sound:false,lang:0,speed:5})]])
 const w=run(390,844,0,null,legacy);w.state();assert.equal(JSON.parse(legacy.get('paperclipworks.v1.options')).music,false)
})
