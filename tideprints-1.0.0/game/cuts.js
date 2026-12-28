/* Tideprints. Vector cuts and paper grain are generated here, without image files.
 * A command consists of path data, fill, stroke, width, offset, scale and opacity.
 */
(function(env,make){
 if(typeof module==='object'&&module.exports)module.exports=make(require('./press'))
 else env.Cuts=make(env.Press)
})(globalThis,function(E){
'use strict'
const C={paper:'#f6ebcf',tile:'#fcf4dd',edge:'#d4bd93',cream:'#fff4d5',line:'#ac966d',red:'#c83c24',orange:'#de5730',blue:'#125980',wave:'#157a98',cross:'#59345f',purple:'#864373',brass:'#e4bc72',dark:'#112f35',deep:'#08212a',wood:'#773f28',green:'#1b5152'}
const fix=n=>Math.round(n*100)/100
const box=(x,y,w,h)=>'M'+x+' '+y+'h'+w+'v'+h+'h-'+w+'Z'
function ring(x,y,r){return 'M'+(x-r)+' '+y+'a'+r+' '+r+' 0 1 0 '+(2*r)+' 0a'+r+' '+r+' 0 1 0 '+(-2*r)+' 0Z'}
function figure(w=660,h=660){
 const parts=[]
 const put=(p,fill='none',stroke='none',width=0,x=0,y=0,s=1,a=1)=>parts.push([p,fill,stroke,width,fix(x),fix(y),fix(s),fix(a)])
 const stroke=(p,c,m=1,x=0,y=0,s=1,a=1)=>put(p,'none',c,m,x,y,s,a)
 const disc=(x,y,r,c,edge='none',m=0)=>put(ring(0,0,r),c,edge,m,x,y)
 const rect=(x,y,width,height,col,edge='none',m=0)=>put(box(fix(x),fix(y),fix(width),fix(height)),col,edge,m)
 return {w,h,parts,put,stroke,disc,rect}
}
function grain(F,seed,amount){
 let r=seed>>>0
 function noise(){r=(Math.imul(1664525,r)+1013904223)>>>0;return r/4294967296}
 const marks=['','','']
 for(let i=0;i<amount;i++){
   const x=4+Math.floor(noise()*(F.w-14)),y=3+Math.floor(noise()*(F.h-6))
   marks[i%3]+='M'+x+' '+y+'l'+fix(0.6+noise()*4)+' '+fix(noise()*1.6-.8)
 }
 marks.forEach((path,i)=>F.stroke(path,[C.wood,'#fffef3',C.dark][i],i===1?1.5:1,0,0,1,[.12,.42,.08][i]))
}
function glyph(F,kind,x,y,diameter,alpha=1){
 const s=diameter/100,u=x-diameter/2,v=y-diameter/2
 const shape=(d,c)=>F.put(d,c,'none',0,u,v,s,alpha)
 const lines=(d,c,w)=>F.stroke(d,c,w,u,v,s,alpha)
 const sun=kind===3?C.purple:C.red,sea=kind===3?C.cross:C.blue
 if(kind===0){
   lines('M43 50H57M50 43V57',C.edge,1.25)
   return
 }
 if(kind&1){
   shape('M50 14C69 13 83 29 83 47C84 67 68 80 50 80C32 81 17 66 17 46C17 30 31 13 50 14Z',sun)
   shape('M23 37C28 16 54 9 69 23C55 15 34 22 23 37Z',kind===3?'#a1668d':C.orange)
   lines('M50 4V9M29 9L32 14M11 26L16 29M89 26L84 29M71 9L68 14M19 14L23 18M81 14L77 18',sun,2)
   lines('M20 40H47M15 45H38M33 35H52M63 30H82',C.tile,2.2)
   if(kind===1){
     lines('M12 56H38M10 62H61M38 68H86M48 74H74',C.tile,2.5)
     lines('M14 82H39M46 82H76M26 88H55M59 88H63',C.red,2.1)
     shape('M54 49Q61 44 65 48Q68 42 76 43Q69 45 66 52Q61 48 54 49Z',C.tile)
     shape('M59 22Q64 19 67 22Q72 17 75 19Q70 20 67 25Z',C.tile)
   }
 }
 if(kind&2){
   if(kind===2){
     shape('M13 33Q28 26 40 28Q50 28 61 19Q52 30 39 31Z',C.wave)
     shape('M38 20Q44 16 51 18Q57 11 66 12Q58 14 52 22Q46 19 38 20Z',C.blue)
   }
   shape('M9 60C36 69 33 39 57 36Q76 33 83 54C72 46 62 49 62 57Q65 69 89 61L87 71L78 81L66 87L36 87L22 82L12 71Z',C.tile)
   shape('M9 63C35 73 37 43 57 39Q74 35 82 55C75 50 72 52 70 49Q66 48 62 52Q57 60 66 64Q75 70 91 60Q86 81 62 89Q36 96 14 76Z',sea)
   shape('M12 69Q22 79 41 62C55 47 54 47 66 44Q55 49 52 65Q47 78 29 82Q19 79 12 69Z',kind===3?C.purple:C.wave)
   lines('M14 71Q33 80 48 56Q56 43 65 44M24 80Q45 76 50 62M35 85Q52 78 55 64M44 88Q54 85 60 76M60 64Q70 77 88 68M56 68Q67 81 82 76M47 90Q58 86 61 80Q67 85 73 82',C.tile,2.3)
   shape(ring(73,56,2)+ring(83,46,1.8)+ring(87,52,1.1)+ring(36,49,1.4),sea)
   lines('M16 58Q26 61 35 54',sea,2.1)
 }
}
const numerals=['','M-5 -5L0 -9V9M-5 9H5','M-6 -5Q-5 -10 1 -9Q7 -9 6 -3Q6 -1 -6 9H6','M-6 -7Q2 -12 5 -7Q7 -3 0 0Q8 0 6 6Q2 12 -6 7','M4 9V-9L-7 4H7','M6 -9H-4L-5 -1Q6 -4 6 4Q6 12 -6 8','M5 -9Q-5 -9 -6 2Q-6 10 1 9Q7 9 6 3Q6 -3 -4 0']
function pin(F,w,num,x,y,selected,paired){
 F.disc(x+1.5,y+3,25,'#b49a76')
 F.disc(x,y,25,C.dark,C.deep,1.8)
 F.disc(x,y,22,C.brass,C.cream,1)
 F.disc(x,y,18,selected?C.cream:C.deep,C.wood,1)
 if(w.kind!=='B'){
   F.stroke('M-15 -14Q0 -28 15 -14',C.red,4,x,y)
   F.put('M10 -12L18 -11L16 -19Z',C.red,'none',0,x,y)
 }
 if(w.kind!=='R'){
   F.stroke('M-15 14Q0 28 15 14',C.blue,4,x,y)
   F.put('M10 12L18 11L15 19Z',C.blue,'none',0,x,y)
 }
 F.stroke(numerals[num],selected?C.deep:C.cream,2.8,x,y)
 if(paired)for(const k of [-1,1])F.disc(x+13*k,y,2.2,selected?C.dark:C.brass)
}
function dims(L){
 const cell=540/Math.max(L.w,L.h)
 return {cell,ox:330-L.w*cell/2,oy:330-L.h*cell/2}
}
function targets(L){
 const {ox,oy,cell}=dims(L)
 return L.pins.flatMap(p=>p.wheels.map(w=>({x:ox+cell*(w.x+1),y:oy+cell*(w.y+1),n:p.number,w,paired:p.wheels.length===2})))
}
function hit(L,x,y){return targets(L).find(t=>Math.hypot(t.x-x,t.y-y)<41)?.n||0}
function surround(F,goal){
 if(goal){
   F.rect(0,0,660,660,C.paper);F.rect(30,30,600,600,C.paper,C.line,2)
   F.rect(37,37,586,586,C.tile,C.edge,1)
 }else{
   F.rect(0,0,660,660,C.deep)
   F.rect(6,6,648,648,C.dark,C.green,2)
   F.rect(23,23,614,614,'none',C.brass,1.5)
   F.rect(31,31,598,598,C.wood,C.brass,2)
   F.rect(35,35,590,590,C.paper,C.edge,2)
   F.rect(44,44,572,572,'none',C.line,1)
   for(const x of [23,637])for(const y of [23,637]){
     F.disc(x,y,11,C.dark,C.brass,1.5);F.disc(x,y,5.2,C.brass)
     F.stroke('M-2 2L2 -2',C.wood,1.5,x,y)
   }
   for(const x of [330]){
     for(const y of [14,646])for(let k=-5;k<=5;k++){
       F.put('M-6 0L0 -3L6 0L0 3Z',k?C.green:C.brass,'none',0,x+22*k,y)
     }
   }
 }
 for(const x of [53,607])for(const y of [53,607])F.stroke('M-4 0H4M0 -4V4',goal?C.red:C.line,1.9,x,y)
}
function scene(L,s,o={}){
 const F=figure(),{cell,ox,oy}=dims(L),layer=o.layer??3,goal=!!o.goal
 surround(F,goal)
 const key=goal?0:(o.pick||0)
 const lit=key?new Set(L.pins[key-1].wheels.flatMap(w=>w.cells)):new Set()
 const turn=o.turn,progress=o.progress??1
 const rotating=!goal&&turn&&progress<1?L.pins[turn.n-1].wheels:[]
 const exposed=[]
 if(oy>70){
   for(const y of [oy-38,660-oy+38])for(let j=-4;j<=4;j++){
     F.stroke('M-25 7Q0 -18 25 7M-15 7Q0 -8 15 7M-6 7Q0 1 6 7',C.edge,2,330+j*53,y)
   }
 }
 for(let i=0;i<L.w*L.h;i++){
   const x=ox+(i%L.w)*cell,y=oy+Math.floor(i/L.w)*cell,cx=x+cell/2,cy=y+cell/2
   F.rect(x+3,y+3,cell-6,cell-6,lit.has(i)?'#ffebbd':C.tile,lit.has(i)?C.wood:C.edge,lit.has(i)?2.5:1.3)
   for(const z of [10,cell-10])F.disc(x+z,y+cell-10,1.2,C.edge)
   const wheel=rotating.find(w=>w.cells.includes(i))
   if(!wheel){glyph(F,E.ink(s,i)&layer,cx,cy,.93*cell);continue}
   for(const film of [1,2]){
     if(!(E.ink(turn.old,i)&layer&film))continue
     const kx=ox+(wheel.x+1)*cell,ky=oy+(wheel.y+1)*cell
     const moves=wheel.kind==='D'||(wheel.kind==='R'?film===1:film===2)
     const a=(moves?1:0)*(film===1?1:-1)*progress*Math.PI/2
     const dx=(cx-kx)*Math.cos(a)-(cy-ky)*Math.sin(a)
     const dy=(cx-kx)*Math.sin(a)+(cy-ky)*Math.cos(a)
     exposed.push([film,kx+dx,ky+dy,cell*(.93-.21*Math.sin(Math.PI*progress))])
   }
 }
 for(const item of exposed)glyph(F,...item,.86)
 grain(F,427+L.id,1200)
 if(!goal)for(const b of targets(L))pin(F,b.w,b.n,b.x,b.y,key===b.n,b.paired)
 return F
}
function paint(ctx,F){
 ctx.save()
 ctx.setTransform(ctx.canvas.width/F.w,0,0,ctx.canvas.height/F.h,0,0)
 ctx.clearRect(0,0,F.w,F.h)
 ctx.lineCap=ctx.lineJoin='round'
 for(const [d,f,c,width,x,y,s,a] of F.parts){
   ctx.save()
   ctx.translate(x,y);ctx.scale(s,s);ctx.globalAlpha=a
   const path=new Path2D(d)
   if(f!=='none'){ctx.fillStyle=f;ctx.fill(path)}
   if(c!=='none'&&width>0){ctx.lineWidth=width;ctx.strokeStyle=c;ctx.stroke(path)}
   ctx.restore()
 }
 ctx.restore()
}
function svg(F){
 return '<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 '+F.w+' '+F.h+'" width="'+F.w+'" height="'+F.h+'" stroke-linecap="round" stroke-linejoin="round">\n'+F.parts.map(([p,f,c,m,x,y,s,a])=>'<path d="'+p+'" fill="'+f+'" stroke="'+c+'" stroke-width="'+m+'" transform="translate('+x+' '+y+') scale('+s+')" opacity="'+a+'"/>').join('\n')+'\n</svg>\n'
}
return Object.freeze({scene,paint,svg,targets,hit,figure,glyph,grain,C})
})
