// Build a single-file edition from the static Site. No bundler or install required.
import {readFileSync,writeFileSync} from 'node:fs'
import {fileURLToPath} from 'node:url'
import {resolve} from 'node:path'
const read=name=>readFileSync(new URL('dist/'+name,import.meta.url),'utf8')
const uri=(name,mime)=>'data:'+mime+';base64,'+readFileSync(new URL('dist/'+name,import.meta.url)).toString('base64')
const strip=s=>s.replace(/^import.*$/gm,'').replaceAll('export ','')
const engine=read('engine.js')
const names=Array.from(engine.matchAll(/export (?:function|const) (\w+)/g),m=>m[1])
const rules='const wiring=(()=>{'+strip(read('circuit.js'))+'\nreturn {rotate,inspect,hint,newBoard}})();\n'
const visual='const createCinema=(()=>{'+strip(read('traffic.js'))+'\n'+strip(read('skyline.js'))+'\n'+strip(read('cinema.js')).replace(/^import.*$/gm,'')+'\nreturn createCinema})()\n'
const scripts=strip(read('score.js'))+'\n'+rules+visual+'const g=(()=>{'+strip(engine)+'\nreturn {'+names+'}})();\n'+strip(read('icons.js'))+'\n'+strip(read('commission.js'))+'\n'+read('app.js').replace(/^import.*$/gm,'')
export function build(){
 const media=Object.fromEntries([
  ...['bench','industry','late','works','drives','control','robotics','night','island'].map(n=>[n+'.webp',uri(n+'.webp','image/webp')]),
  ...['dog','spider','cyborg'].map(n=>[n+'.gif',uri(n+'.gif','image/gif')])
 ])
 const sounds=Object.fromEntries(['clip','move','purchase','menu','error'].map(n=>[n,uri(n+'.wav','audio/wav')]))
 const music=['01-workshop','02-industry','03-robotics','04-takeover'].map(n=>uri(n+'.mp3','audio/mpeg'))
 const js='const scenes='+JSON.stringify(media)+',sounds='+JSON.stringify(sounds)+';\n'+scripts.replace(/const SCORE_TRACKS=\[[^\n]*\]/,()=> 'const SCORE_TRACKS='+JSON.stringify(music)).replace("filename=>filename","filename=>scenes[filename]").replace("name+'.wav'","sounds[name]")
 const css=read('style.css').replace('VT323-Regular.ttf',uri('VT323-Regular.ttf','font/ttf')).replace('icons.webp',uri('icons.webp','image/webp'))
 const result=read('index.html').replaceAll(/^.*rel="preload".*$/gm,'').replace('PixelClip.png',uri('PixelClip.png','image/png')).replace('<link rel="stylesheet" href="style.css?v=221">',()=>'<style>'+css+'</style>').replace('<script type="module" src="app.js?v=223"></script>',()=>'<script>(()=>{\n'+js+'\n})();</script>')
 return result.replace('</head>',()=> '<!-- VT323 licence\n'+read('VT323-OFL.txt').replaceAll('--','—')+'-->\n</head>')
}
if(resolve(process.argv[1])===fileURLToPath(import.meta.url))writeFileSync(process.argv[2]||'Paperclip-Works.html',build())

