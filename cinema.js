import {drawSkyline,stacks} from './skyline.js'

// The last digit identifies a cell in an atlas, in reading order.
// A shot can revisit installed equipment without changing the plant footprint.
const rooms=['bench0','works0','industry0','works1','industry0','works2','works3',
 'industry1','drives0','drives1','drives2','industry2','drives3','control0','control1',
 'control2','industry3','control3','robotics0','late0','robotics1','robotics2','robotics3']

// Each dispatch message has two shots. The front lane contains the nearest actor.
const shots=[
 ['robotics3','late1'],
 ['night0','night1'],
 ['night1 dog','night0 dog dog'],
 ['robotics1','night3 spider'],
 ['night0 spider','night1 spider dog'],
 ['night2','night0 cyborg'],
 ['night1 dog dog','late1'],
 ['night0 cyborg cyborg','night2 dog cyborg'],
 ['night1 cyborg dog','night0 spider spider'],
 ['night2 spider','night1 dog spider'],
 ['night0 dog cyborg','night2 cyborg'],
 ['night1 spider spider','night0 cyborg spider'],
 ['night3 dog dog','night1 spider cyborg'],
 ['night2','night3']
]
const cast={
 dog:[264/384,252/264,.475/1.2,405],
 spider:[264/480,.94,.20/1.2,515],
 cyborg:[360/240,350/360,148/240/1.2,249]
}
const fileURL=filename=>filename
const wrap=n=>n-Math.floor(n)
const cell=key=>Number(key.slice(-1))
const atlas=key=>key.slice(0,-1)
function box(key){
 const i=cell(key)
 if(key==='bench0')return [0,0,1536,1024]
 if(atlas(key)==='late')return i?[0,694,1086,754]:[0,0,1086,694]
 return [i%2*768,Math.floor(i/2)*512,768,512]
}
// Trace the outer edge of the four early workshops to keep the scene transparent.
const outlines=[
 [[25,201],[25,187],[29,183],[29,67],[196,4],[354,65],[354,178],[357,180],[357,194],[174,255]],
 [[21,199],[23,186],[26,184],[26,66],[197,2],[256,23],[256,6],[267,2],[277,8],[275,30],[358,65],[358,179],[365,183],[365,196],[179,255]],
 [[5,197],[6,180],[10,179],[10,136],[17,124],[17,60],[60,43],[61,30],[155,9],[166,12],[197,2],[365,63],[365,184],[368,188],[368,201],[177,253]],
 [[0,205],[0,183],[3,153],[12,128],[29,88],[41,82],[52,57],[62,68],[69,48],[76,45],[86,54],[95,49],[95,35],[109,32],[117,37],[122,24],[127,15],[145,6],[156,9],[142,24],[133,27],[133,42],[155,43],[160,51],[167,49],[208,61],[236,33],[243,14],[256,2],[303,8],[297,26],[306,55],[315,76],[330,71],[335,56],[349,75],[358,88],[371,103],[379,158],[381,199],[193,255]]
]

