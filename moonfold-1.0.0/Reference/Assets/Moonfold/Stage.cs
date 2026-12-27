// Moonfold / pure stage model. Integer tiles are numbered from the back left.
using System;

namespace Moonfold
{
    public enum Cue { North, East, South, West, Rest }
    public enum Fold { Mirror, Clockwise, Opposite }

    [Flags]
    public enum Beat
    {
        None=0, FoxWall=1, HareWall=2, Shut=4, Gap=8, Meet=16, Exchange=32,
        Follow=64, Tear=128, Light=256, GateEntry=512, Upright=1024
    }

    public readonly struct Pose : IEquatable<Pose>
    {
        public readonly int Fox, Hare, Tape, Dark, Gone;
        public Pose(int f,int h,int q,int dark,int gone)
        { Fox=f;Hare=h;Tape=q;Dark=dark;Gone=gone; }
        public bool On(int k){return k==Fox || k==Hare;}
        public bool Equals(Pose p){return Fox==p.Fox && Hare==p.Hare && Dark==p.Dark && Tape==p.Tape && Gone==p.Gone;}
        public override bool Equals(object obj){return obj is Pose && Equals((Pose)obj);}
        public override int GetHashCode(){return ((((Fox*64+Hare)*125+Tape)*16+Dark)*16+Gone);}
        public override string ToString(){return Fox+","+Hare+","+Tape+","+Dark+","+Gone;}
    }

    public sealed class Stage
    {
        public const string Legend="URDL.";
        public readonly string Title, Tip, Map;
        public readonly int Width, Height, Delay, Limit, TargetF, TargetH, Plate, Gate, Stars;
        public readonly Fold Rule;
        public readonly Pose Start;
        readonly int[,] edges;
        readonly int[] stars,paper;
        readonly int pushFactor;

        public Stage(string name,int delay,Fold fold,int limit,string map,string tip)
        {
            string[] rows=map.Split('/');
            Width=rows[0].Length;Height=rows.Length;
            if(Width<1||Width>8||Height>8||delay<1||delay>3||limit<1||limit>60||(uint)fold>2)
                throw new ArgumentException("stage dimensions, echo, or limit");
            foreach(string row in rows)if(row.Length!=Width)throw new ArgumentException("short row");
            Delay=delay;Rule=fold;Limit=limit;Title=name;Tip=tip;
            Map=string.Join("",rows);
            foreach(char c in "ABabpg")
                if((Map.IndexOf(c)<0 && c!='p' && c!='g')||Map.IndexOf(c)!=Map.LastIndexOf(c))
                    throw new ArgumentException("duplicate or absent "+c);
            TargetF=Map.IndexOf('a');TargetH=Map.IndexOf('b');Plate=Map.IndexOf('p');Gate=Map.IndexOf('g');
            if((Plate<0)!=(Gate<0))throw new ArgumentException("plate and gate are a pair");
            pushFactor=Delay==1?1:Delay==2?5:25;
            edges=new int[Map.Length,5];stars=new int[Map.Length];paper=new int[Map.Length];
            int nextStar=1,nextPaper=1;
            for(int i=0;i<Map.Length;i++)
            {
                if("ABabpg~*._".IndexOf(Map[i])<0)throw new ArgumentException("unknown cell");
                // Reject the fifth item before shifting. Checking only after the loop can wrap to zero.
                if((Map[i]=='*'&&nextStar>=16)||(Map[i]=='~'&&nextPaper>=16))
                    throw new ArgumentException("up to four tears and four stars");
                if(Map[i]=='*'){stars[i]=nextStar;nextStar*=2;Stars++;}
                if(Map[i]=='~'){paper[i]=nextPaper;nextPaper*=2;}
                for(int j=0;j<5;j++)
                {
                    int x=i%Width+(j==1?1:j==3?-1:0),y=i/Width+(j==2?1:j==0?-1:0);
                    int k=x+y*Width;
                    edges[i,j]=x>=0&&y>=0&&x<Width&&y<Height&&Map[k]!='_'?k:i;
                }
            }
            Start=new Pose(Map.IndexOf('A'),Map.IndexOf('B'),5*pushFactor-1,nextStar-1,0);
        }
        public static Cue Parse(char c)
        {
            int i=Legend.IndexOf(c);
            if(i<0)throw new ArgumentException("bad cue "+c);
            return (Cue)i;
        }
        public static int Bits(int x){int n=0;while(x!=0){x&=x-1;n++;}return n;}
        public bool Won(Pose s){return s.Fox==TargetF && s.Hare==TargetH && s.Dark==0;}
        public bool Open(Pose s){return s.On(Plate);}
        public bool Star(Pose s,int k){return (stars[k]&s.Dark)!=0;}
        public bool Hole(Pose s,int k){return (paper[k]&s.Gone)!=0;}
        public Cue Turn(Cue c)
        {
            if(c==Cue.Rest)return c;
            if(Rule==Fold.Mirror)return (Cue)((4-(int)c)&3);
            return (Cue)(((int)c+(Rule==Fold.Clockwise?1:2))&3);
        }
        public Cue Old(Pose s,int position=0)
        {
            if(position<0||position>=Delay)throw new ArgumentOutOfRangeException("position");
            return (Cue)((s.Tape/(position==0?1:position==1?5:25))%5);
        }
        public string Strip(Pose s)
        {
            string q="";
            for(int i=0;i<Delay;i++)q+=Legend[(int)Old(s,i)];
            return q;
        }
        int Intent(Pose before,int i,Cue c,Beat wall,ref Beat note)
        {
            if(c==Cue.Rest)return i;
            int k=edges[i,(int)c];
            if(k==i){note|=wall;return i;}
            if(k==Gate&&!Open(before)){note|=Beat.Shut;return i;}
            if(Hole(before,k)){note|=Beat.Gap;return i;}
            return k;
        }
        public Pose Step(Pose before,Cue key,out Beat note)
        {
            if((uint)key>=5)throw new ArgumentOutOfRangeException("key");
            int f=before.Fox,h=before.Hare;
            note=Beat.None;
            // Both intentions observe the old plate. No actor gets priority.
            int a=Intent(before,f,key,Beat.FoxWall,ref note);
            int b=Intent(before,h,Turn((Cue)(before.Tape%5)),Beat.HareWall,ref note);
            if(a==b||a==h&&b==f)
            {
                note|=a==b?Beat.Meet:Beat.Exchange;a=f;b=h;
            }
            else if(a==h||b==f)note|=Beat.Follow;
            int gone=before.Gone;
            if(f!=a && f!=b)gone|=paper[f];
            if(h!=a && h!=b)gone|=paper[h];
            int dark=before.Dark & ~(stars[a]|stars[b]);
            if(gone!=before.Gone)note|=Beat.Tear;
            if(dark!=before.Dark)note|=Beat.Light;
            if(a==Gate&&a!=f || b==Gate&&b!=h)note|=Beat.GateEntry;
            if(a==Plate||b==Plate)note|=Beat.Upright;
            // Even a blocked cue enters the strip. Lowest base-five digit goes first.
            return new Pose(a,b,before.Tape/5+pushFactor*(int)key,dark,gone);
        }
    }
}
