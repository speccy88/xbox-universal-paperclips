// Factory sentinel. Render from this directory with node cyborg.mjs.
// Requires librsvg's rsvg-convert and ImageMagick 7.
// Walk to the right by 148/240 sprite widths per 1.2 second cycle.
import {execFileSync} from 'node:child_process'
import {fileURLToPath} from 'node:url'
import {join} from 'node:path'
import {mkdtempSync,rmSync} from 'node:fs'
import {tmpdir} from 'node:os'

const W=240,H=360,frames=24,delay=5,stride=148,stance=0.60
const {sin,cos,acos,atan2,hypot,PI}=Math, tau=PI*2
const r=x=>+x.toFixed(3)
const q=t=>Math.max(0,Math.min(1,t)), smooth=t=>q(t)**2*(3-2*q(t))
const ink='#080912',oil='#171a23',dark='#30323b',mid='#545566',edge='#a3acc1',hot='#f4e7d7',rust='#96333c',scarlet='#ff2938'
const grad=(id,stops,x=1,y=0)=>'<linearGradient id="'+id+'" x1="0" y1="0" x2="'+x+'" y2="'+y+'">'+
  stops.map(([value,color])=>'<stop offset="'+value+'" stop-color="'+color+'"/>').join('')+'</linearGradient>'
const defs='<defs>'+
 grad('steel',[[0,edge],[.06,'#414553'],[.24,'#777d91'],[.34,'#535969'],[.42,'#4c5261'],[.43,'#292c38'],[.8,oil],[.88,'#67444c'],[1,'#cdb19f']])+
 grad('plate',[[0,'#f2f0ea'],[.08,edge],[.35,'#686d7a'],[.42,'#979fa9'],[.72,'#545868'],[1,'#222733']],.3,1)+
 grad('ivory',[[0,'#cdab93'],[.08,'#fff9de'],[.29,'#dbceba'],[.52,'#ae9e90'],[.74,'#857469'],[1,'#483d43']],.2,1)+
 grad('piston',[[0,oil],[.12,'#484f63'],[.32,'#f5f7ff'],[.49,'#8b8d95'],[.52,'#474b5f'],[.8,'#22242e'],[1,'#9c7275']])+
 grad('armour',[[0,'#c3c8cd'],[.1,'#9295a1'],[.24,'#4e525e'],[.48,'#646c7a'],[.49,'#333744'],[.65,'#2f3240'],[1,'#171a26']],.5,1)+
 grad('farArmour',[[0,'#8c919b'],[.18,'#535a64'],[.45,'#2c3441'],[.65,'#1c202c'],[1,'#11121c']],.5,1)+
 grad('farPlate',[[0,'#aeaab0'],[.1,'#757d89'],[.32,'#414758'],[.67,'#595a65'],[1,'#1a1c29']],.3,1)+
 grad('glint',[[0,'#ff6029'],[.23,'#fff6c5'],[.45,'#ff9c54'],[.72,'#fa1221'],[1,'#ff775b']])+
 '<radialGradient id="halo"><stop offset="0" stop-color="#ff3636" stop-opacity=".98"/><stop offset=".42" stop-color="#ff1424" stop-opacity=".4"/><stop offset="1" stop-color="#ff1320" stop-opacity="0"/></radialGradient></defs>'
const paint=a=>a[0]==='@'?'url(#'+a.slice(1)+')':a
const p=(d,c='@steel',b=ink,w=2)=>'<path d="M'+d+'" fill="'+paint(c)+'" stroke="'+paint(b)+'" stroke-width="'+w+'"/>'
const line=(d,c=ink,w=2)=>p(d,'none',c,w)
const oval=(x,y,a,b,c,border=ink,w=2)=>'<ellipse cx="'+x+'" cy="'+y+'" rx="'+a+'" ry="'+b+'" fill="'+paint(c)+'" stroke="'+paint(border)+'" stroke-width="'+w+'"/>'
const circle=(x,y,r,c,b=ink,w=2)=>oval(x,y,r,r,c,b,w)
const g=(x,y,angle,contents)=>'<g transform="translate('+r(x)+' '+r(y)+') rotate('+r(angle*180/PI)+')">'+contents+'</g>'
const times=(n,f)=>Array.from({length:n},(_,i)=>f(i)).join('')
const bolt=(x,y)=>circle(x,y,1.75,edge,ink,1)
const joint=(x,y,size)=>circle(x,y,size,'@armour',ink,2.4)+circle(x,y,size*.72,oil,ink,1.5)+
  circle(x,y,size*.55,'@plate',ink,2)+circle(x,y,size*.27,dark,ink,1)+line([x-1,y+1,x+1,y-1].join(' '),ink,1.3)
