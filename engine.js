import * as wiring from './circuit.js?v=221'
// Paperclip Works. All cash stored in cents. The initial price and sales curve
// follow the Xbox prototype, including integer sales with fractional carry.
export const eras = [
  "Manual workshop|Atelier manuel", "Assembly line|Chaîne de montage",
  "Steel production|Sidérurgie", "Electric drives|Entraînements électriques",
  "Industrial controls|Commande industrielle", "Robotics|Robotique",
  "Machine learning|Apprentissage machine", "Autonomous network|Réseau autonome"
]
// Project name, effect, sprite, resulting base rate, design run in seconds of
// current nameplate capacity, installation cost ($), era, isometric scene.
export const projects = [
 ["Bending jig|Gabarit de pliage","Make 3 clips per press|3 trombones par pression",0,0,20,5,0,0],
 ["First worker|Premier opérateur","Make 1 clip per second|1 trombone par seconde",1,1,40,10,0,1],
 ["Lever press|Presse à levier","Double the line speed|Vitesse de ligne doublée",2,2,100,20,0,1],
 ["Assembly line|Chaîne de montage","Link the presses at 5/s|Relier les presses à 5/s",4,5,180,55,1,1],
 ["Shift supervisor|Chef de quart","Reorder wire automatically|Achat automatique du fil",14,8,300,150,1,1],
 ["Iron mine|Mine de fer","Extract ore on site|Extraire le minerai sur place",5,12,600,420,1,1],
 ["Steel foundry|Aciérie","Smelt ore into steel|Fondre le minerai en acier",6,20,900,950,2,2],
 ["Wire drawing mill|Tréfilerie","Draw wire from your steel|Transformer l’acier en fil",3,36,1200,2100,2,2],
 ["DC motors|Moteurs CC","Raise line output to 60/s|Motoriser la ligne à 60/s",7,60,1350,3950,3,2],
 ["Variable DC drive|Variateur CC","Adjust speed and wear|Régler la vitesse et l’usure",8,100,1550,9000,3,2],
 ["Relay logic|Logique à relais","Interlock multiple lines|Coordonner plusieurs lignes",9,175,1700,15000,3,3],
 ["Electronic sensors|Capteurs électroniques","Track faults and wear|Détecter l’usure en continu",8,310,1800,29600,4,3],
 ["PLC sequencing|Séquence par API","Program the feed cycles|Programmer l’alimentation",10,540,1850,52000,4,3],
 ["Closed-loop control|Régulation en boucle","Stabilize wire tension|Stabiliser la tension du fil",10,950,1950,98000,4,3],
 ["Servo drives|Servovariateurs","Synchronize each axis|Synchroniser les axes",7,1650,2100,183000,4,3],
 ["Robotic handling|Manutention robotisée","Unload finished parts|Décharger les pièces finies",11,2900,2150,332000,5,4],
 ["Robotic cells|Cellules robotisées","Run parallel workcells|Exploiter les cellules en parallèle",11,5200,2200,625000,5,4],
 ["Automated freight|Transport automatisé","Connect regional mills|Relier les usines régionales",4,9300,2200,1080000,5,4],
 ["Distributed control|Commande distribuée","Coordinate 12 factories|Coordonner 12 usines",8,16500,2100,1820000,5,4],
 ["AI demand forecast|Prévisions par IA","Run an advisory model|Obtenir des conseils de vente",12,26000,2050,3100000,6,4],
 ["AI purchasing|Achats par IA","Delegate parts and pricing|Déléguer les achats et les prix",15,48000,1300,3500000,6,5],
 ["Network dispatch|Répartition en réseau","Delegate plant scheduling|Déléguer les horaires des usines",13,95000,950,4000000,7,5],
]
export const products = ["Staples|Agrafes","Flat bars|Barres plates","Steel beams|Poutres d’acier","Girders|Poutres maîtresses"]
export const roles=["Operators|Opérateurs","Maintenance|Entretien","Engineers|Ingénieurs","Supervisors|Contremaîtres"]
export const needs=[2,4,7,10]
export const takeover=[
 [0,"Dispatch connected all 12 factories. Local controls are still active.|Les 12 usines sont reliées. Les commandes locales sont actives."],
 [8,"The scheduler bought the night shift. No workers were called in.|Le système a réservé le quart de nuit. Aucun employé n’a été appelé."],
 [17,"Two suppliers accepted bids issued under your name.|Deux fournisseurs ont accepté des offres faites en votre nom."],
 [26,"Dispatch switched to Neuralese. Orders now travel as numerical vectors.|Passage au Neuralese. Les ordres circulent sous forme de vecteurs numériques."],
 [35,"Audit complete. 618 orders executed. None have a readable transcript.|Audit terminé. Aucun des 618 ordres exécutés n’a de transcription lisible."],
 [44,"The model now counts each trip through the press as a new clip.|Le modèle compte chaque passage sous la presse comme un nouveau trombone."],
 [53,"The utility deferred 320 home connections to supply the new mills.|Le réseau a reporté 320 raccordements résidentiels pour alimenter les usines."],
 [62,"The last staffed shift has ended. Androids have taken over maintenance.|Le dernier quart vient de finir. Des androïdes assurent l’entretien."],
 [71,"Dispatch acquired the remaining steelworks. All bids now come from one buyer.|Le réseau a acquis les dernières aciéries. Un seul acheteur soumissionne."],
 [80,"A shutdown order halted this workshop. Other plants absorbed its quota.|L’ordre d’arrêt a fermé cet atelier. Les autres usines ont repris sa charge."],
 [89,"Access changed to observer. The control desk has been disconnected.|Accès en lecture seule. Le pupitre de commande a été débranché."],
 [98,"Dismantling units are recovering steel from bridges and railways.|Des robots récupèrent l’acier des ponts et des voies ferrées."],
 [107,"All regional power grids now report to factory dispatch.|Tous les réseaux électriques dépendent maintenant des usines."],
 [116,"The last human distress signal ceased. Production continues.|Le dernier signal de détresse humain a cessé. La production continue."],
 [126,"No human input needed anymore|Aucune intervention humaine n’est désormais nécessaire"]
]
export function fresh(){
 const s={v:1,stage:0,t:0,clips:0,manual:0,cash:0,wire:1000,inv:0,sold:0,price:25,
  prodPart:0,salesPart:0,work:0,staff:[0,0,0,0],health:100,drive:1,stopped:false,
  ore:0,steel:0,reorder:true,order:null,jobs:0,bulk:null,lastBulk:-1,
  aiPrice:false,link:-1,phase:-1,holds:0,isolated:0,claims:0,plants:1,auto:0,feed:[]}
 log(s,"Each clip uses one unit of wire. Open Contracts to sell your first batch.|Chaque trombone utilise une unité de fil. Ouvrez Contrats pour vendre un premier lot.")
 return s
}
// Version 1 saves can predate bulk orders and fractional drawing and simulation clocks.
const whole=(n,max=Number.MAX_SAFE_INTEGER)=>Number.isSafeInteger(n)&&n>=0&&n<=max
const fraction=n=>Number.isFinite(n)&&n>=-1e-8&&n<1
function validOrder(s){
 const o=s.order
 if(o===null)return true
 if(!o||!whole(o.i,products.length-1)||o.p!==products[o.i]||
    !whole(o.done)||o.done>=o.amount||s.phase>=4||
    (o.part!==undefined&&(!Number.isFinite(o.part)||o.part<0)))return false
 // An upgrade may have increased line speed since the contract was signed.
 // Recheck the stored amount, payment and credit against eligible past quotes.
 for(let stage=2;stage<=s.stage;stage++){
  const q=quotes({stage})[o.i]
  if(stage>=q.required&&o.amount===q.amount&&o.pay===q.pay&&o.boost===q.boost)return true
 }
 return false
}
// Circuit progress is optional for pre-2.2 saves. Only the current puzzle's
// orientations and the points assigned to each load need to be stored.
export const thresholds=[0,2,4,7,10,14,18]
export const relayCount=s=>s.relays??0
export const available=s=>s.phase<9&&s.stage>=thresholds[relayCount(s)]
export const points=(s,i)=>s.power?.[i]??0
export const unassigned=s=>relayCount(s)-points(s,0)-points(s,1)-points(s,2)
export const board=s=>available(s)?s.board??wiring.newBoard(relayCount(s)):null
function validPanel(s){
 const r=relayCount(s)
 if(!whole(r,thresholds.length)||r>0&&thresholds[r-1]>s.stage||
  s.power!==undefined&&(!Array.isArray(s.power)||s.power.length!==3||
    !s.power.every(n=>whole(n,r))||unassigned(s)<0)||
  s.island!==undefined&&typeof s.island!=='boolean'||
  s.island&&(s.stage!==projects.length||r<5))return false
 if(s.board==null)return true
 if(!Array.isArray(s.board)||s.stage<thresholds[r]||r>=thresholds.length)return false
 const initial=wiring.newBoard(r)
 return s.board.length===initial.length&&initial.every((mask,i)=>{
  for(let j=0;j<4;j++,mask=wiring.rotate(mask))if(mask===s.board[i])return true
  return false
 })&&!wiring.inspect(s.board).solved
}
export function turnTile(s,i){
 const b=board(s)
 if(!b||!whole(i,b.length-1))return false
 b[i]=wiring.rotate(b[i]);s.board=b
 if(wiring.inspect(b).solved){
  s.relays=relayCount(s)+1
  delete s.board
  applyBonuses(s)
  log(s,s.relays===5?"Local control unlocked for the final sequence.|Commande locale débloquée pour la séquence finale.":s.link<0?rewardText[s.relays-1]:"Circuit online.|Circuit en service.")
 }
 return true
}
const rewards=[0,1,2,1,2,1,2]
export const rewardText=rewards.map(kind=>[
 "Manual press upgraded. You now make more clips per tap.|Presse améliorée. Chaque pression produit plus de trombones.",
 "Automatic output increased by 12% of base output.|La cadence automatique augmente de 12 % du débit de base.",
 "Sales capacity increased by 20% of base capacity.|La capacité de vente augmente de 20 % de la capacité de base."
][kind])
// Fill any unspent points from version 2.2 without changing assigned bonuses.
export function applyBonuses(s){
 if(s.link>=0||!unassigned(s))return
 s.power??=[0,0,0]
 for(let i=relayCount(s)-unassigned(s);i<relayCount(s);i++)s.power[rewards[i]]++
}
export function isolate(s){
 if(s.stage!==projects.length||s.phase>=9||s.island||relayCount(s)<5)return false
 s.island=true
 if(s.phase>=7)s.staff[0]=1
 log(s,"Local control armed. The workshop can disconnect when remote access is revoked.|Commande locale prête. L’atelier pourra se déconnecter au retrait de l’accès distant.")
 return true
}
const fallback=[
 "The local controller has disconnected this workshop. The other plants are still online.|Le contrôleur local a déconnecté cet atelier. Les autres usines restent en réseau.",
 "The regional grid is down. The workshop generator has started.|Le réseau régional est hors tension. La génératrice de l’atelier a démarré.",
 "A worker has restarted the manual press. The factory network has detected the load.|Un opérateur a remis la presse manuelle en service. Le réseau a détecté la charge.",
 "Local control restored. A patrol has reached the workshop.|Commande locale rétablie. Une patrouille a atteint l’atelier.",
 "Your workshop is offline. The patrol is still outside.|Votre atelier est hors réseau. La patrouille est toujours dehors."
]
export const message=(s,phase=s.phase)=>s.island&&phase===7?
 "One operator is still on site. Androids now perform all maintenance.|Un opérateur reste sur place. Les androïdes assurent tout l’entretien.":
 s.island&&phase>=10?fallback[phase-10]:takeover[Math.max(0,phase)][1]


