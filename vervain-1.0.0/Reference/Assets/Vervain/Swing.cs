using System;
namespace Vervain
{
    public struct Moth
    {
        public int X,Y,Vx,Vy,Cord,Clock,Pulls,Trims,Hand,Grace,Buffer,Look,Knot;
        public bool Ground,Bound,Touched,Charged,Planted,Spent,Taut;
        public Failure Error;
        public Pad Prior;
        public static Moth Rest(Flower p){
            return new Moth{X=p.X*16,Y=p.Y*16,Ground=true,Look=1,Grace=5};
        }
    }
    public static class Swing
    {
        public const int Gravity=4,Hop=89,Reach=138,Limit=480;
        const int Q=Vec.Q;
        static int Approach(int now,int end,int pace){
            return now<end?Math.Min(now+pace,end):Math.Max(now-pace,end);
        }
        public static int Distance(Moth a,Stem s,int tick){
            return Vec.Length(a.X-s.Tip(tick)*Q,a.Y-s.Y*Q);
        }
        public static bool Can(Moth a,Stem s,int tick){
            return !a.Ground&&!a.Spent && a.Y<(s.Y-3)*Q && Distance(a,s,tick)<=Reach*Q;
        }
        static void Rope(ref Moth a,Stem s,Pad pad){
            int cx=s.Tip(a.Clock)*Q,cy=s.Y*Q;
            int dx=a.X-cx,dy=a.Y-cy;
            int length=Vec.Length(dx,dy);
            if(a.Cord>s.Length*Q)a.Cord=Math.Max(s.Length*Q,a.Cord-28);
            if((pad&Pad.Trim)!=0 && a.Cord>56*Q){a.Cord=Math.Max(56*Q,a.Cord-20);a.Trims++;}
            if(length<=a.Cord)return;
            a.Taut=true;a.Pulls++;a.Touched=true;
            // Remove outward relative velocity, retaining the component tangent to the arc.
            int carrier=cx-s.Tip(a.Clock-1)*Q;
            long n=(long)(a.Vx-carrier)*dx+(long)a.Vy*dy;
            if(n>0){
                long d2=Vec.Len2(dx,dy);
                a.Vx-=(int)(n*dx/d2);a.Vy-=(int)(n*dy/d2);
            }
            a.X=cx+dx*a.Cord/length;
            a.Y=cy+dy*a.Cord/length;
        }
        public static void Advance(ref Moth a,Flower from,Flower to,Stem s,Pad pad){
            if(a.Error!=Failure.None||a.Planted)return;
            a.Clock++;a.Taut=false;
            Pad tap=pad&~a.Prior;a.Prior=pad;
            if((tap&Pad.Jump)!=0)a.Buffer=6;
            if(a.Ground)a.Grace=6;
            int dir=((pad&Pad.East)!=0?1:0)-((pad&Pad.West)!=0?1:0);
            if(dir!=0)a.Look=dir;
            if(a.Ground)a.Vx=Approach(a.Vx,dir*45,dir==0?10:8);
            else {
                if(dir!=0){
                    if(dir*a.Vx<55)a.Vx+=dir*3;
                }else a.Vx=Approach(a.Vx,0,1);
                a.Vx=Vec.Clamp(a.Vx+s.Wind,-109,109);
            }
            if(a.Buffer>0&&a.Grace>0){
                a.Vy=Hop;a.Ground=false;a.Buffer=0;a.Grace=0;
            }
            if(a.Grace>0)a.Grace--;
            if(a.Buffer>0)a.Buffer--;
            if((pad&Pad.Jump)==0&&a.Vy>38&&!a.Touched&&!a.Bound)a.Vy=38;
            if(a.Bound&&(pad&Pad.Hook)==0){a.Bound=false;a.Spent=true;}
            if(!a.Bound&&(pad&Pad.Hook)!=0&&Can(a,s,a.Clock)){
                a.Bound=true;a.Hand=a.Clock;
                a.Cord=Distance(a,s,a.Clock);
            }
            int old=a.Y;
            a.X+=a.Vx;
            if(a.Ground && Math.Abs(a.X-from.X*Q)>from.R*Q)a.Ground=false;
            if(!a.Ground){
                a.Vy=Math.Max(-118,a.Vy-Gravity);a.Y+=a.Vy;
                if(a.Bound)Rope(ref a,s,pad);
                if(a.Touched && !a.Charged && Vec.Len2(a.X-s.BudX*Q,a.Y+9*Q-s.BudY*Q)<=Vec.Len2(s.Radius*Q,0)){
                    a.Charged=true;a.Knot=a.Clock;
                }
                if(a.Vy<=0){
                    if(old>=to.Y*Q && a.Y<=to.Y*Q && Math.Abs(a.X-to.X*Q)<=to.R*Q){
                        a.Y=to.Y*Q;a.Vx=a.Vy=0;a.Ground=true;a.Bound=false;
                        if(!a.Touched)a.Error=Failure.NoSwing;
                        else if(!a.Charged)a.Error=Failure.NoPollen;
                        else if(!a.Spent)a.Error=Failure.Attached;
                        else a.Planted=true;
                    }else if(old>=from.Y*Q && a.Y<=from.Y*Q && Math.Abs(a.X-from.X*Q)<=from.R*Q){
                        a.Y=from.Y*Q;a.Ground=true;a.Vy=0;a.Bound=false;
                        a.Touched=a.Charged=a.Spent=false;a.Grace=5;
                    }
                }
            }
            if(a.X<4*Q||a.X>595*Q){a.X=Vec.Clamp(a.X,4*Q,595*Q);a.Vx=0;}
            if(a.Y<0)a.Error=Failure.Water;
            if(a.Clock>=Limit&&!a.Planted&&a.Error==Failure.None)a.Error=Failure.TooLate;
        }
    }
}
