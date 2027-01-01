// COILWAKE / Loading plan. Coordinates are integer pixels, y increases downwards.
using System;
namespace Coilwake
{
    public struct P : IEquatable<P>
    {
        public int x,y;
        public P(int x,int y){this.x=x;this.y=y;}
        public static P operator +(P a,P b)=>new P(a.x+b.x,a.y+b.y);
        public static P operator -(P a,P b)=>new P(a.x-b.x,a.y-b.y);
        public static P operator *(P a,int b)=>new P(a.x*b,a.y*b);
        public int Sqr=>x*x+y*y;
        public bool Zero=>x==0&&y==0;
        public bool Equals(P b)=>x==b.x&&y==b.y;
        public bool Near(P b,int r)=>(this-b).Sqr<=r*r;
        public static int Sign(int a)=>a>0?1:a<0?-1:0;
        public static int Div(int x,int n)=>x<0?-((-x+n/2)/n):(x+n/2)/n;
        public P Slice(int f,int n)=>new P(Div(x*f,n),Div(y*f,n));
        public P Speed(int v)
        {
            if(Zero)return default;
            // Nearest integer component of v * vector / length. No floating point in the sim.
            int d=Sqr;
            return new P(Scale(x*v,d),Scale(y*v,d));
        }
        static int Scale(int a,int d)
        {
            if(a==0)return 0;
            long limit=4L*a*a;
            int lo=0,hi=32;
            while(lo<hi){
                int m=(lo+hi)>>1,k=2*m+1;
                if((long)k*k*d<=limit)lo=m+1;else hi=m;
            }
            return Sign(a)*lo;
        }
        public override string ToString()=>x+","+y;
    }
    public struct Box
    {
        public int x,y,w,h;
        public Box(int x,int y,int w,int h){this.x=x;this.y=y;this.w=w;this.h=h;}
        public bool Touch(P a,int r)
        {
            int u=Math.Max(x-a.x,Math.Max(0,a.x-x-w));
            int v=Math.Max(y-a.y,Math.Max(0,a.y-y-h));
            return u*u+v*v<=r*r;
        }
    }
    public struct Keys
    {
        public P move,aim;
        public int bits;
        public const int Fire=1, Recall=2, Dash=4, Assist=8;
        public Keys(int x,int y,int ax,int ay,int f){move=new P(x,y);aim=new P(ax,ay);bits=f;}
        public bool Has(int f)=>(bits&f)!=0;
        public override string ToString()=>move+","+aim+","+bits;
    }
    public enum Kind { Lookout, Brace, Rail, Relay, Engine }
    public struct Foe
    {
        public Kind kind;
        public P root,pos,track,target;
        public int hp,max,alarm,period,tint,age,glint,active,volleys;
        public int Radius=>kind==Kind.Engine?27:kind==Kind.Lookout?13:15;
        public bool Armored=>kind==Kind.Brace||kind==Kind.Engine;
        public Foe(Kind k,int x,int y,int life,int start,int period,int dx=0,int dy=0)
        {
            kind=k;root=pos=new P(x,y);track=new P(dx,dy);target=new P(128,218);
            hp=max=life;alarm=start;this.period=period;tint=age=glint=active=volleys=0;
        }
    }
    public sealed class Cargo
    {
        public const int Left=36,Right=732,Top=54,Bottom=382;
        public const int Hull=11, Disc=8, Shot=5, Clock=60, Phases=24;
        public const int Capacity=3, Run=5;
        public static readonly string[] Banner={"","POSTMARK","THE SIDING","CROSSWIND","BLIND TURN","TRUNK LINE"};
        public readonly Box[] blocks;
        public readonly Foe[] roster;
        public readonly P origin;
        public readonly int id;
        public Cargo(int stage)
        {
            id=stage;origin=new P(118,218);
            switch(stage){
                case 1:
                    blocks=new[]{new Box(315,92,50,58),new Box(315,286,50,58)};
                    roster=new[]{new Foe(Kind.Lookout,506,111,4,126,138),new Foe(Kind.Lookout,506,325,4,184,138),
                                 new Foe(Kind.Brace,597,218,6,225,168)};
                    break;
                case 2:
                    origin=new P(153,307);
                    blocks=new[]{new Box(223,173,57,105),new Box(373,54,57,114),
                                 new Box(458,264,43,118),new Box(554,177,60,47)};
                    roster=new[]{new Foe(Kind.Lookout,119,107,5,97,105),new Foe(Kind.Brace,343,226,8,156,140),
                                 new Foe(Kind.Rail,493,106,5,175,86,178),new Foe(Kind.Brace,641,314,8,120,125)};
                    break;
                case 3:
                    origin=new P(384,218);
                    blocks=new[]{new Box(197,132,53,56),new Box(518,248,53,56),new Box(324,282,57,46),new Box(387,108,57,46)};
                    roster=new[]{new Foe(Kind.Rail,112,90,6,73,96,0,255),new Foe(Kind.Rail,658,347,6,92,91,0,-255),
                                 new Foe(Kind.Lookout,287,90,5,110,120),new Foe(Kind.Lookout,481,346,5,139,120),
                                 new Foe(Kind.Brace,246,266,10,160,124),new Foe(Kind.Brace,522,170,10,176,124)};
                    break;
                case 4:
                    origin=new P(106,114);
                    blocks=new[]{new Box(36,210,133,37),new Box(246,107,49,176),new Box(395,218,43,164),
                                 new Box(467,54,51,102),new Box(566,233,83,43)};
                    roster=new[]{new Foe(Kind.Brace,102,323,8,132,122),new Foe(Kind.Rail,351,106,6,102,82,0,191),
                                 new Foe(Kind.Lookout,585,104,6,75,92),new Foe(Kind.Brace,490,293,10,170,120),
                                 new Foe(Kind.Rail,676,93,7,192,91,0,225),new Foe(Kind.Rail,216,333,6,144,100,121)};
                    break;
                case 5:
                    blocks=new[]{new Box(202,132,63,49),new Box(202,255,63,49),
                                 new Box(411,92,41,67),new Box(411,277,41,67),new Box(525,191,29,54)};
                    roster=new[]{new Foe(Kind.Engine,627,218,48,122,112),
                                 new Foe(Kind.Relay,341,113,10,80,106),new Foe(Kind.Relay,341,323,10,119,106),
                                 new Foe(Kind.Rail,494,96,6,169,96,161),new Foe(Kind.Rail,655,340,6,207,96,-161)};
                    break;
                default:throw new ArgumentOutOfRangeException(nameof(stage));
            }
        }
        public bool Stone(P a,int r)
        {
            if(a.x-r<Left||a.x+r>Right||a.y-r<Top||a.y+r>Bottom)return true;
            for(int i=0;i<blocks.Length;i++)if(blocks[i].Touch(a,r))return true;
            return false;
        }
    }
}