export function layout(stage){
 // All coordinates refer to the same 768 × 512 plot throughout the game.
 const width=[392,422,436,444,451,459,466][stage]??Math.min(519,466+(stage-6)*3.65)
 const bottom=stage<=3?256+width/3:Math.min(488,410+(stage-4)*5.6)
 return {x:(768-width)/2,y:bottom-width*2/3,w:width,h:width*2/3}
}
export function shotAt(stage,phase,seconds){
 if(stage===22){
  const [key,...actors]=shots[Math.max(0,Math.min(13,phase))][seconds>=4.3?1:0].split(' ')
  return {key,actors}
 }
 const turn=Math.floor(seconds/5.6)
 // Alternate between a new installation and other active lines. At stage 4
 // the worker's room becomes part of a continuous line with another press.
 const department=stage<2||turn%2===0?stage:
  stage===4?3:stage>=20&&turn%4===1?19:Math.max(1,stage-1-Math.floor(turn/2)%Math.min(stage-1,5))
 return {key:rooms[department],actors:[]}
}
function glow(ctx,x,y,r,color,power=1){
 ctx.save()
 ctx.globalAlpha=Math.max(0,Math.min(1,power))
 ctx.globalCompositeOperation='lighter'
 const gradient=ctx.createRadialGradient(x,y,0,x,y,r)
 gradient.addColorStop(0,color+'ff');gradient.addColorStop(.28,color+'94');gradient.addColorStop(1,color+'00')
 ctx.fillStyle=gradient;ctx.fillRect(x-r,y-r,r*2,r*2)
 ctx.restore()
}
function oval(ctx,x,y,w,h,color){
 ctx.fillStyle=color;ctx.beginPath();ctx.ellipse(x,y,w,h,0,0,Math.PI*2);ctx.fill()
}
function smoke(ctx,x,y,t,scale){
 ctx.save()
 for(let i=0;i<10;i++){
  const u=wrap(t*.34+i*.1),r=(4+9*u)*scale
  ctx.globalAlpha=.32*(1-u)
  const px=x+scale*(u*24+Math.sin(u*7+t)*4),py=y-scale*u*60
  oval(ctx,px,py,r,r*.8,i%2?'#a7a7a2':'#6a717d')
 }
 ctx.restore()
}
function sparks(ctx,x,y,t,hot){
 const seq=wrap(t*.69)
 glow(ctx,x,y,56,hot?'#ff6110':'#65cfff',.16+Math.max(0,.75-2*seq))
 if(seq>.64)return
 ctx.save();ctx.globalCompositeOperation='lighter'
 for(let i=0;i<18;i++){
  const u=seq*1.8-i*.014
  if(u<0||u>1)continue
  ctx.globalAlpha=1-u
  ctx.fillStyle=i%3?'#ffac43':'#fff7d1'
  ctx.fillRect(x+Math.sin(i*91)*u*110,y-u*(46+i%6*18)+132*u*u,3,5)
 }
 ctx.restore()
}
function spindle(ctx,x,y,r,t){
 ctx.save()
 ctx.translate(x,y);ctx.scale(.57,1);ctx.rotate(t*3.8)
 for(let i=0;i<6;i++){
  ctx.rotate(Math.PI/3);ctx.fillStyle='#ffcf5eb0'
  ctx.fillRect(-3,r*.42,6,r*.53)
 }
 ctx.restore()
}
function scan(ctx,x,y,w,h,t,col){
 const u=(1+Math.sin(t*2))*.5
 ctx.fillStyle=col+'66';ctx.fillRect(x+w*u,y,4,h)
 glow(ctx,x+w*u,y+h*.5,37,col,.37)
}
// A clip and a small highlight move down the belt in the room's perspective.
function conveyor(ctx,x,y,dx,dy,t){
 ctx.save();ctx.translate(x,y);ctx.rotate(Math.atan2(dy,dx))
 const length=Math.hypot(dx,dy)
 for(let i=0;i<3;i++){
  const u=wrap(t*.36+i/3)
  ctx.save();ctx.translate(u*length,0);ctx.scale(1,.68)
  ctx.globalAlpha=Math.min(1,u*9,(1-u)*9)
  ctx.beginPath();ctx.moveTo(3,2);ctx.lineTo(-6,2);ctx.arc(-6,-2,4,Math.PI/2,Math.PI*1.5)
  ctx.lineTo(7,-6);ctx.arc(7,1,7,-Math.PI/2,Math.PI/2);ctx.lineTo(-7,8)
  ctx.strokeStyle='#121519';ctx.lineWidth=7;ctx.stroke()
  ctx.strokeStyle='#f7e1ae';ctx.lineWidth=3;ctx.stroke()
  ctx.restore()
 }
 ctx.restore()
}
function equipment(ctx,key,t,running,hit){
 const pulse=.45+.35*Math.sin(t*3.7)
 if(hit>=0&&hit<.55)sparks(ctx,384,326,hit,true)
 switch(key){
 case 'bench0':glow(ctx,382,119,105,'#ffc350',.19+pulse*.14);break
 case 'works0':glow(ctx,435,135,100,'#ffbe44',.28);break
 case 'works1':if(running)spindle(ctx,276,202,74,t);break
 case 'works2':glow(ctx,371,80,75,'#ffb839',.32+pulse*.18);break
 case 'works3':if(running){smoke(ctx,255,58,t,.92);glow(ctx,526,295,55,'#ff7011',pulse)}break
 case 'industry0':if(running){conveyor(ctx,485,290,-173,71,t);sparks(ctx,534,265,t,true)}break
 case 'industry1':if(running){glow(ctx,562,254,164,'#ff6d19',pulse);sparks(ctx,550,284,t,true);smoke(ctx,625,60,t,1)}break
 case 'drives0':case 'drives1':case 'drives2':
  if(running){const [x,y,r]=[[195,378,57],[159,334,41],[679,272,50]][cell(key)];spindle(ctx,x,y,r,t)}
  break
 case 'industry2':case 'control0':
  for(let j=0;j<8;j++)glow(ctx,127+j*22,205,20,'#9aff37',wrap(t*.8-j/8)<.25?.72:.07)
  break
 case 'drives3':if(running){scan(ctx,376,288,127,61,t,'#25ccff');glow(ctx,432,347,64,'#29ffff',pulse)}break
 case 'control1':
  if(running){spindle(ctx,112,277,58,t);spindle(ctx,562,248,60,t);scan(ctx,283,120,166,46,t,'#a0ff70')}
  break
 case 'control2':if(running)sparks(ctx,426,323,t,true);break
 case 'industry3':if(running){sparks(ctx,299,317,t,false);conveyor(ctx,493,276,-208,95,t)}break
 case 'control3':if(running)sparks(ctx,350,285,t,false);break
 case 'robotics0':glow(ctx,604,236,55,'#ffba40',pulse);break
 case 'robotics1':case 'robotics3':{
  const red=key==='robotics3',color=red?'#ff1c15':'#26cdff'
  const x=red?384:389,y=red?178:194
  glow(ctx,x,y,154,color,pulse*.77)
  for(let i=0;i<3;i++){
   const u=wrap(t*.45+i/3)
   ctx.strokeStyle=color;ctx.lineWidth=3;ctx.globalAlpha=(1-u)*.7
   ctx.beginPath();ctx.ellipse(x,y,47+u*173,21+u*82,t*.27+i,0,Math.PI*2);ctx.stroke()
  }
  ctx.globalAlpha=1;break}
 case 'robotics2':scan(ctx,119,136,149,95,t,'#7aff32');scan(ctx,525,133,137,93,t+.5,'#7aff32');break
 case 'late0':case 'late1':{
  const red=key==='late1'
  if(red)glow(ctx,384,70,115,'#ff1510',pulse)
  smoke(ctx,119,165,t,1.3);smoke(ctx,610,185,t+.6,1.25)
  break}
 }
}
function night(ctx,key,t,final){
 const pulse=.5+.35*Math.sin(t*2.8)
 ctx.save()
 ctx.fillStyle='#0505152c';ctx.fillRect(0,0,768,512)
 if(key==='night0'){
  for(const [x,y] of [[202,136],[332,176],[478,215],[727,71]])glow(ctx,x,y,30,'#ff2823',pulse)
  scan(ctx,455,228,179,146,t*.36,'#419bff')
 }else if(key==='night1'){
  for(const x of [547,615])glow(ctx,x,295,86,'#ff5820',pulse*.65)
  for(let j=0;j<3;j++){
   const x=95+j*177+58*Math.sin(.88*t+j*2),y=60+j*18+9*Math.sin(t*2+j)
   const dest=x+176*Math.sin(t+j)
   const beam=ctx.createLinearGradient(x,y,x,411)
   beam.addColorStop(0,'#ff30238c');beam.addColorStop(1,'#ff12120a')
   ctx.fillStyle=beam;ctx.beginPath();ctx.moveTo(x,y);ctx.lineTo(dest-45,405);ctx.lineTo(dest+45,405);ctx.fill()
   ctx.fillStyle='#0a0b16';ctx.fillRect(x-21,y-4,42,6);ctx.fillRect(x-9,y-8,18,16)
   for(const k of [-1,1]){ctx.fillRect(x+k*24-9,y-7,18,3);ctx.fillRect(x+k*24-3,y-4,6,8)}
   glow(ctx,x,y,17,'#ff1f10',.95)
  }
 }else if(key==='night2'){
  for(const x of [309,464]){
   glow(ctx,x,85,59,'#ff1414',pulse+.15)
   glow(ctx,x+8*Math.sin(t*1.2),85,13,'#ff6969',.92)
  }
 }else{
  glow(ctx,384,127,144,'#ff1f18',pulse)
  ctx.strokeStyle='#ff5b44';ctx.lineWidth=5
  for(let j=0;j<3;j++){
   const a=t*(j%2?-1:1)*1.65+j*2
   ctx.beginPath();ctx.arc(384,127,71+j*24,a,a+1.7);ctx.stroke()
  }
  if(final){
   const u=Math.min(1,final/5.4)
   glow(ctx,384,127,130+u*u*500,'#fa0b08',.6*u)
  }
 }
 for(let i=0;i<49;i++){
  const u=wrap(i*.631+t*(.095+.017*(i%5)))
  ctx.globalAlpha=.7*Math.sin(u*Math.PI)
  ctx.fillStyle=i%3?'#e25636':'#ffd5a4'
  ctx.fillRect((i*171.1+u*121)%768,430-u*397,2,2+i%4)
 }
 ctx.globalAlpha=1
 for(let x of [88,681])glow(ctx,x,453,48,'#ff2110',pulse*.6)
 ctx.restore()
}


