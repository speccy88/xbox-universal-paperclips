import {test} from 'node:test'
import assert from 'node:assert/strict'
import {readFileSync,existsSync} from 'node:fs'
import {fileURLToPath} from 'node:url'
import {join} from 'node:path'

const root=fileURLToPath(new URL('../dist/',import.meta.url))
const origin='https://speccy88.github.io/xbox-universal-paperclips/'
const read=name=>readFileSync(join(root,name),'utf8')
test('All entry points and runtime assets resolve below the Pages project path',()=>{
 const urls=[
  ...Array.from(read('index.html').matchAll(/(?:href|src)="([^"]+)"/g),m=>m[1]),
  ...Array.from(read('style.css').matchAll(/url\(['"]?([^)'"]+)/g),m=>m[1]),
  ...Array.from(read('app.js').matchAll(/from '([^']+)'/g),m=>m[1]),
  ...Array.from(read('cinema.js').matchAll(/from '([^']+)'/g),m=>m[1]),
  ...['cyborg.gif','dog.gif','spider.gif'],
  ...['bench','industry','late','works','drives','control','robotics','night','island'].map(name=>name+'.webp'),
  ...['clip','move','purchase','menu','error'].map(name=>name+'.wav'),
  ...['01-workshop','02-industry','03-robotics','04-takeover'].map(name=>name+'.mp3')
 ]
 assert.ok(existsSync(join(root,'.nojekyll')))
 assert.ok(urls.some(u=>u.split('?')[0]==='app.js')&&urls.some(u=>u.split('?')[0]==='./engine.js')&&urls.includes('icons.webp'))
 for (const url of urls) {
  const target=new URL(url,origin).href
  assert.ok(target.startsWith(origin),url)
  assert.ok(readFileSync(join(root,target.slice(origin.length).split('?')[0])).length>0,url)
 }
})
