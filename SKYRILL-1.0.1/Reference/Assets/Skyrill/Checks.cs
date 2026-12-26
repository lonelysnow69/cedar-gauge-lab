using System;
using System.Collections.Generic;
namespace Skyrill
{
#if UNITY_6000_6_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    public static class Checks
    {
        static int tests;
        static void Expect(bool ok,string reason){
            if(!ok)throw new Exception("SKYRILL CHECK: "+reason);
            tests++;
        }
        static void Steps(Run r,Keys keys,int ticks){for(int i=0;i<ticks;i++)r.Step(keys);}
        // Targeted boundary tests explicitly place the actor. The full route below never calls this.
        static Run Fixture(int room,int deck){
            Run r=new Run();
            r.Started=true;r.Chamber=room;r.Ground=deck;
            Deck p=r.Room.Platforms[deck];r.X=p.Mid(0);r.Y=p.Y*Run.U;
            r.Blue=p.Kind==Material.Azure;
            return r;
        }
        static int Height(int held){
            Run r=new Run();
            int low=r.Y;
            for(int i=0;i<60;i++){
                r.Step(i<held?Keys.Jump:Keys.None);low=Math.Min(low,r.Y);
            }
            Expect(r.Ground==0,"jump settles");return 200*16-low;
        }
        static void HandTests(){
            const int U=16;
            var r=new Run();Steps(r,Keys.None,150);
            Expect(r.Clock==0&&r.Ground==0,"idle");
            Steps(r,Keys.Right,6);Expect(r.Vx==36,"accelerate");
            Steps(r,Keys.None,6);Expect(r.Vx==0,"friction");
            int high=Height(60),low=Height(1);
            // Held: 92 + 88 + ... + 4 = 1104. Tap: 92 + 45 + 41 + ... + 1 = 368.
            Expect(high==1104&&low==368,"long and tapped jump: "+high+" "+low);
            r=new Run();r.Step(Keys.Jump);Steps(r,Keys.None,6);int v=r.Vy;
            r.Step(Keys.Jump);Expect(r.Vy==v+4,"no second jump");
            for(int wait=0;wait<=6;wait++){
                r=Fixture(2,0);r.X=87*U;r.Vx=36;r.Step(Keys.Right);
                Expect(r.Ground<0&&r.Coyote==Run.GraceTicks,"leave edge");
                Steps(r,Keys.None,wait);r.Step(Keys.Jump);
                Expect((r.Vy<0)==(wait<Run.GraceTicks),"grace "+wait);
            }
            r=Fixture(0,1);r.Ground=-1;r.Coyote=0;r.Y-=2*U;r.Vy=16;
            r.Step(Keys.Jump);r.Step(Keys.Jump);
            Expect(r.Ground==1&&r.Queue>0,"buffer pending at landing");
            r.Step(Keys.Jump);Expect(r.Ground<0&&r.Vy<0,"buffer fires");
            r=Fixture(0,1);r.Step(Keys.Down|Keys.Jump);
            Expect(r.Ground<0&&r.Y>161*U,"drop");
            r=Fixture(1,1);r.Step(Keys.Flip);
            Expect(r.Blue&&r.Ground<0&&r.Cooldown==10,"phase removes support");
            r.Step(Keys.None);r.Step(Keys.Flip);
            Expect(r.Blue&&r.Note==Signal.Cooldown,"cooldown");
            Steps(r,Keys.Flip,14);Expect(r.Blue,"held flip has no repeat");
            r=Fixture(1,1);r.Blue=true;r.Ground=-1;r.Y+=U;r.Coyote=0;r.Step(Keys.Flip);
            Expect(!r.Blue&&r.Ground<0&&r.Y>159*U,"no snap from below");
            r=Fixture(1,1);r.Blue=true;r.Ground=-1;r.Y-=U;r.Vy=16;r.Coyote=0;r.Step(Keys.Flip);
            Expect(r.Ground==1&&r.Y==158*U,"catch during descent");
            r=Fixture(2,1);int x=r.X;
            Steps(r,Keys.None,20);Expect(r.Ground==1&&r.X-x==160,"rail carries ten pixels");
            int start=r.X;r.Step(Keys.Jump);int left=r.X;Steps(r,Keys.Jump,7);
            Expect(left!=start&&r.X==left&&r.Ground<0,"detach from rail");
            r=Fixture(2,3);r.Ground=-1;r.Y--;r.Vy=0;r.Step(Keys.None);
            Expect(r.Damage[3]==1&&r.Ground==3,"first impact");
            Steps(r,Keys.None,28);
            Expect(r.Damage[3]==29&&r.Ground==3,"last stable tick");
            r.Step(Keys.None);
            Expect(!r.Solid(3)&&r.Ground<0,"fracture");
            // Move the fixture aside so natural respawn cannot reset the recovery timer.
            r.Ground=2;r.X=r.Room.Platforms[2].Mid(r.Tick);r.Y=128*U;r.Vy=0;
            Steps(r,Keys.None,119);Expect(!r.Solid(3),"still recovering");
            r.Step(Keys.None);Expect(r.Solid(3)&&r.Damage[3]==0,"recovered after 120");
            r=new Run();while(r.Clock<50&&r.Deaths==0)r.Step(Keys.Right);
            Expect(r.Deaths==1&&r.Recovering==28,"spikes hit");
            Steps(r,Keys.None,28);Expect(r.Ground==0&&r.X==27*U,"start respawn");
            r=Fixture(0,2);r.Step(Keys.None);Steps(r,Keys.None,12);
            Expect(r.Checkpoint==2&&r.Collected==2&&r.CurrentBolts==1,"flag and one bolt");
            r.X=90*U;r.Ground=-1;r.Y=236*U;r.Step(Keys.None);
            Expect(r.Recovering==28&&r.Deaths==1,"void");
            Steps(r,Keys.None,28);
            Expect(r.Ground==2&&r.Collected==2&&r.X==205*U,"preserve progress on respawn");
            r.Step(Keys.Restart);Expect(r.Checkpoint==0&&r.Collected==0&&r.Deaths==1,"room reset");
            r=Fixture(0,4);r.Step(Keys.None);Expect(r.Note==Signal.Locked&&r.StageDelay==0,"door needs bolts");
            r=Fixture(2,2);r.X=r.JetX*U;r.Y=100*U;r.Ground=-1;r.Step(Keys.None);
            Expect(r.Deaths==1&&r.JetLive,"jet danger");
            r=Fixture(2,2);r.Tick=110;r.X=r.JetX*U;r.Y=100*U;r.Ground=-1;r.Step(Keys.None);
            Expect(r.Deaths==0&&r.JetWarning&&!r.JetLive,"warning is safe");
            r=Fixture(2,1);r.Step(Keys.Flip);r.Step(Keys.Pause);int freeze=r.X;
            int ticks=r.Tick,clock=r.Clock,charge=r.Cooldown;
            Steps(r,Keys.Left|Keys.Jump,181);
            Expect(r.Paused&&r.Tick==ticks&&r.Clock==clock&&r.Cooldown==charge&&r.X==freeze,"pause");
            r.Step(Keys.Pause);r.Step(Keys.None);
            Expect(!r.Paused&&r.Clock==clock+1,"resume");
        }
        static string FullRoute(){
            var r=new Run();var hits=new List<int>();int before=-1;
            int shutters=0,stands=0,switches=0;
            foreach(Keys action in Tour.Demo){
                bool wasBlue=r.Blue;int previous=r.Chamber;
                r.Step(action);
                Expect(r.Deaths==0,"route failed at "+r.Clock);
                if(previous==r.Chamber&&r.Blue!=wasBlue)switches++;
                if(r.JetLive)shutters++;
                if(r.Ground>=0)stands++;
                if(r.Chamber==3&&r.Clock==725)Expect(r.Collected==1,"no collection from a different floor");
                if((r.StageDelay==32||r.Finished)&&before!=r.Chamber){
                    Expect(r.Collected==7&&r.Ground==r.Room.Door,"door rule");
                    before=r.Chamber;hits.Add(r.Clock);
                }
            }
            string times=string.Join(",",hits.ConvertAll(z=>z.ToString()).ToArray());
            Expect(r.Finished&&r.TotalBolts==12&&r.Clock==901&&Tour.Demo.Length==997,"full game");
            Expect(times=="200,399,596,901","timing "+times);
            int frozen=r.Clock;Steps(r,Keys.Jump,10);Expect(r.Clock==frozen,"finished stays frozen");
            r.Step(Keys.New);Expect(!r.Finished&&r.Clock==0&&r.TotalBolts==0&&r.Ground==0,"fresh run");
            return "frames=997 gates="+times+" bolts=12 falls=0 flips="+switches+" liveJet="+shutters+" grounded="+stands;
        }
        public static string All(){
            tests=0;HandTests();int edges=tests;string path=FullRoute();
            return "PASS checks="+tests+" boundary="+edges+" "+path;
        }
    }
}