// Cache the buildings on the main canvas. The transparent canvas only handles
// light, steam, and foot shadows. Real GIF images retain native browser playback.
export function createCinema($){
 const base=$('factory'),overlay=$('effects'),frame=$('image'),crew=$('cast')
 const cache=new Map(),sprites=[]
 let last='',stamp=-1,start=0,clock=0,hit=-10,redraw=true,lastMove
 function get(file){
  if(!cache.has(file)){
   const image=new Image()
   image.onload=()=>{redraw=true}
   image.src=fileURL(file)
   cache.set(file,image)
  }
  return cache.get(file)
 }
 function play(stage,phase,age,move,running){
  const stampNow=stage*100+phase
  if(stamp!==stampNow){stamp=stampNow;start=clock;redraw=true}
  const seconds=phase>=0?age:clock-start
  const shot=shotAt(stage,phase,seconds)
  const {key,actors}=shot
  const img=get(atlas(key)+'.webp')
  if(stage<22)get(atlas(rooms[stage+1])+'.webp')
  if(stage>=21){
   get('night.webp')
   for(const name in cast)get(name+'.gif')
  }
  if(!img.naturalWidth)return
  const id=[stage,phase,key,...actors].join('-')
  const rect=box(key),wide=atlas(key)==='night'
  const room=wide?{x:0,y:0,w:768,h:512}:layout(stage)
  const change=last!==id
  if(change){
   if(last&&move){
    const build=Number(frame.dataset.stage)<stage&&stage<22
    frame.animate(build?[{opacity:.45,transform:'translateY(12px)'},{opacity:1,transform:'translateY(0)'}]:
     [{opacity:.56},{opacity:1}],{duration:build?540:360,easing:'ease-out'})
   }
   frame.dataset.night=String(wide)
   frame.dataset.stage=stage
   frame.dataset.room=key
   last=id;redraw=true
  }
  if(redraw){
   const c=base.getContext('2d')
   c.setTransform(2,0,0,2,0,0);c.clearRect(0,0,768,512)
   if(!wide){
    drawSkyline(c,stage,0)
    oval(c,384,room.y+room.h*.8,room.w*.36,room.h*.148,'#0004')
   }
   c.save();c.translate(room.x,room.y);c.scale(room.w/768,room.h/512)
   if(atlas(key)==='works'){
    c.beginPath()
    for(const [x,y] of outlines[cell(key)])c.lineTo(x*2,y*2)
    c.closePath();c.clip()
   }
   c.drawImage(img,...rect,0,0,768,512)
   c.restore()
  }
  const ctx=overlay.getContext('2d')
  if(!move&&!redraw&&lastMove===false)return
  lastMove=move;redraw=false
  ctx.clearRect(0,0,768,512)
  if(wide)night(ctx,key,clock,phase===13?Math.max(0,age-4.3):0)
  else{
   for(const [x,y] of stacks(stage))smoke(ctx,x,y,clock+x*.63,.84)
   ctx.save();ctx.translate(room.x,room.y);ctx.scale(room.w/768,room.h/512)
   equipment(ctx,key,clock,running,clock-hit);ctx.restore()
   if(stage>=18&&stage<22){
    const x=104+wrap(clock*.11)*560,y=80+9*Math.sin(clock*3)
    ctx.fillStyle='#131821';ctx.fillRect(x-16,y-3,32,7)
    for(const d of [-1,1])ctx.fillRect(x+d*21-7,y-7,14,5)
    glow(ctx,x,y+1,12,stage>20?'#ff1204':'#69cfff',.9)
   }
  }
  // Repeated walkers keep the lane occupied when the first leaves the shot.
  let slot=0
  function walker(kind,w,x,floor,direction,far){
   const [aspect,feet]=cast[kind],h=w*aspect
   oval(ctx,x,floor,w*.40,h*.045,far?'#03041283':'#020314ba')
   const image=get(kind+'.gif')
   if(!image.naturalWidth)return
   if(!move){
    ctx.save();ctx.translate(x,floor);ctx.scale(direction,1)
    ctx.drawImage(image,-w/2,-h*feet,w,h);ctx.restore()
    return
   }
   let sprite=sprites[slot]
   if(!sprite){
    sprite=document.createElement('img');sprite.alt='';sprite.draggable=false
    crew.append(sprite);sprites[slot]=sprite
   }
   slot++
   if(sprite.dataset.kind!==kind){
    sprite.dataset.kind=kind;sprite.src=image.src
   }
   sprite.hidden=false
   sprite.className=far?'distant':''
   sprite.style.width=w/7.68+'%'
   sprite.style.transform='translate3d('+((x-w/2)*100/w)+'%,'+((floor-h*feet)*100/h)+'%,0) scaleX('+direction+')'
  }
  actors.forEach((kind,i)=>{
   const far=i<actors.length-1
   const [, ,speed,width]=cast[kind],w=far?width*.56:width
   const direction=(phase+i+(seconds>=4.3?1:0))%2?-1:1
   const spacing=far?Math.max(310,w*1.35):Math.max(524,w*1.32)
   const elapsed=Math.max(0,seconds-(seconds>=4.3?4.3:0))
   const center=384+direction*(wrap((elapsed*w*speed+(far?174:-79))/spacing+.5)-.5)*spacing
   for(let j=-2;j<=2;j++){
    const x=center+spacing*j
    if(x<-w/2||x>768+w/2)continue
    walker(kind,w,x,far?406:438,direction,far)
   }
  })
  for(let i=slot;i<sprites.length;i++)sprites[i].hidden=true
 }
 return {
  press(){hit=clock},
  invalidate(){stamp=-1;last='';redraw=true},
  frame(stage,phase,age,move,running,dt){
   if(move)clock+=dt
   play(stage,phase,age,move,running)
  }
 }
}
