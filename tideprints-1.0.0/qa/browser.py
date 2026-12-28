"""Run the unchanged game in an isolated headless Chromium engine.
Only Python standard library + a local Edge, Chrome or Chromium installation.
No browser profile, driver, network download or third-party library is needed.
"""
import argparse
import html
import json
import os
from pathlib import Path
import re
import shutil
import subprocess
import tempfile
import threading
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer
from urllib.parse import urlsplit
from measure import split, map_for

ROOT = Path(__file__).resolve().parents[1]
FILES = {
    'index.html': 'text/html', 'shop.css': 'text/css', 'bay.svg': 'image/svg+xml',
    **{s + '.js': 'text/javascript' for s in ('book', 'session', 'press', 'cuts', 'shop')}
}

def browser():
    for name in ('msedge', 'microsoft-edge', 'google-chrome', 'chromium', 'chromium-browser'):
        exe = shutil.which(name)
        if exe:
            return exe
    for var in ('ProgramFiles(x86)', 'ProgramFiles'):
        if var in os.environ:
            for path in ('Microsoft/Edge/Application/msedge.exe', 'Google/Chrome/Application/chrome.exe'):
                exe = Path(os.environ[var]) / path
                if exe.is_file():
                    return str(exe)
    exe = Path('/Applications/Google Chrome.app/Contents/MacOS/Google Chrome')
    if exe.is_file():
        return str(exe)
    raise SystemExit('Select a Chromium-family browser with --browser PATH')

