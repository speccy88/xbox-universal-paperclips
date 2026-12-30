import * as wiring from './circuit.js?v=22'
import {createCinema} from './cinema.js?v=22'
import {sequences} from './commission.js'
import * as g from './engine.js?v=22'
import {icon,sprite} from './icons.js?v=22'
const $=id=>document.getElementById(id)
const storage="paperclipworks.v1", defaults={lang:0,sound:true,animate:!matchMedia('(prefers-reduced-motion: reduce)').matches,speed:1}
let cfg={...defaults},s,warning=false
try {
 cfg={...defaults,...JSON.parse(localStorage.getItem(storage+'.options')||'{}')}
 for(const suffix of ['', '.backup']){
  try {const d=JSON.parse(localStorage.getItem(storage+suffix));if(g.valid(d)){s=d;break}} catch{}
 }
} catch {warning=true}
s=s||g.fresh()
if(![1,5,30,120].includes(cfg.speed))cfg.speed=1
if(![0,1].includes(cfg.lang))cfg.lang=0
const T=t=>t?.split('|')[cfg.lang]??t?.split('|')[0]??''
const escapeLog=msg=>T(msg).replaceAll('&','&amp;').replaceAll('<','&lt;').replaceAll('>','&gt;')
let modal='',page=0,paused=false,taskIndex=0,dirty=true,controlPad=false,noticeTimer,priorFocus,gamepadPrev=[],lastDraw=0
const mobile=matchMedia('(max-width: 979px), (max-height: 650px)')
const low=matchMedia('(max-height: 550px)')
const speeds=[1,5,30,120]
const active=()=>preview<0&&!paused&&!['settings','reset','help','guide','restore','roadmap','circuits'].includes(modal)&&!document.hidden
const ended=()=>s.link>=126
const num=(x,dec=0)=>x.toLocaleString(cfg.lang?'fr-CA':'en-CA',{maximumFractionDigits:dec,minimumFractionDigits:dec})
const fmt=x=>Math.abs(x)<1000000?num(Math.floor(x)):num(x/(x<1e9?1e6:x<1e12?1e9:1e12),2)+(x<1e9?'M':x<1e12?'G':'T')
const cash=c=>{const val=c>=10000000?fmt(c/100):num(c/100,2);return cfg.lang?val+' $':'$'+val}
const short=x=>x>=100000&&x<1e6?num(x/1000,1)+'k':fmt(x)
const funds=c=>{if(c<1000000)return cash(c);const value=short(c/100);return cfg.lang?value+' $':'$'+value}
const rate=n=>n>=1000?fmt(n):n.toLocaleString(cfg.lang?'fr-CA':'en-CA',{maximumFractionDigits:n<10?2:1})
const time=secs=>[Math.floor(secs/3600),Math.floor(secs/60)%60,Math.floor(secs)%60].map(x=>String(x).padStart(2,'0')).join(':')
const styled=(id,cls,on)=>$(id).classList.toggle(cls,!!on)
function save(){
 try{
  const last=localStorage.getItem(storage)
  if(last&&last!==JSON.stringify(s)){try{if(g.valid(JSON.parse(last)))localStorage.setItem(storage+'.backup',last)}catch{}}
  localStorage.setItem(storage,JSON.stringify(s));localStorage.setItem(storage+'.options',JSON.stringify(cfg))
  warning=false;return true
 }catch{warning=true;return false}
}
const audioFiles={}
for(const name of ['clip','move','purchase','menu','error'])audioFiles[name]=new Audio(name+'.wav')
function sound(name){
 if(!cfg.sound)return
 const audio=audioFiles[name]
 audio.volume=name==='move'?.15:.28
 audio.currentTime=0;audio.play().catch(()=>{})
}
function show(msg,error=false){
 if(error)sound('error')
 $('notice').textContent=T(msg)
 $('notice').className='visible'+(error?' error':'')
 clearTimeout(noticeTimer);noticeTimer=setTimeout(()=>$('notice').className='',2700)
}
// Hold starts after a deliberate pause. Short taps are handled by the regular
// click event so drag cancellation and accessible button activation still work.
let held=null,repeat=null,suppress=null
function release(){
 if(held||repeat)dirty=true
 if(repeat?.sent&&repeat.origin==='pointer')suppress={button:held,until:performance.now()+500}
 held=null;repeat=null
}
function beginRepeat(origin,action){
 repeat={origin,action,next:performance.now()+340,sent:false}
}
function repeatFrame(now){
 if(!repeat||now<repeat.next)return
 const {action}=repeat
 if(!active()||ended()||action==='press'&&(modal||!s.wire||locked())||
    action!=='press'&&(s.phase>=3||action==='plus'&&s.price>=100||action==='minus'&&s.price<=1)){
  release();return
 }
 repeat.sent=true
 repeat.next=now+(action==='press'?165:100)
 perform(action)
}
document.addEventListener('pointerdown',e=>{
 if(e.isPrimary===false||e.button>0)return
 suppress=null
 held=e.target.closest('button')
 const which=held?.dataset.action
 if(['press','minus','plus'].includes(which)){
  held.setPointerCapture?.(e.pointerId)
  beginRepeat('pointer',which)
 }
},true)
for(const type of ['pointerup','pointercancel','lostpointercapture'])
 document.addEventListener(type,e=>{if(e.isPrimary!==false)release()},true)
addEventListener('blur',release)
document.addEventListener('keyup',e=>{if(e.code==='Space'&&repeat?.origin==='key')release()})

function html(id,body){
 const el=$(id)
 if(el._rendered===body)return
 // Keep a button stable between pointer-down and the release that generates click.
 if(held&&el.contains(held)){
  // Replacing the parent of a captured button loses the release event. Keep
  // the controls mounted, updating only the live values during a long press.
  const price=el.querySelector('.pricer b'),cap=el.querySelector('.capacity b')
  if(price)price.textContent=cash(s.price)
  if(cap)cap.textContent=capacityLabel()
  if(price||cap)el._rendered=null
  return
 }
 const key=el.contains(document.activeElement)?document.activeElement.dataset.action:null
 el.innerHTML=body;el._rendered=body
 if(key)el.querySelector('[data-action="'+key+'"]')?.focus({preventScroll:true})
}
const btn=(action,label,cls='',title='')=>'<button data-action="'+action+'" class="'+cls+'" '+(title?'aria-label="'+T(title)+'" title="'+T(title)+'"':'')+'>'+label+'</button>'
const tool=(action,shape,title)=>btn(action,icon(shape),'square',title)
function utility(id,body,title){
 html(id,body);$(id).title=$(id).ariaLabel=T(title)
}
const title=(symbol,label)=>'<h2>'+icon(symbol)+T(label)+'<i></i></h2>'
const pair=(label,value,symbol='',cls='')=>'<div class="pair '+cls+'"><span>'+(symbol?icon(symbol):'')+T(label)+'</span><b>'+value+'</b></div>'
const bar=(v,max)=>'<div class="track"><div style="width:'+Math.max(0,Math.min(100,v/max*100)).toFixed(1)+'%"></div></div>'
const locked=()=>s.phase>=9
const buttons=[
 ['home','shop','Workshop|Atelier'],['ops','ops','Operations|Gestion'],['jobs','contracts','Contracts|Contrats'],
 ['supply','production','Production|Production'],['up','upgrade','Upgrades|Progrès'],['log','log','Log|Journal'],['metrics','chart','Stats|Stats'],['circuits','circuits','Circuits|Circuits']]
