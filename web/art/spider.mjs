// Animated eight-legged dismantling unit, facing right.
// Build with Node 18+, rsvg-convert and ImageMagick 7 on PATH.
// Run node spider.mjs [destination.gif] to recreate the transparent sprite.
// The planted stroke covers 96 / 480 of the sprite width in one 1.20 s cycle.
import {execFileSync} from 'node:child_process'
import {mkdtempSync,rmSync} from 'node:fs'
import {tmpdir} from 'node:os'
import {join,resolve} from 'node:path'

const W=480,H=264,N=24,STRIDE=96,STANCE=15/N,TAU=2*Math.PI
const ink='#080911',steel='#75818b',shine='#d0d7d5',red='#ff251c',hot='#ff9882',muted='#353b48'
const defs=`<defs>
 <linearGradient id="alloy" x2="0" y2="1"><stop stop-color="#fbf9e9"/><stop offset=".1" stop-color="#bcc9cf"/><stop offset=".24" stop-color="#676f7e"/><stop offset=".48" stop-color="#393e4b"/><stop offset=".8" stop-color="#141721"/><stop offset="1" stop-color="#5d282c"/></linearGradient>
 <linearGradient id="edge" x2="1" y2="0"><stop stop-color="#171822"/><stop offset=".16" stop-color="#bac7ce"/><stop offset=".34" stop-color="#697581"/><stop offset=".52" stop-color="#424857"/><stop offset=".78" stop-color="#1c202b"/><stop offset="1" stop-color="#350f16"/></linearGradient>
 <radialGradient id="lens" cx=".38" cy=".34" r=".63"><stop stop-color="#fffde2"/><stop offset=".22" stop-color="#ffa47e"/><stop offset=".57" stop-color="#f91f10"/><stop offset=".86" stop-color="#9f0109"/><stop offset="1" stop-color="#f3190d"/></radialGradient>
 <radialGradient id="halo"><stop stop-color="#ff2016" stop-opacity=".85"/><stop offset=".45" stop-color="#ff160a" stop-opacity=".35"/><stop offset="1" stop-color="#ec0000" stop-opacity="0"/></radialGradient>
</defs>`
const metal='url(#alloy)',rim='url(#edge)'
const p=(d,fill,stroke='none',w=1)=>`<path d="${d}" fill="${fill}" stroke="${stroke}" stroke-width="${w}"/>`
const ln=(d,c=ink,w=2)=>p(d,'none',c,w)
const circ=(x,y,r,c,edge='none',w=1)=>`<circle cx="${x}" cy="${y}" r="${r}" fill="${c}" stroke="${edge}" stroke-width="${w}"/>`
const group=(transform,body)=>`<g transform="${transform}">${body}</g>`
const at=(x,y,body,rot=0,s=1)=>group(`translate(${x} ${y}) rotate(${rot}) scale(${s})`,body)
const add=([x,y],dx,dy)=>[x+dx,y+dy]
const down=(a,b,body,flip=1,w=1)=>{const x=b[0]-a[0],y=b[1]-a[1]
 return group(`translate(${a.join(' ')}) rotate(${-Math.atan2(x,y)*180/Math.PI}) scale(${flip*w} ${Math.hypot(x,y)/100})`,body)}
const hex=(x,y,s=1)=>at(x,y,p('M-4 0L-2-3H2L4 0 2 3H-2Z',steel,ink,1.4)+ln('M-2-1H2',shine,1.4),0,s)
const joint=(pt,r,mark=false)=>at(...pt,
 circ(0,0,13,metal,ink,2.4)+circ(0,0,9,'#161823',ink,1.5)+
 circ(0,0,6,rim,'#65717d',1.3)+hex(0,0,.9)+
 ln('M-11-3Q-7-13 2-11',shine,1.8)+(mark?ln('M5 9Q10 6 10 1',red,2.4):''),0,r/13)
const upper=p('M-7 1L-10 9-9 80-6 99H7L11 76 12 8 5 0Z',rim,ink,3.5)+
  ln('M-3 10V86','#9eacb1',3)+ln('M-6 7V68','#394454',2)+
  p('M-12 6L-16 23-13 59-7 64 10 63 15 55 15 16 11 6Z',rim,ink,2.7)+
  p('M-12 10L-15 23-13 47-9 27-2 7Z',shine)+ln('M-9 52L4 58 12 52',ink,3)+
  ln('M-10 42L4 48 13 43',ink,3)+ln('M-10 37L3 42',steel,2)+
  p('M6 13L12 15 11 37 6 34Z',ink)+ln('M9 18L9 32',red,2)
