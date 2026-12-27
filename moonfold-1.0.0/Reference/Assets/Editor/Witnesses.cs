using System;
namespace Moonfold
{
    public sealed partial class Book
    {
        void Invalid(Action run)
        {
            bool fault=false;
            try{run();}catch(ArgumentException){fault=true;}
            Need(fault,"malformed input must fail");
        }
        void Witnesses()
        {
            var m=new Stage("LOOP",1,Fold.Mirror,6,"AB~pg*ab","");
            Invalid(()=>Stage.Parse('x'));
            Invalid(()=>new Stage("BAD",0,Fold.Mirror,9,"ABab",""));
            Invalid(()=>new Stage("BAD",1,Fold.Mirror,9,"ABag",""));
            Invalid(()=>new Stage("BAD",1,Fold.Mirror,9,"AAbBap",""));
            Invalid(()=>new Stage("BAD",1,Fold.Mirror,9,"ABa/b.",""));
            Invalid(()=>new Stage("BAD",1,Fold.Mirror,9,"ABa/b?.",""));
            Invalid(()=>new Stage("BAD",1,Fold.Mirror,9,"ABa/bp.",""));
            Invalid(()=>new Stage("BAD",1,Fold.Mirror,9,"ABab..../********/********/********/********",""));
            Invalid(()=>new Stage("BAD",1,Fold.Mirror,9,"ABab..../~~~~~~~~/~~~~~~~~/~~~~~~~~/~~~~~~~~",""));
            var full=new Stage("FULL",1,Fold.Mirror,9,"ABab****/~~~~....","");
            Need(full.Start.Dark==15&&full.Stars==4&&full.Start.Gone==0,"four stars and tears allowed");
            Invalid(()=>m.Step(m.Start,(Cue)5,out _));
            Invalid(()=>m.Old(m.Start,1));
            Need(m.Start.Equals(new Pose(0,1,4,1,0)),"initial strip");
            Pose a=m.Step(m.Start,Cue.East,out Beat f);
            Need(a.Equals(new Pose(0,1,1,1,0))&&f==Beat.Meet,"stationary block and queued key");
            Pose swap=m.Step(a,Cue.East,out f);
            Need(swap.Equals(a)&&f==Beat.Exchange,"swap");
            a=m.Step(new Pose(1,3,1,1,0),Cue.East,out f);
            Need(a.Equals(new Pose(1,3,1,1,0))&&f==(Beat.Meet|Beat.Upright),"convergence on plate");
            a=m.Step(new Pose(1,2,3,1,0),Cue.East,out f);
            Need(a.Equals(new Pose(2,3,1,1,0))&&f==(Beat.Follow|Beat.Upright),"following preserves paper");
            a=m.Step(a,Cue.West,out f);
            Need(a.Equals(new Pose(1,2,3,1,0))&&f==Beat.Follow,"handover back");
            a=m.Step(a,Cue.Rest,out f);
            Need(a.Gone==1&&a.Hare==3,"last occupant leaves");
            a=m.Step(a,Cue.East,out f);
            Need(a.Fox==1&&(f&Beat.Gap)!=0,"gap stays a gap");
            a=m.Step(new Pose(2,5,1,0,0),Cue.East,out f);
            Need(a.Equals(new Pose(3,5,1,0,1))&&f==(Beat.Shut|Beat.Tear|Beat.Upright),"no early gate");
            a=m.Step(a,Cue.East,out f);
            Need(a.Fox==3&&a.Hare==5&&f==(Beat.Meet|Beat.Upright),"both want gate");
            a=m.Step(new Pose(3,5,1,0,0),Cue.West,out f);
            Need(a.Equals(new Pose(2,4,3,0,0))&&f==Beat.GateEntry&&!m.Open(a),"last moment entry");
            a=m.Step(a,Cue.West,out f);
            Need(a.Equals(new Pose(1,5,3,0,1))&&f==Beat.Tear,"leave closed gate");
            a=m.Step(new Pose(4,6,4,1,0),Cue.East,out f);
            Need(a.Dark==0&&f==Beat.Light,"star once");
            a=m.Step(a,Cue.Rest,out f);Need(a.Dark==0&&(f&Beat.Light)==0,"star stays lit");
            Need(!m.Won(new Pose(6,7,1,1,0))&&!m.Won(new Pose(7,6,1,0,0))&&m.Won(new Pose(6,7,1,0,0)),"two seals and stars");
            Stage h=Programmes.Acts[0];var a1=new Rehearsal(h);
            foreach(char c in "......URUU")a1.Push(Stage.Parse(c));
            Need(a1.Win&&!a1.Out&&a1.BeatNo==10,"win on final allowed cue");
            var zero=new Route(h,a1.Now,0,1);
            Need(zero.Found&&!zero.Cut&&zero.Count==1&&zero.Word==""&&zero.Size==1,"terminal root");
            var late=new Route(h,h.Start,0,1);
            Need(!late.Found&&!late.Cut&&late.Size==1,"exhausted beat budget");
            Need(new Route(h,h.Start,10,1).Cut,"bounded search");
            Need(Programmes.Acts[3].Turn(Cue.West)==Cue.North&&Programmes.Acts[6].Turn(Cue.North)==Cue.South,"rotation");
            var q=new Rehearsal(Programmes.Acts[2]);
            foreach(char c in "DRUR")q.Push(Stage.Parse(c));
            Need(q.Now.Hare==9&&q.Now.Fox==5&&q.Last==(Beat.GateEntry|Beat.Upright|Beat.FoxWall),"second blocked cue echoed");
            var u=new Rehearsal(Programmes.Acts[2]);
            foreach(char c in "D.UR")u.Push(Stage.Parse(c));
            Need(u.Now.Hare==10&&u.Now.Fox==5&&u.Now.Tape==q.Now.Tape,"same poses on third, different fourth");
        }
        void Modes()
        {
            var d=new Director();
            d.Handle(Key.Cards);d.Handle(Key.West);
            Need(d.Choice==7,"card wrap");
            d.Handle(Key.South);Need(d.Choice==3,"card column");
            d.Handle(Key.Enter);Need(d.Index==3&&d.Playing,"choose act");
            d.Handle(Key.First);d.Handle(Key.Help);d.Handle(Key.East);d.Advance();
            Need(d.Help&&d.Act.BeatNo==0&&d.Tick==0,"help shields");
            d.Handle(Key.Help);
            d.Handle(Key.Hint);Need(d.Guided&&d.Guide==0&&d.Act.BeatNo==0,"hint");
            foreach(char c in optimal[0])d.Handle((Key)Stage.Parse(c));
            Need(d.Act.Win&&d.Best[0]==0,"practice does not set record");
            d.Handle(Key.Restart);Need(!d.Guided,"clean retry");
            for(int i=0;i<8;i++)
            {
                d.Handle(Key.First+i);d.Handle(Key.Show);d.Handle(Key.Single);
                Need(d.Paused&&d.Act.BeatNo==1,"paused preview");
                for(int j=0;j<90;j++)d.Advance();
                Need(d.Act.BeatNo==1,"pause stable");
                d.Handle(Key.Pause);
                for(int k=0;k<1200;k++)d.Advance();
                Need(d.Act.Win&&d.Act.Score==optimal[i]&&d.Best[i]==0,"show only");
                d.Handle(Key.Enter);Need(!d.Watch&&d.Act.BeatNo==0,"return live");
                d.Handle(Key.Show);d.Handle(Key.Single);d.Handle(Key.Enter);
                Need(!d.Watch&&!d.Guided&&!d.Paused&&d.Index==i&&d.Act.BeatNo==0&&d.Best[i]==0,
                    "single step to live play");
            }
            d.Handle(Key.First);
            for(int i=0;i<8;i++)
            {
                foreach(char c in optimal[i])d.Handle((Key)Stage.Parse(c));
                Need(d.Act.Win&&d.Best[i]==Programmes.Gold[i],"manual score");
                d.Handle(Key.Enter);
            }
            Need(d.Count==8&&d.Screen==Page.Curtain&&d.Perfect==8,"curtain call");
            d.Handle(Key.Enter);d.Handle(Key.Rest);
            Need(d.Act.BeatNo==1&&d.Best[7]>0,"replay retention");
            for(int i=1;i<=8;i++)
            {
                float peak=0;foreach(float v in Foil.Sample((CueSound)i))peak=Math.Max(peak,Math.Abs(v));
                Need(peak>0&&peak<=1,"bounded nonempty paper noise");
            }
        }
    }
}
