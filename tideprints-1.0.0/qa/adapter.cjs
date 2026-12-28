/* Isolated controller unit test with memory-only event and drawing sinks.
 * This does not launch a browser or claim visual/device compatibility. */
'use strict'
const assert=require('node:assert/strict'),path=require('node:path'),fs=require('node:fs'),vm=require('node:vm')
const source=n=>fs.readFileSync(path.resolve(__dirname,'..','game',n),'utf8')
const scripts=[...source('index.html').matchAll(/<script src="([^"]+)"/g)].map(m=>m[1])
function rig(noStore,quiet){
 const tasks=new Map(),memory=new Map()
 let index=0,calls=0
 const device={width:990,height:990}
 const ctx={canvas:device,save(){},restore(){},setTransform(){},clearRect(){},translate(){},scale(){},
   stroke(p){if(!p.data)throw Error('empty outline');calls++},
   fill(p){if(!p.data)throw Error('empty fill');calls++}}
 class Node {
   constructor(tag){
     this.tag=tag;this.children=[];this.events={};this.open=false;this.attributes={}
     this.classList={toggle(){},add(){}}
   }
   append(...items){this.children.push(...items)}
   replaceChildren(){this.children=[]}
   setAttribute(k,v){this.attributes[k]=v}
   showModal(){this.open=true}
   close(){this.open=false}
   addEventListener(n,fn){this.events[n]=fn}
   getContext(kind){assert.equal(kind,'2d');return ctx}
   getBoundingClientRect(){return {left:20,top:40,width:330,height:330}}
 }
 const nodes=new Map([...source('index.html').matchAll(/ id="([^"]+)"/g)].map(m=>[m[1],new Node(m[1])]))
 const item=k=>{assert.ok(nodes.has(k),k);return nodes.get(k)}
 const window=new Node('window')
 const sandbox={window,document:{createElement:t=>new Node(t),getElementById:item,createTextNode:s=>s},
    requestAnimationFrame:fn=>{tasks.set(++index,fn);return index},
    cancelAnimationFrame:id=>tasks.delete(id),
    matchMedia:()=>({matches:quiet}),
    localStorage:{getItem:k=>{if(noStore)throw Error('off');return memory.get(k)},setItem:(k,s)=>{if(noStore)throw Error('off');memory.set(k,s)}},
    Path2D:class{constructor(data){this.data=data}}
 }
 const context=vm.createContext(sandbox)
 for(const name of scripts)vm.runInContext(source(name),context,{filename:name})
 function tick(t){for(const [id,fn] of [...tasks.entries()]){tasks.delete(id);fn(t)}}
 function send(key,repeat=false){window.events.keydown({key,repeat,preventDefault(){}})}
 const text=k=>item(k).textContent
 const count=f=>f.parts.reduce((n,[,fill,outline,width])=>n+(fill!=='none'?1:0)+(outline!=='none'&&width>0?1:0),0)
 const L=sandbox.Impression.plate(1)
 const board=count(sandbox.Cuts.scene(L,L.start))
 const example=count(sandbox.Cuts.scene(L,L.goal,{goal:true}))
 const marks=[1,2,3].reduce((n,i)=>{
   const paper=sandbox.Cuts.figure(100,100)
   sandbox.Cuts.glyph(paper,i,50,50,96)
   return n+count(paper)
 },0)
 const first=board+example+marks
 assert.equal(calls,first)
 assert.equal(text('steps'),0)
 item('help').onclick();send('1');assert.equal(text('steps'),0);item('manual').close()
 item('press').events.click({clientX:20+240/2,clientY:40+240/2})
 assert.equal(text('steps'),1)
 assert.equal(item('next').hidden,false)
 assert.equal(tasks.size,quiet?0:1)
 tick(100);tick(214);tick(351);assert.equal(tasks.size,0)
 send('z');assert.equal(text('steps'),0);assert.equal(text('best'),1)
 item('knobs').children[0].events.click()
 send('n')
 assert.equal(text('number'),'02')
 send('1',true);assert.equal(text('steps'),0)
 item('red').onclick();assert.equal(item('red').attributes['aria-pressed'],'true')
 send('1');send('2');assert.equal(text('steps'),2)
 assert.equal(item('all').attributes['aria-pressed'],'true')
 item('catalogue').onclick()
 const shelves=item('shelves').children
 assert.equal(shelves.length,8)
 send('r');assert.equal(text('steps'),2)
 shelves[7].children[4].onclick()
 assert.equal(text('number'),'20')
 send('2');send('h')
 assert.equal(text('caption'),'先撤回一步')
 item('undo').onclick();item('guide').onclick()
 assert.equal(text('caption'),'试试 1 号轮')
 for(const k of '141314314241323')send(k)
 item('red').onclick()
 assert.equal(text('mis'),'错位 2 格')
 send('5')
 assert.equal(text('seal'),'朱 印');assert.equal(text('best'),16)
 assert.equal(text('album'),'已印 3 / 20')
 send('n')
 assert.equal(item('cases').open,true)
 item('cases').close();item('reset').onclick();tick(400)
 assert.equal(tasks.size,0)
 assert.equal(text('steps'),0)
 assert.equal(memory.size,noStore?0:1)
 assert.ok(calls>first+board+example)
 return calls
}
console.log('ADAPTER PASS normal='+rig(false,false),'storageOffAndStill='+rig(true,true),'sheets=1,2,20')
