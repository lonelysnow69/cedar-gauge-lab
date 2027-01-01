using UnityEngine;
using System;
namespace Coilwake
{
    public sealed partial class Press
    {
        static readonly int[] ramps={0,0x24647b,0x554671,0x476677,0x2b544e,0x404267};
        static readonly int[] sky={0,0x8ce3f3,0xffb985,0x9cc0d2,0x87daa7,0x977ecb};
        static readonly int[] stripe={0,0xffb72a,0xff7b58,0xecc258,0xf1c74c,0xfd5a5c};
        void Backdrop(Cargo c){
            if(site!=c.id){
                site=c.id;Deck(c);
                back=(Color32[])page.Clone();
            }else Array.Copy(back,page,page.Length);
        }
        void Deck(Cargo cargo){
            int n=cargo.id,f=ramps[n],r=Mix(f,Ink,47),e=Mix(f,Chalk,20),a=stripe[n];
            Clear(Ink);
            for(int y=0;y<432;y++)Rect(0,y,768,1,Mix(sky[n],n==5?0xf79789:Butter,y,500));
            for(int j=0;j<150;j++){
                int t=Grain(n*161+j);int pos=j%2==0?5:757;
                int y=35+t%360;Oval(pos-27+(t>>6)%55,y,26+(t>>12)%83,4+(t>>8)%18,Mix(sky[n],Chalk,32+(t>>9)%55));
            }
            for(int j=0;j<20;j++){
                int x=j%2==0?(j%8):747-(j%9),y=14+33*j;
                Line(x-18,y,x+31,y-29,Chalk,2);
            }
            for(int j=0;j<2;j++){
                int x=j==0?9:742;
                for(int i=0;i<4;i++){
                    int y=67+98*i;
                    Rect(x+4,y,14,11,Night);Rect(x,y-1,18,9,Steel);
                    Rect(x,y,17,2,Blue);Rect(x+1,y+4,3,3,Ink);Rect(x+10,y+4,5,3,Ink);
                }
                Rect(x+1,33,3,365,Night);Rect(x+1,33,1,365,Blue);
                Rect(x+7,33,1,365,Steel);
                for(int i=0;i<3;i++){
                    int y=112+i*116;
                    Rect(x+1,y,8,18,Night);Rect(x+2,y,6,16,a);Rect(x+2,y+6,6,3,Ink);
                }
            }
            // Top and bottom service trenches, tie-down rails and wheel stops.
            Rect(18,34,732,370,Ink);
            for(int x=21;x<742;x+=32)for(int j=0;j<2;j++){
                int y=j==0?40:385;
                Rect(x,y,29,10,Night);Rect(x,y,29,2,Tone);
                for(int q=0;q<4;q++)Rect(x+3+4*q,y+3,2,5,Ink);
                Rect(x+22,y+3,5,3,(x+32*j)%96==21?a:Steel);
            }
            for(int j=0;j<2;j++){
                int x=j==0?20:733;
                for(int k=0;k<10;k++){
                    int y=54+k*33;Rect(x,y,15,31,Steel);Rect(x+2,y+2,12,26,Night);
                    Rect(x+4,y+1,5,2,Blue);Rect(x+5,y+6,4,16,Ink);
                    if(k%3==1)Rect(x+4,y+7,5,10,a);
                }
                Rect(x+7,54,2,328,Mix(a,Ink,73));
                for(int k=0;k<5;k++){int y=65+k*72;Rect(x+1,y,14,10,Ink);Rect(x+1,y,14,6,a);Rect(x+1,y,14,1,Butter);}
            }
            Rect(33,51,703,335,Ink);Rect(34,52,701,333,e);
            Rect(36,54,697,329,r);
            for(int j=0;j<8;j++)for(int i=0;i<12;i++){
                int x=36+58*i,y=54+41*j,k=Grain(n*291+j*12+i);
                int mat=Mix(f,Ink,k%9+5);int edge=Mix(mat,e,35);
                Rect(x+1,y+1,57,40,mat);Rect(x+2,y+1,55,1,edge);
                Rect(x+1,y+3,1,37,Mix(mat,e,17));
                if(k%6==0)for(int ii=0;ii<6;ii++)Line(x+10+6*ii,y+26,x+14+6*ii,y+16,Mix(mat,Ink,17),3);
                if((i+j)%3==0){Rect(x+4,y+4,3,2,r);Rect(x+51,y+36,3,2,r);}
                for(int z=0;z<7;z++){
                    int q=Grain(k+z);Rect(x+2+q%38,y+2+q/93%36,1+q%15,1,Mix(mat,(q&1)==0?Ink:e,9));
                }
            }
            int guide=Mix(f,e,39);
            var hub=new P(384,218);
            Hoop(hub,117,guide,2);Hoop(hub,109,guide);
            for(int k=0;k<360;k+=15)Line(At(hub,k,110),At(hub,k,k%45==0?123:114),guide,2);
            for(int k=-1;k<=1;k+=2){
                Rect(44,218+75*k,680,1,guide);
                Dash(new P(47,218+k*80),new P(719,218+k*80),guide,13,27);
                for(int q=0;q<4;q++){
                    int x=190+q*14;
                    Line(x,218+61*k,x+7,218+55*k,guide,2);
                    Line(x+7,218+55*k,x,218+49*k,guide,2);
                }
            }
            for(int x=40;x<725;x+=24)for(int j=0;j<2;j++){
                int y=j==0?56:375;
                Line(x,y+5,x+5,y,Mix(a,f,60),3);Line(x+9,y+5,x+14,y,Mix(a,f,60),3);
            }
            for(int j=0;j<2;j++){
                int x=j==0?40:721;
                for(int y=72;y<371;y+=12){Rect(x,y,7,3,r);Rect(x,y,6,1,e);}
            }
            Mid(384,187,"0"+n,Mix(f,e,27),9);
            Mid(384,260,"TRANSIT "+Cargo.Banner[n],guide);
            for(int k=0;k<92;k++){
                int t=Grain(k*701+n);int x=57+t%637,y=80+t/701%270;
                Line(x,y,x+3+t/600%9,y-1,Mix(f,Ink,23));
            }
            foreach(var m in cargo.roster){
                if(m.track.Zero)continue;
                P unit=m.track.y==0?new P(0,1):new P(1,0);
                Line(m.root,m.root+m.track,Ink,9);Line(m.root,m.root+m.track,Steel,6);
                Line(m.root-unit*2,m.root+m.track-unit*2,Blue);
                Dash(m.root,m.root+m.track,Ink,5,9,0,3);
                for(int i=0;i<=1;i++){
                    P p=m.root+m.track*i;
                    Line(p-unit*7,p+unit*7,Ink,6);Line(p-unit*6,p+unit*6,a,3);
                }
            }
            foreach(var b in cargo.blocks)Lock(b,a,n);
        }
        void Lock(Box b,int a,int n){
            int x=b.x,y=b.y,w=b.w,h=b.h;
            Bevel(x+3,y+7,w+5,h+4,7,Mix(Ink,ramps[n],38));
            Bevel(x-2,y-3,w+5,h+7,5,Ink);
            Bevel(x,y-1,w+1,h+3,3,Night);
            for(int j=4;j<w-4;j+=6)Rect(x+j,y+h-6,3,6,Steel);
            Bevel(x,y-3,w+1,h-1,4,0x34405a);
            Bevel(x+1,y-3,w-1,h-4,3,0x8591a0);
            Bevel(x+1,y-3,w-1,h-7,3,0xc9c6ac);
            Rect(x+5,y-3,w-9,2,Chalk);
            Rect(x+4,y+1,w-7,h-15,0x52586a);
            Rect(x+5,y+2,w-9,h-17,0x9a9c98);
            for(int j=0;j<(w-12)/5;j++){
                Rect(x+6+5*j,y+3,2,h-19,0x777e84);Rect(x+8+5*j,y+3,1,h-19,0xc9c6ac);
            }
            for(int j=0;j<h-22;j+=44){
                Rect(x-1,y+j+5,w+3,9,Ink);Rect(x,y+j+5,w+1,7,a);
                for(int i=3;i<w-7;i+=11)Line(x+i,y+j+10,x+i+4,y+j+6,Ink,3);
                Rect(x+2,y+j+6,1,3,Butter);
            }
            for(int j=0;j<2;j++){
                int x0=j==0?x+1:x+w-4;
                Rect(x0,y+h-12,4,8,Ink);Rect(x0+1,y+h-11,2,4,a);
            }
            P p=new P(x+w/2,y+h/2-2);Kite(p,9,Ink);Kite(p,7,Chalk);Kite(p,5,Steel);
            Rect(p.x-1,p.y-2,3,4,Chalk);
        }
    }
}
