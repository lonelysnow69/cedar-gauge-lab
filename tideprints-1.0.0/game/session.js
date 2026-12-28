(function(env,make){
 if(typeof module==='object'&&module.exports)module.exports=make(require('./press'),require('./book'))
 else env.Impression=make(env.Press,env.TideBook)
})(globalThis,function(E,book){
'use strict'
const levels=book.plates.map(E.layout)
function plate(n){
 if(!Number.isInteger(n)||n<1||n>levels.length)throw Error('plate number')
 return levels[n-1]
}
function empty(){return {v:1,plate:1,best:Array(levels.length).fill(null)}}
function load(text){
 try{
   if(!text||typeof text!=='string'||text.length>2048)return empty()
   const t=JSON.parse(text)
   if(t.v!==1||!Array.isArray(t.best)||t.best.length!==levels.length)return empty()
   plate(t.plate)
   for(const [i,n] of t.best.entries())if(n!==null&&(!Number.isSafeInteger(n)||n<book.paths[i].length))return empty()
   return {v:1,plate:t.plate,best:t.best}
 }catch(_){return empty()}
}
class Game{
 constructor(text){
   this.album=load(text)
   this.select(this.album.plate)
 }
 get L(){return levels[this.album.plate-1]}
 get solved(){return this.s===this.L.goal}
 get steps(){return this.trail.length}
 get route(){return book.paths[this.album.plate-1]}
 get best(){return this.album.best[this.album.plate-1]}
 get done(){return this.album.best.filter(n=>n!==null).length}
 get perfect(){return this.album.best.filter((n,i)=>n===book.paths[i].length).length}
 save(){return JSON.stringify(this.album)}
 select(id){
   const L=plate(id)
   this.album.plate=id
   this.s=L.start;this.trail=[];this.layer=3
   this.home=new Map()
   let s=this.s
   for(let k=0;k<this.route.length;k++){
     this.home.set(s,this.route.slice(k))
     s=E.act(L,s,+this.route[k])
   }
   if(s!==L.goal)throw Error('bad reference route')
 }
 focus(mask){
   if(![1,2,3].includes(mask))throw Error('film')
   this.layer=mask
 }
 reset(){this.select(this.L.id)}
 turn(n){
   if(this.solved)return 'finished'
   const goal=E.act(this.L,this.s,n)
   if(this.s===goal)return 'still'
   this.trail.push({n,old:this.s})
   this.s=goal
   if(!this.solved)return 'pressed'
   this.album.best[this.L.id-1]=Math.min(this.steps,this.best??Infinity)
   this.layer=3
   return 'printed'
 }
 undo(){
   if(!this.trail.length)return false
   this.s=this.trail.pop().old
   return true
 }
 hint(){
   if(this.solved)return {type:'done'}
   // A route suffix is itself shortest. Off route, look in a small neighbourhood.
   const path=this.home.get(this.s)??E.solve(this.L,this.s,8,3500).path
   if(path)return {type:'turn',n:+path[0],left:path.length}
   // No estimate is presented as a proof. Undo until a certified state becomes available.
   return {type:'undo',n:this.trail[this.steps-1].n}
 }
}
return Object.freeze({Game,levels,plate,load})
})
