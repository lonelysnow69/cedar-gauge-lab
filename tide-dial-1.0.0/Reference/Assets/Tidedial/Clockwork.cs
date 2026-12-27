using System;
namespace Tidedial
{
    public sealed class Clockwork
    {
        public const int RewindLimit=180,Chime=54;
        public Pose Actor;
        public int Level,Forward,Age,Cost,Falls,Drain,Restarts,Visited,Interlude;
        public bool Running,Finished,Paused,Reversing;
        public Dial Chart {get{return Charts.Atlas[Level];}}
        public int Lit {get{return Visited+Dial.Count(Actor.Mask);}}
        public int Buffered {get{return stored;}}
        public int Credit {get{return RewindLimit-Drain;}}
        public int Possible {get{return Math.Min(stored,Credit);}}
        readonly Pose[] history=new Pose[RewindLimit];
        int cursor,stored;
        Pad held;
        public Clockwork(){NewDial();}
        void NewDial(){
            Actor=Pose.New(Chart);cursor=stored=Drain=Interlude=0;
            Reversing=Paused=false;
        }
        public Pose Past(int back){
            if(back<1||back>stored)throw new ArgumentOutOfRangeException("back");
            return history[(cursor+RewindLimit-back)%RewindLimit];
        }
        public void Step(Pad input)
        {
            Pad tap=input&~held;
            held=input;
            if(Finished){
                if((tap&Pad.Start)!=0){
                    Running=Finished=false;
                    Age=Cost=Forward=Level=Falls=Restarts=Visited=0;NewDial();
                }
                return;
            }
            if((tap&Pad.Pause)!=0){Reversing=false;Paused=!Paused;return;}
            if(Paused)return;
            if(Interlude>0){
                if(--Interlude==0){
                    Visited+=Dial.Count(Chart.All);Level++;NewDial();
                }
                return;
            }
            if((tap&Pad.Reset)!=0){NewDial();Restarts++;return;}
            if(!Running&&(input&(Pad.CW|Pad.CCW|Pad.Jump|Pad.Start))==0)return;
            Running=true;
            Age++;
            Reversing=(input&Pad.Back)!=0&&Possible>0;
            if(Reversing){
                cursor=(cursor+RewindLimit-1)%RewindLimit;
                Actor=history[cursor];stored--;Drain++;Cost++;
                return;
            }
            history[cursor]=Actor;cursor=(cursor+1)%RewindLimit;
            if(stored<RewindLimit)stored++;
            int deadBefore=Actor.Lost;
            Motion.Move(Chart,ref Actor,input);
            Forward++;
            if(deadBefore==0&&Actor.Lost>0)Falls++;
            if(Actor.Home){
                if(Level+1==Charts.Atlas.Length)Finished=true;
                else Interlude=Chime;
            }
        }
    }
}