const shank=p('M-7 5L-9 21-10 81-6 100H6L9 80 9 26 7 6Z',rim,ink,3.5)+
  ln('M-5 30L-6 82',shine,2)+ln('M4 38V83','#632028',2)+
  p('M-11 0L-14 15-12 39-7 67-2 71 5 61 8 37 18 30 12 27 15 9 9 0Z',rim,ink,2.8)+
  p('M-12 16L-9 5-6 5-9 28-6 58-10 41Z',shine)+
  p('M-2 14L10 9 8 25-2 32Z',ink)+ln('M1 18L7 16M1 23L7 21',red,2.4)+
  ln('M-3 38L7 33 4 49',ink,2.6)+ln('M-6 62L-3 69 2 63',steel,2)+
  p('M-9 81L-7 76 7 76 10 82 6 99H-7Z',rim,ink,2.6)+ln('M-8 83L7 83',ink,2)
const claw=p('M-8 0L-11 15-7 37-4 80 0 100 5 66 6 39 14 22 8 23 9 5Z',rim,ink,3.2)+
  ln('M-7 13L-4 40-2 76',shine,2.2)+ln('M2 32L6 22',red,3)+
  p('M-5 44L-1 94 0 100 3 65 4 44Z',ink)+ln('M1 48L1 74',steel,1.8)
const plunger=p('M-4 3V98H4V3Z',rim,ink,2)+ln('M-1 15V94',shine,2)+
 p('M-6 4L-6 57-4 62H4L6 57V4Z',rim,ink,2)+ln('M-6 52H6M-6 45H6',ink,2)
