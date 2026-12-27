using System;
using System.Collections.Generic;

namespace Tidedial
{
    public sealed class Judge
    {
        int checks;
        void Require(bool good,string message){
            checks++;
            if(!good)throw new InvalidOperationException("Tide dial / "+message);
        }
        static Pose On(int level,int pier,int tick=0){
            Dial d=Charts.Atlas[level];
            return new Pose{Pier=pier,Foot=d.Piers[pier].Radius,Angle=d.Piers[pier].Axis(tick),Tick=tick,Sign=1,Grace=5};
        }
        static int Hop(int hold){
            Pose p=On(0,0);int high=p.Foot;
            for(int i=0;i<45;i++){
                Motion.Move(Charts.Atlas[0],ref p,i<hold?Pad.Jump:Pad.None);
                high=Math.Max(high,p.Foot);
            }
            return high-54*8;
        }
        static Clockwork ReplayTo(int n){
            var r=new Clockwork();for(int i=0;i<n;i++)r.Step(Tape.Sequence[i]);return r;
        }
        void Unit()
        {
            Require(Charts.Atlas.Length==5&&Charts.TotalLights()==22,"atlas");
            Require(Circle.Wrap(-1)==2879&&Circle.Wrap(2885)==5&&Circle.Between(2872,8)==16,"wrap");
            Require(Circle.Delta(0,2874)==6&&Circle.Delta(2874,0)==-6,"short crossing");
            Require(Hop(1)==66&&Hop(40)==240,"heights");
            var home=Charts.Atlas[0];
            var p=On(0,0);
            Motion.Move(home,ref p,Pad.None);
            Require(!p.Home,"unlit return");
            p.Mask=home.All;Motion.Move(home,ref p,Pad.None);
            Require(p.Home,"lit return");
            p=On(0,1);p.Angle+=80;
            Motion.Move(home,ref p,Pad.None);Require(p.Mask==1,"lamp edge");
            Motion.Move(home,ref p,Pad.None);Require(p.Mask==1&&p.Flash==21,"no duplicate");
            p=On(0,1);p.Angle+=81;
            Motion.Move(home,ref p,Pad.None);Require(p.Mask==0,"lamp range");
            p=On(0,1);p.Foot--;p.Pier=-1;p.Lift=22;
            Motion.Move(home,ref p,Pad.Jump);
            Require(p.Foot>74*8&&p.Mask==0&&p.Pier<0,"outward crossing");
            for(int delay=0;delay<=5;delay++){
                p=On(0,0);p.Angle=home.Piers[0].Half;p.Spin=16;
                Motion.Move(home,ref p,Pad.CW);
                Require(p.Pier<0&&p.Grace==5,"grace begins");
                for(int i=0;i<delay;i++)Motion.Move(home,ref p,Pad.None);
                Motion.Move(home,ref p,Pad.Jump);
                Require((p.Lift>0)==(delay<5),"grace deadline "+delay);
            }
            p=On(0,0);p.Foot+=5;p.Pier=-1;p.Grace=0;
            Motion.Move(home,ref p,Pad.Jump);Motion.Move(home,ref p,Pad.Jump);
            Require(p.Pier==0&&p.Buffer>0,"pre-press");
            Motion.Move(home,ref p,Pad.Jump);Require(p.Pier<0&&p.Lift==30,"buffer fires");
            Motion.Move(home,ref p,Pad.None);Motion.Move(home,ref p,Pad.Jump);
            Require(p.Lift==9,"no double jump");
            p=On(0,2);p.Pier=-1;p.Lift=0;p.Foot+=80;
            Motion.Move(home,ref p,Pad.Dive);Require(p.Lift==-30,"dive");
            p=On(1,1,4);var moving=Charts.Atlas[1];
            for(int i=0;i<18;i++){
                Motion.Move(moving,ref p,Pad.None);
                Require(p.Angle==moving.Piers[1].Axis(p.Tick)&&p.Pier==1,"ride");
            }
            var tidal=Charts.Atlas[2];var plank=tidal.Piers[1];
            Require(plank.Open(81)&&plank.Warn(81)&&!plank.Open(82)&&!plank.Open(125)&&plank.Open(126),"100 / 44");
            p=On(2,1,81);Motion.Move(tidal,ref p,Pad.None);
            Require(p.Pier<0&&p.Foot<74*8,"tide falls");
            var red=Charts.Atlas[3];var foe=red.Foes[0];
            Require(foe.Hit(3,foe.At(3)+48,foe.R+40)&&!foe.Hit(3,foe.At(3)+49,foe.R+40),"hazard angles");
            Require(!foe.Hit(3,foe.At(3),foe.R+41),"clear by height");
            p=On(3,0);p.Mask=7;p.Pier=-1;p.Angle=foe.At(1);p.Foot=foe.R;
            Motion.Move(red,ref p,Pad.None);
            Require(p.Lost==42,"mine contact");
            for(int i=0;i<42;i++)Motion.Move(red,ref p,Pad.None);
            Require(p.Lost==0&&p.Mask==7&&p.Pier==0&&p.Tick==43,"respawn with lights");
            var a=ReplayTo(29);var b=ReplayTo(30);
            Require(a.Lit==0&&b.Lit==1&&b.Actor.Angle==427&&b.Actor.Foot==592,"first light");
            b.Step(Pad.Back);
            Require(b.Actor.Equals(a.Actor)&&b.Cost==1&&b.Age==31&&b.Lit==0,"undo landing");
            b.Step(Tape.Sequence[29]);
            Require(b.Lit==1&&b.Drain==1&&b.Age==32&&b.Actor.Angle==427,"redo landing");
            for(int i=0;i<12;i++)b.Step(Pad.Back);
            b.Step(Pad.None);
            Require(b.Actor.Angle!=ReplayTo(19).Actor.Angle&&b.Cost==13,"new branch");
            a=ReplayTo(121);a.Step(Pad.Pause);int age=a.Age;Pose fixedA=a.Actor;
            for(int i=0;i<240;i++)a.Step(Pad.Back|Pad.CCW);
            Require(a.Paused&&a.Actor.Equals(fixedA)&&a.Age==age&&a.Cost==0,"pause");
            a.Step(Pad.Pause);Require(!a.Paused,"resume");
            a.Step(Pad.Reset);
            Require(a.Actor.Tick==0&&a.Lit==0&&a.Restarts==1&&a.Buffered==0,"reset");
            var bank=new Clockwork();bank.Step(Pad.Start);
            for(int i=0;i<219;i++)bank.Step(Pad.None);
            Require(bank.Buffered==180,"buffer cap");
            for(int i=0;i<180;i++)bank.Step(Pad.Back);
            Require(bank.Actor.Tick==40&&bank.Drain==180&&bank.Credit==0&&bank.Age==400,"credit exhausted");
            bank.Step(Pad.Back);Require(bank.Actor.Tick==41&&!bank.Reversing,"cannot rewind forever");
            a=new Clockwork();
            for(int i=0;i<100&&a.Falls==0;i++)a.Step(Pad.CW);
            Require(a.Falls==1&&a.Actor.Lost==42,"core fall");
            a.Step(Pad.Back);Require(a.Actor.Lost==0&&a.Falls==1&&a.Drain==1,"rewound failure counted");
            b=ReplayTo(849);Require(b.Level==3&&b.Actor.Tick==88&&b.Actor.Pier==3&&b.Lit==14,"last live tick");
            b.Step(Tape.Sequence[849]);Require(b.Actor.Pier<0&&b.Actor.Grace==5,"tide at tick 89");
            b.Step(Pad.Back);Require(b.Actor.Pier==3&&b.Actor.Tick==88&&b.Credit==179,"rewind tide");
            b=ReplayTo(1184);Require(b.Lit==22&&!b.Finished,"must return to bell");
            var viewer=new Projector();
            for(int i=0;i<5;i++){
                viewer.Mark(i+1);
                Require(viewer.Model.Level==i&&viewer.Frozen&&viewer.Model.Falls==0,"bookmark "+(i+1));
            }
            viewer.Mark(4);viewer.Step();
            Require(viewer.Index==849&&viewer.Model.Actor.Pier==3,"freeze");
            viewer.Seek(viewer.Index+1);
            Require(viewer.Index==850&&viewer.Model.Actor.Pier<0&&viewer.Model.Lit==14,"one frame later");
            viewer.Seek(viewer.Index-1);
            Require(viewer.Model.Actor.Equals(ReplayTo(849).Actor)&&viewer.Model.Cost==0,"seek by replay");
            viewer.Seek(-1);Require(viewer.Index==0&&!viewer.Model.Running,"clamp begin");
            viewer.Seek(1500);Require(viewer.Index==1208&&viewer.Model.Finished,"clamp end");
        }
        public string Verify()
        {
            checks=0;Unit();int boundary=checks;
            var a=new Clockwork();var stamps=new List<int>();
            var levels=new List<int>();var gains=new List<int>();
            int dives=0,bells=0;int[] local={192,193,214,189,204};
            for(int i=0;i<Tape.Sequence.Length;i++){
                int count=a.Lit;bool home=a.Actor.Home;
                Pad pad=Tape.Sequence[i];a.Step(pad);
                Require(a.Falls==0&&a.Lit>=count&&a.Cost==0&&a.Restarts==0,"frame "+(i+1));
                if((pad&Pad.Dive)!=0)dives++;
                if(a.Lit>count)gains.Add(i+1);
                if(a.Actor.Home&&!home){
                    Require(a.Actor.Tick==local[a.Level]&&a.Actor.Mask==a.Chart.All,"home "+a.Level);
                    stamps.Add(i+1);levels.Add(a.Lit);bells++;
                }
            }
            string times=string.Join(",",stamps.ConvertAll(n=>n.ToString()).ToArray());
            string totals=string.Join(",",levels.ConvertAll(n=>n.ToString()).ToArray());
            Require(times=="192,439,707,950,1208"&&totals=="3,7,11,16,22","bell times");
            Require(a.Finished&&a.Age==992&&a.Forward==992&&a.Lit==22&&bells==5&&gains.Count==22,"completion");
            a.Step(Pad.Start);Require(!a.Finished&&a.Level==0&&a.Age==0&&a.Lit==0,"restart");
            return "pass checks="+checks+" isolated="+boundary+" frames="+Tape.Sequence.Length+
                " steps=992 lights="+totals+" bells="+times+" dives="+dives+" falls=0";
        }
    }
}
