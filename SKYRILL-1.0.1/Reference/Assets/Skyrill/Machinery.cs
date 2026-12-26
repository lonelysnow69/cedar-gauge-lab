using System;
using UnityEngine;
namespace Skyrill
{
    public partial class Press
    {
        void Platform(Run r,int i){
            Deck pl=r.Room.Platforms[i];
            int x=pl.Left(r.Tick)/16,y=pl.Y,w=pl.W;
            Color32 lit=pl.Kind==Material.Iron?Light:pl.Kind==Material.Amber?Amber:Azure;
            Color32 trim=pl.Kind==Material.Iron?Steel:pl.Kind==Material.Amber?Copper:Aqua;
            if(pl.Range>0){
                int a=pl.X-pl.Range,b=pl.X+w+pl.Range;
                Box(a,y+9,b-a,3,Edge);Box(a,y+10,b-a,1,Silent);
                for(int k=a;k<b;k+=8)Dot(k,y+9,White);
                Bevel(a-2,y+7,5,7,Dark);Bevel(b-2,y+7,5,7,Dark);
            }
            if(!r.Solid(i)){
                if(r.Damage[i]>=Run.Fracture){
                    int t=r.Damage[i]-Run.Fracture;
                    if(t<23)for(int k=0;k<6;k++)Box(x+8*k+4,y+t*t/(3+k)+k%3,6,4,Edge);
                    for(int k=x;k<x+w-3;k+=6)Box(k,y,3,1,t>100?Gold:Silent);
                    Box(x,y+5,w,2,Night);
                    Box(x,y+5,w*t/Run.Recover,2,t>=100?Mint:Steel);
                }else{
                    for(int k=0;k<w-2;k+=6){
                        Box(x+k,y-1,4,3,Dark);Box(x+k,y,4,1,lit);
                        Box(x+k,y+6,3,1,lit);
                    }
                    Box(x,y+1,1,6,lit);Box(x+w-1,y,1,7,lit);
                }
                return;
            }
            Box(x,y,w,10,Night);Box(x+1,y,w-2,2,lit);
            Box(x+1,y+2,w-2,2,trim);Box(x+3,y+5,w-6,3,Edge);
            for(int a=4;a<w-6;a+=8){
                if(pl.Kind==Material.Azure)Box(x+a,y+5,2,3,lit);
                else if(pl.Kind==Material.Amber)Box(x+a,y+6,6,1,lit);
                else {Box(x+a,y+5,2,2,Steel);Dot(x+a,y+5,Light);}
            }
            if(pl.Range>0){
                for(int k=8;k<w-4;k+=12){Disc(x+k,y+10,4,Night);Disc(x+k,y+10,2,Steel);Dot(x+k,y+10,White);}
            }else if(pl.Breaks){
                int left=w*(Run.Fracture-r.Damage[i])/Run.Fracture;
                Box(x,y+8,left,2,r.Damage[i]>14?Red:Gold);
                for(int k=8;k<w-3;k+=13){
                    Line(x+k,y,x+k-3,y+4,Night);Line(x+k-3,y+4,x+k+1,y+8,Night);
                }
                if(r.Damage[i]>0&&r.Tick%4<2)Box(x,y,w,1,Red);
            }else{
                for(int k=0;k<6;k++){
                    Box(x+3+k,y+10+k,6,1,Dark);Box(x+w-9-k,y+10+k,6,1,Dark);
                }
                if(i==0||i==r.Room.Door&&r.Chamber!=3){
                    for(int j=x+9;j<x+w-4;j+=22){
                        Box(j,y+10,6,H-y,Dark);Box(j+1,y+10,2,H-y,Edge);
                        for(int t=y+16;t<H;t+=20)Box(j-1,t,8,2,Night);
                    }
                    for(int t=y+15;t<H;t+=19)Box(x+9,t,w-16,2,Dark);
                }
            }
        }
        void Jet(Run r){
            if(r.Chamber<2)return;
            int x=r.JetX,y=r.JetTop,t=r.Tick;
            for(int a=y;a<215;a+=7)Dot(x,a,r.JetWarning?Gold:Steel);
            if(r.JetLive){
                for(int a=y;a<219;a++){
                    int w=3+Wave(t+a,3),j=(a/7+t/3)%3-1;
                    Box(x+j-w,a,2*w+1,1,Ruby);Box(x-3,a,7,1,Red);Box(x+j-1,a,3,1,Light);
                    if(a%7==1)Dot(x-6-(a+t)%7,a,Red);
                }
            }else if(r.JetWarning){
                for(int a=y;a<216;a+=6)Box(x-2,a,5,3,(r.Tick/4)%2==0?Amber:Light);
                Bevel(x-4,y-11,9,10,Night);Write(x-1,y-9,"!",Amber);
            }
            Box(x-8,211,16,7,Dark);Box(x-6,211,12,2,r.JetLive?Red:r.JetWarning?Gold:Steel);
            Box(x-6,215,12*(144-r.JetPhase)/144,2,r.JetLive?Red:Gold);
        }
        void Bolt(int x,int y,bool sun){
            var a=sun?Light:Silent;
            Disc(x,y,6,Dark);Disc(x,y,5,sun?Copper:Steel);
            Bevel(x-4,y-4,9,8,sun?Amber:Edge);
            Box(x-3,y-4,7,1,a);Box(x-3,y-2,2,3,a);
            Box(x-1,y-2,4,5,Dark);Dot(x+3,y+3,a);
            if(sun){Dot(x-6,y-5,Light);Box(x+5,y-7,3,1,Light);Box(x+6,y-8,1,3,Light);}
        }
        void Landmark(Run r){
            int flag=r.Room.Platforms[r.Room.Flag].Mid(r.Tick)/16-16;
            int row=r.Room.Platforms[r.Room.Flag].Y;
            Box(flag-1,row-29,3,29,Dark);Box(flag,row-27,1,27,Light);
            Disc(flag,row-29,2,Night);Dot(flag,row-29,White);
            for(int j=1;j<15;j++){
                int swing=Wave(r.Tick/5+j,3)/2;
                Box(flag+j,row-27+swing,1,11-j/3,Dark);
                Box(flag+j,row-26+swing,1,8-j/3,r.Checkpoint>0?Mint:White);
            }
            if(r.Checkpoint==r.Room.Flag){
                Line(flag+2,row-21,flag+4,row-19,Night);
                Line(flag+4,row-19,flag+9,row-24,Night);
            }
            int item=r.Room.Door;
            var exit=r.Room.Platforms[item];
            int x=exit.Mid(r.Tick)/16,y=exit.Y;
            var color=r.Collected==7?Mint:Steel;
            if(!r.Solid(item))color=Silent;
            Bevel(x-13,y-33,27,33,Night);Bevel(x-10,y-30,21,30,Edge);
            Box(x-8,y-26,17,26,Dark);Box(x-13,y-27,3,27,color);Box(x+11,y-27,3,27,color);
            for(int j=0;j<3;j++)Box(x-7+j*6,y-30,4,3,(r.Collected&(1<<j))!=0?Gold:Night);
            if(r.Collected==7){
                for(int j=0;j<4;j++)Box(x-7,y-3-(r.Tick/3+j*6)%24,15,1,Aqua);
                Write(x-3,y-18,">",Mint,2);
            }else{
                Frame(x-3,y-19,7,7,Silent);Bevel(x-5,y-14,11,8,Steel);Box(x,y-12,1,4,Night);
            }
            foreach(var teeth in r.Room.Spikes){
                int end=teeth.X+teeth.W;
                for(int xx=teeth.X;xx<end;xx+=8){
                    int middle=Math.Min(xx+3,end-1);
                    for(int j=0;j<8;j++){
                        int offset=Math.Min(j/2,3);
                        Box(middle-offset,teeth.Y-8+j,Math.Min(2*offset+1,end-middle+offset),1,j<3?White:Red);
                        if(j>3)Dot(middle+offset,teeth.Y-8+j,Ruby);
                    }
                }
                Box(teeth.X,teeth.Y,teeth.W,1,Ruby);
            }
            for(int j=0;j<3;j++){
                if((r.Collected&(1<<j))!=0)continue;
                int i=r.Room.Bolts[j];Deck b=r.Room.Platforms[i];
                Bolt(b.Mid(r.Tick)/16,b.Y-16+Wave((r.Tick+j*7)/6,3),r.Solid(i));
            }
        }
        void Player(Run r,int lift){
            int x=r.X/16,y=r.Y/16+lift,f=r.Facing;
            if(r.Recovering>0){
                int t=28-r.Recovering;
                for(int j=0;j<12;j++){
                    double a=j*Math.PI/6;
                    Box(r.LostX/16+(int)(Math.Cos(a)*(t+2)),Math.Min(206,r.LostY/16-8)+(int)(Math.Sin(a)*t)+t*t/44,2,2,j%2==0?Light:Red);
                }
                return;
            }
            int jog=r.Ground<0?2:Math.Abs(r.Vx)>0?(r.Tick/4)%2*2:0;
            if(r.Flash>0){
                for(int i=0;i<8;i++){
                    double a=i*Math.PI/4;int b=20-r.Flash;
                    Box(x+(int)(Math.Cos(a)*b),y-10+(int)(Math.Sin(a)*b),2,2,r.Blue?Azure:Amber);
                }
            }
            Color32 phase=r.Blue?Azure:Amber;
            Box(x-5,y-5,4,5-jog,Night);Box(x+1,y-5,4,3+jog,Night);
            Bevel(x-5,y-11,11,9,Night);Box(x-3,y-10,7,6,Copper);
            Box(x-2,y-10,5,5,phase);Box(x-4,y-6,9,2,Dark);
            for(int i=0;i<11;i++){
                int a=y-11+Wave((r.Tick/3+i)%10,3)-1;
                Box(x-(5+i)*f,a,2,3,Ruby);Box(x-(5+i)*f,a,2,1,Red);
            }
            int top=y-21+(jog==2&&r.Ground>=0?1:0);
            Bevel(x-7,top,15,12,Night);Bevel(x-5,top-1,11,12,Night);
            Bevel(x-6,top+1,13,8,Light);Box(x-4,top,9,1,White);Box(x-5,top+1,8,2,White);
            Bevel(x-4+f,top+3,10,6,Dark);Box(x-2+f,top+4,6,2,Azure);
            Box(x-6,top+8,13,2,phase);Box(x-5*f-1,top+4,3,4,Steel);
            Dot(x+3*f,top+4,White);Box(x-3,y-11,8,2,Red);
        }
    }
}
