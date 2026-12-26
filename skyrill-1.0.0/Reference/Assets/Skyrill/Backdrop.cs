using System;
using UnityEngine;
namespace Skyrill
{
    public partial class Press
    {
        static readonly int[,] Regions={
            {0x46568c,0xe79278,0xffcf85,0xb06769,0x765571,0x3c3b58,0x29304a},
            {0x242551,0x4f6495,0x83c5c2,0x51688c,0x345378,0x223456,0x1a2642},
            {0x441f48,0xb3495f,0xff9346,0xa23d4e,0x6c3452,0x482343,0x2d1f3e},
            {0x153c5e,0x48989b,0xfbd493,0x598988,0x416371,0x2b4457,0x1a2d41}
        };
        void Peaks(int depth,int seed,Color32 back,Color32 shade){
            int mid=77+depth*24;
            for(int x=0;x<W;x++){
                double h=mid+Math.Sin((x+seed)/35.0)*16+Math.Cos((x+seed)/17.0)*10+Math.Sin((x+seed)/7.0)*3;
                int y=(int)h+Hash(x/3+seed)%3;
                Box(x,y,1,H-y,back);
                if(((x+seed)%21)<10){
                    int height=5+Wave(x+seed,9);
                    Box(x,y+9,1,height,shade);
                }
                if(x%9==0)Box(x,y-2,3,2,back);
            }
        }
        void Chimney(int x,int y,int width,Color32 body,Color32 band,Color32 light){
            Box(x,y,width,H-y,body);
            Box(x,y,2,H-y,band);
            Box(x-2,y-2,width+4,4,body);
            Box(x,y-1,width-2,1,band);
            for(int k=y+8;k<H;k+=22){
                Box(x-1,k,width+2,2,band);
                Box(x+width/3,k+6,2,5,light);
                if(width>=13)Box(x+width/3+4,k+6,2,5,light);
            }
        }
        void Mill(int cx,int cy,int height,int angle,Color32 stone,Color32 foil){
            Box(cx-3,cy,7,height,stone);Box(cx+2,cy,2,height,foil);
            Line(cx-5,cy+height,cx,cy,stone);
            for(int n=0;n<4;n++){
                double a=n*Math.PI/2+angle*.18;
                for(int v=0;v<29;v++){
                    int dx=(int)(Math.Sin(a)*v),dy=(int)(Math.Cos(a)*v);
                    int width=v<7?1:v<21?5:3;
                    Line(cx+dx,cy+dy,cx+dx+(int)(Math.Cos(a)*width),cy+dy-(int)(Math.Sin(a)*width),stone);
                    if(v%6==0)Dot(cx+dx,cy+dy,foil);
                }
            }
            Disc(cx,cy,4,stone);Disc(cx,cy,2,foil);
        }
        void Landscape(int room){
            Color32[] c=new Color32[7];
            for(int i=0;i<7;i++)c[i]=Ink(Regions[room,i]);
            for(int j=0;j<H;j++){
                int y=j/3*3;
                Color32 s=y<78?Mix(c[0],c[1],y,78):Mix(c[1],c[2],Math.Min(62,y-78),62);
                Box(0,j,W,1,s);
            }
            for(int i=0;i<78;i++){
                int x=Hash(i*3+18)%398,y=Hash(7*i+11)%68+22;
                Dot(x,y,Mix(c[1],Light,i%5,7));if(i%13==0)Box(x,y-1,1,3,Light);
            }
            int sx=room%2==0?104:302,sy=room==1?59:70;
            for(int r=45;r>=29;r-=5)Disc(sx,sy,r,Mix(c[1],c[2],46-r,29));
            Disc(sx,sy,26,room==1?Ink(0xc8fcdd):Ink(0xffe4a4));
            if(room==1)Disc(sx-11,sy-6,21,Mix(c[0],c[1],55,78));
            for(int y=3;y<=22;y+=5)Box(sx-25,sy+y,54,1,Mix(c[1],c[2],7,11));
            for(int j=0;j<23;j++){
                int x=Hash(j+67)%400,y=38+Hash(j+215)%58;
                Color32 pale=Mix(y<60?c[0]:c[1],c[2],2,7);
                Box(x-8,y,Hash(j)%53+16,1,pale);Box(x,y-2,Hash(j+9)%24+7,2,pale);
            }
            Peaks(1,room*61+91,c[3],Mix(c[3],c[4],3,8));
            int spool=room%2==0?39:360;
            Mill(spool,68,84,room*3+2,c[3],Mix(c[3],c[2],2,5));
            Mill(245-(room%2)*106,91,78,room-1,c[3],c[4]);
            for(int j=0;j<28;j++){
                int x=Hash(j+room*11)%404,y=110+Hash(j+611)%40;
                Box(x,y,5+Hash(67*j)%21,H-y,c[4]);
                if(j%3==1)Chimney(x,y-16,7,c[4],c[3],c[2]);
            }
            Peaks(2,room*41+20,c[4],Mix(c[4],c[5],2,7));
            for(int i=0;i<5;i++){
                int x=i*92+Hash(room*91+i*6)%33;
                int y=105+Hash(i*9+room)%58;
                Chimney(x,y,12+i%3*6,c[5],c[4],c[2]);
                for(int s=0;s<6;s++){
                    int wx=x+3+s*s/2,wy=y-5-s*3;
                    Box(wx,wy,s+1,2,Mix(c[3],c[2],1,4));
                }
                for(int j=0;j<91;j++){
                    int yy=y+3+(j*(90-j)/135);
                    Dot(x+j,yy,c[5]);
                }
            }
            Peaks(3,40+room*11,c[5],c[6]);
            for(int x=0;x<W;x+=20){
                int y=179+Hash(x+room*5)%47;
                Box(x,y,22,H-y,c[6]);
                Box(x+2,y-3,12,4,c[6]);
                for(int j=0;j<4;j++)if(Hash(x+j)%4!=0)Box(x+3+j*4,y+4,2,4,c[4]);
            }
            for(int y=189;y<H;y+=17){
                Box(0,y,400,6,c[6]);Box(0,y+1,400,1,c[4]);
                for(int x=1;x<W;x+=28)Box(x,y-1,4,8,c[5]);
            }
            Gear(room%2==0?310:94,175,22,c[6],c[5],16);
            Gear(room%2==0?342:128,185,10,c[6],c[5],22);
            Box(0,216,W,9,Dark);
            for(int x=0;x<W;x+=10){
                Box(x,216,4,2,c[4]);Box(x+1,221,3,1,c[5]);
            }
            Array.Copy(Pixels,paper,paper.Length);roomIndex=room;
        }
        void Scenery(Run r){
            if(roomIndex!=r.Chamber)Landscape(r.Chamber);
            Array.Copy(paper,Pixels,paper.Length);
            // Cinders rise from the vents. The backing plate stays still.
            for(int j=0;j<63;j++){
                int x=(Hash(j*9+17)+r.Tick/(5+j%7))%W;
                int y=223-(Hash(89*j)+r.Tick/(2+j%5))%158;
                Dot(x,y,j%4==0?Gold:Ink(Regions[r.Chamber,3]));
            }
            for(int i=0;i<3;i++){
                int x=(r.Tick/3+71+14*i)%450-22,y=47+3*i+Wave(r.Tick/9+5*i,4);
                Line(x-3,y-2,x,y,Edge);Line(x,y,x+3,y-2,Edge);
            }
        }
    }
}
