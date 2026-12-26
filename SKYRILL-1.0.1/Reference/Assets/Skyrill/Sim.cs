using System;
namespace Skyrill
{
    [Flags] public enum Keys {
        None=0,Left=1,Right=2,Jump=4,Flip=8,Down=16,Restart=32,Pause=64,New=128
    }
    public enum Signal { None, Miss, Bolted, Flag, Shift, Cooldown, Locked, Clear, Break, Win, Return }
    public enum Hazard { None, Spikes, Steam, Fall }
    public sealed class Run
    {
        // All motion is integral, in sixteenths of a pixel per 1/60 second.
        public const int U=16,Width=400,Height=225,GraceTicks=6,BufferTicks=7,FlipTicks=10,Fracture=30,Recover=120;
        public int X,Y,Vx,Vy,Ground=-1,Facing=1,Tick,Clock,Deaths,Chamber,Checkpoint,Collected;
        public int Coyote,Queue,Cooldown,Recovering,Flash,StageDelay,Show,LostX,LostY;
        public bool Blue,Paused,Finished,Started;
        public Signal Note;
        public Hazard Loss;
        public readonly int[] Damage=new int[8];
        public Keys Prior;
        public Plan Room {get{return Plan.Rooms[Chamber];}}
        public int CurrentBolts {get{return (Collected&1)+((Collected>>1)&1)+((Collected>>2)&1);}}
        public int TotalBolts {get{return Chamber*3+CurrentBolts;}}
        public Run(){NewGame();}
        public void NewGame(){
            Chamber=Clock=Deaths=0;Paused=Finished=Started=false;Prior=Keys.None;
            EnterRoom();
        }
        void EnterRoom(){
            Tick=StageDelay=Collected=Checkpoint=0;
            Array.Clear(Damage,0,Damage.Length);
            Respawn();
        }
        void Respawn(){
            Deck deck=Room.Platforms[Checkpoint];
            X=Checkpoint==0?Room.StartX*U:deck.Mid(Tick);
            Y=deck.Y*U;
            Ground=Checkpoint;Blue=false;Facing=Chamber==1?-1:1;
            Vx=Vy=Queue=Cooldown=Flash=Recovering=Show=0;
            Note=Signal.None;
            Coyote=GraceTicks;Loss=Hazard.None;LostX=LostY=0;
        }
        public bool Solid(int i){return Room.Platforms[i].Holds(Blue)&&Damage[i]<Fracture;}
        // The third and fourth rooms run a steam curtain with a warning period.
        public int JetX {get{return Chamber==2?162:306;}}
        public int JetTop {get{return Chamber==2?46:76;}}
        public int JetPhase {get{return (Tick+(Chamber==2?16:20))%144;}}
        public bool JetLive {get{return Chamber>=2&&JetPhase<48;}}
        public bool JetWarning {get{return Chamber>=2&&JetPhase>=123;}}
        public void Announce(Signal s,int duration=42){Note=s;Show=duration;}
        static int Approach(int now,int target,int by){
            return now<target?Math.Min(target,now+by):Math.Max(target,now-by);
        }
        bool Overlaps(Deck p,int t){
            int a=p.Left(t);return X+4*U>a&&X-4*U<a+p.W*U;
        }
        void Fail(Hazard cause){
            Loss=cause;
            Deaths++;Recovering=28;LostX=X;LostY=Y;
            Vx=Vy=0;Ground=-1;Queue=Coyote=0;Announce(Signal.Miss,28);
        }
        // A checkpoint revives the player, not the deck. Only a room reset
        // clears fractures. Advance them on every running room tick, even
        // during the 28-step recovery. Pauses and intermissions have no ticks.
        void AdvanceDecks(){
            for(int i=0;i<Room.Platforms.Length;i++)if(Damage[i]>0){
                Damage[i]++;
                if(Damage[i]==Fracture && Recovering==0)Announce(Signal.Break,22);
                if(Damage[i]>=Fracture+Recover)Damage[i]=0;
            }
        }
        public void Step(Keys held){
            Keys pressed=held&~Prior;Prior=held;
            if(Finished){
                if((pressed&Keys.New)!=0){NewGame();Prior=held;}
                return;
            }
            if((pressed&Keys.Pause)!=0){Paused=!Paused;return;}
            if(Paused)return;
            if((pressed&Keys.Restart)!=0){EnterRoom();Announce(Signal.Return);return;}
            if(!Started&&(held&(Keys.Left|Keys.Right|Keys.Jump|Keys.Flip))==0)return;
            Started=true;
            if(StageDelay>0){
                if(--StageDelay==0){Chamber++;EnterRoom();}
                return;
            }
            Clock++;Tick++;
            AdvanceDecks();
            if(Recovering>0){
                if(--Recovering==0){Respawn();Announce(Signal.Return,25);}
                return;
            }
            if(Show>0&&--Show==0)Note=Signal.None;
            if(Cooldown>0)Cooldown--;
            if(Flash>0)Flash--;
            var platforms=Room.Platforms;
            if((pressed&Keys.Flip)!=0){
                if(Cooldown>0)Announce(Signal.Cooldown,13);
                else {Blue=!Blue;Cooldown=FlipTicks;Flash=9;Announce(Signal.Shift,20);}
            }
            if(Ground>=0){
                Deck p=platforms[Ground];
                if(!Solid(Ground))Ground=-1;
                else {X+=p.Left(Tick)-p.Left(Tick-1);Coyote=GraceTicks+1;}
            }
            int ax=((held&Keys.Right)!=0?1:0)-((held&Keys.Left)!=0?1:0);
            if(ax!=0)Facing=ax;
            Vx=Approach(Vx,ax*36,ax==0?7:6);
            bool down=(held&Keys.Down)!=0;
            if((pressed&Keys.Jump)!=0){
                if(down&&Ground>0){Ground=-1;Y+=U;Coyote=Queue=0;Vy=6;}
                else Queue=BufferTicks;
            }
            if(Queue>0&&(Ground>=0||Coyote>0)){
                Vy=-96;Ground=-1;Coyote=Queue=0;
            }
            if(Queue>0)Queue--;
            X=Math.Max(5*U,Math.Min(X+Vx,(Width-5)*U));
            if(Ground>=0&&!Overlaps(platforms[Ground],Tick))Ground=-1;
            if(Ground<0){
                if(Coyote>0)Coyote--;
                if((held&Keys.Jump)==0&&Vy<-49)Vy=-49;
                Vy=Math.Min(112,Vy+4);
                int next=Y+Vy,landing=-1;
                if(Vy>=0)for(int i=0;i<platforms.Length;i++){
                    var plank=platforms[i];int top=plank.Y*U;
                    if(Solid(i)&&Y<=top&&next>=top&&Overlaps(plank,Tick)&&
                       (landing<0||top<platforms[landing].Y*U))landing=i;
                }
                if(landing<0)Y=next;
                else{
                    Ground=landing;Y=platforms[landing].Y*U;Vy=0;Coyote=GraceTicks;
                    if(platforms[landing].Breaks&&Damage[landing]==0)Damage[landing]=1;
                }
            }
            if(Y>=(Height+10)*U){Fail(Hazard.Fall);return;}
            if(JetLive&&Math.Abs(X-JetX*U)<7*U&&Y>JetTop*U){Fail(Hazard.Steam);return;}
            foreach(var teeth in Room.Spikes){
                if(X+4*U>teeth.X*U&&X-4*U<(teeth.X+teeth.W)*U&&
                   Y>(teeth.Y-8)*U&&Y-14*U<teeth.Y*U){Fail(Hazard.Spikes);return;}
            }
            for(int i=0;i<3;i++){
                var shelf=platforms[Room.Bolts[i]];
                int bx=shelf.Mid(Tick),by=(shelf.Y-15)*U;
                if((Collected&(1<<i))==0&&Ground==Room.Bolts[i]&&Solid(Ground)&&Math.Abs(X-bx)<11*U&&Math.Abs(Y-8*U-by)<14*U){
                    Collected|=1<<i;Announce(Signal.Bolted,26);
                }
            }
            if(Ground==Room.Flag&&Checkpoint==0){
                Checkpoint=Room.Flag;Announce(Signal.Flag,35);
            }
            if(Ground==Room.Door&&Math.Abs(X-platforms[Room.Door].Mid(Tick))<=14*U){
                if(Collected!=7){Announce(Signal.Locked,28);return;}
                if(Chamber==Plan.Rooms.Length-1){Finished=true;Announce(Signal.Win,100);}
                else {StageDelay=32;Announce(Signal.Clear,32);}
            }
        }
    }
}