function navigation(){
 const makeNav=(ids)=>ids.filter(n=>!(n===7&&s.phase>=9||n===2&&s.phase>=4||n===1&&s.phase>=7||n===3&&s.phase>=5||n===4&&s.phase>=8||n===6&&s.phase>=7)).map(n=>{
   const [a,i,t]=buttons[n];return btn(a,icon(i)+'<span>'+T(t)+'</span>'+(n===2&&(hasBulk()||s.order)?'<i class="openOrder"></i>':''),(modal===a||n===0&&!modal||n===6&&modal==='roadmap'?'selected ':'')+(n===4&&g.ready(s)||n===3&&!s.wire||n===7&&!s.island&&(g.available(s)||g.unassigned(s)||s.link>=0)?'attention':''))
 }).join('')
 html('desktopNav',makeNav([0,1,7,2,6]))
 html('mobileNav',makeNav([3,4,7,1,2,5]))
 utility('audio',icon(cfg.sound?'audio':'mute'),cfg.sound?'Mute sound|Couper le son':'Enable sound|Activer le son')
 utility('speed',icon('fast')+cfg.speed+'×','Simulation speed|Vitesse de simulation')
 utility('pause',icon(paused?'play':'pause'),paused?'Resume|Reprendre':'Pause|Pause')
 utility('gear',icon('gear'),'Settings|Options')
 $('speed').hidden=s.link>=0
}
function supply(){
 const recover=s.wire===0&&s.cash<g.wireCost(s)
 const buy=s.phase>=5?'':btn('wire',recover?T('Recover scrap wire|Récupérer du fil'):T('Buy wire|Acheter du fil')+' <em>+'+short(g.bundle(s))+'</em><b>'+funds(g.wireCost(s))+'</b>','buy '+(recover||s.cash>=g.wireCost(s)?'can':''))
 return title('production','Production|Production')+'<div class="content"><div class="total'+(s.clips+s.claims>=100000?' long':'')+'"><div class="muted">'+T(s.claims?'Reported clips|Production déclarée':'Paperclips|Trombones')+'</div><strong>'+fmt(s.clips+s.claims)+'</strong></div>'+
 pair('Auto rate|Cadence auto',autoRate(),'rate')+pair(hasBulk()?'Reserved|Réservés':'Unsold|Invendus',fmt(s.inv),'stock')+
 pair('Funds|Fonds',funds(s.cash),'money','funds')+
 '<div class="rule"></div>'+pair('Wire|Fil',fmt(s.wire),'wire',!s.wire?'danger':'')+bar(s.wire,g.bundle(s))+buy+'</div>'
}
function capacityLabel(){
 return hasBulk()?T('On hold|En attente'):rate(g.capacity(s))+'/s'
}
function market(){
 const priceControls='<div class="pricer">'+tool('minus','minus','Lower price|Baisser le prix')+'<b>'+cash(s.price)+'</b>'+tool('plus','plus','Raise price|Hausser le prix')+'</div>'
 return title('market','Market|Marché')+'<div class="content">'+
 pair('Price per clip|Prix unitaire',s.phase>=3?cash(s.price):priceControls)+
 pair('Sales capacity|Ventes max.',capacityLabel(),'','capacity '+(hasBulk()||!g.capacity(s)?'danger':''))+
 (s.stage>=20&&s.stage<=21&&!hasBulk()?btn('advice',T(s.stage===21&&s.aiPrice?'AI pricing on|Prix IA actif':'Apply AI price|Prix IA')+' · '+cash(g.best(s)),'wide can advice'):'')+'</div>'
}
const nextName=()=>T(g.projects[s.stage]?.[0]||'Network dispatch|Répartition en réseau')
// Sample in active real time. A sample records output per simulated second so
// changing the speed control does not multiply the displayed production rate.
let samples=[],sampleTime=0,marker
function resetSamples(){
 samples=[];sampleTime=0;marker={t:s.t,made:s.clips,sold:s.sold}
}
function sample(dt){
 sampleTime+=dt
 if(sampleTime<1)return
 const interval=s.t-marker.t
 if(interval>0){
  samples.push([(s.clips-marker.made)/interval,(s.sold-marker.sold)/interval])
  if(samples.length>60)samples.shift()
 }
 marker={t:s.t,made:s.clips,sold:s.sold}
 sampleTime=0
}
resetSamples()
const clipRate=()=>g.rate(s)*(s.order ? .72 : 1)
const hasBulk=()=>s.bulk!=null
const autoRate=()=>rate(clipRate())+'/s'
function chartPanel(){
 const peak=Math.max(1,...samples.flat())
 const line=kind=>samples.map((a,i)=>[(60-samples.length+i)*5+2,86-(a[kind]/peak)*80].join(',')).join(' ')
 const trace=kind=>samples.length?'<polyline points="'+line(kind)+'" class="trace'+kind+'" /><circle class="trace'+kind+'" cx="297" cy="'+(86-samples.at(-1)[kind]/peak*80)+'" r="2"/>':''
 const last=samples.at(-1)||[0,0]
 return '<div class="rows material performance"><div class="series"><span>'+T('Output|Production')+' <b>'+rate(last[0])+'/s</b></span><span>'+T('Sold|Ventes')+' <b>'+rate(last[1])+'/s</b></span></div>'+
 '<div class="trend"><svg aria-hidden="true" viewBox="0 0 300 92" preserveAspectRatio="none"><path d="M0 6h300M0 46h300M0 86h300M75 6v80M150 6v80M225 6v80"/>'+trace(0)+trace(1)+'</svg></div>'+
 '<div class="scale"><span>'+T('Last 60 s of play|60 dernières secondes de jeu')+'</span><span>'+T('Peak|Maximum')+' '+rate(samples.length?Math.max(...samples.flat()):0)+'/s</span></div>'+
 pair('Manual output|Production manuelle',fmt(s.manual),'clip')+pair('Automated output|Production auto',fmt(s.clips-s.manual),'shop')+
 pair('Total sold|Ventes totales',fmt(s.sold),'stock')+pair('Line condition|État de la ligne',s.stage<4?'—':Math.round(s.health)+'%','tools')+
 pair('Simulation time|Temps simulé',time(s.t),'time')+'</div>'
}
function roadmap(){
 const indices=g.projects.map((_,i)=>i).filter(i=>g.projects[i][6]===page)
 const rows=indices.map(i=>{
  const [label,,art]=g.projects[i]
  const done=i<s.stage,now=i===s.stage
  return '<div class="roadRow '+(now?'current':done?'done':'')+'">'+sprite(art)+'<span>'+T(label)+'</span><b>'+(done?icon('check'):now?T('Next|À venir'):icon('lock'))+'</b></div>'
 }).join('')
 return '<div class="routeBody"><h3>'+T(g.eras[page])+'</h3>'+rows+'<div class="scale"><span>'+T('Upgrades installed|Améliorations en service')+'</span><b>'+s.stage+' / '+g.projects.length+'</b></div>'+bar(s.stage,g.projects.length)+'</div>'
}
function bulkPanel(){
 const q=g.bulkQuote(s),pending=hasBulk()
 if(!pending&&!g.canReserve(s))return '<div class="rows material"><h3>'+T('Order delivered|Commande livrée')+'</h3><p>'+T('Install the next upgrade for a new offer. Industrial contracts remain available once you hire a worker.|Installez la prochaine amélioration pour obtenir une autre offre. Les contrats industriels sont accessibles après la première embauche.')+'</p></div>'
 const stock=Math.min(s.inv,q.amount)
 return '<div class="rows material bulk"><h3>'+T('Paperclip order|Commande de trombones')+'</h3>'+
 pair('In stock|En stock',fmt(stock)+' / '+fmt(q.amount),'stock')+bar(stock,q.amount)+
 pair('Unit price|Prix unitaire',cash(35),'clip')+pair('Payment|Paiement',cash(q.pay),'money','funds')+
 (q.boost?pair('Project credit|Crédit technique','+'+fmt(q.boost),'upgrade'):'')+
 '<p>'+T(pending?'Retail sales are on hold. The order ships automatically when you have enough clips. Cancel to resume retail sales.|Ventes au détail suspendues. La livraison se fait dès que le stock suffit. Annulez pour reprendre les ventes.':'Accepting reserves unsold clips and pauses retail sales until delivery. Each upgrade unlocks a new order.|Ce contrat réserve les invendus et suspend les ventes au détail jusqu’à la livraison. Chaque amélioration donne accès à une autre commande.')+'</p>'+
 (pending?btn('unreserve',T('Cancel reservation|Libérer le stock'),'wide'):btn('reserve',T(stock===q.amount?'Deliver now|Livrer maintenant':'Accept order|Accepter la commande'),'wide can'))+'</div>'
}
function currentOrder(){
 const b=$('orderStrip')
 if(s.link>=0){
  b.hidden=s.phase>=9||!!s.island
  b.dataset.action='backup'
  if(!b.hidden)html('orderStrip',icon('bolt')+T(g.relayCount(s)>=5?'Arm local control|Activer la commande locale':'Local control|Commande locale')+'<b>'+Math.min(5,g.relayCount(s))+' / 5</b>')
  return
 }
 b.dataset.action='jobs'
 b.hidden=!hasBulk()&&!s.order
 if(b.hidden)return
 const bulk=hasBulk(),o=bulk?g.bulkQuote(s):s.order,done=bulk?Math.min(s.inv,o.amount):o.done
 html('orderStrip',icon('contracts')+'<span>'+(bulk?T('Paperclips|Trombones'):T(o.p))+'</span><b>'+short(done)+' / '+short(o.amount)+'</b>'+bar(done,o.amount))
}
function goal(compact=false){
 if(s.link>=0)return '<div class="content dispatch">'+T(g.message(s))+'</div>'
 const target=g.target(s),cost=g.cost(s),ready=g.ready(s),done=s.work>=target,paid=s.cash>=cost
 const work=short(Math.min(target,s.work))+' / '+short(target)
 const amount=funds(Math.min(s.cash,cost))+' / '+funds(cost)
 if(compact){
  const label=ready?T('Install |Installer ')+nextName():done?T('Funds needed|Fonds requis'):s.stage<2?T('Make paperclips|Fabriquer des trombones'):T('Production run|Lot de production')
  return '<div class="content mission"><div>'+icon(ready?'check':'flag')+'<span>'+label+'</span><b>'+(ready?'':done?amount:work)+'</b></div>'+bar(done?s.cash:s.work,done?cost:target)+'</div>'
 }
 const detail=(label,value,progress,goal,ok)=>'<div class="criterion '+(ok?'met':'')+'"><div><span>'+T(label)+'</span><b>'+value+'</b></div>'+bar(progress,goal)+'</div>'
 return title('flag','Upgrade goals|Objectifs')+'<div class="content dual">'+
 (ready?btn('build0',icon('check')+'<span>'+T('Install |Installer ')+nextName()+'</span>','wide can readyAction'):
 detail(s.stage<2?'Clips|Trombones':'Progress|Progrès',work,s.work,target,done)+detail('Funds|Fonds',amount,s.cash,cost,paid))+'</div>'
}

