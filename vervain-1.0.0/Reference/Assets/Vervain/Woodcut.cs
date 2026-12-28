using UnityEngine;
using System;

namespace Vervain
{
#if UNITY_6000_0_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    public sealed partial class Woodcut
    {
        public const int Width=600,Height=360;
        const int Coal=0x10282f,Black=0x101f2a,Leaf=0x236256,Fern=0x54af77,
            Lily=0xf8f0ce,Sun=0xffc951,Lemon=0xfef695,Sand=0xe8a15e,
            Red=0xe45239,Blue=0x78e3d1,Muted=0x8eafa0,Dim=0x294749,River=270;
        readonly Color32[] ink=new Color32[Width*Height];
        readonly Color32[] behind=new Color32[Width*Height];
        int cached=-1;
        static Color32 Paint(int c){return new Color32((byte)(c>>16),(byte)(c>>8),(byte)c,255);}
        static int Shade(int a,int b,int n,int size){
            int k=size-n;
            return (((a>>16)*k+(b>>16)*n)/size<<16)|
                ((((a>>8)&255)*k+((b>>8)&255)*n)/size<<8)|
                (((a&255)*k+(b&255)*n)/size);
        }
        static int R(int t){
            unchecked{uint x=(uint)(t+81)*0xd168aaadU;x=(x^(x>>15))*0x2c1b3c6dU;return (int)((x^(x>>13))&0x7fffffff);}
        }
        void D(int x,int y,int c){
            if((uint)x<Width&&(uint)y<Height)ink[(Height-y-1)*Width+x]=Paint(c);
        }
        void Bar(int x,int y,int w,int h,int c){
            int ax=Math.Max(0,x),bx=Math.Min(Width,x+w),by=Math.Min(Height,y+h);
            Color32 col=Paint(c);
            for(int j=Math.Max(y,0);j<by;j++){
                int z=(Height-1-j)*Width;
                for(int i=ax;i<bx;i++)ink[z+i]=col;
            }
        }
        void Oval(int x,int y,int rx,int ry,int c){
            if(ry<1){Bar(x-rx,y,2*rx+1,1,c);return;}
            for(int j=-ry;j<=ry;j++){
                int span=(int)Math.Sqrt((double)rx*rx*(ry*ry-j*j)/(ry*ry));
                Bar(x-span,y+j,span*2+1,1,c);
            }
        }
        void Stroke(int x,int y,int u,int v,int c,int width=1){
            int steps=Math.Max(1,Math.Max(Math.Abs(u-x),Math.Abs(v-y)));
            for(int i=0;i<=steps;i++){
                int xx=x+(u-x)*i/steps,yy=y+(v-y)*i/steps;
                if(width==1)D(xx,yy,c);else Bar(xx-width/2,yy-width/2,width,width,c);
            }
        }
        void Star(int x,int y,int r,int c){
            for(int k=-r;k<=r;k++){
                int w=r-Math.Abs(k);Bar(x-w,y+k,w*2+1,1,c);
            }
        }
        void Tile(int x,int y,int w,int h,int bg,int edge){
            Bar(x+3,y,w-6,h,edge);Bar(x,y+3,w,h-6,edge);Bar(x+1,y+1,w-2,h-2,edge);
            Bar(x+3,y+1,w-6,h-2,bg);Bar(x+1,y+3,w-2,h-6,bg);Bar(x+2,y+2,w-4,h-4,bg);
        }
        const string Letters="ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789+.-/:!?<>";
        // 4 by 6 cut type. Each hex nibble describes one horizontal row.
        static readonly string[] Forms={
            "699f99","e9e99e","788887","e9999e","f8e88f","f8e888","788b97",
            "99f999","e4444e","711196","9aca99","88888f","9ff999","9dbb99",
            "699996","e99e88","6999b7","e99ea9","78611e","f22222","999996",
            "999966","999ff9","996699","996222","f1248f",
            "69bd96","262227","69168f","e1611e","99f111","f8e11e","68e996","f11244","696996","699716",
            "044e40","000066","000f00","112488","060060","444404","692404","024842","084248"
        };
        static int Len(string s,int z=1){return (5*s.Length-1)*z;}
        void Write(int x,int y,string s,int col,int z=1){
            foreach(char c in s){
                int k=Letters.IndexOf(c);
                if(k>=0)for(int row=0;row<6;row++){
                    int n=Forms[k][row];n-=n>=97?87:48;
                    for(int b=0;b<4;b++)if((n&(8>>b))!=0)Bar(x+z*b,y+z*row,z,z,col);
                }
                x+=5*z;
            }
        }
        void Head(int x,int y,string s,int col,int z=1){Write(x-Len(s,z)/2,y,s,col,z);}
        void End(int x,int y,string s,int col){Write(x-Len(s),y,s,col);}
    }
}
