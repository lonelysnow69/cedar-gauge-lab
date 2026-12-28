using System;
namespace Vervain
{
    [Flags] public enum Pad : byte { Idle=0,West=1,East=2,Jump=4,Hook=8,Trim=16,Go=32,Retry=64,Again=128 }
    public enum ScreenMode : byte { Seed, Run, Dew, Bloom, Grove }
    public enum Failure : byte { None, Water, NoPollen, NoSwing, TooLate, Attached }
    public readonly struct Flower
    {
        public readonly int X,Y,R,Slip,Period,Offset;
        public Flower(int x,int y,int half=27,int slip=0,int period=132,int offset=0){
            X=x;Y=y;R=half;Slip=slip;Period=period;Offset=offset;
            if(period<60||period%4!=0||half<14)throw new ArgumentOutOfRangeException();
        }
        public int Center(int t){return X+Vec.Sway(t,Slip,Period,Offset);}
    }
    public readonly struct Stem
    {
        public readonly int X,Y,Length,BudX,BudY,Radius,Slide,Cycle,Shift,Wind;
        public Stem(int x,int y,int cord,int seedX,int seedY,int radius=19,int slide=0,int cycle=168,int shift=0,int wind=0){
            X=x;Y=y;Length=cord;BudX=seedX;BudY=seedY;Radius=radius;Slide=slide;Cycle=cycle;Shift=shift;Wind=wind;
        }
        public int Tip(int t){return X+Vec.Sway(t,Slide,Cycle,Shift);}
    }
    public static class Vec
    {
        public const int Q=16;
        public static int Sway(int tick,int width,int period,int phase){
            int m=(tick+phase)%period;
            return -width+4*width*Math.Min(m,period-m)/period;
        }
        public static int Clamp(int a,int lo,int hi){return Math.Max(lo,Math.Min(hi,a));}
        public static long Len2(int dx,int dy){return (long)dx*dx+(long)dy*dy;}
        public static int Length(int dx,int dy){
            long sq=Len2(dx,dy);int r=(int)Math.Sqrt(sq);
            while((long)r*r>sq)r--;
            while((long)(r+1)*(r+1)<=sq)r++;
            return r;
        }
    }
    public sealed class Bed
    {
        public readonly string Title;
        public readonly Flower[] Platforms;
        public readonly Stem[] Links;
        public Bed(string label,Flower[] p,Stem[] s){
            Title=label;Platforms=p;Links=s;
            if(p.Length!=s.Length+1)throw new ArgumentException();
        }
    }
}
