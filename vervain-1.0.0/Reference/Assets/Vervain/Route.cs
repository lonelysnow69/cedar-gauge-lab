using System;
using System.Collections.Generic;

namespace Vervain
{
    public sealed class Route
    {
        public int Page,Step,Pollen,Lost,Total,Restarts;
        public Moth Actor;
        public bool Frozen;
        public Pad Held;
        public ScreenMode Mode;
        public Bed Scene {get{return Terraces.All[Page];}}
        public Stem Vine {get{return Scene.Links[Step];}}
        public Route(){Open(0,0);Mode=ScreenMode.Seed;}
        public void Open(int level,int ledge){
            Page=level;Step=ledge;Actor=Moth.Rest(Scene.Platforms[Step]);Mode=ScreenMode.Run;Frozen=false;
        }
        public void Toggle(){
            if(Mode==ScreenMode.Run)Frozen=!Frozen;
        }
        public void Act(Pad p){
            if(Frozen)return;
            Pad edges=p&~Held;
            Held=p;
            bool ok=(edges&Pad.Go)!=0;
            if(Mode==ScreenMode.Seed||Mode==ScreenMode.Grove){
                if(ok){Total=Pollen=Lost=Restarts=0;Open(0,0);}
                return;
            }
            if((edges&Pad.Again)!=0){
                Restarts++;Pollen=3*Page;Open(Page,0);return;
            }
            if(Mode==ScreenMode.Bloom){
                if(ok){if(Step<2)Open(Page,Step+1);else Open(Page+1,0);}
                return;
            }
            if((edges&Pad.Retry)!=0||(Mode==ScreenMode.Dew&&ok)){
                Restarts++;Open(Page,Step);return;
            }
            if(Mode!=ScreenMode.Run)return;
            Total++;
            Swing.Advance(ref Actor,Scene.Platforms[Step],Scene.Platforms[Step+1],Vine,p);
            if(Actor.Planted){
                Pollen++;
                Mode=Pollen==18?ScreenMode.Grove:ScreenMode.Bloom;
            }else if(Actor.Error!=Failure.None){
                Lost++;Mode=ScreenMode.Dew;
            }
        }
    }

    public readonly struct Gesture
    {
        public readonly int Wait,Run,Hook,Release,Reel,Coast,Finish;
        public Gesture(int w,int r,int h,int d,int length,int slide,int end){
            Wait=w;Run=r;Hook=h;Release=d;Reel=length;Coast=slide;Finish=end;
        }
        public Pad At(int tick,int release){
            int local=tick-1-Wait-Run;
            Pad key=Pad.Idle;
            if(local>=-Run && local<Release+Coast)key|=Pad.East;
            if(local>=0&&local<23)key|=Pad.Jump;
            // A release experiment may change the hook key only.
            if(local>=Hook && local<release)key|=Pad.Hook;
            if(local>=Math.Max(Hook,Release-Reel) && local<Release)key|=Pad.Trim;
            return key;
        }
    }

    public sealed class Glass
    {
        public const int First=10,Last=72;
        public int Stage,Leg,Drop,Tick;
        public Moth Animal;
        public readonly Moth[] Outcome=new Moth[Last+1];
        public readonly Moth[] Flight=new Moth[Swing.Limit+1];
        public bool Pause;
        public Bed Map {get{return Terraces.All[Stage];}}
        public Gesture Plan {get{return Script.Steps[Stage*3+Leg];}}
        public bool Done{get{return Tick==Outcome[Drop].Clock;}}
        public Glass(int page,int segment){Read(page,segment);}
        public void Read(int page,int segment){
            Stage=page;Leg=segment;
            for(int d=First;d<=Last;d++)Outcome[d]=Trace(d,false);
            Choose(Plan.Release);
        }
        Moth Trace(int d,bool capture){
            Gesture g=Plan;
            var from=Map.Platforms[Leg];var to=Map.Platforms[Leg+1];var s=Map.Links[Leg];
            var a=Moth.Rest(from);
            if(capture)Flight[0]=a;
            for(int t=1;t<=Swing.Limit;t++){
                Swing.Advance(ref a,from,to,s,g.At(t,d));
                if(capture)Flight[t]=a;
                if(a.Error!=Failure.None||a.Planted)break;
            }
            return a;
        }
        public void Choose(int d){
            Drop=Vec.Clamp(d,First,Last);
            Trace(Drop,true);Seek(Outcome[Drop].Clock);
        }
        public void Seek(int t){
            Tick=Vec.Clamp(t,0,Outcome[Drop].Clock);Animal=Flight[Tick];Pause=true;
        }
        public void Play(){
            if(Done)Seek(0);
            Pause=!Pause;
        }
        public void Go(){
            if(Pause||Done)return;
            Tick++;Animal=Flight[Tick];
            if(Done)Pause=true;
        }
    }
    public sealed class Parade
    {
        public Route Game=new Route();
        public int Index;
        public bool Finished {get{return Index==Script.Movie.Length;}}
        public void Next(){
            if(!Finished)Game.Act(Script.Movie[Index++]);
        }
        public void Move(int target){
            if(target<Index){Game=new Route();Index=0;}
            target=Vec.Clamp(target,0,Script.Movie.Length);
            while(Index<target)Next();
        }
    }
}
