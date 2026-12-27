using System;
using UnityEngine;

namespace Tidedial
{
    public sealed partial class Ink
    {
        void Rail(Ledge p,int tick,bool home,bool rescued,bool bright)
        {
            int axis=p.Axis(tick),h=p.Half,r=p.Radius/8;
            bool warning=p.Warn(tick);
            int edge=home?(bright?Pearl:Milk):p.Tidal?(warning?Rose:Lilac):p.Travel!=0?Cyan:Gold;
            int plate=home?(bright?Gold:Silver):p.Tidal?(warning?Cherry:0x9c65bd):p.Travel!=0?Aqua:0xbf6747;
            int baseColor=home?Mid:p.Tidal?0x572e64:p.Travel!=0?Water:Brown;
            if(p.Travel!=0){
                Bow(p.At,Math.Abs(p.Travel)+h,r-9,Mid);
                for(int side=-1;side<=1;side+=2){
                    int a=p.At+side*(Math.Abs(p.Travel)+h);
                    Gem(X(a,r-9),Y(a,r-9),2,Water);
                    Gem(X(a,r-9),Y(a,r-9),1,Cyan);
                }
            }
            if(p.Open(tick)){
                for(int band=-7;band<=1;band++)Bow(axis,h+6,r+band,Deep);
                for(int band=-6;band<=-1;band++)Bow(axis,h,r+band,baseColor);
                Bow(axis,h,r-4,plate);Bow(axis,h,r-3,plate);Bow(axis,h,r-1,edge);
                Bow(axis,h,r,warning&&(tick/3)%2==0?Pearl:edge);
                for(int a=axis-h+17;a<axis+h-9;a+=29)Ray(a,r-6,r-3,baseColor);
                if(p.Tidal){
                    int remaining=100-p.Phase(tick);
                    Bow(axis-h+h*remaining/100,h*remaining/100,r-6,warning?Rose:Silver);
                }
                for(int side=-1;side<=1;side+=2){
                    int a=axis+side*h;
                    Gem(X(a,r-3),Y(a,r-3),3,Deep);Gem(X(a,r-3),Y(a,r-3),2,plate);
                    Dot(X(a,r-3),Y(a,r-3),Milk);
                }
            }else{
                for(int i=-h;i<h;i+=28)Bow(axis+i,6,r,0xbd85af);
                Bow(axis-h+h*(p.Phase(tick)-100)/44,h*(p.Phase(tick)-100)/44,r-5,0x715482);
                Gem(X(axis,r-4),Y(axis,r-4),1,Lilac);
            }
            if(home){
                int a=axis;
                Ray(a,r+1,r+16,Deep);
                int u=X(a,r+12),v=Y(a,r+12);
                Stroke(u-1,v-4,u-1,v+5,Milk);
                for(int j=0;j<4;j++)Band(u,v-4+j,8-j*2,bright?Cyan:Sunset);
                if(bright)Spark(u+2,v-7,3,Pearl);
                Gem(X(a,r-9),Y(a,r-9),3,Milk);Gem(X(a,r-9),Y(a,r-9),2,bright?Gold:Aqua);
            }else if(p.Light>0){
                int u=X(axis,r+10),v=Y(axis,r+10);
                if(rescued){
                    Gem(X(axis,r-4),Y(axis,r-4),4,Deep);
                    Gem(X(axis,r-4),Y(axis,r-4),3,Cyan);
                    Gem(X(axis,r-4),Y(axis,r-4),1,Milk);
                }else{
                    if(p.Open(tick)){
                        int gl=(tick/10+p.Light)%3;
                        Gem(u,v,8+gl,0x51334a);Gem(u,v,7,0x86434a);
                        Gem(u,v,6,Sunset);Gem(u,v,5,Gold);
                        Gem(u,v,3,Pearl);Gem(u,v,1,Milk);
                        if(gl%2==0)Spark(u+5,v-5,2,Milk);
                        Band(u-1,v-7,3,Milk);Dot(u,v+8,Gold);
                    }else{
                        Gem(u,v,4,0x6e4f79);Gem(u,v,3,Deep);Gem(u,v,1,Lilac);
                    }
                }
            }
        }
        void Threat(Urchin u,int tick){
            int a=u.At(tick),r=u.R/8;
            for(int i=1;i<=9;i++){
                int mark=a-u.Speed*i*2;
                Dot(X(mark,r),Y(mark,r),i%2==0?Cherry:Rose);
            }
            int x=X(a,r),y=Y(a,r);
            Disk(x,y,8,Brown);
            for(int k=0;k<8;k++){
                int spoke=Circle.Wrap(k*360+tick*12);
                int px=(int)(sx[spoke]*8),py=(int)(sy[spoke]*8);
                Stroke(x,y,x+px,y+py,Rose);
                Dot(x+px,y+py,Milk);
            }
            Disk(x,y,6,Cherry);Halo(x,y,6,Rose);Disk(x,y,5,Deep);
            Block(x-3,y-2,2,3,Gold);Block(x+2,y-2,2,3,Gold);
            Band(x-1,y+2,3,Rose);
        }
        // Local coordinates follow the rotating ground normal, even at six o'clock.
        void Mote(int a,int r,int side,int height,int c){
            int n=Circle.Wrap(a);
            int dx=(int)Math.Round(sx[n]*(r+height)-sy[n]*side);
            int dy=(int)Math.Round(sy[n]*(r+height)+sx[n]*side);
            Dot(CX+dx,CY+dy,c);
        }
        static readonly string[] Hare={
            "   ww   ww    ",
            "   wpw  wpw   ",
            "    wpw wpw   ",
            "    www www   ",
            "    wwwwwww   ",
            "   wwwwwwwww  ",
            "  wwwwwwwbww  ",
            "  wwwwwwwbwww ",
            "  swwwwwwwww  ",
            "   ssswwwss   ",
            "    rrrrrrr   ",
            "   yyybbby    ",
            "   ybyyyyww   ",
            " wwyyybbby    ",
            " wsbyyyyyb    ",
            "    ss  ss    ",
            "   www  www   "
        };
        void Keeper(Pose p,bool reverse){
            int a=p.Angle,r=(p.Foot+4)/8,sign=p.Sign;
            int u=X(a,r+7),v=Y(a,r+7);
            if(p.Lost>0){
                int range=3+(42-p.Lost)/2;
                for(int k=0;k<12;k++){
                    int turn=Circle.Wrap(k*240+p.Tick*4);
                    int q=u+(int)(sx[turn]*range),w=v+(int)(sy[turn]*range);
                    if(p.Lost>=10)Gem(q,w,k%2==0?1:2,k%3==0?Gold:Rose);else Dot(q,w,Silver);
                }
                return;
            }
            if(p.Flash>0)for(int k=0;k<6;k++){
                int o=Circle.Wrap(k*480+p.Flash*6),t=22-p.Flash;
                Spark(u+(int)(sx[o]*(9+t)),v+(int)(sy[o]*(9+t)),p.Flash/8,Gold);
            }
            for(int i=0;i<12;i++){
                int h=5+(int)Math.Round(Math.Sin(i*0.58+p.Tick*0.31)*1.25)+i/5;
                Mote(a,r,(-3-i)*sign,h,Cherry);Mote(a,r,(-3-i)*sign,h+1,Rose);
            }
            int wobble=p.Pier>=0&&p.Spin!=0?(p.Tick/4)%2:0;
            for(int pass=0;pass<=1;pass++)for(int j=0;j<Hare.Length;j++){
                for(int i=0;i<Hare[j].Length;i++){
                    char t=Hare[j][i];if(t==' ')continue;
                    int dx=(i-6)*sign,dy=17-j;
                    if(j<15)dy+=wobble;
                    if(j>=15&&p.Pier>=0)dx+=(wobble==0?0:i<7?1:-1)*sign;
                    if(j<=3&&p.Spin!=0)dx-=sign*(4-j)/2;
                    if(pass==0){
                        Mote(a,r,dx+1,dy,Deep);Mote(a,r,dx-1,dy,Deep);
                        Mote(a,r,dx,dy-1,Deep);Mote(a,r,dx,dy+1,Deep);
                    }else{
                        int c=t=='w'?Milk:t=='b'?Deep:t=='p'?Rose:t=='s'?Silver:t=='y'?Aqua:Rose;
                        if(reverse&&t=='w')c=Lilac;Mote(a,r,dx,dy,c);
                    }
                }
            }
        }
        void Wake(Clockwork clock){
            int start=Math.Min(clock.Buffered,clock.Reversing?70:17);
            for(int i=start;i>1;i-=2){
                Pose w=clock.Past(i);
                if(w.Lost>0||w.Pier>=0)continue;
                int r=w.Foot/8+5,x=X(w.Angle,r),y=Y(w.Angle,r);
                int tone=clock.Reversing?Lilac:Cyan;
                Gem(x,y,i<=6?1:0,Blend(Deep,tone,214-170*i/start));
            }
        }
        public Color32[] Print(Clockwork clock,int anim,bool demo,Pad input,int index=0,bool frozen=false,bool slow=false){
            Dial chart=clock.Chart;Pose hero=clock.Actor;
            if(cached!=clock.Level){
                Case(clock.Level);Array.Copy(ink,paper,paper.Length);cached=clock.Level;
            }
            Array.Copy(paper,ink,ink.Length);
            bool complete=hero.Mask==chart.All;
            int time=clock.Paused?hero.Tick:clock.Running?hero.Tick:anim;
            Heart(time,complete,clock.Reversing);
            foreach(var ledge in chart.Piers)
                Rail(ledge,hero.Tick,ledge==chart.Piers[0],(hero.Mask&ledge.Light)!=0,complete);
            foreach(var foe in chart.Foes)Threat(foe,hero.Tick);
            Wake(clock);
            Keeper(hero,clock.Reversing);
            Cards(clock,anim,demo,input,index,frozen,slow);
            return ink;
        }
    }
}
