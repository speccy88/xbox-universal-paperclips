import {mkdirSync,writeFileSync} from 'node:fs'
import {join} from 'node:path'
import {renderCue,NAMES} from './compose.mjs'
const dir=process.argv[2];if(!dir)throw Error('usage: node audio/render.mjs OUTPUT_DIR')
mkdirSync(dir,{recursive:true})
for(let i=0;i<NAMES.length;i++){
 const b=renderCue(i), data=Buffer.alloc(44+b.length*4)
 data.write('RIFF',0);data.writeUInt32LE(data.length-8,4);data.write('WAVEfmt ',8);data.writeUInt32LE(16,16);data.writeUInt16LE(1,20);data.writeUInt16LE(2,22);data.writeUInt32LE(b.sampleRate,24);data.writeUInt32LE(b.sampleRate*4,28);data.writeUInt16LE(4,32);data.writeUInt16LE(16,34);data.write('data',36);data.writeUInt32LE(b.length*4,40)
 for(let k=0;k<b.length;k++)for(let c=0;c<2;c++)data.writeInt16LE(Math.round(Math.max(-1,Math.min(1,b.getChannelData(c)[k]))*32767),44+k*4+c*2)
 writeFileSync(join(dir,NAMES[i]+'.wav'),data);console.log(NAMES[i],b.length,b.sampleRate)
}
