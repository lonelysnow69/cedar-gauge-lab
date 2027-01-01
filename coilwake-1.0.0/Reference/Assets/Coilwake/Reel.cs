using System;
using System.Collections.Generic;
namespace Coilwake
{
    public sealed class Reel
    {
        List<Mast> marks=new List<Mast>();
        List<int> events=new List<int>();
        readonly List<Keys> frames;
        public Mast View{get;private set;}
        public readonly bool personal,gold;
        public int Level=>View.yard.id;
        public int Count=>frames.Count;
        public int Cursor=>View.t;
        public Reel(int stage,bool expert,IList<Keys> keys=null)
        {
            personal=keys!=null;gold=expert&&!personal;
            var m=new Mast(stage);View=m.Copy();marks.Add(m.Copy());
            frames=new List<Keys>();
            IEnumerable<Keys> actions=personal?(IEnumerable<Keys>)keys:Route.Read(stage,m,gold);
            foreach(var k in actions){
                int prev=m.stamps;frames.Add(k);m.Tick(k);
                if(m.t%60==0)marks.Add(m.Copy());
                for(int i=prev;i<m.stamps;i++){
                    Mark a=m.At(i).tag;
                    if(a==Mark.Slice||a==Mark.Damage||a==Mark.Burn||a==Mark.Shift||a==Mark.Repel){
                        events.Add(m.t);break;
                    }
                }
                if(m.state!=Result.Flying)break;
            }
        }
        public Keys At(int i)=>frames[i];
        public void Seek(int where){
            where=Math.Min(Count,Math.Max(0,where));
            if(where<Cursor||where-Cursor>=60)View=marks[where/60].Copy();
            while(Cursor<where)View.Tick(frames[Cursor]);
        }
        public void Skip(int direction){
            if(direction>0){
                foreach(int t in events)if(t>Cursor){Seek(t);return;}
                Seek(Count);
            }else{
                for(int i=events.Count-1;i>=0;i--)if(events[i]<Cursor){Seek(events[i]);return;}
                Seek(0);
            }
        }
        public List<Keys> Prefix()=>frames.GetRange(0,Cursor);
    }

    public sealed class Scope
    {
        public int recall=57,delay,tick=62;
        public Mast[] frames;
        public Mast View=>frames[tick];
        public int nearest{get;private set;}
        public int nearStep{get;private set;}
        public int nearSlot{get;private set;}
        public int nearTick{get;private set;}
        public P spot{get;private set;}
        public int final=>frames[Gauge.Until].foes[2].hp;
        public Scope(){Set(57,0,62);}
        public void Set(int r,int d,int at)
        {
            recall=Math.Max(Gauge.First,Math.Min(Gauge.Last,r));
            delay=Math.Max(0,Math.Min(Gauge.Wait,d));
            tick=Math.Max(0,Math.Min(Gauge.Until,at));
            frames=Gauge.Experiment(recall,delay);
            nearest=int.MaxValue;
            for(int time=recall;time<=Gauge.Until;time++){
                for(int slot=0;slot<3;slot++){
                    var m=frames[time];var f=m.foes[2];var s=m.rotors[slot];
                    if(s.way!=Way.Back)continue;
                    for(int sub=1;sub<=Cargo.Phases;sub++){
                        P p=s.last+s.v.Slice(sub,Cargo.Phases);int d2=(p-f.pos).Sqr;
                        if(d2>=nearest)continue;
                        nearest=d2;spot=p;nearStep=sub;nearTick=time;nearSlot=slot;
                    }
                }
            }
        }
        public void Seek(int at){tick=Math.Min(Gauge.Until,Math.Max(0,at));}
    }

    public sealed class Manifest
    {
        public Mast play{get;private set;}
        public bool practice{get;private set;}
        public bool paused;
        public int banked{get;private set;}
        public int Earned=>banked+(play==null?0:play.Total);
        public bool Whole=>play!=null&&play.yard.id==5&&!practice&&play.state==Result.Cleared;
        public List<Keys> inputs{get;private set;}=new List<Keys>();
        public void Open(int stage=1,bool free=false){
            if(!free&&stage!=1)throw new ArgumentException("campaign starts at 1");
            practice=free;banked=0;play=new Mast(stage);paused=false;inputs.Clear();
        }
        public void Close(){play=null;inputs.Clear();paused=false;practice=false;banked=0;}
        public void Retry(){if(play!=null){play=new Mast(play.yard.id);paused=false;inputs.Clear();}}
        public void Advance(){
            if(play==null||Whole){Open();return;}
            if(play.state==Result.Flying)return;
            if(play.state==Result.Cleared&&!practice){
                banked+=play.Total;play=new Mast(play.yard.id+1);paused=false;inputs.Clear();
            }else Retry();
        }
        public void Take(Reel r){
            if(r.View.state!=Result.Flying)return;
            bool free=practice||!r.personal;
            if(!r.personal)banked=0;
            play=r.View.Copy();inputs=r.Prefix();paused=true;practice=free;
        }
        public void Drive(Keys k){
            if(play==null||play.state!=Result.Flying||paused)return;
            inputs.Add(k);play.Tick(k);
        }
    }
}
