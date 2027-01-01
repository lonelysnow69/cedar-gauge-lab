using System;
using System.Collections.Generic;
namespace Coilwake
{
    // The small synthetic test fixtures below never enter either playable recording.
    public sealed class Exam
    {
        int assertions;
        void Expect(bool pass,string note){
            assertions++;if(!pass)throw new InvalidOperationException(note);
        }
        static Keys Pad(int mask,int x=0,int y=0)=>new Keys(x,y,1,0,mask);
        void Edges(){
            var g=new Cargo(1);
            Expect(g.Stone(new P(46,205),11)&&!g.Stone(new P(47,205),11),"hull edge");
            Expect(g.Stone(new P(307,103),8)&&!g.Stone(new P(306,103),8),"tangent");
            var box=new Box(20,20,8,10);
            for(int y=-23;y<=60;y++)for(int x=-23;x<=60;x++){
                int d=int.MaxValue;
                for(int u=20;u<=28;u++)for(int v=20;v<=30;v++)d=Math.Min(d,(u-x)*(u-x)+(v-y)*(v-y));
                foreach(int r in new[]{5,8,11})Expect(box.Touch(new P(x,y),r)==(d<=r*r),"rounded corner");
            }
            for(int x=-75;x<=75;x++)for(int y=-75;y<=75;y++){
                if(x==0&&y==0)continue;
                foreach(int speed in new[]{3,4,5,12,18,24}){
                    var v=new P(x,y).Speed(speed);double dist=Math.Sqrt(x*x+y*y);
                    Expect(Math.Abs(v.x-x*speed/dist)<.500001&&Math.Abs(v.y-y*speed/dist)<.500001,"direction");
                    Expect(v.Equals(new P(-x,-y).Speed(speed)*-1),"reflection");
                }
            }
            for(int speed=1;speed<=24;speed++){
                int prev=0;
                for(int i=1;i<=24;i++){
                    int d=P.Div(i*speed,24);Expect(d-prev==0||d-prev==1,"sweep spacing");prev=d;
                }
                Expect(prev==speed,"sweep finish");
            }
        }
        void Handling(){
            var m=new Mast(1);
            for(int i=0;i<7;i++)m.Tick(Pad(4,1));
            Expect(m.pilot.x==202&&m.burst==0&&m.rest==72&&m.grace==4,"seven shifts");
            for(int i=0;i<72;i++)m.Tick(Pad(4));
            Expect(m.rest==0&&m.pilot.x==202,"held dash is not a second press");
            m.Tick(default);m.Tick(Pad(4,-1));Expect(m.rest==78&&m.pilot.x==190,"dash reload");
            m=new Mast(1);
            for(int i=0;i<55;i++)m.Tick(Pad(1));
            Expect(m.Loaded==0&&m.casts==3&&m.foes[2].hp==6&&m.Bounced==3,"no phantom ammunition");
            foreach(var d in m.rotors)Expect(d.way==Way.Pinned&&d.p.x==724,"pinned at perimeter");
            m.Tick(Pad(3));Expect(m.returns==3&&m.casts==3,"recall priority");
            for(int i=0;i<32;i++)m.Tick(Pad(2));
            Expect(m.Loaded==3&&m.sent==3&&m.foes[2].hp==0,"return hit and dock");
            m=new Mast(1);m.pilot=new P(290,93);m.Tick(Pad(1));
            Expect(m.rotors[0].p.x==306&&m.rotors[0].way==Way.Pinned,"no overshoot on cast");
            m.pilot=new P(303,106);for(int i=0;i<18;i++)m.Tick(Pad(0,1,-1));
            Expect(m.pilot.x==320&&m.pilot.y==70,"slide around cargo");
            m=new Mast(1);m.pilot=new P(290,115);
            m.rotors[0]=new Rotor{p=new P(380,115),way=Way.Pinned};
            for(int i=0;i<4;i++)m.Tick(Pad(2));
            Expect(m.Loaded==3&&m.sent==1,"recall crosses obstacle");
            m=new Mast(1);m.pilot=new P(303,110);for(int i=0;i<8;i++)m.Tick(Pad(4,1));
            Expect(m.pilot.x==303&&m.grace>0,"dash cannot tunnel");
            m=new Mast(1);m.Tick(Pad(9));Expect(m.aim.Equals(new P(388,-107))&&m.Loaded==2,"stable auto aim");
            m=new Mast(1);
            for(int i=0;i<108;i++)m.Tick(default);
            var pos=m.pilot;for(int i=0;i<18;i++)m.Tick(Pad(0,1));
            Expect(m.foes[0].target.Equals(pos)&&m.foes[0].volleys==1&&m.shots==1,"aim is locked");
        }
        void Conflicts(){
            var m=new Mast(1);
            m.rest=35;m.sparks[0]=new Spark{p=new P(134,218),v=new P(-4,0),live=true};
            m.rotors[0]=new Rotor{p=new P(146,218),way=Way.Back};
            m.Tick(default);
            Expect(m.hp==6&&m.cut==1&&m.rest==22&&m.points==25,"cut beats contact");
            m=new Mast(1);m.rest=6;
            for(int j=0;j<2;j++)m.sparks[j]=new Spark{p=m.pilot,v=new P(-4,0),live=true};
            m.Tick(default);Expect(m.hp==5&&m.grace==60&&m.Shields==1,"same tick immunity");
            m=new Mast(5);
            m.foes[1].hp=m.foes[2].hp=2;
            for(int j=0;j<3;j++)m.rotors[j]=new Rotor{p=m.foes[2-j].pos,way=Way.Back};
            m.Tick(default);
            Expect(!m.CoreLocked&&m.foes[0].hp==48&&m.Bounced==1,"relay barrier frozen for the tick");
            m.rotors[2]=new Rotor{p=m.foes[0].pos,way=Way.Back};
            m.Tick(default);
            Expect(m.foes[0].hp==46,"barrier opened");
            m=new Mast(5);m.foes[0].hp=24;m.foes[0].alarm=1;
            m.Tick(default);Expect(m.shots==7&&m.foes[0].alarm==70,"low health volley");
            m=new Mast(1);m.hp=1;m.foes[0].hp=m.foes[1].hp=0;m.foes[2].hp=2;
            m.rotors[0]=new Rotor{p=m.foes[2].pos,way=Way.Back};
            m.sparks[2]=new Spark{p=m.pilot,v=new P(0,4),live=true};
            m.t=Mast.Max-1;m.Tick(default);
            Expect(m.Remaining==0&&m.state==Result.Wreck,"wreck before clear before timeout");
            var check=FreightLog.Snapshot(m);m.Tick(Pad(7,-1));Expect(FreightLog.Snapshot(m)==check&&m.t==Mast.Max,"terminal freeze");
            m=new Mast(5);for(int k=1;k<=Mast.Max;k++)m.Tick(default);
            Expect(m.t==10800&&m.state==Result.Time&&m.hp==6,"safe start cannot win");
        }
        void InputFlights(){
            int[,] expected={{202,427,592,664,734},{202,421,380,658,690}};
            for(int gold=0;gold<2;gold++){
                var game=new Manifest();game.Open();
                for(int yard=1;yard<=5;yard++){
                    Mast m=game.play;
                    var film=new Reel(yard,gold==1);
                    var states=new List<string>{FreightLog.Snapshot(m)};
                    foreach(Keys k in Route.Read(yard,m,gold==1)){
                        game.Drive(k);states.Add(FreightLog.Snapshot(m));
                        Expect(m.Loaded+m.casts-m.sent==3,"three disc conservation");
                        if(m.state!=Result.Flying)break;
                    }
                    Expect(m.t==expected[gold,yard-1]&&m.state==Result.Cleared,"route "+yard);
                    if(gold==1)Expect(m.hp==6,"clean run");
                    Expect(film.Count==m.t,"duration");
                    for(int i=0;i<=m.t;i++){
                        film.Seek(i);
                        Expect(FreightLog.Snapshot(film.View)==states[i],"linear replay");
                    }
                    for(int j=m.t;j>=0;j-=23){
                        film.Seek(j);Expect(FreightLog.Snapshot(film.View)==states[j],"seek "+j);
                    }
                    var mine=new Reel(yard,false,game.inputs);mine.Seek(m.t);game.Take(mine);
                    Expect(game.play==m,"no terminal takeover");
                    mine.Skip(-1);Expect(mine.Cursor<m.t,"skip prev");
                    if(yard<5)game.Advance();
                }
                Expect(game.Whole&&(gold==0||game.Earned==11229),"total and victory");
                game.Advance();Expect(game.banked==0&&game.play.t==0&&game.play.yard.id==1,"reopen");
            }
            var run=new Manifest();run.Open();
            for(int k=0;k<18;k++)run.Drive(Pad(1,1));
            var r=new Reel(1,false,run.inputs);r.Seek(7);run.Take(r);
            int ax=run.play.pilot.x;run.Drive(Pad(0,-1));
            Expect(run.play.t==7&&run.inputs.Count==7&&!run.practice,"hold after take");
            run.paused=false;run.Drive(Pad(0,-1));
            Expect(run.play.pilot.x==ax-3&&run.inputs.Count==8&&run.inputs[7].move.x==-1,"fork");
            r.Seek(8);Expect(r.View.pilot.x==ax+3,"original film intact");
            run.Take(new Reel(4,true));Expect(run.practice&&run.play.yard.id==4,"demo branch is practice");
            run.Retry();Expect(!run.paused&&run.inputs.Count==0&&run.play.Loaded==3,"new practice attempt");
            run.Open();for(int i=0;i<1180;i++)run.Drive(default);
            Expect(run.play.state==Result.Wreck,"idle");
            run.Advance();Expect(run.play.t==0&&run.play.hp==6&&run.play.yard.id==1,"retry");
        }
        void Tangency(){
            var s=new Scope();
            Expect(s.final==0&&s.nearest==509&&s.nearTick==62&&s.nearStep==2&&s.spot.Equals(new P(602,196)),"early");
            Expect(s.frames[61].foes[2].hp==6&&s.frames[62].foes[2].hp==0,"three simultaneous discs");
            int ends=0;foreach(var r in s.frames[62].rotors){
                if((r.last-new P(597,218)).Sqr>529&&(r.p-new P(597,218)).Sqr>529)ends++;
            }
            Expect(ends==3,"both endpoints miss");
            s.Set(58,0,63);
            Expect(s.final==6&&s.nearest==554&&s.nearTick==63&&s.nearStep==2&&s.spot.Equals(new P(602,195)),"late");
            s.Set(58,1,63);Expect(s.final==0&&s.nearest==509,"delaying climb restores the cut");
        }
        void RandomWalks(){
            uint seed=82013;
            int Take(int n){unchecked{seed=seed*22695477u+1;}return (int)((seed>>8)%(uint)n);}
            for(int i=0;i<100;i++){
                Mast m=new Mast(i%5+1);
                for(int j=0;j<610&&m.state==Result.Flying;j++){
                    int mask=(Take(4)>0?1:0)|(Take(27)==1?2:0)|(Take(60)==1?4:0)|(Take(2)==1?8:0);
                    int count=m.casts;int hp=m.hp;
                    m.Tick(new Keys(Take(3)-1,Take(3)-1,Take(1411)-705,Take(683)-341,mask));
                    Expect(!m.yard.Stone(m.pilot,11),"player clipped");
                    Expect(m.Loaded==3-m.casts+m.sent&&m.sent<=m.returns&&m.returns<=m.casts&&m.casts<=count+1,"slot accounting");
                    Expect(m.hp>=0&&m.hp<=hp&&m.hp>=hp-1&&m.rest>=0&&m.rest<=78,"bounds");
                    foreach(var r in m.rotors)if(r.way==Way.Cast||r.way==Way.Pinned)Expect(!m.yard.Stone(r.p,8),"crossed outbound");
                }
            }
        }
        public int Run(){Edges();Handling();Conflicts();InputFlights();Tangency();RandomWalks();return assertions;}
    }
}
