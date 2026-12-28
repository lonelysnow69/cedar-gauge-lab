'use strict'
const fs=require('node:fs'),path=require('node:path'),A=require('../game/cuts'),E=require('../game/press'),S=require('../game/session')
const root=path.resolve(__dirname,'..')
const strip=A.figure(528,148)
strip.rect(0,0,528,148,A.C.paper)
for(let k=0;k<4;k++){
 strip.rect(8+130*k,11,122,125,A.C.tile,A.C.edge,1)
 A.glyph(strip,k,69+130*k,73,118)
}
A.grain(strip,601,240)
const first=S.plate(1),tide=S.plate(10),last=S.plate(20)
const frames={
 'seed/typecase.svg':strip,
 'proof/01-ready.svg':A.scene(first,first.start,{pick:1}),
 'proof/10-after-5.svg':A.scene(tide,E.act(tide,tide.start,5),{pick:2}),
 'proof/20-before-last.svg':A.scene(last,E.replay(last,'141314314241323'),{pick:5}),
 'proof/20-result.svg':A.scene(last,last.goal,{goal:true})
}
for(const [file,frame] of Object.entries(frames)){
 const name=path.join(root,file),data=A.svg(frame)
 if(process.argv[2]==='create'){
   fs.mkdirSync(path.dirname(name),{recursive:true})
   fs.writeFileSync(name,data,{flag:'wx'})
 }else if(fs.readFileSync(name,'utf8').replaceAll('\r\n','\n')!==data)throw Error('art mismatch '+file)
}
console.log('CUTS PASS typecase=1 plateSamples=4')
