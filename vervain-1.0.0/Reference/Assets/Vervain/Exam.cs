using System;
namespace Vervain
{
    public sealed class Exam
    {
        readonly int[][] target={
            new[]{37,71},
            new[]{37,71},
            new[]{37,71},
            new[]{24,52},
            new[]{31,43,45,52},
            new[]{33,55},
            new[]{33,56},
            new[]{22,25,36,41},
            new[]{35,37,41,47},
            new[]{53,72},
            new[]{27,43},
            new[]{51,66},
            new[]{26,34,43,52},
            new[]{23,27,37,43},
            new[]{26,39},
            new[]{25,30,42,45},
            new[]{29,29,56,57},
            new[]{24,32,35,39}
        };
        int count,good,miss,states;
        void Check(bool ok,string what){
            count++;
            if(!ok)throw new InvalidOperationException("Vervain / "+what);
        }
        public string Run(){
            count=good=miss=states=0;
            Fixtures();Progress();Atlas();Witness();
            return "assertions="+count+" polls="+Script.Movie.Length+" sim=1539 planted="+good+" missed="+miss+
                    " traced="+states+" viable=29,56,57";
        }
        bool Should(int n,int offset){
            var list=target[n];
            for(int k=0;k<list.Length;k+=2)if(offset>=list[k]&&offset<=list[k+1])return true;
            return false;
        }
        void Fixtures(){
            var p=Terraces.All[0];
            var f=p.Platforms[0];var to=p.Platforms[1];var s=p.Links[0];
            Moth a=Moth.Rest(f),b=a;int hi=0,lo=0;
            for(int t=1;t<=52;t++){
                Swing.Advance(ref a,f,to,s,Pad.Jump);
                Swing.Advance(ref b,f,to,s,t<4?Pad.Jump:0);
                hi=Math.Max(hi,a.Y);lo=Math.Max(lo,b.Y);
            }
            Check(a.Ground&&b.Ground&&hi>lo&&hi==f.Y*16+946,"short hop");
            var near=Moth.Rest(f);near.Ground=false;near.X=s.X*16;
            near.Y=(s.Y-Swing.Reach)*16;
            Check(Swing.Can(near,s,1),"cord at limit");
            near.Y--;Check(!Swing.Can(near,s,1),"cord beyond");
            near.Y+=2;near.Spent=true;Check(!Swing.Can(near,s,1),"no twin catch");
            for(int t=0;t<120;t++){
                int tip=Terraces.All[5].Links[2].Tip(t);
                Check(tip>=462&&tip<=504&&tip==Terraces.All[5].Links[2].Tip(t+116),"sway");
            }
            for(int k=0;k<4;k++){
                var q=Moth.Rest(f);q.Ground=false;
                q.Y=to.Y*16+1;q.X=to.X*16;q.Vy=-8;
                q.Touched=k!=0;q.Charged=k==2||k==3;q.Spent=k!=2;
                Swing.Advance(ref q,f,to,s,Pad.Idle);
                Check(q.Planted==(k==3)&&q.Error==(k==0?Failure.NoSwing:k==1?Failure.NoPollen:k==2?Failure.Attached:Failure.None),"landing contract");
            }
            Moth edge=Moth.Rest(f);edge.Ground=false;edge.Y=to.Y*16+1;edge.Vy=-100;
            edge.X=(to.X+to.R)*16;edge.Charged=edge.Touched=edge.Spent=true;
            var past=edge;past.X++;
            Swing.Advance(ref edge,f,to,s,Pad.Idle);Swing.Advance(ref past,f,to,s,Pad.Idle);
            Check(edge.Planted&&!past.Planted,"platform interval");
            for(int j=1;j<=6;j++){
                var m=Moth.Rest(f);m.X=(f.X+f.R)*16;
                for(int t=0;t<j;t++)Swing.Advance(ref m,f,to,s,Pad.East);
                Swing.Advance(ref m,f,to,s,Pad.Jump);
                Check((m.Vy>0)==(j<=5),"edge grace");
            }
            var run=new Route();
            run.Act(Pad.Go);run.Toggle();for(int j=0;j<100;j++)run.Act(Pad.East);
            Check(run.Total==0&&run.Actor.Clock==0,"pause");run.Toggle();
            for(int j=0;j<480;j++)run.Act(0);
            Check(run.Mode==ScreenMode.Dew&&run.Lost==1&&run.Actor.Error==Failure.TooLate,"timeout");
            run.Act(Pad.Retry);Check(run.Actor.Clock==0&&run.Restarts==1,"retry");
        }
        void Progress(){
            Parade p=new Parade();
            int landed=0,pulls=0,trim=0;
            while(!p.Finished){
                p.Next();var run=p.Game;
                Check(run.Lost==0&&run.Restarts==0&&run.Mode!=ScreenMode.Dew,"complete trace");
                if(run.Pollen>landed){
                    int n=landed++;
                    Check(run.Pollen==landed&&run.Actor.Planted&&run.Actor.Spent&&run.Actor.Charged,"one seed");
                    Check(p.Index==Script.Entry[n]+Script.Steps[n].Finish,"arrival time");
                    pulls+=run.Actor.Pulls;trim+=run.Actor.Trims;
                }
            }
            Check(landed==18&&p.Index==2135&&p.Game.Total==1539&&p.Game.Mode==ScreenMode.Grove,"parade");
            Check(pulls==266&&trim==156,"tension");
            p.Game.Act(Pad.Idle);p.Game.Act(Pad.Go);
            Check(p.Game.Mode==ScreenMode.Run&&p.Game.Pollen==0&&p.Game.Total==0,"reopen");
            p.Move(1115);Check(p.Game.Page==3&&p.Game.Step==1&&p.Game.Pollen==10,"bookmark");
            p.Game.Act(Pad.Idle);p.Game.Act(Pad.Retry);
            Check(p.Game.Step==1&&p.Game.Pollen==10,"checkpoint");
            p.Game.Act(Pad.Again);
            Check(p.Game.Step==0&&p.Game.Page==3&&p.Game.Pollen==9,"grove reset");
        }
        void Atlas(){
            for(int n=0;n<18;n++){
                var g=new Glass(n/3,n%3);var s=g.Map.Links[g.Leg];
                Check(g.Animal.Planted&&g.Done,"standard cut");
                for(int d=Glass.First;d<=Glass.Last;d++){
                    g.Choose(d);var end=g.Animal;
                    bool pass=Should(n,d);
                    Check(end.Planted==pass,"golden interval "+n+" / "+d);
                    Check(end.Error==Failure.None?end.Planted:!end.Planted,"terminal");
                    if(pass)good++;else miss++;
                    // Exercise the interactive state machine independently of the laboratory trace.
                    Route live=new Route();live.Open(n/3,n%3);
                    for(int t=1;t<=end.Clock;t++){
                        var frame=g.Flight[t];
                        Pad k=g.Plan.At(t,d);
                        Check(((k^g.Plan.At(t,g.Plan.Release))&~Pad.Hook)==0,"single control");
                        live.Act(k);var l=live.Actor;
                        Check(l.X==frame.X&&l.Y==frame.Y&&l.Vx==frame.Vx&&l.Vy==frame.Vy&&l.Pulls==frame.Pulls&&l.Knot==frame.Knot,"route vs lab");
                        Check(frame.X>=64&&frame.X<=9520&&frame.Y<16*222,"play area");
                        if(frame.Bound)Check(Swing.Distance(frame,s,t)<=frame.Cord+1,"rope limit");
                        if(frame.Charged)Check(frame.Touched&&frame.Knot>0,"charged by tension");
                        states++;
                    }
                    Check(live.Actor.Error==end.Error&&live.Actor.Planted==pass,"end state");
                }
            }
            Check(good==347&&miss==787,"sweep totals");
        }
        void Witness(){
            var lens=new Glass(5,1);
            int[] keys={28,29,30,55,56,57,58};
            int[] xs={6195,6494,7386,7111,6362,6127,5917};
            int[] clock={60,63,72,121,116,116,121};
            for(int i=0;i<keys.Length;i++){
                var m=lens.Outcome[keys[i]];
                Check(m.Clock==clock[i]&&m.X==xs[i],"moonwell witness");
            }
            Check(lens.Outcome[28].Error==Failure.NoSwing&&lens.Outcome[29].Pulls==1&&lens.Outcome[30].Error==Failure.Water,"isolated pass");
            lens.Read(0,0);
            lens.Choose(36);lens.Seek(37);var x=lens.Animal;
            lens.Choose(37);lens.Seek(37);var y=lens.Animal;
            Check(x.X==2240&&x.Y==1121&&x.Vy==-59&&!x.Touched,"early release");
            Check(y.X==2239&&y.Y==1123&&y.Vy==7&&y.Charged&&y.Taut,"catch");
            lens.Play();for(int i=0;i<200;i++)lens.Go();
            Check(lens.Done&&lens.Animal.Planted&&lens.Pause,"replay");
        }
    }
}
