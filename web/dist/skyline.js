// Isometric extension of the workshop. Coordinates are in the 768 × 512 scene.
// A site's inlet stays fixed as the adjacent wings are commissioned.
const stacksForWorks = [
 // stage, x, top, stack foot, chimney radius, brick
 [4,183,156,248,11,1], [6,149,132,252,14,1],
 [8,614,123,244,13,0], [9,638,146,251,9,0],
 [11,208,85,207,12,0], [12,228,102,215,9,0],
 [14,539,90,190,11,1], [15,563,74,193,12,1],
 [17,107,121,272,14,0], [18,82,153,263,10,0],
 [19,310,47,142,10,0], [20,454,60,161,10,0],
 [21,476,42,172,11,0], [22,388,28,138,14,0]
]
export function stacks(stage) {
 return stacksForWorks.filter(a=>a[0]<=stage).map(([,x,y])=>[x,y])
}

export function drawSkyline(ctx,stage,t) {
 if(stage<3)return
 const slope=.385, dark='#12131a',rim='#b1abad',steel='#696973'
 const L=stage>=22?['#ffdbb3','#ff4630','#ae1814','#6c1820']:
         stage===21?['#ffeeb4','#ff6e25','#d33810','#64201b']:
         stage===20?['#fff1c0','#ffab31','#da5014','#6f3618']:
         ['#fff3ba','#ffc043','#dd7b13','#774319']
 const [white,gold,amber,shade]=L
 let seed=6281
 const rand=()=>((seed=Math.imul(seed,1664525)+1013904223>>>0)/4294967296)
 const round=Math.round
 ctx.save()
 ctx.lineCap='round';ctx.lineJoin='round'
 function geom(points,fill,stroke,w=1){
  ctx.beginPath()
  for(let j=0;j<points.length;j+=2){
   const x=round(points[j]),y=round(points[j+1])
   if(j===0)ctx.moveTo(x,y)
   else ctx.lineTo(x,y)
  }
  if(fill){ctx.closePath();ctx.fillStyle=fill;ctx.fill()}
  if(stroke){ctx.strokeStyle=stroke;ctx.lineWidth=w;ctx.stroke()}
 }
 const line=(c,w,...q)=>geom(q,null,c,w)
 const poly=(c,...q)=>geom(q,c)
 const rect=(x,y,w,h,c)=>{ctx.fillStyle=c;ctx.fillRect(round(x),round(y),round(w),round(h))}
 function oval(x,y,rx,ry,fill,edge,w=1){
  ctx.beginPath();ctx.ellipse(round(x),round(y),rx,ry,0,0,Math.PI*2)
  ctx.fillStyle=fill;ctx.fill()
  if(edge){ctx.lineWidth=w;ctx.strokeStyle=edge;ctx.stroke()}
 }
 function glow(x,y,r,c,opacity){
  const g=ctx.createRadialGradient(x,y,0,x,y,r)
  g.addColorStop(0,c);g.addColorStop(1,c+'00')
  const a=ctx.globalAlpha;ctx.globalAlpha*=opacity;rect(x-r,y-r,2*r,2*r,g);ctx.globalAlpha=a
 }
 function beacon(x,y){
  rect(x-3,y,6,4,dark);rect(x-2,y-1,4,3,'#ff3827');rect(x-1,y-1,2,1,'#ffe6ba');glow(x,y,9,'#ff2519',.38)
 }
 // x, y is the nearest bottom corner. a and b are projected wall lengths.
 function block(x,y,a,b,h,left='#65616a',right='#38373c',roof='#928b82',edge=2){
  const l=x-a,r=x+b,ly=y-a*slope,ry=y-b*slope,by=ly-b*slope-h
  geom([l,ly,l,ly-h,x,y-h,x,y],left,dark,edge)
  geom([x,y,x,y-h,r,ry-h,r,ry],right,dark,edge)
  geom([x,y-h,l,ly-h,x-a+b,by,r,ry-h],roof,dark,edge)
  line('#c6bfb0',1,l+1,ly-h+2,x,y-h+2,r-1,ry-h+2)
 }
 // Vertical wall panels in local coordinates.
 function panel(x,y,dir,u,v,w,h,c) {
  const a=x+u*dir,b=a+w*dir,Y=y-slope*u-v
  poly(c,a,Y,b,Y-slope*w,b,Y-slope*w-h,a,Y-h)
 }
 function deck(x,y,a,b,h=12){
  block(x,y,a,b,h,'#665f5e','#4f4c50','#847970',2.8)
  for(const d of [-1,1]){
   const len=d===-1?a:b
   for(let i=17;i<len;i+=18){
    line('#554f4e',1,x+d*i,y-h-i*slope,x+d*i-d*(d===-1?b:a),y-h-(i+(d===-1?b:a))*slope)
   }
   const f=(u,v,w,H,c)=>panel(x,y,d,u,v,w,H,c)
   f(0,0,len,3,'#27252c')
   f(5,2,len-10,h-5,'#18151b')
   for(let i=7;i<len-12;i+=14){
    const X=x+d*i,Y=y-2-slope*i
    poly(gold,X,Y,X+6*d,Y-6*slope,X+10*d,Y-h+5-10*slope,X+4*d,Y-h+5-4*slope)
   }
   for(const i of [2,len-3])rect(x+d*i-1,y-i*slope-h+4,2,2,rim)
  }
 }
 function wall(x,y,d,len,h,brick,mode){
  const f=(u,v,w,H,c)=>panel(x,y,d,u,v,w,H,c)
  if(brick)for(let j=3;j<h-5;j+=5){
   for(let k=(j%2?2:7);k<len-9;k+=10)
    f(k,j,9,4,rand()>.48?'#ffd39d18':'#180d1770')
  }
  else for(let k=3;k<len-3;k+=5)f(k,2,1,h-3,'#19191f64')
  for(let i=3;i<len-4;i+=28){
   f(i,2,5,h-1,'#282932');f(i,4,3,h-4,'#706e71');f(i,6,1,h-7,'#a8a3a0')
  }
  f(1,2,len-1,5,'#20202a');f(1,6,len-1,2,'#858287')
  f(0,h-6,len,6,'#1e1d23');f(0,h-2,len,2,'#858484')
  for(let v=h-29;v>7;v-=28){
   for(let i=9;i<len-15;i+=28){
    const w=Math.min(19,len-i-3)
    f(i-1,v-1,w+2,20,'#242329')
    f(i,v+1,w,16,dark)
    const lite=rand()>.19
    for(let k=2;k<w-3;k+=6)for(let j=3;j<15;j+=7){
     const c=lite?(rand()>.28?gold:amber):'#466070'
     f(i+k,v+j,4,5,c);f(i+k,v+j,4,2,lite?white:'#80979b')
    }
    f(i-2,v-1,w+4,2,'#b8aaa0')
    if(lite)glow(x+d*(i+w/2),y-slope*(i+w/2)-v-9,18,gold,.18)
   }
  }
  if(mode&&len>=45){
   const start=round(len*.35)
   f(start-2,1,30,35,dark);f(start+1,1,24,31,'#4a4850')
   for(let j=4;j<31;j+=4)f(start+1,j,24,2,'#26262e')
   f(start,31,26,2,gold)
   for(const i of [start-2,start+25])for(let j=5;j<30;j+=8)f(i,j,3,4,amber)
   glow(x+d*(start+12),y-(start+12)*slope-32,18,gold,.23)
  }
 }
 function duct(x,y,a,b,h){
  block(x,y,a,b,h,'#908c85','#494854','#b0a99b',1.5)
  for(let i=3;i<a-1;i+=4)panel(x,y,-1,i,3,2,h-5,'#302f35')
 }
 function hall(x,y,a,b,h,brick=false,extras=1){
  block(x,y,a,b,h,brick?'#814f3d':'#5a5860',brick?'#543934':'#383b45','#777477')
  wall(x,y,-1,a,h,brick,extras&&a>b)
  wall(x,y,1,b,h,brick,extras&&a<=b)
  block(x,y-h+1,a,b,5,'#706a6a','#514d52','#97908a')
  const z=y-h-5
  block(x,z,a-6,b-6,2,'#534f55','#3c393d','#55545a',1.4)
  for(let i=9;i<a-7;i+=8)
   line('#757275',1,x-i,z-i*slope-3,x-i+b-7,z-(i+b-7)*slope-3)
  if(extras&&a>35&&b>35){
   const n=Math.min(3,Math.floor(b/28))
   for(let i=n-1;i>=0;i--){
    const X=x+12+i*23,Y=z-4-(24+23*i)*slope
    duct(X,Y,Math.min(28,a-15),14,11)
    panel(X,Y,1,2,4,10,4,amber)
   }
  }
 }
 function silo(x,y,r,h,isStack=false,brick=false){
  const top=y-h,R=r*(isStack?.68:1)
  const grad=ctx.createLinearGradient(x-r,y,x+r,y)
  const colors=brick?['#472622','#8a4932','#bf7451','#80412d','#492626','#251c21']:
    ['#343541','#716e75','#b8b4ac','#797881','#3a3944','#22212a']
  colors.forEach((c,i)=>grad.addColorStop(i/(colors.length-1),c))
  oval(x,y,r,r*.32,grad,dark,2)
  poly(grad,x-r,y,x-R,top,x+R,top,x+r,y)
  line(dark,2,x-r,y,x-R,top);line(dark,2,x+r,y,x+R,top)
  const band=(v,c,w)=>{
   const u=R+(r-R)*(v/h)
   line(c,w,x-u,top+v,x-u*.57,top+v+u*.18,x,top+v+u*.28,x+u*.57,top+v+u*.18,x+u,top+v)
  }
  if(brick)for(let v=4;v<h-4;v+=5)band(v,'#36161183',1)
  if(isStack)for(let v=9;v<h-5;v+=24){
   band(v,dark,4);band(v-1,v===9?amber:steel,2)
  }
  else{
   band(h*.53,dark,13);band(h*.53,gold,9);band(h*.53-3,white,2)
   band(5,dark,3);band(h-6,dark,4);band(h-7,rim,2)
   for(let v=9;v<h-7;v+=5)rect(x+r*.54,top+v,2,2,'#c8bdb3')
  }
  oval(x,top,R+2,R*.36+1,isStack?'#b4a194':'#a5a0a1',dark,2)
  oval(x,top,R*.74,R*.25,isStack?'#17131b':'#747174',isStack?'#47332f':'#47464d')
  if(!isStack)oval(x,top-2,R*.32,R*.18,rim,dark,1.3)
 }
 function pipe(...q){
  line('#101219',9,...q);line('#55545c',6,...q)
  line('#b1aba5',2,...q.map(v=>v-1))
  for(let i=2;i<q.length-2;i+=2){
   oval(q[i],q[i+1],5,4,'#76727a',dark,1);rect(q[i]-3,q[i+1]-2,5,2,rim)
  }
 }
 function chimney(index){
  const [st,x,y,b,r,br]=stacksForWorks[index]
  if(stage>=st)silo(x,b,r,b-y,true,!!br)
 }
 function crane(x,y,height,arm,d){
  const Y=y-height,X=x+arm*d,B=x-34*d
  const bar=(...q)=>{line(dark,5,...q);line(amber,3,...q);line(gold,1,...q)}
  for(let i=0;i<height-15;i+=14){
   line(dark,4,x-7,y-i,x+7,y-i-14,x-7,y-i-14,x+7,y-i)
   line(amber,2,x-7,y-i,x+7,y-i-14,x-7,y-i-14,x+7,y-i)
  }
  for(const side of [-7,7])bar(x+side,y,x+side,Y)
  block(x,y+3,13,13,11)
  line(dark,3,B,Y,x,Y-30,X,Y)
  line(steel,1,B,Y,x,Y-30,X,Y)
  bar(x-7,Y,x,Y-30,x+7,Y)
  for(let i=-30;i<arm-11;i+=12){
   line(dark,4,x+i*d,Y,x+(i+6)*d,Y-10,x+(i+12)*d,Y)
   line(amber,2,x+i*d,Y,x+(i+6)*d,Y-10,x+(i+12)*d,Y)
  }
  bar(B,Y,X,Y);bar(B,Y-10,X,Y-10)
  block(B,Y+11,12,10,18)
  block(x,Y+17,13,13,18,amber,shade,gold,2)
  panel(x,Y+17,-1,2,6,9,8,dark);panel(x,Y+17,1,2,6,9,8,white)
  line(dark,2,X-3,Y,X-3,Y+43,X+3,Y+43,X+3,Y)
  rect(X-5,Y+39,10,8,dark);rect(X-4,Y+41,8,3,gold)
  line(dark,3,X,Y+47,X,Y+54,X+5,Y+54,X+6,Y+51);beacon(x,Y-30)
 }
 function city(x,y,w,h,level){
  const a=Math.floor(w*.55),b=w-a
  block(x,y,a,b,h,'#343743','#24232e','#62606b',1.2)
  for(const d of [-1,1])for(let j=7;j<h-4;j+=7){
   for(let i=3;i<(d<0?a:b)-3;i+=5){
    const c=rand()>.5?(rand()>.6?amber:gold):'#515767'
    panel(x,y,d,i,j,3,3,c)
   }
  }
  const top=y-h-(a+b)*.18
  block(x,top+3,6,6,9)
  if(level%3===0){line('#292835',2,x,top-4,x,top-22);beacon(x,top-22)}
 }
 // Rear buildings are smaller, with less contrast and narrower window spacing.
 if(stage>=13){
  ctx.globalAlpha=.89
  for(let n=0;n<25;n++){
   const x=72+26*n,D=Math.abs(384-x)
   if(D>104+(stage-13)*27||n%4===0&&stage<18)continue
   const y=180+D*.27
   const high=stage>=21?125:stage>=19?117:stage>=15?99:76
   city(x,y,36+(n*17%19),Math.min(high+(n*29%41)-26,y-56),n)
  }
  ctx.globalAlpha=1
 }
 if(stage>=19){
  hall(384,218,116,116,75,false,0)
  for(const i of [10,11,12,13])chimney(i)
  duct(381,122,25,17,12)
  if(stage>=20){silo(350,150,15,66);silo(415,153,14,70)}
 }
 if(stage>=11){
  hall(251,259,90,106,65,false,0)
  duct(274,145,32,26,16);duct(258,155,34,13,14)
  chimney(4);chimney(5)
  if(stage>=13)crane(266,186,78,100,1)
 }
 if(stage>=12){
  hall(520,247,105,82,63,false,0)
  duct(486,148,32,25,15);duct(482,165,26,13,13)
  chimney(6);chimney(7)
  if(stage>=16)crane(500,189,91,93,-1)
 }
 if(stage>=15){
  deck(116,337,70,130)
  hall(116,323,68,108,58,false,0)
  chimney(8);chimney(9)
  if(stage>=18){silo(60,290,13,70);pipe(62,285,62,309,105,326)}
 }
 if(stage>=16){
  deck(650,337,130,70)
  hall(650,324,102,68,65,false,0)
  if(stage>=17)crane(652,225,124,83,1)
  if(stage>=18){silo(697,295,15,73);silo(663,309,17,78)}
 }
 // The starter press grows a boiler annex, then a mirror-image dispatch hall.
 const left=Math.max(135,205-(stage-3)*5),right=768-left
 const low=329+Math.min(54,stage*3),span=stage<5?55:stage<12?80:98
 deck(left,low,span,130)
 if(stage>=4){
  hall(left,low-12,span-3,120,stage<7?53:72,true,0)
  if(stage>=7) {
   duct(left+46,low-119,30,18,16)
   duct(left+14,low-112,30,18,14)
   pipe(left-28,low-107,left-28,low-126,left-1,low-137,left+38,low-122)
  }
  chimney(0);chimney(1)
 }else{
  silo(left-18,low-32,20,48)
  pipe(left-18,low-82,left+9,low-91,left+9,low-46,left+52,low-62)
 }
 if(stage>=7){
  const f=left-span+25
  silo(f,low-40,18,67)
  pipe(f,low-71,f,low-36,left+22,low-13,left+51,low-25)
 }
 if(stage>=5){
  deck(right,low,130,span)
  hall(right,low-12,119,span-3,stage<8?48:76,stage<10,0)
  if(stage>=9){
   duct(right-42,low-125,24,22,13)
   duct(right-13,low-115,28,17,15)
  }
  chimney(2);chimney(3)
  if(stage>=10){
   const X=right+span-27
   silo(X,low-41,19,76)
   pipe(X,low-111,X-14,low-121,X-68,low-98,X-68,low-45)
  }
 }
 if(stage>=19){
  for(const d of [-1,1]){
   const X=384+309*d
   deck(X,372,53,53,11)
   hall(X,360,49,49,43,false,0)
   silo(X,317,17,68)
   pipe(X,318,X,346,X-d*53,368,X-d*109,348)
   if(stage>=21){const u=X+29*d;silo(u,335,11,83);beacon(u,248)}
  }
 }
 ctx.restore()
}
