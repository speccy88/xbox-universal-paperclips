// Local freight cycles. Coordinates u, v follow the road and its transverse
// axis. Height z is measured from the concrete roadway, in scene pixels.
export function drawTraffic(ctx,stage,t,running){
 if(stage<4||stage>=22)return
 const slope=.385,ink='#11131c',rim='#ddd0ae',amber='#ffc142'
 const metal=['#65656e','#40404e','#999799'],iron=['#343643','#212331','#646572']
 const paint=['#de8217','#98480e','#ffd152'],alloy=['#b7bcc3','#646976','#ece8e2']
 const wood=['#a86738','#764226','#e5ab6a'],pane=['#405469','#2c3c55','#acc5ce']
 const led=stage>20?'#ff4422':'#47e6f8'
 const n=Math.min(14,stage-4),x=202-1.45*n,y=393+3.72*n
 const depot=-54-n*2.5
 function ramp(u,a,b){
  const f=Math.max(0,Math.min(1,(u-a)/(b-a)))
  return f*f*(3-2*f)
 }
 const pt=(u,v,z=0)=>[u+v,(v-u)*slope-z]
 function line(c,w,...points){
  ctx.beginPath()
  for(const [x,y] of points)ctx.lineTo(x,y)
  ctx.lineWidth=w;ctx.strokeStyle=c;ctx.stroke()
 }
 function face(c,points,w=1.5){
  ctx.beginPath()
  for(const [x,y] of points)ctx.lineTo(x,y)
  ctx.closePath();ctx.fillStyle=c;ctx.fill()
  if(w){ctx.lineWidth=w;ctx.strokeStyle=ink;ctx.stroke()}
 }
 function oval(x,y,w,h,c,edge=0){
  ctx.beginPath();ctx.ellipse(x,y,w,h,0,0,Math.PI*2);ctx.fillStyle=c;ctx.fill()
  if(edge){ctx.lineWidth=edge;ctx.strokeStyle=ink;ctx.stroke()}
 }
 function box(u,v,z,l,w,h,palette,edge=1.5){
  const a=u+l,b=v+w,k=z+h
  face(palette[0],[pt(u,b,z),pt(a,b,z),pt(a,b,k),pt(u,b,k)],edge)
  face(palette[1],[pt(u,v,z),pt(u,b,z),pt(u,b,k),pt(u,v,k)],edge)
  face(palette[2],[pt(u,v,k),pt(a,v,k),pt(a,b,k),pt(u,b,k)],edge)
 }
 function light(u,v,z,color,r=9){
  const [x,y]=pt(u,v,z)
  const g=ctx.createRadialGradient(x,y,0,x,y,r)
  g.addColorStop(0,color+'cb');g.addColorStop(1,color+'00')
  ctx.fillStyle=g;ctx.fillRect(x-r,y-r,2*r,2*r)
  oval(x,y,1.8,1.7,'#fff1c2')
 }
 function wheel(u,v,r,angle){
  ctx.save();ctx.translate(...pt(u,v,r));ctx.transform(1,-slope,0,1,0,0)
  oval(-3,-2,r,r,ink);oval(0,0,r,r,'#373742',2)
  oval(0,0,r*.65,r*.65,'#a6a5a0',1.7)
  ctx.rotate(angle);line('#383944',2,[-r*.55,0],[r*.55,0])
  oval(0,0,r*.23,r*.23,amber,1)
  ctx.restore()
 }
 function gears(pos,points,r){
  for(const u of points)wheel(u,15,r,pos/r)
 }
 function beacon(u,v,z,time){
  box(u-2,v-2,z,4,4,4,paint,1)
  if(running)light(u,v,z+3,amber,5+8*(.5+.5*Math.sin(time*7)))
 }
 function tailpipe(u,v,z){
  box(u,v,z,3,3,17,metal,1)
  if(!running)return
  for(let i=0;i<4;i++){
   const k=(t*.96+i/4)%1
   const [x,y]=pt(u-6*k,v,z+19+20*k)
   ctx.globalAlpha=(1-k)*.32
   oval(x,y,2+k*4,2+k*3,'#ccd1cc')
  }
  ctx.globalAlpha=1
 }
 function pavement(auto,bulk,p){
  const start=depot-37,end=76
  box(start,-23,-5,end-start,46,5,['#353437','#2b2b33','#44444a'])
  for(let u=start+12;u<end;u+=23)line('#2b2b33',1,pt(u,-22),pt(u,22))
  for(const v of [-20,20]){
   line('#686361',1,pt(start+2,v),pt(end-2,v))
   for(let u=start+2;u<end-11;u+=18)line(auto?led:'#d89a3f',2,pt(u,v),pt(u+9,v))
  }
  for(const v of [-9,9])line('#37363b',3,pt(start+4,v),pt(end-4,v))
  const dock=bulk?29:35
  box(dock,-16,0,end-dock,32,5,iron)
  for(let u=dock+2;u<end;u+=5)line(metal[2],2,pt(u,-14,5),pt(u,14,5))
  for(const v of [-20,16]){
   box(end-5,v,0,5,5,10,paint)
   if(running&&p>.43&&p<.74)light(end-3,v+2,11,auto?led:'#a6f874',7)
  }
 }
 function crate(u,z,height){
  if(height<.25)return
  box(u,-12,z,22,24,height,wood)
  for(const f of [3,18]){
   line('#482e25',2.7,pt(u+f,12,z+1),pt(u+f,12,z+height),pt(u+f,-12,z+height))
   line(rim,1,pt(u+f+1,12,z+1),pt(u+f+1,12,z+height),pt(u+f+1,-12,z+height))
  }
  line('#573320',2,pt(u,-10,z+1),pt(u,10,z+height-1))
  line('#573320',2,pt(u,10,z+1),pt(u,-10,z+height-1))
 }
 function lift(pos,p){
  const height=5+10*(ramp(p,.02,.15)-ramp(p,.47,.58))
  // Lower the pallet onto the rollers and withdraw the bare forks.
  const received=ramp(p,.62,.76),fresh=ramp(p,.90,1)
  const size=p<.8?1-received:fresh
  const cargo=p<.58?pos+30:p<.8?30+19*received:depot+30
  box(-24,-14,6,45,28,10,iron)
  box(-23,-14,12,19,28,9,paint)
  line(ink,3,pt(-23,-10,16),pt(-23,10,16))
  line('#ff5820',2,pt(-23,-11,19),pt(-23,-6,19))
  line('#ff5820',2,pt(-23,6,19),pt(-23,11,19))
  line(ink,3,pt(-20,14,16),pt(-6,14,16))
  box(-12,-8,21,5,16,5,iron)
  tailpipe(-22,-11,21)
  // Driver and overhead guard.
  box(-4,-2,18,10,10,11,pane)
  oval(...pt(1,5,33),5,5,'#d29d5e',1)
  oval(...pt(0,5,36),6,4,amber,1.4)
  line(ink,2,pt(1,5,28),pt(10,5,25),pt(13,5,29))
  for(const u of [-15,15])line(ink,3,pt(u,12,16),pt(u,12,48))
  box(-18,-13,47,36,26,3,paint)
  beacon(-10,-3,50,p*7)
  gears(pos,[-15,14],8)
  for(const v of [-11,10]){
   line(ink,5,pt(22,v,5),pt(22,v,49))
   line('#8b8d93',2,pt(22,v,5),pt(22,v,49))
   line(ink,4,pt(25,v,height+17),pt(25,v,height),pt(50,v,height))
   line('#a7a7a5',1.5,pt(25,v,height+17),pt(25,v,height),pt(50,v,height))
  }
  line(ink,4,pt(22,-11,47),pt(22,11,47))
  if(running)light(17,11,48,'#ffe5a0',9)
  crate(cargo-pos,height+2,22*size)
 }
 function dump(pos,p){
  // The bed hinges at its rear and the hydraulic cylinder follows its angle.
  const tip=ramp(p,.44,.54)-ramp(p,.62,.75)
  const load=1-ramp(p,.49,.63)+ramp(p,.91,1)
  box(-30,-16,7,55,32,11,iron)
  tailpipe(-11,-13,20)
  const bed=(u,v,z)=>pt(25+(u-25)*Math.cos(tip*.67)+z*Math.sin(tip*.67),v,
     19+z*Math.cos(tip*.67)+(25-u)*Math.sin(tip*.67))
  line('#b5b0a6',4,pt(12,13,18),bed(-5,13,0))
  face('#653e24',[bed(25,-16,0),bed(28,-16,18),bed(28,16,18),bed(25,16,0)])
  face('#864420',[bed(-11,-16,0),bed(-16,-16,18),bed(28,-16,18),bed(25,-16,0)])
  face('#46312e',[bed(-11,-16,0),bed(-11,16,0),bed(25,16,0),bed(25,-16,0)])
  if(load>0)for(let i=0;i<9;i++){
   const u=-8+i*4+7*(1-load),v=i%3*6-7,z=(18+Math.sin(i*14)*4)*load
   oval(...bed(u,v,z),6,5,'#81594b',1.4)
   oval(...bed(u-2,v,z+2),2,1,'#bd8765')
  }
  face('#9b541c',[bed(-16,-16,18),bed(-16,16,18),bed(-11,16,0),bed(-11,-16,0)])
  line(amber,2.5,bed(-16,-16,18),bed(-16,16,18))
  face('#bf6712',[bed(-11,16,0),bed(-16,16,18),bed(28,16,18),bed(25,16,0)])
  for(let u=-10;u<25;u+=8)line('#733e17',2,bed(u,16,2),bed(u-2,16,16))
  line(amber,3,bed(-15,16,17),bed(28,16,17))
  line(ink,3,bed(25,16,0),bed(25,-16,0))
  box(-30,-15,15,17,30,10,paint);box(-28,-14,25,15,28,13,pane)
  box(-31,-16,38,21,32,4,paint)
  line(rim,1.6,pt(-26,14,35),pt(-18,14,35))
  line(ink,3,pt(-30,-6,19),pt(-30,6,19))
  line('#88aabb',2,pt(-28,-12,35),pt(-28,12,35))
  beacon(-20,5,42,p*9)
  gears(pos,[-20,4,20],9)
  if(running){
   for(const v of [-10,10]){
    const [a,b]=pt(-30,v,20)
    const [c,d]=pt(-68,v)
    const shine=ctx.createLinearGradient(a,b,c,d)
    shine.addColorStop(0,'#fff2b877');shine.addColorStop(1,'#ffcf7a00')
    face(shine,[[a,b],[c-12,d-4],[c+12,d+4]],0)
   }
   light(-30,-11,20,'#fff0be',11)
   light(-30,13,20,'#fff0be',11);light(24,15,17,'#ff4420',8)
  }
  for(let i=0;i<9;i++){
   const f=(p-.50-i*.012)/.085
   if(f>0&&f<1)oval(...pt(29+20*f,(i%3-1)*7,26-20*f*f),3.7,3.5,'#995d34',1)
  }
 }
 function carrier(pos,p){
  const lift=6*(ramp(p,.06,.17)-ramp(p,.49,.62))
  const handoff=ramp(p,.46,.63)
  const payload=1-ramp(p,.64,.75)+ramp(p,.90,1)
  box(-30,-15,5,58,30,10,iron)
  box(-31,-16,13,59,32,6,alloy)
  line(ink,4,pt(-30,16,16),pt(25,16,16))
  line(led,2,pt(-27,16,16),pt(18,16,16))
  gears(pos,[-22,-8,7,21],6)
  box(-27,-13,19,9,26,14,iron)
  box(-26,-5,33,7,10,4,alloy)
  if(running){
   for(const v of [-11,11])light(-30,v,16,led,12)
   light(-22,0,36,led,9+4*Math.sin(p*24))
  }
  box(-16,-11,19,36,22,2+lift,metal)
  if(payload>0){
   const u=p>.8?-14:-14+(51-pos)*handoff,z=p>.8?21:21+lift-15*handoff
   for(let i=0;i<3;i++)box(u,-12+i*8,z,28,7,14*payload,alloy,1)
   for(const d of [5,23])line(ink,3,pt(u+d,12,z),pt(u+d,12,z+14*payload),pt(u+d,-12,z+14*payload))
  }
 }
 function lane(right){
  const auto=stage>=18&&!right
  const p=(t/(right?8.8:auto?5.9:7.4)+(right ? .60 : .17))%1
  const pos=depot*(1-ramp(p,.14,.44)+ramp(p,right ? .75 : .63,.91))
  ctx.save()
  ctx.translate(right?768-x:x,y)
  if(right)ctx.scale(-1,1)
  pavement(auto,right,p)
  ctx.translate(...pt(pos,0))
  ctx.save();ctx.transform(1,-slope,1,slope,0,0)
  oval(0,0,37,20,'#070910b0');ctx.restore()
  if(right)dump(pos,p)
  else if(auto)carrier(pos,p)
  else lift(pos,p)
  ctx.restore()
 }
 ctx.save();ctx.lineJoin='round';ctx.lineCap='round'
 lane(false)
 if(stage>=6)lane(true)
 ctx.restore()
}


