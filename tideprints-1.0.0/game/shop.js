(function(E,B,S,A){
'use strict'
const $=k=>document.getElementById(k),main=$('press'),sample=$('sample')
const ctx=main.getContext('2d'),ref=sample.getContext('2d')
const chapters=['拣字台','分墨间','对花架','潮汐机']
const chaptersText=['初学套色','分开两层','隔角借位','两地联动']
const sk='tideprints.1.album',less=matchMedia('(prefers-reduced-motion: reduce)')
let saved=null,canStore=true
try{saved=localStorage.getItem(sk)}catch(_){canStore=false}
const g=new S.Game(saved)
let pick=0,hover=0,ticket='',frame=0,active=null
const num=n=>String(n).padStart(2,'0')
const buttons=[]
function save(){
 if(canStore)try{localStorage.setItem(sk,g.save())}catch(_){canStore=false}
 $('storage').textContent=canStore?'记录本机最佳步数 · 不存中途走法':'本次记录仅保留至页面关闭'
}
function draw(){
 const key=g.solved?0:(hover||pick)
 const options={pick:key,layer:g.layer}
 if(active){
   options.turn=active.turn
   options.progress=active.p
 }
 A.paint(ctx,A.scene(g.L,g.s,options))
 const label=g.L.id+'-'+g.layer
 if(label!==ticket){
   A.paint(ref,A.scene(g.L,g.L.goal,{goal:true,layer:g.layer}))
   ticket=label
 }
 buttons.forEach((b,j)=>b.classList.toggle('lit',j+1===key))
}
function stop(){
 if(frame)cancelAnimationFrame(frame)
 active=null;frame=0
}
function animate(turn){
 if(less.matches){draw();return}
 active={turn,p:0}
 let start
 function tick(now){
   if(start===undefined)start=now
   const dt=Math.min(1,(now-start)/245)
   active.p=dt*dt*(3-2*dt)
   if(dt>=1){active=null;frame=0}
   else frame=requestAnimationFrame(tick)
   draw()
 }
 frame=requestAnimationFrame(tick)
}
function say(title,line){
 $('caption').textContent=title
 $('hint').textContent=line
}
function describe(){
 const id=g.L.id,chapter=Math.floor((id-1)/5)
 if(g.solved)return say(g.steps===g.route.length?'朱印 · 恰好到位':'靛印 · 已经套准',
   (id===20?'末版已成，':'本版已成，')+'共 '+g.steps+' 步。已收 '+g.done+' 张，其中 '+g.perfect+' 张朱印。')
 if(id===1)return say('先转 1 号轮','点铜钮。朱日顺时针，靛浪逆时针，各转四分之一圈。对齐样纸即可印成。')
 if(id===10&&!g.steps)return say('先错开，再合拢','第一步无论选哪个轮，都会多一处错位。试着先让靛浪让路。')
 if(id===20&&!g.steps)return say('两两相扣','试着先单看朱日，观察左右两端的牵连。靛浪也会照常移动。')
 say(chaptersText[chapter],[
   '同一格的太阳和浪头可以叠在一起。先看一层，再用另一层检验走法。',
   '有些铜钮只动一种墨。看钮上方的朱线和下方的靛线，或看下方按钮的文字。',
   '中间的轮连着四个角。先安排下一次要被带走的图形，暂时不必顾全颜色。',
   '两侧有点的同号钮会一起转。先选一个编号，看看它牵动的两块版。'
 ][chapter])
}
function refresh(){
 const L=g.L,miss=E.distance(L,g.s),won=g.solved,par=g.route.length
 $('album').textContent='已印 '+g.done+' / 20'
 $('number').textContent=num(L.id)
 $('name').textContent=L.name
 $('chapter').textContent=chapters[Math.floor((L.id-1)/5)]+'  /  套版二十帖'
 $('steps').textContent=g.steps
 $('minimum').textContent=par
 $('best').textContent=g.best??'—'
 $('mis').textContent=won?'两色对齐':'错位 '+miss+' 格'
 $('seal').textContent=won?(g.steps===par?'朱 印':'靛 印'):'校 版'
 $('seal').className=won?(g.steps===par?'star':'done'):''
 $('hook').textContent=g.layer===1?'SUN':g.layer===2?'TIDE':'PRESS'
 $('undo').disabled=g.steps===0
 $('guide').hidden=won
 $('next').hidden=!won
 $('next').textContent=L.id===20?'看版簿':'下一版'
 $('reset').textContent=won?'重玩':'重置'
 $('record').textContent=g.steps?'最近按键  '+g.trail.slice(-18).map(t=>t.n).join(' '):'数字转轮 · Z 撤回 · H 提示'
 for(const [k,i] of [['all',3],['red',1],['blue',2]]){
   $(k).setAttribute('aria-pressed',String(g.layer===i))
 }
 const readable=s=>E.unpack(L,s).join('，').replaceAll('.','空').replaceAll('X','叠').replaceAll('B','浪').replaceAll('R','日')
 $('readable').textContent='当前版 '+readable(g.s)+'。样纸 '+readable(L.goal)+'。错位 '+miss+' 格。'
 buttons.forEach(b=>{b.disabled=won})
}
function choose(n){
 stop();g.select(n);pick=0;hover=0
 $('knobs').replaceChildren()
 buttons.length=0
 for(const pin of g.L.pins){
   const b=document.createElement('button'),n=pin.number,duo=pin.wheels.length>1
   const k=document.createElement('b')
   k.textContent=n
   const names={R:'朱',B:'靛',D:'双色'}
   const label=duo?'联动':names[pin.wheels[0].kind]
   b.append(k,document.createTextNode(label))
   const details=pin.wheels.map(w=>'从第'+(w.y+1)+'行第'+(w.x+1)+'列起的四格，'+names[w.kind]).join('，同时带动')
   b.title='第 '+n+' 号轮，'+details
   b.setAttribute('aria-label',b.title)
   b.addEventListener('click',()=>press(n))
   b.addEventListener('pointerenter',e=>{if(e.pointerType==='mouse')peek(n)})
   b.addEventListener('pointerleave',()=>peek(0))
   b.addEventListener('focus',()=>peek(n))
   b.addEventListener('blur',()=>peek(0))
   buttons.push(b)
   $('knobs').append(b)
 }
 refresh();describe();save();draw()
}
function press(n){
 if(g.solved||!g.L.pins[n-1])return
 stop();pick=hover=0
 const turn={n,old:g.s}
 const code=g.turn(n)
 if(code==='still'){
   pick=n;draw()
   say('空转 · 未计步','这只轮下的墨迹转完没有变化。试试另一个编号。')
   return
 }
 refresh();describe()
 if(code==='printed')save()
 animate(turn)
}
function peek(n){
 if(n!==hover){hover=n;draw()}
}
function back(){
 stop();pick=hover=0
 g.undo();refresh();describe();draw()
}
function guide(){
 if(g.solved)return
 stop();hover=pick=0
 const tip=g.hint()
 if(tip.type==='undo'){
   say('先撤回一步','刚才按的是 '+tip.n+' 号。先撤回，再取提示，可以回到有确定走法的版面。')
 }else{
   pick=tip.n
   say('试试 '+tip.n+' 号轮','从现在起最少还需 '+tip.left+' 步。亮起的是这一步会带动的区域。')
 }
 draw()
}
function catalogue(){
 const holder=$('shelves')
 holder.replaceChildren()
 chapters.forEach((name,i)=>{
   const h=document.createElement('h3'),line=document.createElement('div')
   h.textContent='第'+'一二三四'[i]+'章 · '+name
   holder.append(h,line)
   for(const L of S.levels.slice(5*i,5*i+5)){
     const k=L.id,b=document.createElement('button'),cnt=g.album.best[k-1]
     const span=document.createElement('b')
     span.textContent=num(k)+' / '+(cnt===null?'—':cnt)
     b.append(span,document.createTextNode(L.name))
     if(cnt!==null)b.classList.add(B.paths[k-1].length===cnt?'stamped':'inked')
     if(k===g.L.id)b.classList.add('current')
     b.onclick=()=>{$('cases').close();if(k!==g.L.id)choose(k)}
     line.append(b)
   }
 })
 $('cases').showModal()
}
function next(){
 if(!g.solved)return
 if(g.L.id===20)catalogue()
 else choose(g.L.id+1)
}
function locate(e){
 const r=main.getBoundingClientRect()
 return A.hit(g.L,(e.clientX-r.left)*660/r.width,(e.clientY-r.top)*660/r.height)
}
main.addEventListener('pointermove',e=>{if(e.pointerType!=='touch')peek(locate(e))})
main.addEventListener('pointerleave',()=>peek(0))
main.addEventListener('click',e=>{
 const n=locate(e)
 if(n)press(n)
 else if(!g.solved)say('点格子之间的铜钮','也可以用下方的编号键。轮会带动铜钮周围的四格。')
})
$('guide').onclick=guide
$('catalogue').onclick=catalogue
$('undo').onclick=back
$('reset').onclick=()=>choose(g.L.id)
$('help').onclick=()=>$('manual').showModal()
$('next').onclick=next
for(const [k,n] of [['all',3],['red',1],['blue',2]])$(k).onclick=()=>{
 stop();hover=0;g.focus(n);refresh();draw()
 if(n===3||g.solved)describe()
 else say(n===1?'只看朱日':'只看靛浪','另一层墨仍然会转，错位数仍按两层计算。按全色查看实际叠印。')
}
for(const [i,id] of ['sun','wave','both'].entries()){
 const sheet=A.figure(100,100)
 A.glyph(sheet,i+1,50,50,96)
 A.paint($(id).getContext('2d'),sheet)
}
window.addEventListener('keydown',e=>{
 if(e.repeat||e.metaKey||e.ctrlKey||e.altKey||$('cases').open||$('manual').open)return
 const k=e.key.toLowerCase()
 if(/^[1-6]$/.test(k))press(+k)
 else if(k==='h')guide()
 else if(k==='r')choose(g.L.id)
 else if(k==='z')back()
 else if(k==='n')next()
 else return
 e.preventDefault()
})
choose(g.L.id)
})(Press,TideBook,Impression,Cuts)
