using System;
using System.Collections.Generic;
using UnityEngine;

namespace Skyrill
{
    // Tiny pixel press. No font asset or GPU readback is required.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public partial class Press
    {
        const int W=Run.Width,H=Run.Height;
        public readonly Color32[] Pixels=new Color32[W*H];
        readonly Color32[] paper=new Color32[W*H];
        int roomIndex=-1;
        public static Color32 Ink(int n){return new Color32((byte)(n>>16),(byte)(n>>8),(byte)n,255);}
        static readonly Color32 Night=Ink(0x10162c),Dark=Ink(0x1b2034),Edge=Ink(0x344059),Steel=Ink(0x55728a),
         Copper=Ink(0xb8643f),Gold=Ink(0xf9af47),Amber=Ink(0xffbb4a),Light=Ink(0xfff2c6),
         Azure=Ink(0x59e4f6),Aqua=Ink(0x2997b9),Red=Ink(0xf54458),Ruby=Ink(0x992f4b),
         White=Ink(0xfffcf0),Mint=Ink(0x97edab),Silent=Ink(0x96a3b2);
        static Color32 Mix(Color32 a,Color32 b,int t,int n){
            return new Color32((byte)((a.r*(n-t)+b.r*t)/n),(byte)((a.g*(n-t)+b.g*t)/n),
                (byte)((a.b*(n-t)+b.b*t)/n),255);
        }
        void Dot(int x,int y,Color32 ink){
            if((uint)x<W&&(uint)y<H)Pixels[(H-y-1)*W+x]=ink;
        }
        void Box(int x,int y,int w,int h,Color32 ink){
            int right=Math.Min(W,x+w),bottom=Math.Min(H,y+h);
            x=Math.Max(x,0);
            if(right<=x)return;
            for(int j=Math.Max(0,y);j<bottom;j++){
                int k=(H-j-1)*W;
                for(int i=x;i<right;i++)Pixels[k+i]=ink;
            }
        }
        void Frame(int x,int y,int w,int h,Color32 ink){
            Box(x,y,w,1,ink);Box(x,y+h-1,w,1,ink);Box(x,y,1,h,ink);Box(x+w-1,y,1,h,ink);
        }
        void Line(int x,int y,int bx,int by,Color32 ink){
            int dx=Math.Abs(bx-x),dy=-Math.Abs(by-y),sx=x<bx?1:-1,sy=y<by?1:-1,err=dx+dy;
            for(;;){
                Dot(x,y,ink);if(x==bx&&y==by)break;
                int e=2*err;
                if(e>=dy){err+=dy;x+=sx;}
                if(e<=dx){err+=dx;y+=sy;}
            }
        }
        void Disc(int x,int y,int radius,Color32 ink){
            for(int a=-radius;a<=radius;a++){
                int b=(int)Math.Sqrt(radius*radius-a*a);Box(x-b,y+a,b*2+1,1,ink);
            }
        }
        void Bevel(int x,int y,int w,int h,Color32 ink){
            Box(x+1,y,w-2,h,ink);Box(x,y+1,w,h-2,ink);
        }
        // Each numeric character is a 3-bit horizontal scanline.
        static readonly Dictionary<char,string> Glyph=new Dictionary<char,string>{
            {'A',"25755"},{'B',"65656"},{'C',"34443"},{'D',"65556"},{'E',"74647"},
            {'F',"74644"},{'G',"34553"},{'H',"55755"},{'I',"72227"},{'J',"11152"},
            {'K',"55655"},{'L',"44447"},{'M',"57755"},{'N',"57775"},{'O',"25552"},
            {'P',"65644"},{'Q',"25573"},{'R',"65655"},{'S',"34216"},{'T',"72222"},
            {'U',"55557"},{'V',"55552"},{'W',"55775"},{'X',"55255"},{'Y',"55222"},{'Z',"71247"},
            {'0',"75557"},{'1',"26227"},{'2',"71747"},{'3',"71717"},{'4',"55711"},
            {'5',"74717"},{'6',"74757"},{'7',"71122"},{'8',"75757"},{'9',"75717"},
            {'.',"00002"},{'/',"11244"},{'-',"00700"},{'+',"02720"},{':',"02020"},
            {'!',"22202"},{'>',"42124"},{'<',"12421"},{'?',"61202"},{'=',"07070"},{'|',"22222"}
        };
        void Write(int x,int y,string text,Color32 ink,int size=1){
            for(int a=0;a<text.Length;a++){
                string rows;
                if(!Glyph.TryGetValue(text[a],out rows))continue;
                for(int r=0;r<5;r++)for(int c=0;c<3;c++)
                    if(((rows[r]-'0')&(4>>c))!=0)Box(x+(4*a+c)*size,y+r*size,size,size,ink);
            }
        }
        void Center(int x,int y,string text,Color32 ink,int size=1){
            Write(x-((text.Length*4-1)*size)/2,y,text,ink,size);
        }
        static int Wave(int t,int size){return size-Math.Abs((t%(size*2))-size);}
        static int Hash(int n){return ((n*547+449)*(n*31+919)&65535)%997;}
        void Gear(int x,int y,int r,Color32 outer,Color32 hole,int tick){
            for(int i=0;i<12;i++){
                double angle=i*Math.PI/6+tick*.012;
                int x1=x+(int)Math.Round(r*Math.Cos(angle)),y1=y+(int)Math.Round(r*Math.Sin(angle));
                Box(x1-2,y1-2,5,5,outer);
            }
            Disc(x,y,r,outer);Disc(x,y,r-3,hole);
            for(int i=0;i<6;i++){
                double a=i*Math.PI/3+tick*.012;
                Line(x,y,x+(int)(r*Math.Cos(a)),y+(int)(r*Math.Sin(a)),outer);
            }
            Disc(x,y,3,outer);Dot(x,y,hole);
        }
    }
}