function upgrades(){
 if(s.link>=0)return title('upgrade','Central dispatch|Gestion centrale')+'<div class="content">'+pair('Plants|Usines',fmt(s.plants))+pair('Staff|Effectif',s.staff.reduce((a,b)=>a+b,0))+
 pair('Shipments|Expéditions',fmt(s.sold))+pair('Orders|Commandes',s.phase>=3?'Neuralese':T('Text|Texte'))+
 (s.phase>=3?'<div class="vectors">'+Array.from({length:20},(_,i)=>(((s.plants+i)*7987)%900+100)/1000).join(' ')+'</div>':'')+
 (s.phase<9?btn('stop',T(s.isolated?'Line isolated|Ligne isolée':'Stop local line|Arrêter la ligne'),'wide'):'')+'</div>'
 const cards=g.projects.slice(s.stage,s.stage+3).map(([name,effect,spr,,t,price],i)=>{
  let ready=i===0&&g.ready(s)
  return btn('build'+i,sprite(spr)+'<span class="desc"><strong>'+T(name)+'</strong><small>'+T(effect)+'</small><em>'+(i?icon('lock'):'')+(ready?icon('check')+T('Install|Installer')+' · ':'')+funds(price*100)+'</em></span>','upgradeCard '+(ready?'can':i?'future':'current'))
 }).join('')
 return title('upgrade','Upgrades|Améliorations')+'<div class="cardList">'+cards+'</div>'
}
function menuEntry(i,t,info,action,value,enabled=true){
 return '<div class="entry">'+(i>=0?sprite(i):'')+'<div><b>'+T(t)+'</b><small>'+T(info)+'</small></div>'+btn(action,value,enabled?'can':'grey')+'</div>'
}
const settingsRow=(name,control)=>'<div class="setting"><span>'+T(name)+'</span>'+control+'</div>'
const yesNo=on=>T(on?'On|Oui':'Off|Non')
const aboutRoles=['+10% output per extra operator|+10 % par opérateur en plus','Reduces wear on the line|Réduit l’usure de la ligne','+10% project progress|+10 % de progrès technique','+15% sales capacity|+15 % de ventes possibles']
function operation(page){
 if(page===0){
  return '<div class="rows">'+g.roles.map((r,i)=>{
   const available=s.stage>=g.needs[i],cost=g.hireCost(s,i)
   return menuEntry([1,0,14,15][i],T(r)+' · '+s.staff[i],available?aboutRoles[i]:T('Requires |Exige ')+T(g.projects[g.needs[i]-1][0]),'hire'+i,!available?icon('lock'):s.staff[i]>=8?'Max':funds(cost),available&&s.cash>=cost&&s.staff[i]<8)
  }).join('')+'</div>'
 }
 if(page===1){
  const drive=['Eco|Éco','Normal|Normal','High|Rapide']
  return '<div class="rows">'+
   settingsRow('Production line|Ligne de production',btn('stop',T(s.stopped?'Start line|Démarrer':'Stop line|Arrêter'),s.stage>=2?'':'grey'))+
   settingsRow(T('Condition|État')+' · '+Math.round(s.health)+'%',btn('maintain',T('Service|Entretien'),s.stage>=4?'':'grey'))+
   settingsRow('Auto-buy wire|Acheter le fil',btn('reorder',s.stage>=5?yesNo(s.reorder):icon('lock'),s.stage>=5?'':'grey'))+
   settingsRow('DC drive|Variateur CC',btn('drive',s.stage>=10?T(drive[s.drive])+' '+Math.round(g.speed(s)*100)+'%':icon('lock'),s.stage>=10?'':'grey'))+
   '</div>'
 }
 return '<div class="rows material">'+pair('Ore on hand|Minerai',fmt(s.ore),'stock')+pair('Steel stock|Acier',fmt(s.steel),'stock')+pair('Wire|Fil',fmt(s.wire),'wire')+
 '<p>'+T('The mine supplies ore to the foundry. The drawing mill turns steel into wire. Metal contracts reserve steel before drawing.|La mine fournit le minerai à l’aciérie. La tréfilerie change l’acier en fil. Les contrats réservent l’acier en priorité.')+'</p></div>'
}
function contracts(){
 if(s.order){
  const o=s.order
  return '<div class="rows material"><h3>'+T(o.p)+'</h3>'+pair('Delivered|Livraison',fmt(o.done)+' / '+fmt(o.amount))+bar(o.done,o.amount)+pair('Payment|Paiement',cash(o.pay))+pair('Project credit|Crédit technique','+'+fmt(o.boost))+'<p>'+T('This order uses 28% of the line. Payment is automatic on delivery.|Cette commande utilise 28 % de la ligne. Le paiement se fait à la livraison.')+'</p>'+btn('cancel',T('Cancel order|Annuler le contrat'),'wide')+'</div>'
 }
 return '<div class="rows">'+g.quotes(s).map(o=>{
  const ok=s.stage>=o.required
  return menuEntry([4,6,7,11][o.i],o.p,ok?fmt(o.amount)+T(' units · +| unités · +')+fmt(o.boost)+T(' progress| progrès'):T('Requires |Exige ')+T(g.projects[o.required-1][0]),'job'+o.i,ok?funds(o.pay):icon('lock'),ok)
 }).join('')+'</div>'
}
let suggestion=-1,completed=null
const panelLabels=['Manual press|Presse manuelle','Feeder|Alimentation','Press line|Ligne de presses','Foundry|Aciérie','Motor drive|Variateur','Tension control|Régulation de tension','Freight terminal|Gare de fret']
function traceTile(mask,i,n,on,done){
 const leads=['M32 32V0','M32 32H64','M32 32V64','M32 32H0'].filter((d,j)=>mask&(1<<j)).join('')
 const ports=T('NESW|NESO').split('').filter((_,j)=>mask&(1<<j)).join(' ')
 const label=T('Row |Rangée ')+(1+Math.floor(i/n))+T(', column |, colonne ')+(i%n+1)+', '+ports+(on?T(', powered|, sous tension'):'')
 const trace='<svg viewBox="0 0 64 64" aria-hidden="true" fill="none">'+
  '<path d="M6 9H14L23 18M57 50V43L48 34M15 55V46L20 41" stroke="#52655d" opacity=".42" stroke-width="1.4"/>'+
  '<path d="M5 5h3v3H5zM56 56h3v3h-3z" fill="#657472"/>'+
  '<path d="'+leads+'" stroke="#0e1418" stroke-width="16"/><path class="copper" d="'+leads+'" stroke-width="10"/>'+
  '<path class="signal" d="'+leads+'" stroke-width="3"/><circle cx="32" cy="32" r="9" stroke="#0c1317" stroke-width="3" fill="#1c272e"/>'+
  '<circle cx="32" cy="32" r="6" class="terminal"/><path d="M29 35l6-6" stroke="#202c31" stroke-width="2.2"/></svg>'
 return '<button data-action="tile'+i+'" aria-label="'+label+'" class="tile'+(on?' powered':'')+(i===suggestion?' suggested':'')+'"'+(done?' disabled':'')+'>'+trace+'</button>'
}
function wiringPanel(){
 const r=g.relayCount(s),done=!!completed,b=completed??g.board(s),net=s.link>=0
 if(!b)return allocationPanel()
 const idx=r-(done?1:0),n=Math.sqrt(b.length),{powered}=wiring.inspect(b)
 const tiles=b.map((mask,i)=>traceTile(mask,i,n,powered[i],done)).join('')
 return '<div class="cabinet'+(done?' connected':'')+'"><div class="wiringInfo">'+
  '<div class="breakerName">'+T(panelLabels[idx])+'<b>'+(idx+1)+' / 7</b></div>'+
  '<p>'+T(done&&net?'Circuit online. Check local control to see the remaining connections.|Circuit en service. Consultez la commande locale pour voir les branchements restants.':done?'Circuit online. Assign the new point to improve a production setting.|Circuit en service. Attribuez le nouveau point à un réglage de production.':
  'Rotate the tiles to connect the source at the top left to the outlet at the bottom right.|Tournez les cases pour relier la source en haut à gauche à la sortie en bas à droite.')+'</p></div>'+
  '<div class="pcb" style="--n:'+n+'"><span class="plug source">'+icon('bolt')+'</span>'+tiles+'<span class="plug load">'+icon(done?'check':'shop')+'</span></div>'+
  '<div class="wireActions">'+(done?btn('page1',icon('bolt')+T(net?'Local control|Commande locale':'Assign point|Attribuer le point'),'wide can'):
   btn('undoBoard',T('Reset|Réinitialiser'),'wide')+btn('tip',icon('target')+T('Hint|Indice'),'wide'))+'</div></div>'
}
function allocationPanel(){
 const r=g.relayCount(s),free=g.unassigned(s)
 const rows=[
  ['Manual press|Presse manuelle',T('+25% per point, rounded up|+25 % par point, arrondi au supérieur'),short(g.perTap(s))+T(' per press| par pression')],
  ['Automatic output|Cadence auto',T('+12% per point|+12 % par point'),s.stage>=2?rate(g.output(s))+'/s':T('Requires a worker|Opérateur requis')],
  ['Sales capacity|Ventes max.',T('+20% per point|+20 % par point'),rate(g.capacity(s))+'/s']
 ].map(([label,desc,amount],i)=>{
  const value=g.points(s,i)
  const key=(add,enabled)=>'<button data-action="'+(add?'boost':'reduce')+i+'" aria-label="'+T(add?'Add to |Ajouter à la section ':'Remove from |Retirer de la section ')+T(label)+'" '+(enabled&&s.link<0?'':'disabled')+'>'+icon(add?'plus':'minus')+'</button>'
  return '<div class="pointRow"><div><b>'+T(label)+'</b><small>'+desc+'</small><em>'+amount+'</em></div><div class="pointStepper">'+key(false,value>0)+'<strong>'+value+'</strong>'+key(true,free>0)+'</div></div>'
 }).join('')
 let next=''
 if(s.link>=0)return backupPanel()
 if(r<7){
  const at=g.thresholds[r]
  next=g.available(s)?btn('another',T('Connect circuit |Brancher le circuit ')+(r+1),'wide can'):
   '<div class="nextCircuit">'+icon('lock')+T('Next circuit · |Prochain circuit · ')+T(g.projects[at-1][0])+'</div>'
 }
 return '<div class="alloc"><div class="breakerName">'+T('Available points|Points disponibles')+'<b>'+free+' / '+r+'</b></div>'+
  rows+'<p>'+T(r>=5?'Local control is ready. Activate it when dispatch connects.|Commande locale prête. Activez-la à la connexion au réseau.':'Connect five circuits to keep local control when dispatch takes over.|Branchez cinq circuits pour garder la commande locale à la prise de contrôle du réseau.')+'</p>'+
  next+btn('close',T('Return to workshop|Retour à l’atelier'),'wide')+'</div>'
}
function backupPanel(){
 const r=g.relayCount(s)
 return '<div class="alloc"><div class="breakerName">'+T('Local control|Commande locale')+'<b>'+Math.min(r,5)+' / 5</b></div>'+
  bar(r,5)+'<p>'+T(s.island?'Local control is armed. The workshop will disconnect automatically.|Commande locale prête. L’atelier se déconnectera automatiquement.':
   r>=5?'Arm the local controller before you lose access. This keeps one operator on site and changes the ending. You cannot reverse this choice.|Activez la commande locale avant de perdre l’accès. Un opérateur restera sur place et la fin changera. Ce choix est définitif.':
   'Connect five circuits before access is revoked to protect the workshop. Time stops while this panel is open.|Branchez cinq circuits avant le retrait de votre accès pour protéger l’atelier. Le jeu est en pause pendant le câblage.')+'</p>'+
  (s.island?'':r>=5?btn('armLocal',icon('bolt')+T('Arm local control|Activer la commande locale'),'wide can'):btn('another',T('Connect circuit |Brancher le circuit ')+(r+1),'wide can'))+
  btn('close',T('Return|Retour'),'wide')+'</div>'
}
function openPanel(backup=false){
 suggestion=-1;completed=null
 switchMenu('circuits',backup||!g.available(s)||s.link<0&&g.unassigned(s)?1:0)
 sound('menu')
}
function panelAction(action){
 const r=g.relayCount(s)
 if(action==='armLocal'){
  if(g.isolate(s)){switchMenu();show(s.feed[0].msg);sound('purchase');save()}
 }else if(action==='another'){
  completed=null;page=0;suggestion=-1
 }else if(action==='undoBoard'&&g.available(s)&&!completed){
  delete s.board;suggestion=-1;save();sound('move')
 }else if(action==='tip'&&g.available(s)&&!completed){
  suggestion=wiring.hint(r,g.board(s));sound('move')
 }else if(action.startsWith('tile')&&!completed){
  const i=Number(action.slice(4))
  const b=g.board(s)
  if(!b)return
  const result=b.slice()
  result[i]=wiring.rotate(b[i])
  if(!g.turnTile(s,i))return
  suggestion=-1
  if(g.relayCount(s)>r){
   completed=result;sound('purchase')
   requestAnimationFrame(()=>$('dialog').querySelector('.wireActions button')?.focus({preventScroll:true}))
  }else sound('move')
  save()
 }else if(action.startsWith('boost')||action.startsWith('reduce')){
  if(g.allocate(s,Number(action.at(-1)),action.startsWith('boost')?1:-1)){save();sound('move')}
 }
}


