using System;

namespace Tidedial
{
    [Flags]
    public enum Pad { None=0, CCW=1, CW=2, Jump=4, Dive=8, Back=16, Reset=32, Pause=64, Start=128 }

    // Only the local physical state is rewindable. Totals live in Clockwork.
    public struct Pose
    {
        public int Tick,Angle,Spin,Foot,Lift,Pier,Grace,Buffer,Mask,Lost,Sign,Flash,Trail;
        public Pad Last;
        public bool Home;
        public static Pose New(Dial c,int tick=0,int lights=0){
            return new Pose{Tick=tick,Angle=c.Piers[0].Axis(tick),Foot=c.Piers[0].Radius,
                Mask=lights,Pier=0,Sign=c.Heading,Grace=5};
        }
    }

    public static class Motion
    {
        public const int SafeWindow=5,Early=6,Respawn=42;
        static int Approach(int speed,int limit,int rate){
            int delta=limit-speed;
            return speed+Math.Min(rate,Math.Max(-rate,delta));
        }
        public static void Move(Dial c,ref Pose s,Pad input)
        {
            if(s.Home)return;
            bool jump=(input&Pad.Jump)!=0&&(s.Last&Pad.Jump)==0;
            s.Last=input;
            s.Tick++;
            if(s.Lost>0){
                if(--s.Lost==0){
                    s=Pose.New(c,s.Tick,s.Mask);
                    s.Last=input;
                }
                return;
            }
            if(s.Flash>0)s.Flash--;
            if(s.Trail>0)s.Trail--;
            if(s.Pier>=0){
                Ledge p=c.Piers[s.Pier];
                int shift=Circle.Delta(p.Axis(s.Tick),p.Axis(s.Tick-1));
                s.Angle=Circle.Wrap(s.Angle+shift);
                if(!p.Open(s.Tick))s.Pier=-1;
                s.Grace=SafeWindow+1;
            }
            int direction=((input&Pad.CW)!=0?1:0)-((input&Pad.CCW)!=0?1:0);
            if(direction!=0)s.Sign=direction;
            s.Spin=Approach(s.Spin,direction*16,direction==0?4:3);
            if(jump)s.Buffer=Early;
            if(s.Buffer>0&&(s.Pier>=0||s.Grace>0)){
                s.Pier=-1;s.Lift=32;s.Grace=s.Buffer=0;s.Trail=10;
            }
            if(s.Buffer>0)s.Buffer--;
            s.Angle=Circle.Wrap(s.Angle+s.Spin);
            if(s.Pier>=0&&!c.Piers[s.Pier].Carries(s.Tick,s.Angle))s.Pier=-1;
            if(s.Pier<0){
                if(s.Grace>0)s.Grace--;
                if((input&Pad.Jump)==0&&s.Lift>13)s.Lift=13;
                if((input&Pad.Dive)!=0&&s.Lift<1)s.Lift=Math.Min(s.Lift,-28);
                s.Lift=Math.Max(-44,s.Lift-2);
                int r=s.Foot+s.Lift,landing=-1;
                if(s.Lift<=0)for(int i=0;i<c.Piers.Length;i++){
                    Ledge p=c.Piers[i];
                    if(s.Foot>=p.Radius&&r<=p.Radius&&p.Carries(s.Tick,s.Angle)
                       &&(landing<0||p.Radius>c.Piers[landing].Radius))landing=i;
                }
                if(landing>=0){
                    s.Foot=c.Piers[landing].Radius;s.Lift=0;s.Pier=landing;s.Grace=SafeWindow;
                }else s.Foot=r;
            }
            bool hit=s.Foot<=29*8;
            foreach(var foe in c.Foes)if(foe.Hit(s.Tick,s.Angle,s.Foot))hit=true;
            if(hit){
                s.Lost=Respawn;s.Spin=s.Lift=s.Buffer=s.Grace=0;s.Pier=-1;
                return;
            }
            if(s.Pier<0)return;
            var deck=c.Piers[s.Pier];
            if(Circle.Between(s.Angle,deck.Axis(s.Tick))<=10*8){
                int light=deck.Light;
                if((light&~s.Mask)!=0){
                    s.Mask|=light;s.Flash=22;
                }
                if(s.Pier==0&&s.Mask==c.All)s.Home=true;
            }
        }
    }
}
