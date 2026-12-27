using System;
namespace Moonfold
{
    public sealed partial class Theatre
    {
        static bool In(float x,float y,float u,float v,float w,float h)
            =>Math.Abs(x-u)<=w/2 && Math.Abs(y-v)<=h/2;
        public static Key Hit(Director d,float x,float y)
        {
            bool At(float u,float v,float w,float h)=>In(x,y,u,v,w,h);
            if(x<0||x>=W||y<0||y>=H)return Key.None;
            if(d.Help)return At(640,650,233,46)?Key.Help:Key.None;
            if(d.Screen==Page.Marquee||d.Screen==Page.Curtain)
            {
                if(At(640,731,263,55))return Key.Enter;
                if(At(371,731,196,43))return Key.Cards;
                if(At(909,731,209,43))return Key.Help;
                if(At(138,733,130,52))return Key.Show;
                if(At(1146,733,140,52))return Key.Audio;
            }
            if(d.Screen==Page.Cards)
            {
                for(int j=0;j<8;j++)if(At(298+j%4*228,293+j/4*217,205,197))return Key.First+j;
                if(At(640,731,256,48))return Key.Enter;
                if(At(364,731,232,44))return Key.Back;
                if(At(916,731,232,44))return Key.Show;
            }
            if(!d.Playing)return Key.None;
            if(At(160,642,162,40))return Key.Flat;
            if(At(1120,642,160,40))return Key.Audio;
            for(int j=0;j<7;j++)if(At(640+(j-3)*169,731,148,43))return DockKey(d,j);
            if(d.Paused&&!d.Watch||d.Act.Win||d.Act.Out)return At(640,447,330,48)?Key.Enter:Key.None;
            if(d.Watch)return Key.None;
            for(int j=0;j<5;j++){
                float a=x-PadX(j),b=y-PadY(j);
                if(a*a+b*b<=26*26)return (Key)j;
            }
            return Key.None;
        }
    }
}
