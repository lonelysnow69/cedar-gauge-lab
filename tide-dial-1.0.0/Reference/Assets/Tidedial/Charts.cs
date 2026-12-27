using System;

namespace Tidedial
{
    // Angles in eighths of a degree. Noon = 0, clockwise positive.
    public static class Circle
    {
        public const int Lap=2880;
        public static int Wrap(int a){a%=Lap;return a<0?a+Lap:a;}
        public static int Delta(int a,int b){
            return Wrap(a-b+1440)-1440;
        }
        public static int Between(int a,int b){return Math.Abs(Delta(a,b));}
    }
    public sealed class Ledge
    {
        public readonly int At,Radius,Half,Light,Travel,Offset;
        public readonly bool Tidal;
        public Ledge(int deg,int r,int half,int light=0,int travel=0,int offset=0,bool tidal=false)
        {
            At=deg*8;Radius=r*8;Half=half*8;Light=light;Travel=travel*8;
            Offset=offset;Tidal=tidal;
        }
        public int Axis(int time){
            int t=(time+Offset)%192;
            return Circle.Wrap(At+Travel*(48-Math.Abs(t-96))/48);
        }
        public int Phase(int time){return (time+Offset)%144;}
        public bool Open(int time){return !Tidal||Phase(time)<100;}
        public bool Warn(int time){return Tidal&&Phase(time)>=76&&Phase(time)<100;}
        public bool Carries(int t,int a){return Open(t)&&Circle.Between(a,Axis(t))<=Half;}
    }
    public sealed class Urchin
    {
        public readonly int R,Initial,Speed;
        public Urchin(int px,int deg,int speed){R=px*8;Initial=deg*8;Speed=speed;}
        public int At(int t){return Circle.Wrap(Initial+Speed*(t%Circle.Lap));}
        public bool Hit(int t,int angle,int foot){
            return Circle.Between(At(t),angle)<=6*8 && foot<=R+5*8 && foot+11*8>=R-5*8;
        }
    }
    public sealed class Dial
    {
        public readonly string Title,Hint;
        public readonly Ledge[] Piers;
        public readonly Urchin[] Foes;
        public readonly int All,Heading;
        public Dial(string title,string hint,int heading,Ledge[] piers,params Urchin[] enemies)
        {
            Piers=piers;Title=title;Hint=hint;Foes=enemies;Heading=heading;
            int mask=0;
            foreach(var a in piers){
                if((a.Light&mask)!=0||a.Half<8||a.Radius>94*8)throw new ArgumentException(title);
                mask|=a.Light;
            }
            All=mask;
        }
        public static int Count(int x){int n=0;while(x>0){n++;x&=x-1;}return n;}
    }
    // The fixed catalogue is shared. All changing values are held by each Clockwork.
#if UNITY_6000_6_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    public static class Charts
    {
        // The first platform is home. Other lights can be reached in any order.
        public static readonly Dial[] Atlas={
            new Dial("NEW MOON","HOLD SPACE TO CLIMB",1,new[]{
                new Ledge(0,54,24),
                new Ledge(54,74,20,1),
                new Ledge(110,94,21),
                new Ledge(175,74,20,2),
                new Ledge(242,54,23),
                new Ledge(299,74,21,4)
            }),
            new Dial("SEA GLASS","RIDE THE BLUE RAILS",1,new[]{
                new Ledge(342,54,19),
                new Ledge(35,74,17,1,10,60),
                new Ledge(93,94,18,2),
                new Ledge(161,74,18,0,13,30),
                new Ledge(225,54,19,4),
                new Ledge(282,74,17,8,-10,96)
            }),
            new Dial("EBB STAR","DOTTED RAILS VANISH",-1,new[]{
                new Ledge(32,54,18),
                new Ledge(337,74,16,1,0,18,true),
                new Ledge(283,94,18,2),
                new Ledge(220,74,14,0,7,140),
                new Ledge(158,54,18,4,0,20,true),
                new Ledge(103,74,16,8),
                new Ledge(61,94,12,0,0,113,true)
            }),
            new Dial("RED ORBIT","CLEAR THE RED MINES",1,new[]{
                new Ledge(283,54,16),
                new Ledge(335,74,17,1,-8,89),
                new Ledge(32,94,14,2),
                new Ledge(96,74,14,4,0,11,true),
                new Ledge(154,94,16,8,10,98),
                new Ledge(218,74,17,16)
            },new Urchin(80,116,-5)),
            new Dial("HIGH TIDE","RETURN TO THE BELL",-1,new[]{
                new Ledge(180,54,15),
                new Ledge(127,74,15,1,9,19),
                new Ledge(71,94,13,2,0,131,true),
                new Ledge(14,74,14,4,10,92),
                new Ledge(322,94,13,8),
                new Ledge(265,74,14,16,0,76,true),
                new Ledge(222,54,12,32,6,42)
            },new Urchin(82,230,6),new Urchin(100,280,-4))
        };
        public static int TotalLights(){
            int n=0;foreach(var chart in Atlas)n+=Dial.Count(chart.All);return n;
        }
    }
}