# The parent holds the test data. No game globals or engine internals are read.
# The child frame loads the production page, as-is, on the same loopback origin.
PAGE = r'''<!doctype html><meta charset="utf-8">
<style>body{margin:0}iframe{display:block;border:none}pre{margin:0}</style>
<pre id="report">WAIT</pre><iframe title="test" id="app"></iframe>
<script>
const app=document.querySelector('#app'), report=document.querySelector('#report')
const solutions=SOLUTIONS, plates=PLATES, after=FILMS
let checks=0, phase=0, keyCount=0, pinCount=0, buttonCount=0, widthTests=0
const assert=(condition,why)=>{checks++;if(!condition)throw Error(why)}
function size(w,h){app.width=w;app.height=h}
function test(){
 const win=app.contentWindow, doc=app.contentDocument, at=id=>doc.getElementById(id)
 const read=id=>at(id).textContent, number=id=>Number(read(id))
 const click=id=>at(id).click()
 const key=key=>win.dispatchEvent(new win.KeyboardEvent('keydown',{key,bubbles:true,cancelable:true}))
 const won=()=>!at('next').hidden && at('guide').hidden
 function open(id){
   click('catalogue')
   const all=doc.querySelectorAll('#shelves button')
   assert(at('cases').open&&all.length===20&&doc.querySelectorAll('#shelves h3').length===4,'catalogue')
   all[id-1].click()
   assert(!at('cases').open&&number('number')===id,'select '+id)
 }
 function shape(w,h){
   size(w,h)
   const client=doc.documentElement.clientWidth
   assert(win.innerWidth===w,'frame width '+w)
   assert(doc.documentElement.scrollWidth<=client,'page wider than '+w)
   for(const id of ['press','sample','knobs','reset','catalogue','help','red','blue','all','undo',won()?'next':'guide']){
      const r=at(id).getBoundingClientRect()
      assert(r.width>0 && r.height>0 && r.left>=-1 && r.right<=client+1,'outside '+id+' '+w)
      if(w>=1200&&h>=720)assert(r.bottom<=h,'controls below fold '+id+' '+w)
   }
   for(const k of at('knobs').children)assert(k.scrollWidth<=k.clientWidth+1,'button text '+w)
   widthTests++
 }
 function pin(plate,n,index=0){
   const p=plate.pins[n-1].split('+')[index]
   const canvas=at('press'), r=canvas.getBoundingClientRect(), cell=540/Math.max(plate.w,plate.h)
   const u=330+cell*(Number(p[0])+1-plate.w/2), v=330+cell*(Number(p[1])+1-plate.h/2)
   const e=new win.PointerEvent('click',{clientX:r.left+r.width*u/660,clientY:r.top+r.height*v/660,
      pointerType:index?'touch':'mouse',bubbles:true,cancelable:true})
   canvas.dispatchEvent(e)
 }
 function sample(id){
   const c=at(id),ctx=c.getContext('2d')
   const rgba=ctx.getImageData(0,0,c.width,c.height).data
   // Read ink in cell interiors. Avoid comparing renderer-specific edge antialiasing.
   const p=plates[number('number')-1], step=c.width*540/660/Math.max(p.w,p.h)
   const x0=(c.width-step*p.w)/2,y0=(c.height-step*p.h)/2
   let grid=''
   for(let y=0;y<p.h;y++)for(let x=0;x<p.w;x++){
     const hits=[0,0,0]
     for(let v=3;v<17;v++)for(let u=3;u<17;u++){
       const i=4*(Math.floor(x0+(x+u/20)*step)+c.width*Math.floor(y0+(y+v/20)*step))
       const r=rgba[i],g=rgba[i+1],b=rgba[i+2]
       if(r>150&&g<110&&b<95)hits[0]++
       if(b>100&&b>r+60&&g>r+45)hits[1]++
       if(r<165&&g<108&&b>g+23&&r>g+22)hits[2]++
     }
     const peak=Math.max(...hits)
     grid+=peak<5?'.':'RBX'[hits.indexOf(peak)]
   }
   return grid
 }
 assert(doc.readyState==='complete'&&number('number')>0,'game did not load')
 if(phase===1){
   assert(number('number')===20&&number('steps')===0&&number('best')===16,'reload last plate')
   assert(read('album')==='已印 20 / 20','reload progress')
   click('catalogue')
   assert(doc.querySelectorAll('#shelves .stamped').length===20,'perfect seals')
   report.textContent='PASS plates=20 turns=175 keys='+keyCount+' buttons='+buttonCount+' canvas='+pinCount+
     ' inkFrames='+after.flat().length+' layouts='+widthTests+' checks='+checks+' saved=20/20'
   return
 }
 assert(number('number')===1&&number('steps')===0&&read('mis')==='错位 4 格','start')
 const paper=sample('sample'), board=sample('press')
 assert(board===plates[0].start.join('')&&paper===plates[0].goal.join(''),'first canvas '+board+' '+paper)
 click('red')
 assert(sample('sample')===paper.replaceAll('B','.').replaceAll('X','R')&&sample('press')===board.replaceAll('B','.').replaceAll('X','R'),'red view')
 click('blue')
 assert(sample('sample')===paper.replaceAll('R','.').replaceAll('X','B')&&sample('press')===board.replaceAll('R','.').replaceAll('X','B'),'blue view')
 assert(read('mis')==='错位 4 格'&&number('steps')===0,'layer state')
 click('all')
 assert(sample('sample')===paper&&sample('press')===board,'full view')
 click('help');key('1')
 assert(at('manual').open&&number('steps')===0,'manual blocks shortcuts')
 doc.querySelector('#manual button').click()
 open(9);key('1')
 assert(number('steps')===0&&at('undo').disabled&&read('caption').includes('空转'),'no move')
 open(10);key('h')
 assert(number('steps')===0&&read('caption').includes('5')&&read('mis')==='错位 7 格','hint')
 key('5');key('h')
 assert(read('mis')==='错位 8 格'&&read('caption').includes('2'),'counterintuitive step')
 key('z');assert(number('steps')===0&&read('mis')==='错位 7 格','undo')
 open(5)
 for(const path of ['111143214','43214','111143214']){
   key('r');for(const c of path)key(c)
   assert(won()&&read('seal').includes(path.length===5?'朱':'靛'),'over par')
 }
 assert(number('best')===5,'best overwritten')
 open(20);key('2');key('h')
 assert(read('caption').includes('撤回')&&number('steps')===1,'detour')
 key('z');key('h')
 assert(read('caption').includes('1')&&number('steps')===0,'back to route')
 for(const [w,h] of [[320,650],[360,800],[390,844],[720,900],[768,1024],[1280,720],[1366,768],[1440,900]])shape(w,h)
 pin(plates[19],1);const first=read('readable')
 click('reset');size(390,844);pin(plates[19],1,1)
 assert(number('steps')===1&&read('readable')===first,'linked knobs')
 open(1)
 for(const {id,path,minimum} of solutions){
   const plate=plates[id-1]
   assert(number('number')===id&&number('steps')===0&&number('minimum')===minimum,'entry '+id)
   assert(sample('press')===plate.start.join('')&&sample('sample')===plate.goal.join(''),'opening art '+id)
   if(id===20)click('red')
   for(let i=0;i<path.length;i++){
     const c=path[i]
     if((i+id)%3===0){key(c);keyCount++}
     else if((i+id)%3===1){at('knobs').children[Number(c)-1].click();buttonCount++}
     else {pin(plate,Number(c));pinCount++}
     assert(number('steps')===i+1&&won()===(i+1===minimum),'turn '+id+'/'+(i+1))
     if(id===20&&i===14)assert(read('mis')==='错位 2 格'&&at('red').getAttribute('aria-pressed')==='true','one layer')
     // The layer switch finishes the current tween without changing the position.
     const single=id===20&&i+1<minimum
     const show=s=>single?s.replaceAll('B','.').replaceAll('X','R'):s
     if(won())assert(at('all').getAttribute('aria-pressed')==='true','full colour after win')
     click(single?'red':'all')
     const target=plate.goal.join(''), expected=after[id-1][i]
     const off=[...target].filter((c,n)=>c!==expected[n]).length
     assert(read('mis')===(off?'错位 '+off+' 格':'两色对齐'),'distance '+id+'/'+(i+1))
     assert(sample('press')===show(expected)&&sample('sample')===show(target),'visible ink '+id+'/'+(i+1))
   }
   assert(number('best')===minimum&&read('seal').includes('朱')&&read('mis')==='两色对齐','end '+id)
   key('1');assert(number('steps')===minimum,'input after win')
   click('all')
   assert(sample('press')===plate.goal.join('')&&sample('sample')===plate.goal.join(''),'printed art '+id)
   if(id===10)size(1366,768)
   if(id<20){if(id%2)key('n');else click('next')}
 }
 assert(keyCount+buttonCount+pinCount===175,'move count')
 click('all');sample('press');sample('sample')
 shape(390,844)
 key('n');assert(at('cases').open&&doc.querySelectorAll('#shelves .stamped').length===20,'final catalogue')
 phase=1
 win.location.reload()
}
app.onload=()=>{try{test()}catch(e){report.textContent='FAIL '+e.message+' at '+checks}}
size(1366,768);app.src='/game/index.html'
</script>'''

