// Paperclip Works. Patrol quadruped. Run with Node.js, librsvg and ImageMagick 7.
// 24 × 50 ms. Advance the image by 0.475 frame width every 1.20 s.
// The near front foot contacts the ground at y = 252 / 264.
import {execFileSync as run} from 'node:child_process'
import {mkdtempSync,rmSync} from 'node:fs'
import {join,dirname} from 'node:path'
import {fileURLToPath} from 'node:url'
import {tmpdir} from 'node:os'

const root = dirname(fileURLToPath(import.meta.url))
const N = 24, W = 384, H = 264, stride = W*.475
const tau = 2*Math.PI, sin = Math.sin, cos = Math.cos
const ink='#0b0d12', shade='#222935', slate='#475160', alloy='#818994', ivory='#e9e6d5'
const warm='#ffe1a6', glint='#fffced', red='#f32b1e', scarlet='#ff653b'
const paint = name=>'url(#'+name+')'
const path = (d,fill='none',stroke=ink,w=3)=>`<path d="${d}" fill="${fill}" stroke="${stroke}" stroke-width="${w}"/>`
const line = (d,color,w=2)=>path(d,'none',color,w)
const rect = (x,y,w,h,fill,rx=0,stroke=ink,lw=2)=>`<rect x="${x}" y="${y}" width="${w}" height="${h}" rx="${rx}" fill="${fill}" stroke="${stroke}" stroke-width="${lw}"/>`
const circ = (x,y,r,fill,stroke=ink,w=2)=>`<circle cx="${x}" cy="${y}" r="${r}" fill="${fill}" stroke="${stroke}" stroke-width="${w}"/>`
const at = (x,y,deg,content)=>`<g transform="translate(${x} ${y}) rotate(${deg})">${content}</g>`
const repeat = (n,fn)=>Array.from({length:n},(_,i)=>fn(i)).join('')
const gradient = (name,colors,cross=false)=>`<linearGradient id="${name}" x2="${cross?1:0}" y2="${cross?0:1}">`+colors.map((color,i)=>`<stop offset="${i/(colors.length-1)}" stop-color="${color}"/>`).join('')+'</linearGradient>'
const defs = '<defs><filter id="recess" color-interpolation-filters="sRGB"><feColorMatrix values=".58 0 0 0 0 0 .62 0 0 0 0 0 .71 0 0 0 0 0 1 0"/></filter>'+
 gradient('shell',[glint,ivory,'#c3c4bb','#a4a299','#757878'])+
 gradient('rim',['#ffe2b2',alloy,'#333943','#181d27','#080d14'])+
 gradient('metal',[alloy,'#414853','#252c36','#2f3540','#141923'])+
 gradient('piston',[shade,'#c0d4df',alloy,'#272f3b'],true)+
 gradient('strut',['#615f5a',glint,'#d4d3c8','#888c8d','#52565b'],true)+
 '<radialGradient id="flare"><stop stop-color="#ffd7a4"/><stop offset=".15" stop-color="#ff4025"/><stop offset=".42" stop-color="#ed1c10" stop-opacity=".7"/><stop offset="1" stop-color="#e62107" stop-opacity="0"/></radialGradient></defs>'