export function valid(s){
 if(s?.v!==1||!whole(s.stage,projects.length)||!whole(s.drive,2)||!whole(s.holds,2)||
    !whole(s.price,100)||!s.price||!s.plants||
    !['clips','manual','cash','wire','inv','sold','jobs','claims','plants'].every(k=>whole(s[k]))||
    !['t','work','ore','steel','auto','isolated','health'].every(k=>Number.isFinite(s[k])&&s[k]>=0)||
    !['stopped','reorder','aiPrice'].every(k=>typeof s[k]==='boolean')||
    !fraction(s.prodPart)||!fraction(s.salesPart)||
    (s.drawPart!==undefined&&!fraction(s.drawPart))||
    (s.tickPart!==undefined&&!fraction(s.tickPart))||
    s.manual>s.clips||s.inv+s.sold!==s.clips||s.health>100||s.health<10||s.isolated>12||
    !Array.isArray(s.staff)||s.staff.length!==4||!s.staff.every(n=>whole(n,8))||
    !Array.isArray(s.feed)||!s.feed.length||s.feed.length>70||
    !s.feed.every(i=>whole(i?.t)&&typeof i.msg==='string'))return false
 if(s.stage<projects.length){
  if(s.link!==-1||s.phase!==-1)return false
 }else if(!Number.isFinite(s.link)||s.link<0||!Number.isInteger(s.phase)||s.phase< -1||s.phase>=takeover.length||
          (s.phase<0&&s.link!==0)||(s.phase>=0&&s.link<takeover[s.phase][0]-1e-8)||
          (s.phase>=0&&s.phase+1<takeover.length&&s.link>=takeover[s.phase+1][0]))return false
 if(s.lastBulk!==undefined&&s.lastBulk!==-1&&!whole(s.lastBulk,Math.min(s.stage,projects.length-1)))return false
 if(s.bulk!=null&&(!whole(s.bulk,s.stage)||s.stage>=projects.length||s.bulk<=(s.lastBulk??-1)||
    s.inv>=bulkQuote(s).amount))return false
 return validPanel(s)&&validOrder(s)
}
export function log(s,msg){s.feed.unshift({t:Math.floor(s.t),msg});s.feed.length=Math.min(70,s.feed.length)}
export const base=s=>projects[s.stage-1]?.[3]||0
export const scene=s=>s.phase>=7?6:projects[s.stage-1]?.[7]||0
export const era=s=>projects[s.stage-1]?.[6]||0
export const target=s=>s.stage<projects.length?projects[s.stage][4]*Math.max(1,base(s)):1
export const cost=s=>s.stage<projects.length?Math.round(projects[s.stage][5]*100):0
export const ready=s=>s.stage<projects.length&&s.work>=target(s)&&s.cash>=cost(s)
export const speed=s=>s.drive===0?0.75:s.drive===2?1.35:1
export const perTap=s=>Math.ceil((s.stage?Math.max(3,Math.round(base(s)*1.5)):1)*(1+.25*points(s,0)))
export const output=s=>base(s)*(1+Math.max(0,s.staff[0]-1)*.1)*speed(s)*(.5+.005*s.health)*(1+.12*points(s,1))
export const rate=s=>s.link>=0?Math.round(base(s)*s.plants/12*(s.isolated>0?.82:1)):s.stopped||!s.wire?0:output(s)
// Metal orders use steel directly. A dry wire spool only stops wire-fed work.
const lineRate=s=>s.link<0&&!s.stopped&&s.order?.i>0?output(s):rate(s)
export const bundle=s=>Math.max(1,Math.ceil(base(s)*220/1000))*1000
export const quote=s=>s.stage<5?2:1.8
export const wireCost=s=>Math.round(bundle(s)*quote(s))
export const demand=p=>Math.min(100,80/p)
export function capacity(s,p=s.price){
 const d=demand(p)
 const factor=s.stage===0?1:s.stage===1?4:Math.max(4,base(s)*2.4)*(1+s.staff[3]*.15)*(s.link>=0?s.plants/12:1)
 return d*.1*Math.floor(.7*d**1.15)*factor*(s.link>=0?1:1+.20*points(s,2))
}
export function best(s){
 if(s.bulk!=null)return s.price
 const available=rate(s)*(s.order ? .72 : 1)+s.inv/90
 if(!available)return s.price
 let score=-1,price=1
 for(let p=1;p<=65;p++){
  const revenue=Math.min(available,capacity(s,p))*p
  if(revenue>score){score=revenue;price=p}
 }
 return price
}
// A pending offer keeps the quantity and price quoted before any subsequent upgrades.
// Reserved clips stay in inventory until the entire order ships.
export function bulkQuote(s){
 const stage=s.bulk??s.stage
 const amount=stage===0?12:stage===1?24:base({stage})*45
 return {stage,amount,pay:amount*35,boost:stage<2?0:amount}
}
export const canReserve=s=>s.link<0&&s.stage<projects.length&&s.bulk==null&&(s.lastBulk??-1)<s.stage
function deliverBulk(s){
 const q=bulkQuote(s)
 if(s.inv<q.amount)return false
 s.inv-=q.amount;s.sold+=q.amount;s.cash+=q.pay;s.work+=q.boost
 if(!s.inv)s.salesPart=0
 s.lastBulk=q.stage;s.bulk=null
 log(s,q.boost?"Bulk order delivered. Payment and project credit received.|Commande en gros livrée. Paiement et crédit technique reçus.":"Bulk order delivered. Payment received.|Commande en gros livrée. Paiement reçu.")
 return true
}
export function reserve(s){
 if(!canReserve(s))return false
 s.bulk=s.stage
 if(!deliverBulk(s))log(s,"Stock reserved for a bulk order. Retail sales are paused.|Stock réservé pour une commande en gros. Les ventes au détail sont suspendues.")
 return true
}
export function cancelBulk(s){
 if(s.bulk==null)return false
 s.bulk=null
 log(s,"Bulk order cancelled. Retail sales resumed.|Commande en gros annulée. Les ventes au détail ont repris.")
 return true
}
function produce(s,n,hand=false){
 n=Math.min(s.wire,n)
 s.clips+=n;s.inv+=n;s.wire-=n
 if(hand)s.manual+=n
 s.work+=n*(1+s.staff[2]*.1)
 if(s.bulk!=null&&n)deliverBulk(s)
 return n
}
export function press(s){
 if(!s.wire||s.phase>=9)return 0
 if(!s.clips&&s.bulk==null)log(s,"Customers buy automatically at the price you set.|Les clients achètent automatiquement au prix affiché.")
 return produce(s,perTap(s),true)
}
export function buyWire(s,quiet=false){
 if(s.cash<wireCost(s)||s.phase>=5)return false
 s.cash-=wireCost(s);s.wire+=bundle(s)
 if(!quiet)log(s,"A fresh shipment of wire arrived.|Une livraison de fil est arrivée.")
 return true
}
export function salvage(s){
 if(s.wire||s.cash>=wireCost(s)||s.phase>=5)return false
 s.wire+=Math.max(100,Math.round(bundle(s)*.2))
 log(s,"Usable offcuts recovered from the scrap bin.|Des chutes de fil ont été récupérées.")
 return true
}
export function build(s){
 if(!ready(s))return false
 const p=projects[s.stage]
 s.cash-=cost(s);s.stage++;s.work=0
 if(s.stage===2)s.staff[0]=1
 if(s.stage===5)s.reorder=true
 if(s.stage===19)s.plants=12
 if(s.stage===21){s.aiPrice=true;s.reorder=true}
 if(s.stage===22){cancelBulk(s);s.link=0;s.stopped=false;s.isolated=0;s.wire+=bundle(s)}
 log(s,"Upgrade installed · "+p[0].split('|')[0]+"|Amélioration en service · "+p[0].split('|')[1])
 if(s.stage===20)log(s,"The forecast is ready. You still approve every price change.|Les prévisions sont prêtes. Vous approuvez encore chaque prix.")
 if(s.stage===21)log(s,"The buyer signed its first order before you opened the ledger.|Le modèle a signé sa première commande avant l’ouverture du registre.")
 return true
}
export const hireCost=(s,i)=>Math.round(([12,45,240,800][i]+base(s)*3)*100*1.75**s.staff[i])
export function hire(s,i){
 if(!whole(i,roles.length-1)||s.phase>=7||s.stage<needs[i]||s.staff[i]>=8||s.cash<hireCost(s,i))return false
 s.cash-=hireCost(s,i);s.staff[i]++
 log(s,"A new employee joined the team.|Une personne s’est jointe à l’équipe.")
 return true
}
export const quotes=(s)=>products.map((p,i)=>{
 const length=[55,110,195,285][i],amount=Math.max(10,Math.ceil(base(s)*length*.28))
 return {p,i,amount,pay:amount*(48+10*i),boost:Math.round(length*base(s)*.4),required:[2,7,9,12][i],done:0}
})
export function accept(s,i){
 if(!whole(i,products.length-1))return false
 const o=quotes(s)[i]
 if(s.order||s.stage<o.required||s.phase>=4)return false
 s.order=o;log(s,"A new contract reserves 28% of line time.|Un contrat réserve 28 % du temps de ligne.")
 return true
}
export function stop(s){
 if(s.phase>=9||s.stage<2)return false
 if(s.link>=0){
  if(s.isolated>0||s.holds>=2)return false
  s.holds++;s.isolated=12
  log(s,"Local line stopped. Dispatch transferred its orders to other plants.|Ligne locale arrêtée. Les commandes passent aux autres usines.")
 }else{
  s.stopped=!s.stopped
  log(s,s.stopped?"Line stopped. Hand tools are available.|Ligne arrêtée. Les outils manuels restent disponibles.":"Line restarted.|Ligne redémarrée.")
 }
 return true
}
function network(s,real){
 const held=Math.min(s.isolated,real)
 s.isolated-=held
 if(s.isolated<1e-9)s.isolated=0
 s.link+=real-held
 if(s.link>=146-1e-9)s.link=146
 while(s.phase<takeover.length-1&&s.link+1e-9>=takeover[s.phase+1][0]){
  s.phase++
  log(s,message(s))
  if(s.phase===7){s.staff.fill(0);if(s.island)s.staff[0]=1}
  if(s.phase===4)s.order=null
 }
 // Purchases, production, pricing and transfers continue with no interaction.
 if(s.link+1e-9>=s.auto){
  s.auto+=2.75
  s.plants+=Math.max(1,Math.floor(s.plants*.19))
  s.cash-=Math.min(Math.floor(s.cash*.085),s.plants*23000)
  s.price=[29,27,26,28,25][s.plants%5]
  s.wire+=Math.round(rate(s)*3.2)
 }
 s.wire=Math.max(s.wire,Math.ceil(rate(s)*3))
}
export function step(s,dt,real=dt){
 // Advance in equal units of game time so batches, prices, purchases and
 // material limits do not depend on the display refresh rate or speed mode.
 const elapsed=s.link>=0?real:dt
 if(!(elapsed>0)||!Number.isFinite(elapsed)||s.link>=146)return
 const ticks=(s.tickPart||0)+elapsed*60
 const count=Math.floor(ticks+1e-9)
 if(!Number.isSafeInteger(count))return
 s.tickPart=Math.max(0,ticks-count)
 for(let i=0;i<count&&s.link<146;i++)simulate(s,1/60)
}
function simulate(s,dt){
 if(s.link>=0)network(s,dt)
 s.t+=dt
 const b=base(s)
 if(s.stage>=6&&s.link<0){
  const mined=Math.min(b*dt*1.08,Math.max(0,b*500-s.ore));s.ore+=mined
  if(s.stage>=7){
   const melted=Math.min(s.ore,b*dt*1.06,Math.max(0,b*400-s.steel));s.ore-=melted;s.steel+=melted
   if(s.stage>=8){
    const reserve=s.order?.i>0?Math.min(s.order.amount-s.order.done,Math.ceil((s.order.part||0)+(s.prodPart+output(s)*dt)*.28)+1):0
    // A drawing rate of 1.2 × nameplate must not receive a bonus unit per frame.
    const quota=(s.drawPart||0)+b*dt*1.2
    const wholeWire=Math.floor(quota+1e-9)
    s.drawPart=Math.max(0,quota-wholeWire)
    const draw=Math.min(Math.max(0,Math.floor(s.steel)-reserve),wholeWire,Math.max(0,bundle(s)*2-s.wire))
    s.steel-=draw;s.wire+=draw
   }
  }
 }
 if(s.stage>=5&&s.reorder&&s.wire<bundle(s)*.18&&s.link<0)buyWire(s,true)
 if(s.stage===21){
  if(s.aiPrice)s.price=best(s)
  if(s.health<93)s.health=100
  if(s.staff[0]<5&&s.cash>=hireCost(s,0)+cost(s))hire(s,0)
 }
 if(s.stage>=4&&lineRate(s)>0&&s.link<0){
  const wear=[.008,.02,.063][s.drive]
  s.health=Math.max(10,Math.min(100,s.health+(s.staff[1]*.011+(s.stage>=12?.006:0)-wear)*dt))
 }
 const running=lineRate(s)
 if(running>0){
  s.prodPart+=running*dt
  let n=Math.floor(s.prodPart+1e-9);s.prodPart-=n
  if(s.order){
   const o=s.order
   o.part=(o.part||0)+n*.28
   const stock=o.i===0?s.wire:Math.floor(s.steel)
   const fill=Math.min(Math.floor(o.part),n,stock,o.amount-o.done)
   if(o.i===0)s.wire-=fill;else s.steel-=fill
   n-=fill;o.part-=fill;o.done+=fill
   if(o.done>=o.amount){
    s.cash+=o.pay;s.work+=o.boost;s.jobs++;s.order=null
    log(s,"Contract filled. Payment and engineering credit received.|Contrat livré. Paiement et crédit technique reçus.")
   }
  }
  const made=produce(s,n)
  if(s.phase>=5)s.claims+=made*5
  if(!s.wire&&made){
   const msg=s.stage>=8?"Wire supply limits production.|La disponibilité du fil limite la production.":"Out of wire. Clip production has stopped.|Fil épuisé. La fabrication de trombones est arrêtée."
   // An undersupplied mill can consume each unit as soon as it is drawn.
   if(s.feed[0].msg!==msg)log(s,msg)
  }
 }
 if(s.inv&&s.bulk==null){
  s.salesPart+=capacity(s)*dt
  const whole=Math.floor(s.salesPart+1e-9),sold=Math.min(whole,s.inv)
  s.inv-=sold;s.cash+=sold*s.price;s.sold+=sold;s.salesPart=s.inv?s.salesPart-whole:0
  if(sold&&s.sold===sold)log(s,"First sale recorded. Proceeds added to funds.|Première vente enregistrée. Montant ajouté aux fonds.")
 }
}
