using UnityEngine;
using System;
using System.Collections.Generic;
namespace Coilwake
{
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public sealed partial class Press
    {
        public const int W=768,H=432;
        const int Ink=0x10192b, Night=0x192740, Steel=0x354968, Tone=0x64859a, Blue=0x86bcd0,
            Sea=0x167f94, Cyan=0x26e3ed, Ice=0xb4ffff, CyanD=0x0982a2, Cobalt=0x2646a4,
            Red=0xff4355, Ash=0x93244a, Orange=0xff7629, Rust=0xb24824, Mustard=0xe99522,
            Sun=0xffce39, Butter=0xffed94, Chalk=0xfff8d9, Snow=0xffffff, Green=0xa3f478;
        Color32[] page=new Color32[W*H],back;
        int site=-1;
        public Color32[] Surface=>page;
        static Color32 Paint(int c)=>new Color32((byte)(c>>16),(byte)(c>>8),(byte)c,255);
        static int Mix(int a,int b,int n,int d=100){
            n=Math.Min(d,Math.Max(0,n));int k=d-n;
            return (((a>>16)*k+(b>>16)*n)/d<<16)
                 | (((a>>8&255)*k+(b>>8&255)*n)/d<<8)
                 | ((a&255)*k+(b&255)*n)/d;
        }
        static int Grain(int x){
            unchecked{uint t=0x371b434dU*(uint)(x+12345);t=(t^(t>>17))*0xc0314513U;return (int)((t^(t>>11))&0x7fffffff);}
        }
        static P Spin(int i,int r){
            double a=(i%360)*Math.PI/180;
            return new P((int)Math.Round(Math.Cos(a)*r),(int)Math.Round(Math.Sin(a)*r));
        }
        static P At(P p,int deg,int r)=>p+Spin(deg,r);
        void Dot(int x,int y,int c){
            if((uint)x<W&&(uint)y<H)page[(H-1-y)*W+x]=Paint(c);
        }
        void Dot(P a,int c)=>Dot(a.x,a.y,c);
        void Rect(int x,int y,int w,int h,int c){
            int r=Math.Min(W,x+w),b=Math.Min(H,y+h);var q=Paint(c);
            int first=Math.Max(0,x);
            if(first>=r)return;
            for(int j=Math.Max(0,y);j<b;j++){
                int o=(H-1-j)*W;
                for(int i=o+first;i<o+r;i++)page[i]=q;
            }
        }
        void Boxed(int x,int y,int w,int h,int c){
            Rect(x,y,w,1,c);Rect(x,y+h-1,w,1,c);
            Rect(x,y,1,h,c);Rect(x+w-1,y,1,h,c);
        }
        void Bevel(int x,int y,int w,int h,int cut,int c){
            for(int j=0;j<h;j++){
                int pad=Math.Max(0,cut-Math.Min(j,h-j-1));Rect(x+pad,y+j,w-2*pad,1,c);
            }
        }
        void Line(int x,int y,int X,int Y,int c,int size=1){
            int dx=Math.Abs(X-x),dy=-Math.Abs(Y-y),ix=x<X?1:-1,iy=y<Y?1:-1,e=dx+dy;
            for(;;){
                if(size==1)Dot(x,y,c);else Rect(x-size/2,y-size/2,size,size,c);
                if(x==X&&y==Y)return;
                int a=2*e;if(a>=dy){e+=dy;x+=ix;}if(a<=dx){e+=dx;y+=iy;}
            }
        }
        void Line(P a,P b,int c,int s=1)=>Line(a.x,a.y,b.x,b.y,c,s);
        void Dash(P a,P b,int c,int on=4,int cycle=9,int phase=0,int size=1){
            P r=b-a;int len=Math.Max(Math.Abs(r.x),Math.Abs(r.y));
            for(int i=0;i<len;i++){
                if((i+phase)%cycle>=on)continue;
                P p=a+r.Slice(i,len);
                if(size<=1)Dot(p,c);else Rect(p.x-size/2,p.y-size/2,size,size,c);
            }
        }
        void Oval(int x,int y,int w,int h,int c){
            for(int j=-h;j<=h;j++){
                int i=(int)Math.Round(w*Math.Sqrt(Math.Max(0,1.0-(double)j*j/(h*h+.15))));
                Rect(x-i,y+j,2*i+1,1,c);
            }
        }
        void Disk(P p,int r,int c)=>Oval(p.x,p.y,r,r,c);
        void Hoop(P p,int r,int c,int thickness=1){
            if(r<=0)return;
            int rr=r*r,inner=Math.Max(0,r-thickness);inner*=inner;
            for(int i=-r;i<=r;i++){
                int end=(int)Math.Sqrt(rr-i*i);int min=i*i<=inner?(int)Math.Sqrt(inner-i*i)+1:0;
                if(min==0)Rect(p.x-end,p.y+i,end*2+1,1,c);
                else{Rect(p.x-end,p.y+i,end-min+1,1,c);Rect(p.x+min,p.y+i,end-min+1,1,c);}
            }
        }
        void Arc(P p,int r,int from,int len,int c,int size=1){
            P a=At(p,from,r);
            for(int j=3;j<len+3;j+=3){
                P b=At(p,from+Math.Min(j,len),r);Line(a,b,c,size);a=b;
            }
        }
        void Poly(int c,params P[] pts){
            int bottom=0,top=H;
            for(int i=0;i<pts.Length;i++){top=Math.Min(top,pts[i].y);bottom=Math.Max(bottom,pts[i].y);}
            for(int y=Math.Max(0,top);y<=Math.Min(H-1,bottom);y++){
                int l=W,r=-1;
                for(int i=0;i<pts.Length;i++){
                    P a=pts[i],b=pts[(i+1)%pts.Length];
                    if(a.y>b.y){P tmp=a;a=b;b=tmp;}
                    if(y<a.y||y>b.y||a.y==b.y)continue;
                    int x=a.x+P.Div((b.x-a.x)*(y-a.y),b.y-a.y);
                    l=Math.Min(l,x);r=Math.Max(r,x);
                }
                if(l<=r)Rect(l,y,r-l+1,1,c);
            }
        }
        void Kite(P p,int r,int c)=>Poly(c,p+new P(-r,0),p+new P(0,-r),p+new P(r,0),p+new P(0,r));
        void Cross(P p,int n,int c){
            Rect(p.x-n,p.y,n*2+1,1,c);Rect(p.x,p.y-n,1,n*2+1,c);
        }
        void Star(P p,int s,int c){
            Cross(p,s,c);Kite(p,Math.Max(1,s/3),c);
        }
        void Tip(P p,int deg,int size,int c){
            Poly(c,At(p,deg,size),At(p,deg+128,size),At(p,deg-128,size));
        }
        // Each pair encodes a five bit scanline. Uppercase hand-set depot stencil.
        static readonly Dictionary<char,byte[]> glyphs=Cut();
        static Dictionary<char,byte[]> Cut(){
            var d=new Dictionary<char,byte[]>();
            foreach(string token in new[]{
                "A0e11111f111111","B1e11111e11111e","C0f10101010100f","D1e11111111111e",
                "E1f10101e10101f","F1f10101e101010","G0f10101711110f","H1111111f111111",
                "I0e04040404040e","J0702020212120c","K11121418141211","L1010101010101f",
                "M111b1515111111","N11191513111111","O0e11111111110e","P1e11111e101010",
                "Q0e11111115120d","R1e11111e141211","S0f10100e01011e","T1f040404040404",
                "U1111111111110e","V11111111110a04","W11111115151b11","X11110a040a1111",
                "Y1111110a040404","Z1f01020408101f","00e11131519110e","1040c040404040e",
                "21e01010e10101f","31e01010e01011e","402060a121f0202","51f101e0101011e",
                "60e10101e11110e","71f010204080808","80e11110e11110e","90e11110f01010e",
                ",00000000000604",".00000000000606","/01010204081010","-0000001f000000",":00040400040400",
                "+0004041f040400","[0e08080808080e","]0e02020202020e",">00100804081000",
                "<00010204020100","!04040404040004","?0e110102040004","=00001f001f0000",
                "%19190204081313","|04040404040404","#0a0a1f0a1f0a0a","'04040800000000"
            }){
                var rows=new byte[7];
                for(int i=0;i<7;i++)rows[i]=Convert.ToByte(token.Substring(1+2*i,2),16);
                d.Add(token[0],rows);
            }
            return d;
        }
        static int Width(string s,int z=1)=>Math.Max(0,6*s.Length-1)*z;
        void Txt(int x,int y,string s,int c,int z=1,int slant=0){
            foreach(char ch in s){
                if(glyphs.TryGetValue(ch,out var lines)){
                    for(int i=0;i<7;i++)for(int k=0;k<5;k++)
                        if((lines[i]&(16>>k))!=0)Rect(x+k*z+(6-i)*slant,y+i*z,z,z,c);
                }
                x+=6*z;
            }
        }
        void Right(int r,int y,string s,int c,int z=1)=>Txt(r-Width(s,z),y,s,c,z);
        void Mid(int x,int y,string s,int c,int z=1)=>Txt(x-Width(s,z)/2,y,s,c,z);
        void Rulers(int x,int y,int w,int col,int n=8){
            for(int i=0;i<w;i+=n)Rect(x+i,y,1,(i/n)%5==0?5:2,col);
        }
        void Key(int x,int y,string note,int fill){
            int n=Width(note)+12;Bevel(x,y+1,n,15,2,Ink);Bevel(x,y,n,14,2,fill);Mid(x+n/2,y+3,note,Ink);
        }
        void Clear(int c){Rect(0,0,W,H,c);}
    }
}