// Toe tracks have a linear ground-contact segment and a smooth return. Lift
// the knee and fold the ankle during recovery. Opposite legs form two tetrapods.
function leg(t,spec,i,far,dx,dy) {
 const [x,y,kx,ky,fx,fy]=spec
 const z=(t+(i%2)*.5+(far?.5:0)+.05*i)%1
 const u=Math.max(0,(z-STANCE)/(1-STANCE))
 const lift=Math.sin(Math.PI*u)**2
 const travel=STRIDE*(STANCE*.5-z+(u-Math.sin(TAU*u)/TAU))
 const reverse=fx<x?-1:1
 const toe=[fx+travel,fy-lift*(far?27:33)]
 const ankle=add(toe,-reverse*(9+5*lift)-.18*travel,-43+lift*9)
 const knee=[kx+travel*.41+dx,ky+dy*.5-lift*11+Math.sin(TAU*z)*3]
 const hip=[x+dx,y+dy]
 const w=far?.81:1
 const outward=kx>x?1:-1
 const pistonStart=add(hip,0,8),pistonEnd=add(knee,-outward*8,23)
 const shield=at(knee[0],knee[1],group(`scale(${outward} 1)`,p('M-14-4L-2-15 20-23 14-12 11 2 3 5Z',metal,ink,2.6)+ln('M-8-9L17-21',shine,2)),0,w)
 return down(pistonStart,pistonEnd,plunger,1,w)+down(hip,knee,upper,outward,w)+
  down(ankle,toe,claw,reverse,w)+down(knee,ankle,shank,reverse,w)+
  shield+joint(ankle,8*w)+joint(knee,13*w,true)+joint(hip,12*w)
}
const rearLegs=[[164,100,106,49,99,199],[194,102,165,38,178,206],[245,103,301,43,293,210],[281,117,390,67,433,212]]
const nearLegs=[[169,117,87,87,45,230],[193,125,141,91,130,242],[236,133,217,82,227,248],[269,146,363,102,381,238]]
function hull(){
 let body=p('M110 68L129 51 173 36 212 42 254 69 303 84 310 123 277 159 203 149 145 125 113 102Z',metal,ink,5)
 // Layered abdomen and power bus.
 body+=p('M112 76L123 52 165 35 189 36 196 45 159 53 137 73 135 100 112 92Z',metal,ink,3)+
   ln('M117 65L125 53 167 37 186 38',shine,3)+
   p('M144 95L146 66 166 50 202 38 226 45 240 60 206 63 186 83 184 102Z',metal,ink,3.5)+
   ln('M149 67L168 51 203 40 223 46',shine,3)+
   p('M147 76L183 85 181 98 145 90Z',ink)+
   p('M116 74L135 78 134 94 113 88Z',ink)+
   ln('M119 80L131 83M151 82L178 89',red,4)+ln('M120 79L129 81M152 81L175 87',hot,1.5)
 body+=ln('M171 61L199 48 206 48M165 68L194 55M159 75L185 63',ink,4)+
   ln('M172 60L198 48M166 67L191 55M160 74L179 65','#d23b2e',1.6)+
   hex(135,58,.8)+hex(221,50,.6)+ln('M131 68L151 50 174 41','#404854',2)
 body+=p('M187 93L202 67 228 53 259 60 273 81 256 100 226 107Z',metal,ink,3.5)+
    ln('M194 84L207 66 228 56 256 62',shine,3)+
    p('M217 75L239 65 254 70 246 82 229 91 207 90Z',ink)+
    ln('M220 78L235 71M226 82L241 75M232 86L247 79',red,3)+
    p('M154 98L191 93 232 100 275 96 285 151 238 159 168 138Z',rim,ink,4)
 for(let i=0;i<6;i++)body+=ln(`M${163+i*14} ${101+i}l-2 17`,ink,6)
 body+=ln('M158 112Q227 157 273 117',ink,9)+ln('M158 112Q227 157 273 117','#9d1719',4)
 return body
}
function head(t) {
 const sweep=Math.sin(t*TAU*2)
 let body=''
 // The lower jaw carries two independent hydraulic shears.
 for(const side of [1,-1]){
  const point=[side>0?322:292,side>0?138:141]
  body+=at(...point,p('M-9 0L9-5 24 13 24 23 3 56 10 26-3 17Z',rim,ink,3.4)+
   ln('M12 0L21 13 21 20 9 41',shine,2.5)+
   p('M6 9L14 15 15 22 9 20Z',red)+joint([0,1],10,true),
    (side>0?-13:10)+sweep*side*9)
 }
 // Sensor pod.
 body+=p('M243 92L265 70 290 66 320 77 343 100 340 128 318 146 280 145 247 129Z',metal,ink,5)+
  p('M254 86L276 69 303 72 325 83 337 101 314 102 294 92 265 101Z',metal,ink,3)+
  ln('M257 84L277 70 301 73 322 83',shine,3)+
  p('M255 101L268 97 279 119 270 135 251 125Z',rim,ink,3)+
  p('M266 104L285 90 317 95 341 106 337 128 316 145 284 140Z','#0b0d15',ink,3)+
  ln('M271 99L284 91 304 95 322 97 336 104','#8b8b91',2)+
  ln('M277 130L289 140 314 143 332 130','#9f3531',2)
 body+=hex(274,82)+hex(309,85)+hex(259,115)
 const light=(x,y,r)=>circ(x,y,r+3,rim,ink,2)+circ(x,y,r,'url(#lens)','#4f0507',1.5)+
     circ(x,y,r*2.2,'url(#halo)')+circ(x-r*.14,y-r*.22,r*.49,'#fff0cd')+circ(x-r*.12,y-r*.19,r*.36,'#fffef3')
 body+=light(286,106,6)+light(293,129,6)+light(329,115,6)+light(310,118,13)
 body+=ln('M297 103L305 99 315 101',red,2.5)
 return body
}
function frame(t) {
 const dy=2.6*Math.sin(t*TAU*2+.35)+1.4*Math.sin(t*TAU)
 const dx=1.8*Math.sin(t*TAU)
 const layer=(legs,far)=>legs.map((l,i)=>leg(t,l,i,far,dx,dy)).join('')
 const bg=layer(rearLegs,true)
 const darkBG=bg.replaceAll('#d0d7d5','#87939c').replaceAll('#ff251c','#ab1512').replaceAll('url(#edge)','url(#dark)').replaceAll('url(#alloy)','url(#dark)')
 return `<svg xmlns="http://www.w3.org/2000/svg" width="${W}" height="${H}" viewBox="0 0 ${W} ${H}" stroke-linejoin="round">${defs}<defs>
 <linearGradient id="dark"><stop stop-color="#0c101a"/><stop offset=".28" stop-color="#69717d"/><stop offset=".5" stop-color="#333945"/><stop offset=".8" stop-color="#181c27"/><stop offset="1" stop-color="#390c14"/></linearGradient></defs>
 ${darkBG}${group(`translate(${dx} ${dy}) rotate(${1.25*Math.sin(TAU*t)} 240 120)`,hull(t))}${layer(nearLegs,false)}${group(`translate(${dx} ${dy}) rotate(${1.25*Math.sin(TAU*t)} 240 120)`,head(t))}</svg>`
}
const out=resolve(process.argv[2]||'spider.gif')
const dir=mkdtempSync(join(tmpdir(),'spider-'))
try{
 const frames=[]
 for(let i=0;i<N;i++){
  const name=join(dir,'frame-'+String(i).padStart(2,'0')+'.png')
  execFileSync('rsvg-convert',['-o',name],{input:frame(i/N)})
  frames.push(name)
 }
 execFileSync('magick',['-delay','5','-dispose','background',...frames,'-channel','A','-threshold','50%','+channel','+dither','-colors','108','-loop','0',out])
}finally{rmSync(dir,{recursive:true,force:true})}