const shell=paint('shell'),metal=paint('metal'),rim=paint('rim')
function joint(radius,turn,light=true){
 const r=radius
 return circ(0,0,r,metal,ink,3)+line(`M${-r*.85} ${-r*.43}A${r*.95} ${r*.95} 0 0 1 ${r*.68} ${-r*.68}`,light?warm:alloy,1.9)+
   circ(0,0,r*.74,rim,ink,2.5)+at(0,0,turn,repeat(6,i=>circ(sin(tau*i/6)*r*.57,cos(tau*i/6)*r*.57,r*.068,i<=2?'#878f92':'#cdb398',ink,1)))+
   circ(0,0,r*.36,shade,ink,2)+line(`M${-r*.29} 0 q${r*.21} ${-r*.5} ${r*.54} ${-r*.18}`,alloy,1.6)+
   at(0,0,turn,rect(-r*.16,-1,r*.32,2,light?scarlet:'#c1b8a6',.6,'none'))
}
// Solving each knee as the intersection of the two link-length circles
// keeps both shafts rigid throughout the swing and ground-contact phases.
function leg(hipX,hipY,ankleX,ankleY,far,roll){
 const a=72,b=84,dx=ankleX-hipX,dy=ankleY-hipY,dist=Math.hypot(dx,dy)
 if(dist>a+b||dist<Math.abs(a-b))throw new RangeError('Leg outside workspace')
 const reach=(a*a-b*b+dist*dist)/(2*dist), bend=Math.sqrt(a*a-reach*reach)
 const kx=hipX+(dx*reach-dy*bend)/dist,ky=hipY+(dy*reach+dx*bend)/dist
 const angle=(x,y)=>-Math.atan2(x,y)*360/tau
 const upper=angle(kx-hipX,ky-hipY),lower=angle(ankleX-kx,ankleY-ky)
 const foot=at(ankleX,ankleY,roll,
   path('M-7 -4 L4 -4 10 3 14 5 15 10 11 12 -10 12 -11 7Z',metal)+
   path('M-9 8 L12 8 15 11 12 13 -10 13Z',ink,ink,1)+
   line('M-8 3 L-3 -3 4 -2 10 5',alloy,2)+circ(0,0,4,slate,ink,1.6)+line('M9 7H12',warm,1.8))
 const shin=at(kx,ky,lower,
   path('M-8 1 H8 L7 24 4 33 4 79 0 84 -4 81 -5 31 -8 24Z',paint('piston'),ink,3.5)+
   path('M-8 0 H9 L7 27 4 35 -6 35 -8 24Z',metal,ink,2.2)+
   line('M-5 7 L-4 25 -2 32',alloy,2)+line('M5 8 L4 23',scarlet,1.7)+
   rect(-6,32,12,6,slate,1,ink,1.8)+rect(-5,72,10,8,shade,1)+line('M1 39 L1 70',ivory,1.2))
 const thigh=at(hipX,hipY,upper,
   path('M-16 0 Q-16 15 -11 32 L-9 64 -6 75 7 75 11 45 16 13 16 0Z',metal,ink,4)+
   path('M-12 5 L13 7 9 41 6 51 -7 51 -11 38Z',paint('strut'),ink,2.2)+
   path('M-7 24 L-1 23 0 43 -6 43Z',slate,ink,1.6)+line('M5 22 L4 43',glint,2.4)+
   rect(-8,48,16,6,shade,1)+line('M-6 50H5',far?alloy:'#f4b02c',2.1)+
   line('M-12 15 Q-21 30 -12 56 L-7 65',ink,4.2)+line('M-12 15 Q-21 30 -12 56 L-7 65',slate,1.8)+
   path('M-7 56 L6 56 5 68 -6 68Z',rim,ink,1.7))
 const knee=at(kx,ky,0,joint(10.5,upper-lower,false))
 const hip=at(hipX,hipY,0,joint(20,upper))
 return far?'<g filter="url(#recess)">'+foot+shin+thigh+knee+hip+'</g>':foot+shin+thigh+knee+hip
}
function star(r){
 return path('M'+repeat(10,i=>`${sin(i*tau/10)*r*(i%2?.43:1)},${-cos(i*tau/10)*r*(i%2?.43:1)} `)+'Z','#c22116','#ad1e15',1)
}
function dorsal(t){
 return at(0,0,-2.4+sin(t*tau)*.3,
  // Only an inert silhouette, with an elevated optic and mounting collar.
  path('M-94 -13 H-69 L-55 -6 -39 -6 -39 5 -62 8 -81 7 -90 21 -98 20Z',metal,ink,3.6)+
  line('M-92 -10 H-69 L-56 -3 H-46',alloy,2.2)+line('M-90 -5 L-88 8 M-85 -5V3',ink,2)+
  path('M-18 1 L-7 6 -17 25 -32 23Z',shade)+path('M11 3 L29 3 39 22 17 26Z',metal)+line('M18 9L23 20M24 9L30 19',slate,2.2)+
  rect(-45,-14,93,24,metal,3,ink,3.2)+rect(-43,-19,96,6,shade,1)+
  repeat(10,i=>rect(-42+i*10,-21,6,4,slate,.6,ink,1))+
  rect(-36,-9,43,9,ink,2)+line('M-35 -7H-3',alloy,1.8)+rect(-20,-6,15,4,slate,1)+
  rect(16,-9,22,9,slate,2)+circ(25,-4,2.5,ivory,ink,1.4)+
  rect(-11,-32,31,12,metal,3,ink,2.7)+rect(11,-34,16,16,metal,3,ink,2.5)+rect(24,-32,3,11,red,1,ink,1)+
  rect(-13,-34,7,17,shade,1)+line('M-7 -30H8 M12 -32 H21',warm,1.8)+
  rect(46,-14,60,20,metal,3,ink,3.2)+line('M48 -11H102',alloy,2)+
  repeat(7,i=>rect(51+i*7.2,-7,4,9,ink,1,'none'))+
  path('M95 -12L100 -23H105V-9Z',shade,ink,2.6)+
  rect(105,-8,47,7,metal,0,ink,2.6)+rect(108,-9,8,10,slate,1)+rect(144,-10,23,11,metal,1,ink,3)+
  line('M119 -6H143 M147 -8H163',alloy,1.5)+line('M150 -6V-2 M155 -6V-2',ink,2)+
  line('M-95 -12H-69 L-56 -6 M-44 -18H-18 M31 -18H50 M51 -13H94 M106 -7H139 M146 -9H164 M-11 -33 H6 M11 -34 H27','#fa8f65',1.5))
}
function chassis(t){
 const z=1+.15*sin(tau*t)
 return line('M75 81L61 29',ink,4)+line('M74 73L62 31',ivory,1.2)+circ(61,28,2,red,ink,1)+
   rect(99,61,36,22,metal,4)+rect(93,56,46,13,metal,4)+line('M96 59H135',alloy,2)+line('M98 65H134',scarlet,2)+
   rect(145,70,89,16,shade,3)+rect(154,62,68,13,metal,2)+rect(173,45,31,20,rim,3)+
   line('M137 80 Q129 45 164 45 M234 79Q253 65 225 48',ink,5)+line('M137 80 Q129 45 164 45 M234 79Q253 65 225 48',slate,1.8)+
   at(197,46,0,dorsal(t))+
   path('M64 91 L84 77 259 77 309 83 326 97 320 117 305 131 280 140 87 140 61 123Z',shade,ink,4)+
   path('M60 91 L88 76H286L311 85 288 98 79 99Z',shell,ink,3)+
   path('M71 86L93 76H280L291 79 269 88Z','#bebdb6',ink,1.8)+
   path('M56 94 L70 86H265L292 95 286 118 263 130 107 130 64 123 56 112Z',shell,ink,3.5)+
   path('M67 92 L75 88H250L263 93 116 97 98 94Z',glint,'none')+
   path('M57 102 L69 102 71 120 58 116Z',metal,ink,2.5)+line('M59 107H65 M59 113H65',red,3)+
   path('M109 95 H142 L147 102 V118 L141 123H111Z',metal,ink,2.2)+
   repeat(4,i=>line('M'+(118+i*6)+' 99 l-2 18',ink,3))+
   path('M152 94 H203 L208 99V120L203 125H152Z',shell,'#58534d',1.5)+
   at(177,109,0,star(15))+repeat(4,i=>circ(i<2?156:203,i%2===0?98:121,1.35,'#383b3e','none'))+
   rect(217,95,23,28,metal,3)+repeat(4,i=>line('M221 '+(100+i*6)+'H236',ink,3))+
   path('M108 126 H246 L243 139 H224L219 144H125L117 138Z',metal,ink,3)+
   line('M119 128H239 M133 139H214',alloy,1.6)+
   repeat(10,i=>rect(129+i*9,130,5,6,i<2?'#e0b158':ink,.5,ink,1))+
   path('M279 89L303 82 325 92 322 118 298 131 279 126Z',shell,ink,3.5)+
   path('M287 96 L314 87 324 94 319 114 295 124 286 120Z',metal,ink,2.4)+
   path('M288 96L311 87 324 90 330 96 311 98 294 104Z',ivory,ink,2.4)+
   line('M295 122 L318 112 325 96',ink,3.6)+
   circ(305,108,9,ink,alloy,1.2)+circ(320,103,5.5,ink,'#6d6867',1)+
   circ(305,108,19*z,paint('flare'),'none')+circ(320,103,11*z,paint('flare'),'none')+
   circ(305,108,4.5,'#ffcab5',red,2.5)+circ(320,103,2.4,glint,red,1.4)+
   line('M300 126 L317 119','#ff6544',1.7)+line('M69 88H250',glint,2)+line('M75 84L88 76 H287 L308 84 M325 95L328 96 321 115',scarlet,2)
}
function frame(t){
 const pitch=1.8+cos(t*tau)*1.2, rise=-2.5*cos(tau*t*2), sway=1.3*sin(t*tau*2)
 const angle=pitch*tau/360
 const point=(x,y)=>[192+sway+(x-192)*cos(angle)-(y-110)*sin(angle),110+rise+(x-192)*sin(angle)+(y-110)*cos(angle)]
 const drawLeg=(front,far)=>{
   const p=(t+(front===far ? .5 : 0))%1
   const stance=.53,step=stride*stance,u=Math.max((p-stance)/(1-stance),0)
   // Cycloidal swing. The foot speed exactly matches the ground at both ends.
   const offset=step*.5-stride*p+stride*(u-sin(u*tau)/tau)
   const lift=24*sin(u*Math.PI)**2
   const roll=13*sin(u*tau)
   const hip=(front?264:88)+(far?22:0)
   const [x,y]=point(hip,far?100:113)
   return leg(x,y,hip+offset+(front?4:-4),(front?239:232)-(far?15:0)-lift,far,roll)
 }
 const frameBody=at(192+sway,110+rise,pitch,at(-192,-110,0,chassis(t)))
 return `<svg xmlns="http://www.w3.org/2000/svg" width="${W}" height="${H}" viewBox="0 0 ${W} ${H}" stroke-linejoin="round" stroke-linecap="round">${defs}`+
  drawLeg(false,true)+drawLeg(true,true)+frameBody+drawLeg(false,false)+drawLeg(true,false)+'</svg>'
}
const dir=mkdtempSync(join(tmpdir(),'dog-rig-'))
try{
 const pictures=[]
 for(let i=0;i<N;i++){
  const target=join(dir,'step'+i+'.png')
  run('rsvg-convert',['-o',target],{input:frame(i/N)})
  pictures.push(target)
 }
 run('magick',['-delay','5','-dispose','Background',...pictures,'-channel','A','-threshold','50%','+channel','+dither','-colors','128','-loop','0',join(root,'dog.gif')])
 if(process.argv.includes('--preview')){
  const rows=Array.from({length:4},(_,i)=>['(',pictures[i*6],pictures[i*6+3],'+append',')']).flat()
  run('magick',[...rows,'-append','-background','#232328','-alpha','remove',join(root,'dog-preview.png')])
 }
}finally{rmSync(dir,{recursive:true,force:true})}
