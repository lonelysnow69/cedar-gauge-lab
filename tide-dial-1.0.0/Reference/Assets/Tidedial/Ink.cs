using System;
using UnityEngine;
namespace Tidedial
{
    // Coordinates start at the top left. The texture buffer has its first row at the bottom.
    public sealed partial class Ink
    {
        public const int W=544,H=306,CX=272,CY=153;
        const int Deep=0x09122b,InkBlue=0x101f39,Glaze=0x1f3851,Slate=0x4f7488,
            Milk=0xfff5d6,Silver=0xbddce3,Gold=0xffc95b,Pearl=0xfff9ab,Sunset=0xcb674e,
            Brown=0x643442,Cyan=0x70ffdb,Aqua=0x2bb6ac,Water=0x1c728a,
            Rose=0xff6475,Cherry=0xab3659,Lilac=0xd8aaff,Mid=0x31536a;
        readonly Color32[] ink=new Color32[W*H],paper=new Color32[W*H];
        int cached=-1;
        static int Blend(int left,int right,int t){
            t=Math.Min(255,Math.Max(0,t));int s=255-t;
            return (((left>>16)*s+(right>>16)*t)/255<<16)|
                ((((left>>8)&255)*s+((right>>8)&255)*t)/255<<8)|
                (((left&255)*s+(right&255)*t)/255);
        }
        static Color32 Hue(int value){return new Color32((byte)(value>>16),(byte)(value>>8),(byte)value,255);}
        static int Hash(int i){
            unchecked {uint v=(uint)i+0x4cf63339u;v^=v>>13;v*=0x5bd1e995u;v^=v>>15;return (int)(v&0x7fffffff);}
        }
        void Dot(int x,int y,int c){
            if((uint)x<W&&(uint)y<H)ink[(H-1-y)*W+x]=Hue(c);
        }
        void Block(int x,int y,int w,int h,int c){
            int xl=Math.Max(0,x),xr=Math.Min(W,x+w),bottom=Math.Min(H,y+h);
            Color32 color=Hue(c);
            for(int row=Math.Max(y,0);row<bottom;row++){
                int pos=(H-1-row)*W;
                for(int i=xl;i<xr;i++)ink[pos+i]=color;
            }
        }
        void Band(int x,int y,int length,int c){Block(x,y,length,1,c);}
        void Stroke(int x,int y,int X,int Y,int c){
            int a=Math.Abs(X-x),b=-Math.Abs(Y-y);
            int sx=x<X?1:-1,sy=y<Y?1:-1,e=a+b;
            while(true){
                Dot(x,y,c);if(x==X&&y==Y)break;
                int twice=e*2;
                if(twice>=b){e+=b;x+=sx;}
                if(twice<=a){e+=a;y+=sy;}
            }
        }
        void Disk(int x,int y,int r,int c){
            for(int v=-r;v<=r;v++){
                int dx=(int)Math.Sqrt(r*r-v*v);
                Band(x-dx,y+v,2*dx+1,c);
            }
        }
        void Halo(int x,int y,int r,int c){
            int dx=r,dy=0,p=1-r;
            while(dx>=dy){
                Dot(x+dx,y+dy,c);Dot(x-dx,y+dy,c);Dot(x+dx,y-dy,c);Dot(x-dx,y-dy,c);
                Dot(x+dy,y+dx,c);Dot(x-dy,y+dx,c);Dot(x+dy,y-dx,c);Dot(x-dy,y-dx,c);
                dy++;
                if(p<0)p+=2*dy+1;else{dx--;p+=2*(dy-dx)+1;}
            }
        }
        void Gem(int x,int y,int r,int col){
            for(int i=-r;i<=r;i++){int d=r-Math.Abs(i);Band(x-d,y+i,2*d+1,col);}
        }
        void Spark(int x,int y,int r,int col){
            Band(x-r,y,2*r+1,col);Block(x,y-r,1,2*r+1,col);
            if(r>=4)Gem(x,y,2,col);
        }
        // Five by seven hand-set capitals. Each column is a seven-bit vertical strip.
        const string Alphabet="ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789:+-./<>!?[]";
        static readonly byte[,] Letter={
            {126,9,9,9,126},{127,73,73,73,54},{62,65,65,65,34},{127,65,65,34,28},
            {127,73,73,73,65},{127,9,9,9,1},{62,65,73,73,122},{127,8,8,8,127},
            {65,65,127,65,65},{32,64,65,63,1},{127,8,20,34,65},{127,64,64,64,64},
            {127,2,12,2,127},{127,2,12,16,127},{62,65,65,65,62},{127,9,9,9,6},
            {62,65,81,33,94},{127,9,25,41,70},{38,73,73,73,50},{1,1,127,1,1},
            {63,64,64,64,63},{15,48,64,48,15},{127,32,24,32,127},{99,20,8,20,99},
            {3,4,120,4,3},{97,81,73,69,67},
            {62,81,73,69,62},{64,66,127,64,64},{98,81,73,73,70},{34,65,73,73,54},
            {24,20,18,127,16},{47,73,73,73,49},{62,73,73,73,50},{1,113,9,5,3},
            {54,73,73,73,54},{38,73,73,73,62},
            {0,0,36,0,0},{8,8,62,8,8},{8,8,8,8,8},{0,0,64,0,0},{32,16,8,4,2},
            {8,20,34,65,0},{0,65,34,20,8},{0,0,95,0,0},{2,1,81,9,6},
            {0,127,65,65,0},{0,65,65,127,0}
        };
        void Text(int x,int y,string str,int c,int scale=1,int gap=1){
            foreach(char ch in str){
                int id=Alphabet.IndexOf(ch);
                if(id>=0)for(int dx=0;dx<5;dx++){
                    int marks=Letter[id,dx];
                    for(int i=0;i<7;i++)if((marks&(1<<i))!=0)Block(x+dx*scale,y+i*scale,scale,scale,c);
                }
                x+=scale*5+gap;
            }
        }
        void MidText(int x,int y,string str,int c,int scale=1,int gap=1){
            Text(x-((5*scale+gap)*str.Length-gap)/2,y,str,c,scale,gap);
        }
        // Polar lookup. Rendering never feeds trigonometric approximations into the game.
        readonly double[] sx=new double[2880],sy=new double[2880];
        public Ink(){
            for(int i=0;i<2880;i++){
                double a=i*Math.PI/1440.0;sx[i]=Math.Sin(a);sy[i]=-Math.Cos(a);
            }
        }
        int X(int a,int r){return CX+(int)Math.Round(sx[Circle.Wrap(a)]*r);}
        int Y(int a,int r){return CY+(int)Math.Round(sy[Circle.Wrap(a)]*r);}
        void Ray(int a,int r,int to,int color){Stroke(X(a,r),Y(a,r),X(a,to),Y(a,to),color);}
        void Bow(int axis,int span,int r,int col){
            int from=axis-span,to=axis+span,x=X(from,r),y=Y(from,r);
            for(int a=from+6;a<to;a+=6){
                int u=X(a,r),v=Y(a,r);
                Stroke(x,y,u,v,col);x=u;y=v;
            }
            Stroke(x,y,X(to,r),Y(to,r),col);
        }
    }
}