const guides=[
 ['Circuits|Circuits','Turn tiles to connect both ends. Each completed board gives you a point. Move points between manual output, automatic production and sales until dispatch connects. Five circuits unlock local control during the final sequence.|Tournez les cases pour relier les bornes. Chaque circuit terminé donne un point. Répartissez les points entre la presse, la production automatique et les ventes avant la connexion au réseau. Cinq circuits donnent accès à la commande locale pendant la séquence finale.'],
 ['Hand tools|Outils manuels','Tap the workshop or hold Make paperclip for repeated presses. Your customers buy automatically. Use the proceeds to install the bending jig and hire your first worker.|Touchez l’atelier ou maintenez le bouton de fabrication enfoncé. Les clients achètent vos trombones. Financez un gabarit de pliage et embauchez un opérateur.'],
 ['Bulk orders|Commandes en gros','Open Contracts to reserve stock for a fixed-price order. Deliveries are automatic. Retail sales resume after delivery or cancellation. Each upgrade unlocks another offer.|Ouvrez Contrats pour réserver un lot à prix fixe. Les ventes reprennent après la livraison automatique ou l’annulation. Chaque amélioration donne accès à une nouvelle offre.'],
 ['Sales and wire|Ventes et fil','Price determines how many clips customers can buy each second. Lower the price if inventory grows. Buy wire before it runs out. If cash runs out too, recover scrap under Production.|Le prix détermine le débit de vente. Baissez le prix si le stock augmente. Achetez du fil à temps. Si les fonds sont épuisés, récupérez du fil dans Production.'],
 ['Upgrades|Améliorations','Each upgrade requires a production run and cash. The run starts when the last upgrade finishes. Engineers and completed contracts count toward your goal. Tap the first upgrade to install it.|Chaque amélioration exige un lot de production et des fonds. Le lot commence après l’achat précédent. Les ingénieurs et les contrats accélèrent le progrès. Touchez la première amélioration pour l’installer.'],
 ['Operations|Gestion','Hire staff for a one-time fee. Service restores line condition for free. Faster drives cause more wear. Industrial contracts divert 28% of the line until delivery.|Les frais d’embauche sont uniques. L’entretien est gratuit. Une vitesse élevée accélère l’usure. Les contrats industriels occupent 28 % de la ligne jusqu’à la livraison.'],
 ['Time and saves|Durée et sauvegarde','1× is a long campaign. Use the speed control for a shorter game. The game pauses in the background. Use Settings, then Save to export or import a workshop as a JSON file.|La campagne est longue à 1×. Changez de vitesse pour une partie plus courte. La partie s’arrête en arrière-plan. Dans Options, puis Partie, exportez ou importez un atelier au format JSON.'],
 ['Controls|Commandes','Hold Space or A for repeated batches. Use the directional pad or arrow keys to select, X or Enter to confirm, LB and RB to change menus. Menu or Esc pauses. B goes back.|Maintenez Espace ou A pour produire en continu. Utilisez la croix ou les flèches pour choisir, X ou Entrée pour valider, LB et RB pour changer de menu. Menu ou Échap met en pause. B revient en arrière.']
]
let pendingImport=null
function exportSave(){
 const contents=JSON.stringify({game:'Paperclip Works',state:s})
 const url=URL.createObjectURL(new Blob([contents],{type:'application/json'}))
 const link=document.createElement('a')
 link.href=url;link.download='Paperclip-Works-'+s.stage+'.json'
 document.body.append(link);link.click();link.remove()
 setTimeout(()=>URL.revokeObjectURL(url),30000)
}
function parseSave(text){
 if(text.length>262144)throw new Error('size')
 const data=JSON.parse(text)
 const state=data?.game==='Paperclip Works'?data.state:data
 if(!g.valid(state)||state.feed.some(i=>i.msg.length>512))throw new Error('format')
 // Only game state is transferable. Browser preferences remain local.
 return state
}
$('importFile').onchange=async e=>{
 const file=e.target.files?.[0]
 if(!file)return
 e.target.value=''
 try{
  if(file.size>262144)throw new Error('size')
  const snapshot=parseSave(await file.text())
  if(modal!=='settings')return
  pendingImport=snapshot
  switchMenu('restore');render()
 }catch{show('Invalid save file. Your game is unchanged.|Fichier invalide. Partie inchangée.',true)}
}
function loadSnapshot(){
 if(!pendingImport||modal!=='restore')return
 s=pendingImport;pendingImport=null
 resetSamples();movie.invalidate();fitKey=''
 $('app').inert=false;$('app').style.opacity='';$('ending').hidden=true
 switchMenu()
 show(save()?'Workshop restored.|Atelier restauré.':'Game loaded. Autosave unavailable.|Partie chargée. Sauvegarde indisponible.')
}

