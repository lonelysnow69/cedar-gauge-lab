'use strict'
const {Game}=require('../game/session'),E=require('../game/press'),A=require('../game/cuts')
const [num,input='',mode='press',mask='3',show='0']=process.argv.slice(2)
const route=input==='-'?'':input
const g=new Game()
g.select(+num)
g.focus(+mask)
for(const c of route){
 if(!['pressed','printed'].includes(g.turn(+c)))throw Error('route includes idle action')
}
if(mode==='check'){
 console.log('PLATE',g.L.id,'turns='+g.steps,'changesLeft='+E.distance(g.L,g.s),'red='+E.distance(g.L,g.s,1),'blue='+E.distance(g.L,g.s,2),'complete='+g.solved)
 console.log(E.unpack(g.L,g.s).join('/'),'target='+E.unpack(g.L,g.L.goal).join('/'))
 console.log('guide',JSON.stringify(g.hint()))
}else{
 if(!['press','goal'].includes(mode))throw Error('mode')
 const goal=mode==='goal'
 process.stdout.write(A.svg(A.scene(g.L,goal?g.L.goal:g.s,{layer:g.layer,goal,pick:+show})))
}