def main():
    cli = argparse.ArgumentParser(description=__doc__)
    cli.add_argument('--browser', help='Path to your installed Chromium-family executable')
    args = cli.parse_args()
    exe = args.browser or browser()
    page = PAGE
    solutions = json.loads((ROOT/'qa/solutions.json').read_bytes())
    plates = json.loads((ROOT/'seed/plates.json').read_bytes())
    frames = []
    for level, solution in zip(plates, solutions, strict=True):
        inks = split(level['start'])
        turns = []
        for digit in solution['path']:
            inks = map_for(level,level['pins'][int(digit)-1],False)(inks)
            turns.append(''.join('.RBX'[r + 2*b] for r,b in zip(*inks)))
        frames.append(turns)
    for key, payload in [('SOLUTIONS',solutions),('PLATES',plates),('FILMS',frames)]:
        page = page.replace(key, json.dumps(payload).replace('<', r'\u003c'))
    pages = {'/': ('text/html', page.encode())}
    for name, mime in FILES.items():
        pages['/game/' + name] = (mime, (ROOT/'game'/name).read_bytes())
    versions = set()
    class Handler(BaseHTTPRequestHandler):
        def log_message(self, *items):
            pass
        def do_GET(self):
            row = pages.get(urlsplit(self.path).path)
            if row is None:
                return self.send_error(404)
            ua = re.search(r'(HeadlessChrome|Chrome)/([0-9.]+)', self.headers.get('User-Agent',''))
            if ua:
                versions.add(ua.group())
            self.send_response(200)
            self.send_header('Content-Type', row[0]+'; charset=utf-8')
            self.send_header('Content-Length', str(len(row[1])))
            self.send_header('Cache-Control','no-store')
            self.end_headers()
            self.wfile.write(row[1])
    with ThreadingHTTPServer(('127.0.0.1',0),Handler) as http:
        thr = threading.Thread(target=http.serve_forever,daemon=True)
        thr.start()
        try:
            with tempfile.TemporaryDirectory(dir=ROOT.parent,prefix='tide-test-',ignore_cleanup_errors=True) as profile:
                command = [exe, '--headless', '--disable-background-networking', '--disable-sync',
                           '--no-first-run','--no-default-browser-check','--disable-extensions',
                           '--user-data-dir='+profile, '--window-size=1440,900','--force-device-scale-factor=1',
                           '--virtual-time-budget=12000','--dump-dom','http://127.0.0.1:%d/' % http.server_port]
                proc = subprocess.run(command,timeout=60,capture_output=True,
                                      creationflags=getattr(subprocess,'CREATE_NO_WINDOW',0))
                found = re.search(r'<pre id="report">([^<]*)</pre>',proc.stdout.decode('utf8','replace'))
                result = html.unescape(found[1]) if found else 'NO REPORT'
                print('BROWSER',','.join(sorted(versions)),result)
                if proc.returncode or not result.startswith('PASS '):
                    raise SystemExit(1)
        finally:
            http.shutdown()
            thr.join()

if __name__ == '__main__':
    main()