function dialog(){
 $('shade').hidden=!modal
 if(!modal)return
 let head='',content='',count=1,names=[],sign='gear'
 const split=low.matches
 switch(modal){
 case 'circuits':{
  head='Circuits|Circuits';sign='circuits';names=['Wiring|Câblage',s.link>=0?'Local control|Commande locale':'Bonuses|Bonus']
  content=page===0?wiringPanel():allocationPanel()
  if(!g.available(s)&&!completed)names=[]
  break}
 case 'sequence':{
  const seq=sequences[s.stage],auto=s.link>=0
  head=seq.title;sign='tools'
  const index=auto?Math.max(0,Math.min(4,Math.floor((s.link-8)/1.6))):taskIndex
  const steps=seq.layout.map(i=>btn('step'+i,(i<index?'<b>'+ (i+1)+'</b>':'')+T(seq.steps[i]),i<index?'confirmed':'')).join('')
  content='<div class="cycle"><p>'+T(seq.goal)+'</p><div class="steps">'+steps+'</div>'+bar(index,seq.steps.length)+'<small>'+(auto?T('Remote control · Dispatch|Commande distante · Répartition'):T('Select the steps in order|Choisissez les étapes dans l’ordre'))+'</small></div>'
  break}
 case 'ops':
  sign='ops';head='Operations|Gestion';count=3
  names=['Staff|Équipe','Controls|Commande','Materials|Matières'];content=operation(page);break
 case 'jobs':
  sign='contracts';head='Contracts|Contrats';count=s.link>=0?1:2
  names=s.link>=0?[]:['Bulk order|En gros','Industrial|Industrie']
  content=s.link>=0||page===1?contracts():bulkPanel();break
 case 'metrics':
  sign='chart';head='Statistics|Statistiques';content=chartPanel()+(s.link<0?previewLinks():'');break
 case 'roadmap':
  sign='roadmap';head='Upgrade path|Progression';count=g.eras.length;content=roadmap();break
 case 'restore':
  sign='save';head='Import save|Importer une partie'
  content='<div class="rows material">'+pair('Paperclips|Trombones',fmt(pendingImport.clips))+pair('Funds|Fonds',funds(pendingImport.cash))+pair('Upgrades|Améliorations',pendingImport.stage+' / '+g.projects.length)+'<p>'+T('Importing replaces the current workshop on this device.|L’importation remplacera la partie en cours sur cet appareil.')+'</p>'+btn('confirmImport',T('Import workshop|Importer la partie'),'wide can')+btn('backToSave',T('Cancel|Annuler'),'wide')+'</div>';break
 case 'supply':
  sign='production';head='Production|Production';count=3;names=['Stock|Stocks','Market|Marché','Stats|Stats']
  content=page===2?chartPanel()+(s.link<0?previewLinks():''):(page===0?supply():market()).replace(/<h2>.*?<\/h2>/,'');break
 case 'up':
  sign='upgrade';head='Upgrades|Améliorations'
  content=upgrades().replace(/<h2>.*?<\/h2>/,'')+(split?'':goal(true));break
 case 'log':{
  head='Shift log|Journal de quart';sign='log'
  const many=split?2:4
  count=Math.ceil(s.feed.length/many)
  const items=s.feed.slice(page*many,page*many+many)
  content='<div class="logs">'+items.map(e=>'<div><time>'+time(e.t)+'</time><span>'+escapeLog(e.msg)+'</span></div>').join('')+'</div>';break}
 case 'settings':
  head='Settings|Options'
  count=2;names=['Game|Jeu','Save|Partie']
  content='<div class="rows">'+(!page?
   settingsRow('Language|Langue',btn('lang',T('English|Français')))+
   settingsRow('Sound|Son',btn('audio',yesNo(cfg.sound)))+
   settingsRow('Animations|Animations',btn('motion',yesNo(cfg.animate)))+
   settingsRow('Game speed|Vitesse',btn('speed',cfg.speed+'×')) :
   settingsRow(T('Time|Durée')+' · '+time(s.t),btn('save',T('Save now|Enregistrer')))+
   '<div class="setting transfer">'+btn('export',T('Export save|Exporter'))+btn('import',T('Import save|Importer'))+'</div>'+
   settingsRow('Instructions|Instructions',btn('guide',T('How to play|Règles')))+
   settingsRow('New workshop|Nouvel atelier',btn('reset',T('Restart|Recommencer'),'warn'))+
   '<small class="saveNote">'+T(warning?'Saving is unavailable in this browser.|Sauvegarde non disponible dans ce navigateur.':'Your progress saves automatically in this browser.|La partie est sauvegardée dans ce navigateur.')+'</small>')+'</div>';break
 case 'guide':
  head='How to play|Règles du jeu';sign='contracts';count=guides.length
  content='<div class="rows material"><h3>'+T(guides[page][0])+'</h3><p>'+T(guides[page][1])+'</p></div>';break
 case 'paused':
  head='Game paused|Jeu en pause';sign='pause'
  content='<div class="rows material">'+pair('Simulation time|Temps simulé',time(s.t))+btn('pause',T('Resume|Reprendre'),'wide can')+btn('guide',T('How to play|Règles du jeu'),'wide')+btn('settings',T('Settings|Options'),'wide')+'</div>';break
 case 'reset':
  head='New workshop|Nouvel atelier';sign='shop'
  content='<div class="rows material"><p>'+T('Starting over will replace this saved workshop in your browser.|La nouvelle partie remplacera la sauvegarde dans ce navigateur.')+'</p>'+btn('confirmReset',T('Replace save|Remplacer la partie'),'wide warn')+btn('settings',T('Cancel|Annuler'),'wide')+'</div>';break
 }
 const sections=names.length?'<div class="pages">'+names.map((l,i)=>btn('page'+i,T(l),page===i?'selected':'')).join('')+'</div>':''
 const pager=count>1&&!names.length?'<div class="pages">'+btn('page'+((page+count-1)%count),T('Previous|Précédent'))+'<span>'+(page+1)+' / '+count+'</span>'+btn('page'+((page+1)%count),T('Next|Suivant'))+'</div>':''
 $('dialog').className='window '+modal
 html('dialog','<h2 id="dialogTitle">'+icon(sign)+T(head)+'<i></i>'+tool('close','close','Close|Fermer')+'</h2>'+sections+content+pager)
}
const movie=createCinema($)
let preview=-1,elapsed=0,playing=cfg.animate,accumulator=0
const chapters=g.projects.length+g.takeover.length-1
const sceneNames=[
 'Network dispatch|Répartition en réseau','Unstaffed assembly line|Chaîne de montage sans personnel',
 'Robot dog patrol|Patrouille de chiens robots','AI control centre|Centre de commande de l’IA',
 'Robotic spiders|Araignées robotisées','Cyborg assembly|Assemblage des cyborgs',
 'Steelworks expansion|Expansion de l’aciérie','Android maintenance crew|Équipe d’entretien androïde',
 'Automated steelworks|Aciérie automatisée','Workshop shutdown|Arrêt de l’atelier',
 'Observer access|Lecture seule','Dismantling units|Unités de démantèlement',
 'Power grid control|Commande du réseau électrique','Autonomous production|Production autonome'
]
function picture(dt=0){
 const tour=preview>=0,stage=tour?Math.min(22,preview):s.stage
 const phase=tour?Math.max(-1,preview-22):s.phase
 const age=tour?elapsed:phase>=0?s.link-g.takeover[phase][0]:0
 const moving=tour?playing&&!document.hidden:cfg.animate&&active()&&!ended()
 movie.frame(stage,phase,age,moving,tour||g.rate(s)>0,dt,!tour&&!!s.island,tour?0:g.relayCount(s))
}
function filmUI(){
 const tour=preview>=0
 styled('app','preview',tour)
 $('film').hidden=!tour
 if(!tour)return
 const name=preview>=22?sceneNames[preview-22]:preview?g.projects[preview-1][0]:g.eras[0]
 const step=String(preview+1).padStart(2,'0')
 html('filmTitle','<span>'+step+' / '+chapters+'</span> '+T(name))
 html('filmPlay',icon(playing?'pause':'play'))
 $('filmPlay').ariaLabel=T(playing?'Pause|Pause':'Play|Lecture')
 $('filmPrev').ariaLabel=T('Previous scene|Scène précédente')
 $('filmNext').ariaLabel=T('Next scene|Scène suivante')
 $('filmExit').textContent=T('Close|Fermer')
 $('filmJump').textContent=T(preview<22?'Finale|Fin':'Factory|Usine')
 $('ending').hidden=true
 $('app').inert=false;$('app').style.opacity=''
}
function setScene(value){
 preview=(value+chapters)%chapters
 elapsed=0;movie.invalidate();dirty=true
}
function openFilm(start){
 if(modal)switchMenu()
 release();playing=cfg.animate;setScene(start)
 requestAnimationFrame(()=>$('filmPlay').focus?.({preventScroll:true}))
}
function filmAction(action){
 if(action==='filmExit'||action==='close'){
  preview=-1;movie.invalidate()
  if(['#expansion','#machines'].includes(globalThis.location?.hash))history.replaceState(null,'',location.pathname+location.search)
 }else if(action==='filmPlay'||action==='pause')playing=!playing
 else if(action==='filmPrev')setScene(preview-1)
 else if(action==='filmNext')setScene(preview+1)
 else if(action==='filmJump')setScene(preview<22?24:0)
 render()
}
function previewLinks(){
 return '<div class="filmLinks">'+btn('roadmap',icon('roadmap')+T('Upgrade path|Progression'),'routeLink')+
  btn('film',icon('play')+T('Factory preview|Aperçu de l’usine'),'routeLink')+'</div>'
}
function render(){
 dirty=false
 document.documentElement.lang=cfg.lang?'fr':'en'
 filmUI()
 styled('app','motion',cfg.animate)
 styled('app','still',preview>=0?!playing:!cfg.animate||!active())
 styled('app','late',preview>=0?preview>=22:s.phase>=7)
 styled('app','observer',s.phase>=10)
 styled('app','offline',s.phase>=12)
 styled('app','network',s.link>=0)
 styled('app','shortage',!s.wire)
 styled('app','isolated',preview<0&&s.island&&s.phase>=10)
 $('left').classList.toggle('lost',s.phase>=8)
 $('left').inert=s.phase>=8
 $('right').inert=s.phase>=10
 $('mobileStats').inert=s.phase>=7
 $('right').classList.toggle('lost',s.phase>=10)
 navigation();picture()
 const tag='<span class="eraTag"><i></i>'+T('ERA |ÈRE ')+String(1+g.era(s)).padStart(2,'0')+' / 08<i></i></span>'
 const caption=T(g.eras[g.era(s)])
 html('era',s.link<0?btn('roadmap',tag+'<span class="eraName">'+caption+'</span>','eraButton',T('Upgrade path · |Progression · ')+caption):tag+'<h2>'+caption+'</h2>')
 currentOrder()
 styled('app','running',g.rate(s)>0)
 styled('app','available',g.ready(s))
 styled('app','suspended',hasBulk())
 const make=T('Make paperclip|Fabriquer')
 $('image').ariaLabel=make
 $('image').disabled=$('press').disabled=preview>=0||locked()
 html('press',icon('clip')+'<span>'+make+'</span><kbd>'+(controlPad?'A':T('Space|Espace'))+'</kbd>')
 const per=g.perTap(s)
 const cue=s.island?T('Local control armed|Commande locale prête'):locked()?T('Observer access|Lecture seule'):!s.wire?T('Restock wire in Production|Ajouter du fil dans Production'):s.stopped?T('Line stopped · Hand tools available|Ligne arrêtée · Outils disponibles'):s.isolated?T('Local line stopped|Ligne locale arrêtée'):s.stage<2?T('Hold to repeat|Maintenir pour répéter')+' · '+short(per)+T(' per press| par pression'):short(per)+T(' per press| par pression')+' · '+autoRate()+' auto'
 html('hint',cue)
 if(mobile.matches){
  html('mobileStats',btn('supply',icon('clip')+'<span>'+T('Clips|Trombones')+'<b>'+short(s.clips+s.claims)+'</b></span>')+btn('market',icon('money')+'<span>'+T('Funds|Fonds')+'<b>'+funds(s.cash)+'</b></span>')+btn('supply',icon('wire')+'<span>'+T('Wire|Fil')+'<b>'+short(s.wire)+'</b></span>'))
  html('mobileGoal',s.link>=0?goal(true):btn(g.ready(s)?'build0':'up',goal(true),g.ready(s)?'good':''))
 } else{
  html('production',supply());html('market',market())
  html('upgrades',upgrades());html('objective',goal())
 }
 html('log','<span class="logTitle">'+icon('log')+T('Shift log|Journal')+'</span><span class="recent"><time>'+time(s.feed[0].t)+'</time><span>'+escapeLog(s.feed[0].msg)+'</span></span><span class="logAll">'+icon('list')+T('View log|Historique')+'</span>')
 if(ended()&&preview<0){
  $('ending').hidden=false
  $('ending').style.opacity=Math.min(1,(s.link-126)/3)
  $('app').style.opacity=Math.max(0,1-(s.link-126)/15)
  $('app').inert=true
  $('lastline').textContent=T(g.message(s,14))
  $('lastline').style.opacity=Math.max(0,1-(s.link-139)/6)
  $('restart').hidden=s.link<146
  $('restart').textContent=T('Start again|Recommencer')
 }
 if(s.phase>=4&&modal==='jobs'||s.phase>=7&&['ops','supply','metrics'].includes(modal)||s.phase>=9&&modal==='up')switchMenu()
 dialog()
 fitPanels()
}
let fitKey=''
function fitPanels(){
 // Smallest landscape phones and browser toolbars can leave little vertical space.
 const key=[innerWidth,innerHeight,modal,page,g.relayCount(s),!!completed,cfg.lang,s.stage,s.phase,s.clips+s.claims>=100000,!!s.order,hasBulk(),s.lastBulk,s.feed.length,s.work>=g.target(s),s.cash>=g.cost(s)].join('/')
 if(key===fitKey)return
 fitKey=key
 if(modal){
  const d=$('dialog')
  d.style.zoom='';d.style.maxHeight=''
  const available=d.clientHeight
  if(available&&d.scrollHeight>available+1){
   const factor=Math.min(1,(available-4)/d.scrollHeight)
   d.style.zoom=factor
   // Some WebKit versions apply zoom after computing percentage max-height.
   if(d.scrollHeight>d.clientHeight+1)d.style.maxHeight=(available/factor-3)+'px'
  }
 }
 if(!mobile.matches){
  for(const id of ['left','right']){
   const panel=$(id)
   panel.style.zoom=''
   const available=$('workshop').clientHeight
   const needed=Math.max(panel.offsetHeight,panel.scrollHeight)
   if(available&&needed>available)panel.style.zoom=(available-3)/needed
  }
 }
}
function make(){
 if(!s.wire&&!locked()){switchMenu('supply');show('Buy wire or recover scrap.|Achetez du fil ou récupérez des chutes.');return}
 const n=g.press(s)
 if(!n){show(s.wire?'Observer access|Lecture seule':'Open Production to get wire.|Ouvrez Production pour obtenir du fil.',true);return}
 sound('clip')
 if(!cfg.animate)return
 movie.press()
 const f=document.createElement('div');f.innerHTML='+'+fmt(n)+icon('clip')
 f.style.left=(49+Math.random()*11)+'%';$('floaters').append(f)
 f.onanimationend=()=>f.remove();setTimeout(()=>f.remove(),1400)
 $('press').animate([{transform:'translateY(3px)'},{transform:'translateY(0)'}],{duration:110})
 $('lamp').animate([{opacity:1},{opacity:.15}],{duration:240})
 for(let i=0;i<6;i++){
  const j=document.createElement('i');$('floaters').append(j)
  j.style.setProperty('--dx',Math.round(Math.random()*60-30)+'px')
  j.style.setProperty('--dy',Math.round(Math.random()*-45-8)+'px')
  setTimeout(()=>j.remove(),550)
 }
}
function switchMenu(name='',p=0){
 release()
 if(name!=='restore')pendingImport=null
 if(modal==='circuits'&&name!=='circuits'&&globalThis.location?.hash==='#circuits')history.replaceState(null,'',location.pathname+location.search)
 if(name==='sequence')taskIndex=0
 if(!modal&&name)priorFocus=document.activeElement
 page=p;modal=name;paused=name==='paused'
 if(name)save()
 $('field').inert=$('desktopNav').inert=$('mobileNav').inert=$('utilities').inert=!!name
 if(!name){priorFocus?.focus?.({preventScroll:true});priorFocus=null}
 else requestAnimationFrame(()=>focusList()[0]?.focus({preventScroll:true}))
}
function reset(){
 s=g.fresh();resetSamples();movie.invalidate();previousBulk=-1;save()
 try{localStorage.removeItem(storage+'.backup')}catch{}
 $('ending').hidden=true;$('app').inert=false;$('app').style.opacity=''
 switchMenu()
}
function purchase(){
 if(!g.build(s))return
 if(g.thresholds.includes(s.stage)&&g.available(s))g.log(s,'A new wiring puzzle is available under Circuits.|Un nouveau câblage est disponible dans Circuits.')
 sound('purchase');save()
 if(modal)switchMenu()
 show(s.feed[0].msg)
}
let previousBulk=s.lastBulk??-1
function feedback(){
 const latest=s.lastBulk??-1
 if(latest!==previousBulk){
  previousBulk=latest
  if(latest>=0){
   const paid=g.bulkQuote({stage:latest}).pay
   show(T('Order delivered · +|Commande livrée · +')+cash(paid));sound('purchase');save()
  }
 }
}
function perform(action){
 if(preview>=0){filmAction(action);return}
 if(action==='film'){openFilm(0);render();return}
 if(!action||ended()&&action!=='replay')return
 const n=Number(action.slice(-1))
 if((action==='circuits'||action==='backup')&&s.phase<9){
  openPanel(action==='backup')
 }else if(modal==='circuits'&&/^(armLocal|another|undoBoard|tip|tile[0-9]+|boost[0-2]|reduce[0-2])$/.test(action)){
  panelAction(action)
 }else if(action==='press'){
  if(!modal)make()
 }else if(action==='roadmap'&&s.link<0){
  switchMenu('roadmap',g.projects[s.stage]?.[6]??g.era(s));sound('menu')
 }else if(action==='metrics'&&s.phase<7){switchMenu('metrics');sound('menu')
 }else if(action==='reserve'){
  if(g.reserve(s)){switchMenu();save();if(hasBulk()){sound('purchase');show(s.feed[0].msg)}}
 }else if(action==='unreserve'){
  if(g.cancelBulk(s)){switchMenu();save();show(s.feed[0].msg)}
 }else if(action==='export'){exportSave()}
 else if(action==='import'){$('importFile').click()}
 else if(action==='confirmImport'){loadSnapshot();previousBulk=s.lastBulk??-1}
 else if(action==='backToSave'){switchMenu('settings',1)}
 else if(['ops','supply','up','jobs','log','settings','guide','reset'].includes(action)){
  if(s.phase>=4&&action==='jobs'||s.phase>=7&&['ops','supply'].includes(action)||s.phase>=9&&action==='up')return
  sound('menu');switchMenu(action,action==='jobs'&&s.order&&!hasBulk()&&s.link<0?1:0)
 }else if(action==='market'){
  if(s.phase<7)switchMenu('supply',1)
 }else if(action==='home'||action==='close'){
  sound('menu');switchMenu()
 }else if(action==='pause'){
  sound('menu');switchMenu(paused?'':'paused')
 }else if(action.startsWith('page')){
  page=Number(action.slice(4));sound('move')
 }else if(action.startsWith('build')){
  if(n>0){show(T('Requires |Exige ')+T(g.projects[s.stage+n-1][0]),true)}
  else if(g.ready(s)){
   if(sequences[s.stage]){switchMenu('sequence');sound('menu')}
   else purchase()
  }else if(s.work<g.target(s)){
   show(T('Production still needed · |Production restante · ')+fmt(Math.ceil(g.target(s)-s.work)),true)
  }else show(T('Additional funds needed · |Fonds manquants · ')+cash(g.cost(s)-s.cash),true)
 }else if(action.startsWith('step')&&modal==='sequence'){
  if(s.link>=0)show('Remote control has priority.|La commande distante est prioritaire.',true)
  else if(n===taskIndex){
   taskIndex++
   if(taskIndex>=sequences[s.stage].steps.length){
    if(g.ready(s))purchase()
    else {switchMenu();show('The line needs more funds.|Fonds insuffisants.',true)}
   }else sound('move')
  }else if(n>taskIndex)show(T('Next step · |Étape suivante · ')+T(sequences[s.stage].steps[taskIndex]),true)
 }else if(action==='wire'){
  if(g.buyWire(s)||g.salvage(s)){sound('purchase');show(s.feed[0].msg)}
  else show(T('Wire costs |Le fil coûte ')+funds(g.wireCost(s)),true)
 }else if(action==='plus'||action==='minus'||action==='advice'){
  if(s.phase>=3)return
  s.price=action==='advice'?g.best(s):Math.max(1,Math.min(100,s.price+(action==='minus'?-1:1)))
  if(s.stage===21)s.aiPrice=action==='advice'
  if(!g.capacity(s)&&!repeat?.sent)show('No buyers at this price.|Aucun acheteur à ce prix.',true)
  else sound('move')
 }else if(action.startsWith('hire')){
  if(g.hire(s,n)){sound('purchase');save()}
  else show(s.stage<g.needs[n]?'Requires a later upgrade.|Amélioration requise.':s.staff[n]>=8?'Team at capacity.|Équipe complète.':'Insufficient funds.|Fonds insuffisants.',true)
 }else if(action.startsWith('job')){
  if(g.accept(s,n)){sound('purchase');save()}
  else show('Required equipment is missing.|Équipement requis manquant.',true)
 }else if(action==='cancel'){s.order=null;sound('menu')}
 else if(action==='maintain'){
  if(s.stage>=4){s.health=100;sound('purchase');show('Line serviced.|Entretien terminé.')}
  else show('Requires the assembly line.|Chaîne de montage requise.',true)
 }else if(action==='stop'){
  if(g.stop(s)){show(s.feed[0].msg);sound('menu')}
  else show(s.link>=0?'Request denied by dispatch.|Demande refusée par le réseau.':'Hire your first worker.|Embauchez un opérateur.',true)
 }else if(action==='drive'){
  if(s.stage>=10){s.drive=(s.drive+1)%3;sound('move')}
  else show('Requires a variable DC drive.|Variateur CC requis.',true)
 }else if(action==='reorder'){
  if(s.stage>=5){s.reorder=!s.reorder;sound('move')}
  else show('Requires the shift supervisor.|Chef de quart requis.',true)
 }else if(action==='audio'){cfg.sound=!cfg.sound;sound('menu');save()}
 else if(action==='motion'){cfg.animate=!cfg.animate;save()}
 else if(action==='lang'){cfg.lang=1-cfg.lang;save()}
 else if(action==='speed'){
  if(s.link>=0){show('Dispatch sets the speed.|Le réseau règle la vitesse.');return}
  cfg.speed=speeds[(speeds.indexOf(cfg.speed)+1)%speeds.length];sound('move');save()
  show(T('Game speed · |Vitesse · ')+cfg.speed+'×')
 }else if(action==='save')show(save()?'Workshop saved.|Partie enregistrée.':'Save unavailable.|Sauvegarde indisponible.')
 else if(action==='confirmReset'||action==='replay'){reset();sound('menu')}
 feedback();render()
}
function focusList(){
 return [...document.querySelectorAll(preview>=0?'#film button':ended()?'#restart':modal?'#dialog button':'#app button:not(#image)')].filter(b=>b.offsetWidth&&b.offsetHeight&&!b.disabled&&!b.closest('[inert]'))
}
function tileFocus(direction){
 if(modal!=='circuits'||page!==0||completed)return false
 const key=document.activeElement?.dataset?.action||''
 if(!key.startsWith('tile'))return false
 const i=Number(key.slice(4)),n=Math.sqrt(g.board(s).length)
 const j=i+({Left:-1,Right:1,Up:-n,Down:n})[direction]
 if(j<0||j>=n*n||direction==='Left'&&i%n===0||direction==='Right'&&i%n===n-1)return false
 $('dialog').querySelector('[data-action="tile'+j+'"]')?.focus({preventScroll:true})
 return true
}
function select(dir){
 const bs=focusList(),idx=bs.indexOf(document.activeElement)
 if(!bs.length)return
 bs[idx<0?0:(idx+dir+bs.length)%bs.length].focus({preventScroll:true});sound('move')
}
function cycle(d){
 const tabs=mobile.matches?['home','supply','up','circuits','ops','jobs','log']:['home','ops','circuits','jobs','metrics','log']
 const avail=tabs.filter(a=>!(a==='circuits'&&s.phase>=9||a==='jobs'&&s.phase>=4||['ops','metrics'].includes(a)&&s.phase>=7||a==='supply'&&s.phase>=7||a==='up'&&s.phase>=9))
 const i=Math.max(0,avail.indexOf(modal||'home'))
 perform(avail[(i+d+avail.length)%avail.length])
}
function poll(){
 let pad
 try{pad=navigator.getGamepads?.()}catch{return}
 const p=pad&&Array.from(pad).find(Boolean)
 if(!!p!==controlPad){controlPad=!!p;dirty=true}
 if(!p){if(repeat?.origin==='pad')release();gamepadPrev=[];return}
 if(document.hidden)return
 const keys=p.buttons.map(b=>b.pressed)
 keys[12]||=p.axes[1]<-.65;keys[13]||=p.axes[1]>.65;keys[14]||=p.axes[0]<-.65;keys[15]||=p.axes[0]>.65
 keys.forEach((on,i)=>{
  if(!on||gamepadPrev[i])return
  if(preview>=0){
   if([0,1,4,5,9,14,15].includes(i))filmAction(i===1?'filmExit':i===0||i===9?'filmPlay':i===4||i===14?'filmPrev':'filmNext')
   return
  }
  if(ended()){if(i===0&&s.link>=146)perform('replay');return}
  if(i===0&&!modal){perform('press');if(!modal)beginRepeat('pad','press')}
  else if(i===2||i===0)focusList().includes(document.activeElement)?document.activeElement.click():select(1)
  else if(i===1)perform('close')
  else if(i===9)perform('pause')
  else if(i===4||i===5)cycle(i===4?-1:1)
  else if(i>=12&&i<=15&&!tileFocus(['Up','Down','Left','Right'][i-12]))select(i===12||i===14?-1:1)
 })
 if(!keys[0]&&repeat?.origin==='pad')release()
 gamepadPrev=keys
}
document.addEventListener('click',ev=>{
 const b=ev.target.closest('button')
 if(b&&suppress?.button===b&&ev.detail!==0&&performance.now()<=suppress.until){suppress=null;return}
 if(b)perform(b.dataset.action)
 else if(ev.target===$('shade'))perform('close')
})
document.addEventListener('keydown',e=>{
 if(e.ctrlKey||e.metaKey||e.altKey)return
 if(preview>=0){
  const cmd={Space:'filmPlay',Escape:'filmExit',ArrowLeft:'filmPrev',ArrowRight:'filmNext'}[e.code]
  if(cmd){e.preventDefault();if(!e.repeat)filmAction(cmd)}
  return
 }
 if(ended()){if(s.link>=146&&e.key==='Enter')perform('replay');return}
 if(e.code==='Space'&&!modal){e.preventDefault();if(!e.repeat){perform('press');if(!modal)beginRepeat('key','press')}}
 else if(e.key==='Escape'){e.preventDefault();perform(modal?'close':'pause')}
 else if(e.key.startsWith('Arrow')||e.key==='Tab'&&modal){e.preventDefault();if(e.key!=='Tab'&&tileFocus(e.key.slice(5)))return;select(['ArrowLeft','ArrowUp'].includes(e.key)||e.shiftKey?-1:1)}
 else if(e.key==='['||e.key===']')cycle(e.key==='['?-1:1)
})
let previous=performance.now(),autosave=0
function loop(now){
 const real=Math.min(.25,Math.max(0,(now-previous)/1000));previous=now
 poll();repeatFrame(now)
 if(preview>=0&&playing&&!document.hidden){
  elapsed+=real
  if(elapsed>=(preview<22?2.7:8.6)){
   if(preview===chapters-1){playing=false;dirty=true}
   else setScene(preview+1)
  }
 }
 if(active()&&s.link<146){
  if(s.link>=0){
   const before=s.phase
   g.step(s,real,real)
   if(modal==='sequence'&&s.link>16)switchMenu()
   if(before!==s.phase){
    if(s.phase===1&&!modal)switchMenu('sequence')
    if(modal&&((s.phase===4&&modal==='jobs')||(s.phase===7&&['ops','supply','metrics'].includes(modal))||(s.phase>=9&&['up','log'].includes(modal))))switchMenu()
    if(s.phase>=1&&s.phase<14)sound('menu')
    save();dirty=true
   }
  }else{
   let remain=real*cfg.speed
   while(remain>0){const dt=Math.min(remain,.25);g.step(s,dt);remain-=dt}
  }
  sample(real);feedback()
  if((autosave+=real)>10||s.link>=146){save();autosave=0}
  if(now-lastDraw>(ended()?32:150))dirty=true
 }
 if(!document.hidden){
  accumulator+=real
  if(accumulator>=1/30){picture(accumulator);accumulator=0}
 }
 if(dirty){render();lastDraw=now}
 requestAnimationFrame(loop)
}
document.addEventListener('visibilitychange',()=>{release();previous=performance.now();save();dirty=true})
addEventListener('pagehide',save)
addEventListener('resize',()=>{fitKey='';dirty=true;if(modal==='log')page=0})
document.fonts?.ready.then(()=>{fitKey='';dirty=true})
$('dust').innerHTML=Array.from({length:18},(_,i)=>'<i style="left:'+(30+Math.random()*40)+'%;top:'+(35+Math.random()*25)+'%;animation-delay:-'+(i*.57)+'s"></i>').join('')
document.querySelector('[data-icon="clip"]').innerHTML=icon('clip')
if(warning)show('Autosave unavailable.|Sauvegarde indisponible.')
function readSceneLink(){
 const hash=globalThis.location?.hash
 if(hash==='#circuits'&&s.phase<9){
  if(preview>=0)preview=-1
  openPanel();dirty=true
  return
 }
 if(hash==='#expansion'||hash==='#machines')openFilm(hash==='#machines'?24:0)
}
addEventListener('hashchange',readSceneLink)
readSceneLink()
render();requestAnimationFrame(loop)
