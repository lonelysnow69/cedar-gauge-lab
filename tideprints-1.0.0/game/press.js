/* Two ink films, one press. No graphics or I/O in this module. */
(function(env,make){
 if(typeof module==='object'&&module.exports)module.exports=make()
 else env.Press=make()
})(globalThis,function(){
'use strict'
function need(b,why){if(!b)throw Error(why)}
const mark='.RBX'
function pack(rows,w,h){
 need(Array.isArray(rows)&&rows.length===h&&rows.every(x=>typeof x==='string'&&x.length===w&&/^[.RBX]+$/.test(x)),'invalid plate')
 let s=0
 for(const [i,c] of Array.from(rows.join('')).entries()){
   if(c==='R'||c==='X')s|=1<<i
   if(c==='B'||c==='X')s|=1<<(i+16)
 }
 return s>>>0
}
function ink(s,i){return ((s>>>i)&1)|(((s>>>(i+16))&1)<<1)}
function unpack(L,s){
 return Array.from({length:L.h},(_,y)=>Array.from({length:L.w},(_,x)=>mark[ink(s,y*L.w+x)]).join(''))
}
function tally(s){
 let a=0,b=0
 for(let i=0;i<16;i++){a+=(s>>>i)&1;b+=(s>>>(16+i))&1}
 return [a,b]
}
function layout(raw){
 const {w,h}=raw
 need([w,h].every(n=>Number.isInteger(n)&&n>=2&&n<=4),'size')
 const start=pack(raw.start,w,h),goal=pack(raw.goal,w,h)
 need(tally(start).join()===tally(goal).join(),'ink lost')
 need(start!==goal,'already printed')
 need(Array.isArray(raw.pins)&&raw.pins.length>0&&raw.pins.length<=6,'bad pins')
 const used=new Set()
 const pins=raw.pins.map((str,idx)=>{
   const localCells=new Set()
   need(typeof str==='string'&&/^[0-2][0-2][DRB](\+[0-2][0-2][DRB])?$/.test(str),'pin syntax')
   const wheels=str.split('+').map(q=>{
     const x=+q[0],y=+q[1],kind=q[2],a=x+y*w
     need(x<w-1&&y<h-1&&!used.has(a),'pin position')
     used.add(a)
     const cells=[a,a+1,a+w+1,a+w]
     for(const i of cells){need(!localCells.has(i),'linked wheels overlap');localCells.add(i)}
     return {x,y,kind,cells}
   })
   // A wheel action is a permutation of individual pigment bits. Linked wheels have disjoint cells.
   let clear=0
   const moves=[]
   for(const r of wheels)for(const off of [0,16]){
     if((r.kind==='B'&&off===0)||(r.kind==='R'&&off===16))continue
     for(let k=0;k<4;k++){
       const a=r.cells[k]+off,b=r.cells[(k+(off?3:1))%4]+off
       clear|=1<<a
       moves.push([a,b])
     }
   }
   return {number:idx+1,wheels,moves,keep:~clear}
 })
 return {w,h,id:raw.id,name:raw.name,pins,start,goal}
}
function twist(s,p,back=false){
 let z=s&p.keep
 for(let i=0;i<p.moves.length;i++){
   const pair=p.moves[i],a=pair[back?1:0],b=pair[back?0:1]
   z|=((s>>>a)&1)<<b
 }
 return z>>>0
}
function act(L,s,k,back=false){
 need(Number.isInteger(k)&&k>=1&&k<=L.pins.length,'bad number')
 return twist(s,L.pins[k-1],back)
}
function replay(L,seq,s=L.start,back=false){
 need(typeof seq==='string'&&/^[1-6]*$/.test(seq),'bad replay')
 for(const digit of seq)s=act(L,s,Number(digit),back)
 return s
}
function distance(L,s,layer=3){
 let n=0
 for(let i=0;i<L.w*L.h;i++)n+=+!!((ink(s,i)^ink(L.goal,i))&layer)
 return n
}
function half(s){return {area:new Map([[s,{path:'',ways:1}]]),rim:[s],depth:0}}
function extend(L,z,rev,limit=Infinity){
 const border=[]
 for(const s of z.rim){
   const v=z.area.get(s)
   for(const p of L.pins){
     const t=twist(s,p,rev),old=z.area.get(t)
     if(!old){
       if(z.area.size>=limit)return false
       const path=rev?p.number+v.path:v.path+p.number
       z.area.set(t,{path,ways:v.ways});border.push(t)
     }else if(old.path.length===z.depth+1)old.ways+=v.ways
   }
 }
 z.rim=border;z.depth++
 return true
}
/* The first intersection of two complete directed balls gives a certificate.
   Each minimum route crosses this one split depth exactly once. */
function solve(L,s=L.start,depth=20,cap=130000){
 need(Number.isInteger(depth)&&depth>=0&&depth<=30,'depth')
 const a=half(s),b=half(L.goal)
 const result=(path,ways,reason)=>({path,ways,reason,visited:a.area.size+b.area.size,left:a.depth,right:b.depth})
 if(s===L.goal)return result('',1,'exact')
 for(let t=1;t<=depth;t++){
   const rev=(t%2===0),p=rev?b:a,q=rev?a:b
   if(!extend(L,p,rev,cap))return result(null,0,'budget')
   if(!p.rim.length)return result(null,0,'unreachable')
   let ways=0,best=null
   for(const m of p.rim)if(q.area.has(m)){
     const i=a.area.get(m),j=b.area.get(m)
     need(i.path.length+j.path.length===t,'bad split')
     const candidate=i.path+j.path
     if(best===null||candidate<best)best=candidate
     ways+=i.ways*j.ways
   }
   if(best!==null)return result(best,ways,'exact')
 }
 return result(null,0,'depth')
}
return Object.freeze({layout,pack,unpack,tally,ink,twist,act,replay,distance,solve})
})