const glow=(x,y,w,h)=>oval(x,y,w,h,'@halo','none')
// A cooler, darker finish on the far limbs keeps the silhouettes readable.
const far=content=>content.replaceAll('url(#plate)','url(#farPlate)').replaceAll('url(#armour)','url(#farArmour)').replaceAll('url(#ivory)','url(#farPlate)').replaceAll(edge,'#727687').replaceAll(hot,'#b0a7a7')

// Each boot pivots about the heel in early stance and about the toe at push-off.
function foot(phase,near){
 const u=q((phase-stance)/(1-stance)),fall=1-smooth(phase/.085),tip=smooth((phase-.485)/.115)
 let a
 if(phase<=stance)a=-.17*fall+.4*tip
 else a=.4+.13*sin(PI*2*u)-.57*smooth(u)
 const pivot=a<0?-16:35
 const dx=pivot*(1-cos(a))+22*sin(a)
 const dy=22*(1-cos(a))-pivot*sin(a)
 const x=112+(near?-15:15)+stride*(stance/2-phase+smooth(u))+dx
 const y=(near?328:320)+dy-22*sin(PI*u)**2
 return {x,y,a}
}
function boot(){
 return p('-17 -8 -4 -13 8 -9 16 0 33 5 39 12 38 18 35 22 1 22 -3 19 -7 22 -17 22 -20 17 -20 6Z',oil,ink,3)+
 p('-18 -7 -3 -12 9 -9 15 1 4 10 -19 9Z','@steel')+
 p('-3 5 12 -1 33 4 37 8 37 13 5 13 -4 10Z','@armour')+
 p('20 3 33 4 38 8 36 11 15 11Z','@plate',ink,1.4)+
 p('-20 10 -3 11 3 14 39 14 38 18 1 18 -4 15 -20 15Z',dark,ink,1.3)+
 line('-16 15 -16 20 M-10 15 -10 20 M6 17 6 21 M13 17 13 21 M21 17 21 21 M29 17 29 21',ink,3)+
 line('11 1 7 9 M16 2 12 9 M-18 1 -19 9',edge,1.6)+joint(-4,-1,8)
}
function upperLeg(){
 return p('-18 1 -14 -7 13 -9 20 5 16 44 11 71 -12 75 -19 19Z',oil,ink,3)+
 p('-20 6 -11 -2 11 3 19 12 17 34 11 48 -6 51 -16 38Z','@armour')+
 p('-19 8 -12 14 -10 35 -2 46 -7 49 -16 38Z','@steel',ink,1.4)+
 p('-10 8 11 9 15 14 11 32 -3 37 -8 31Z','@plate',ink,1.6)+
 line('-9 8 10 9 13 13 M-17 8 -14 31',edge,1.8)+
 line('-4 17 9 18 M-4 21 9 22 M-3 25 8 26',ink,2.5)+
 p('-8 51 3 50 0 65 -8 68Z','@piston',ink,1.4)+
 p('-18 31 -13 35 -8 66 -13 67Z','@piston',ink,1.3)+
 p('6 40 12 37 11 68 5 64Z','@piston',ink,1.4)+
 line('15 33 16 48 12 59',rust,2.3)+line('-9 57 10 56',dark,3)+bolt(9,13)+bolt(-2,32)
}
function lowerLeg(){
 return p('-13 5 9 2 14 30 8 78 -10 77 -18 29Z',oil,ink,3)+
 p('-13 10 -17 14 -14 59 -8 65 -6 22Z','@piston',ink,1.6)+
 p('-18 13 -12 10 -10 36 -13 40 -18 40 -21 33Z','@steel',ink,1.8)+
 p('-10 11 4 8 14 14 11 50 4 58 -7 52 -9 27Z','@armour')+
 p('-5 17 7 12 10 18 8 46 2 52 -1 46Z','@plate',ink,1.5)+
 line('-2 21 5 18 4 40 2 44',oil,2.8)+line('5 22 5 30',scarlet,1.9)+
 line('-10 23 -7 44',edge,1.7)+p('-5 54 6 56 6 72 -6 74Z','@piston',ink,1.4)+
 p('-12 65 8 62 13 69 11 74 -13 75 -15 70Z','@armour')+joint(-1,0,12)+
 p('5 -12 15 -13 19 -6 17 5 10 11 5 7 7 -1Z','@plate',ink,1.6)+line('12 -10 17 -6 15 1',hot,1.3)+bolt(0,14)
}
function leg(phase,near,pelvis){
 const ankle=foot(phase,near), hx=pelvis.x+(near?-12:12), hy=pelvis.y+(near?4:-4)
 const dx=ankle.x-hx,dy=ankle.y-hy,dist=hypot(dx,dy),L1=74,L2=79
 const upper=atan2(-dx,dy)-acos(Math.min(1,(dist*dist+L1*L1-L2*L2)/(2*L1*dist)))
 const kx=hx-L1*sin(upper),ky=hy+L1*cos(upper), lower=atan2(kx-ankle.x,ankle.y-ky)
 return g(hx,hy,upper,upperLeg())+g(kx,ky,lower,lowerLeg())+g(ankle.x,ankle.y,ankle.a,boot())
}
function glove(){
 return p('-13 -4 9 -7 16 -1 18 10 14 21 8 26 -7 25 -15 18 -16 5Z',oil,ink,2.8)+
 p('-14 -5 11 -6 13 4 5 9 -7 8 -15 4Z','@armour',ink,1.6)+
 times(4,i=>g(-13+i*6.2,6+Math.sin(i*1.2)*2,0,p('0 0 5 0 7 8 5 12 1 11 -1 6Z','@plate',ink,1.3)+p('1 12 6 12 4 16 0 14Z','@steel',ink,1)))+
 p('11 0 16 2 18 9 13 16 9 13 11 9 8 5Z','@plate',ink,1.6)+line('-10 -2 5 -3',edge,1.7)
}
function arm(phase,x,y){
 const rotation=cos(tau*(phase-.04))
 const upper=.17+.53*rotation,lower=upper-.41+.11*sin(tau*(phase-.05))
 const elbowX=x-53*sin(upper),elbowY=y+53*cos(upper)
 const handX=elbowX-52*sin(lower),handY=elbowY+52*cos(lower)
 return g(x,y,upper,
 p('-13 0 15 0 14 22 12 45 5 54 -10 51 -15 25Z',oil,ink,3)+
 p('-17 9 -9 13 -8 45 -14 44 -18 19Z','@piston',ink,1.4)+
 p('-9 16 11 17 15 34 7 40 -4 39Z','@armour',ink,1.4)+
 line('13 14 17 24 15 38 10 46',ink,4)+line('13 14 17 24 15 38 10 46',rust,1.8)+
 p('-6 32 2 33 3 50 -5 47Z','@piston',ink,1.4)+line('-10 22 3 25 8 23',edge,2)+
 line('-15 29 -9 30 M-15 33 -9 34',ink,2.3))+
 g(elbowX,elbowY,lower,
 p('-13 -2 10 -3 13 38 9 53 -10 52 -15 19Z',oil,ink,3)+
 p('-9 24 6 25 7 52 -10 50Z','@piston',ink,1.5)+
 p('-17 7 -4 2 12 7 16 20 12 37 4 44 -10 38 -17 28Z','@armour')+
 p('-17 9 -12 6 -6 9 -8 30 3 40 -10 37 -17 28Z','@steel',ink,1.2)+
 p('-5 9 6 10 11 15 8 34 3 37 -5 32Z',dark,ink,1.5)+
 line('-2 14 4 15 4 29 1 31',ink,3)+line('3 16 3 26',scarlet,1.8)+
 line('-16 11 -15 24 M-11 33 -3 37',edge,1.3)+joint(-1,0,10)+bolt(9,12)+
 p('-11 44 -4 47 9 44 12 49 5 53 -11 52 -14 49Z','@plate',ink,1.5))+
 g(handX,handY,lower*.58+.07,glove())+
 g(x,y,upper*.23,
 p('-25 -2 -21 -19 -11 -26 9 -25 21 -15 24 0 21 15 3 23 -15 19 -25 12Z','@armour',ink,3)+
 p('-25 -4 -20 -19 -9 -25 8 -25 19 -17 22 -6 12 -11 -7 -11 -20 -1Z','@plate',ink,1.7)+
 p('-25 0 -16 -9 -6 -10 13 -9 16 3 14 15 3 18 -12 15 -23 10Z','@steel',ink,1.6)+
 p('-23 -4 -19 -16 -10 -22 8 -22 16 -17 12 -15 -9 -16Z','@ivory',ink,1.5)+
 line('-21 -16 -10 -23 7 -23',hot,1.9)+line('-23 1 -22 8 -11 13 1 14',edge,2)+
 p('-12 -6 7 -6 9 0 5 11 -6 10 -12 5Z',oil,ink,1.5)+
 times(3,i=>line((-8+i*5)+' -3 '+(-6+i*5)+' 6',i===1?'#ff5c43':scarlet,2.4))+
 bolt(-16,3)+bolt(13,-4)+bolt(12,12))
}
function body(phase,pelvis){
 const yaw=cos(tau*(phase-.04)),x=pelvis.x+8+2*yaw,y=pelvis.y-86,
 nearX=x-38-yaw*4,farX=x+36+yaw*2
 const abdomen=g(pelvis.x,pelvis.y,0,
  p('-21 -61 23 -53 25 -11 32 4 23 20 9 21 -3 20 -21 15 -29 5 -24 -18Z',oil,ink,3)+
  p('-21 -58 -12 -53 -16 -14 -24 -12Z','@piston')+
  p('21 -54 28 -55 24 -14 20 -17Z','@piston')+
  times(4,i=>g(6-i*1.7,-52+i*10,0,p('-16 0 -2 2 13 -2 20 2 14 10 1 13 -14 9Z','@steel',ink,2)+line('-12 2 1 6 16 2',edge,1.4)+line('11 7 16 5',rust,2)))+
  p('-31 -58 -22 -53 -21 -47 -17 -28 -24 -17 -30 -29Z','@steel',ink,2)+
  line('-32 -44 -30 -28 -25 -23 M-23 -40 -21 -30',edge,1.8)+
  line('-37 -54 -38 -41 -32 -23 -25 -15 M29 -51 33 -28 27 -14',ink,6)+
  line('-37 -54 -38 -41 -32 -23 -25 -15 M29 -51 33 -28 27 -14',rust,2.5)+
  times(3,i=>g(-22+2*i,-43+i*8,-.08,p('-7 -7 6 -2 11 5 -5 2Z','@armour',ink,1.4)+line('-5 -4 5 0',edge,1.3)))+
  p('20 -43 36 -48 34 -34 25 -23 17 -22Z','@armour',ink,1.8)+
  line('22 -37 31 -39 M22 -31 29 -33',edge,1.6)+
  p('-30 -12 -18 -19 5 -12 22 -17 31 -6 24 9 6 22 -12 13 -27 11Z','@armour',ink,2.5)+
  p('-12 -9 7 -5 22 -10 16 7 8 16 0 12Z','@steel')+
  p('0 -9 12 -9 15 -4 8 0 -1 -3Z',rust,ink,1.5)+
  joint(-20,1,12)+line('1 -11 10 -10',scarlet,2)+line('-27 -13 -19 -17 -9 -15',hot,1.4))
 const torso=g(x,y,-.01-yaw*.021,
  // Split chest armour and articulated spinal housing.
  p('-50 -24 -27 -35 13 -35 38 -25 46 -10 43 10 30 39 13 48 -12 42 -37 34 -51 13Z',oil,ink,3)+
  p('-52 10 -58 2 -59 -31 -48 -40 -28 -37 -25 13Z','@steel',ink,2.5)+
  line('-55 -28 -54 -9 M-48 -36 -40 -35',edge,2)+
  p('-45 -23 -45 -41 -37 -46 -28 -41 -29 -13Z','@steel')+
  p('-43 -36 -38 -39 -31 -37 -31 -32 -42 -30Z',scarlet,ink,1.3)+
  p('-38 -28 -8 -33 34 -29 42 -19 27 7 -37 9Z','@plate')+
  p('-33 13 -9 18 30 16 32 28 23 39 6 46 -21 35Z','@steel')+
  times(3,i=>g(-2-i*2,21+6*i,0,line('-14 0 7 5 19 3',ink,4)+line('-14 -1 7 4 19 2','#8c929e',1.3)))+
  p('-41 -11 -17 -18 0 -12 16 -7 11 13 3 24 -23 18 -36 10Z','@armour',ink,2.5)+
  p('14 -8 30 -17 42 -13 46 -2 39 15 15 22 10 13Z','@plate',ink,2.5)+
  p('-33 -10 -16 -16 0 -10 6 -5 3 -1 -17 -7 -33 -3Z','@ivory',ink,1.6)+
  p('19 -6 31 -14 40 -12 43 -6 32 -8 18 0Z','@ivory',ink,1.4)+
  p('-24 1 -7 3 -4 10 -21 8Z',oil,ink,1.4)+line('-20 3 -10 5',scarlet,2)+
  line('27 3 39 -1 M26 8 37 4 M27 12 35 9',dark,3)+
  line('-21 14 0 20 M24 19 36 14',edge,1.8)+
  bolt(-3,-6)+bolt(37,-10)+bolt(4,26)+
  g(12,8,0,
   circle(0,0,14,'@plate',ink,2.5)+circle(0,0,11,oil,ink,2)+
   times(8,i=>g(0,0,i*PI/4,line('0 8 0 10','#ff5850',2)))+
   circle(0,0,6,scarlet,rust,1.2)+glow(0,0,15+3*sin(phase*2*tau),16)+circle(0,0,3,'#fff4c8','none')))
 const head=g(x+17+yaw*3,y-54+sin(phase*2*tau),.065+.03*sin(tau*2*phase+.7),'<g transform="scale(1.10 1.08)">'+skull(phase)+'</g>')
 return far(arm(phase+.5,farX,y-3))+abdomen+torso+head+arm(phase,nearX,y+5)
}
function skull(phase){
 const pulse=1+.15*sin(tau*2*phase)
 return p('-24 -5 -19 -22 -9 -29 13 -29 25 -23 31 -10 28 4 24 12 24 26 18 32 4 32 -7 25 -17 12 -25 7Z',oil,ink,3)+
 line('-14 6 Q-39 12 -28 32 L-20 40 M-9 15 Q-30 19 -16 35',ink,6)+
 line('-14 6 Q-39 12 -28 32 L-20 40',rust,2)+line('-9 15 Q-30 19 -16 35',edge,1.6)+
 p('-15 -20 -8 -29 13 -30 24 -24 30 -15 30 -9 24 -4 17 -1 -6 -10 -15 -10Z','@ivory',ink,1.8)+
 p('-21 -12 -16 -24 -6 -28 -9 -12 -15 -4Z','@plate',ink,1.5)+
 p('-9 -27 7 -29 16 -21 13 -15 9 -19 1 -22 -11 -18Z','#f8f1d8','none')+
 line('-14 -22 -8 -27 11 -28 20 -24',hot,2)+line('1 -26 0 -19 4 -13 M12 -28 15 -23 15 -19',dark,1.5)+
 p('-10 -13 6 -10 18 -4 28 -11 31 -9 28 2 22 9 4 6 -8 1Z',ink,ink,1)+
 p('-10 -10 5 -8 19 -1 29 -9 29 -4 22 5 7 3 -7 -3Z','#981427','none')+
 p('-7 -7 7 -4 17 1 6 1 1 -1Z','@glint','none')+
 p('21 1 29 -7 28 -2 23 2Z','#ffad69','none')+
 glow(7,-2,18*pulse,11)+glow(25,-2,11*pulse,11)+
 line('1 -5 13 0 M24 -1 28 -5','#ffdfb3',2.5)+
 p('-10 0 3 5 8 7 15 5 18 6 15 13 10 17 1 12 -6 11Z','@ivory',ink,1.6)+
 p('25 4 30 0 28 9 23 14 21 7Z','@ivory',ink,1.5)+
 p('18 6 22 13 20 15 14 14Z',ink,ink,1)+
 p('-9 11 -3 12 5 20 23 18 25 24 20 30 5 30 -6 23Z','@plate',ink,1.8)+
 p('3 16 10 15 21 14 24 16 23 23 8 24 3 21Z',oil,ink,1.3)+
 times(5,i=>line((5+i*4)+' '+(17-i*.23)+' '+(6+i*4)+' '+(21-i*.23),i===0?'#b8afb5':'#e2d7bf',2))+
 line('7 27 18 27 22 25',hot,1.5)+line('-2 15 -3 20 2 25',rust,1.8)+
 joint(-16,0,11)+circle(-16,0,3,scarlet,ink,1)+bolt(-9,-16)+bolt(22,-15)
}
function frame(phase){
 const bounce=cos((phase-.055)*2*tau)
 const pelvis={x:112+1.8*sin(phase*tau),y:179+3.1*bounce}
 return '<svg xmlns="http://www.w3.org/2000/svg" width="'+W+'" height="'+H+'" viewBox="0 0 '+W+' '+H+'" stroke-linejoin="round" stroke-linecap="round">'+
 defs+far(leg((phase+.5)%1,false,pelvis))+leg(phase,true,pelvis)+body(phase,pelvis)+'</svg>'
}
const dst=fileURLToPath(new URL('cyborg.gif',import.meta.url))
const tmp=mkdtempSync(join(tmpdir(),'cyborg-'))
try{
 const images=[]
 for(let i=0;i<frames;i++){
  const png=join(tmp,'frame-'+i+'.png')
  execFileSync('rsvg-convert',['-o',png],{input:frame(i/frames)})
  images.push(png)
 }
 execFileSync('magick',['-delay',String(delay),'-dispose','Background',...images,'-channel','A','-threshold','50%','+channel','+dither','-colors','120','-loop','0',dst])
}finally{rmSync(tmp,{recursive:true,force:true})}
