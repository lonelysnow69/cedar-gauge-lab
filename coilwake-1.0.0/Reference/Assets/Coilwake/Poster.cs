using System;
using UnityEngine;
namespace Coilwake
{
    public sealed partial class Press
    {
        void Cloud(int x,int y,int n,int col){
            for(int i=0;i<15;i++){
                int r=Grain(n*634+i);int xx=x+(r%190)-92;
                int h=8+r/202%32;
                Oval(xx,y-h/2,h+9,h/2+1,col);
            }
            Rect(x-122,y-4,258,4,col);Rect(x-158,y+4,93,2,col);
        }
        void Spire(int x,int y,int h,int col,int lit){
            Rect(x,y,29,h,col);Rect(x,y-5,32,6,col);
            Rect(x+3,y-16,13,18,col);Rect(x+9,y-43,2,31,col);Dot(x+9,y-44,lit);
            Rect(x+1,y-9,18,4,col);Rect(x+5,y-13,10,3,lit);
            for(int i=18;i<h;i+=18){
                Rect(x-3,y+i,36,4,col);Rect(x,y+i,11,2,lit);Line(x+23,y+i-14,x+12,y+i-3,lit);
            }
            Line(x+9,y-35,x+38,y+31,col);
        }
        void Freight(int x,int y,int scale,int col,int light){
            int n=scale;
            Bevel(x-26*n,y-6*n,44*n,12*n,4*n,col);
            Rect(x-19*n,y-10*n,16*n,5*n,col);Rect(x-17*n,y-8*n,11*n,2*n,light);
            Rect(x-2*n,y-8*n,8*n,n*2,col);
            Rect(x-18*n,y+6*n,25*n,3*n,col);
            for(int i=0;i<3;i++)Rect(x-15*n+9*n*i,y+7*n,7*n,8*n,col);
            for(int i=0;i<2;i++)Rect(x+17*n,y-8*n+9*n*i,7*n,4*n,col);
            Rect(x+24*n,y-2*n,27*n,n,light);Rect(x+24*n,y+1*n,17*n,n,light);
        }
        Color32[] paper;
        void Skyline(){
            int top=0x1472a1,cloud=0xf7b06e;
            for(int y=0;y<H;y++)Rect(0,y,W,1,Mix(top,0xffce79,Math.Max(0,y),274));
            for(int i=0;i<500;i++){
                int t=Grain(i);int y=t%214;int x=(t/300)%W;
                Rect(x,y,1+t%3,1,Mix(top,0xffce79,y+12,274));
            }
            Disk(new P(600,162),128,0xffcb73);Disk(new P(600,162),121,0xffea9d);
            Hoop(new P(600,162),138,Butter);
            for(int i=0;i<5;i++)Rect(488,212+i*12,235,1+i*2,cloud);
            for(int j=0;j<7;j++){
                int x=130*j-40,y=143+Grain(j)%97;
                Cloud(x,y,j,0xf7c78c);Cloud(x+20,y-6,j,Chalk);
                if(j%2==1)Cloud(x-20,y-80,j+20,0x96c7c6);
            }
            for(int i=0;i<49;i++){
                int x=i*17-3,y=200+Grain(i)%75;int w=10+Grain(35+i)%24;
                Rect(x,y,w,152,0x967589);Rect(x,y,2,74,0xce8674);
                if(i%6==0)Spire(x,y-5,135,0x967589,0xffca8a);
            }
            for(int i=0;i<35;i++){
                int x=i*24-8,y=221+Grain(i)%85;
                Rect(x,y,31,120,0x485275);
                for(int j=0;j<5;j++)Rect(x+3,y+j*5+1,24,2,0x89687a);
            }
            for(int i=0;i<10;i++){
                int x=i*93-41,y=280+i%2*30;
                Spire(x,y,93,Steel,0xed886a);Line(x,y,x+97,y-42,Steel,4);
            }
            Line(-1,334,772,270,Night,14);Line(-1,331,772,267,Orange,2);
            for(int i=0;i<12;i++){
                int x=i*76-8,y=335-x/12;
                Line(x,y,x+32,y+49,Ink,8);Line(x+32,y+49,x+71,y-6,Ink,8);
                Line(x+32,y+49,x+32,413,Ink,14);
            }
            for(int i=0;i<4;i++){
                int x=437+i*75,y=305-i*6;Bevel(x,y-28,70,22,4,Night);
                Rect(x+3,y-26,63,3,Red);
                for(int j=0;j<6;j++)Rect(x+6+j*10,y-19,7,6,i==2?Sun:Blue);
                Rect(x+3,y-9,64,2,Mustard);
            }
            Spire(691,282,100,Night,Red);
            Line(672,249,767,209,Night,6);Line(696,236,717,273,Night,6);Line(761,209,761,274,Ink,2);
            for(int i=0;i<7;i++)Line(723,206+i,768,258+i,Steel);
            Spire(22,272,129,Ink,Orange);
            Rect(0,372,W,60,Ink);
            // Shipping label on the left, clipped at opposite corners.
            Poly(Ink,new P(0,25),new P(424,25),new P(473,74),new P(422,336),new P(365,388),new P(0,388));
            Poly(Night,new P(0,35),new P(415,35),new P(460,79),new P(411,330),new P(362,372),new P(0,372));
            for(int i=0;i<53;i++)Line(14,63+5*i,391,63+5*i,Mix(Night,Steel,11));
            Rect(0,29,414,3,Sun);
            for(int i=0;i<7;i++)Line(24+6*i,44,28+6*i,37,Sun,3);
            Txt(28,61,"NORTH SPUR  /  MAGNETIC COURIER SERVICE",Cyan);
            int x0=27;
            Txt(x0+1,94,"COILWAKE",Ink,8,2);Txt(x0-1,89,"COILWAKE",Orange,8,2);Txt(x0,84,"COILWAKE",Sun,8,2);
            Txt(30,159,"THREE DISCS. ONE WAY HOME.",Chalk,2);
            Rect(28,189,344,1,Steel);
            Rulers(29,190,341,Steel);
            Bevel(28,211,322,35,6,Sun);
            Txt(41,222,"ENTER",Ink,2);Txt(129,222,"FLY THE LINE",Ink,2);Tip(new P(330,228),0,8,Ink);
            Key(28,263,"1 - 5",Blue);Txt(81,267,"PRACTICE ONE YARD",Chalk);
            Key(28,288,"T",Blue);Txt(56,292,"WATCH A CLEAN RUN",Chalk);
            Key(216,288,"TAB",Cyan);Txt(256,292,"TIMING LAB",Ice);
            Key(28,313,"H",Blue);Txt(56,317,"HOW TO FLY",Chalk);
            Rect(28,342,285,1,Steel);Txt(28,353,"FIRE THROUGH RED. RECALL THROUGH ARMOR.",Butter);
            Txt(25,397,"01  /  05",Steel,2);Txt(161,398,"COILWAKE",Chalk);
            Txt(161,410,"FREIGHT ENGINEERING   +   UNIT CW-03",Blue);
            for(int i=0;i<35;i++){
                int k=Grain(i);Rect(578+i*4,393,1+k%3,18+k%4,Blue);
            }
            Rect(724,393,8,21,Sun);Rect(737,393,4,21,Chalk);
            paper=(Color32[])page.Clone();
        }
        void Wheel(P h,int t){
            int a=t*2;
            for(int j=0;j<13;j++){
                int ang=147+j*9;
                Line(At(h,ang,92),At(h,ang,124+(j%4)*12),j%2==0?Chalk:Orange,j%2==0?2:1);
            }
            Disk(h,104,Ink);Disk(h,100,Night);
            for(int i=0;i<12;i++){
                int deg=i*30+a;
                Poly(Ink,At(h,deg,88),At(h,deg+18,118),At(h,deg+32,93));
                Poly(Chalk,At(h,deg+4,87),At(h,deg+18,112),At(h,deg+30,93));
                Poly(Orange,At(h,deg+12,87),At(h,deg+18,108),At(h,deg+19,93));
                Arc(h,98,i*30-a/2,16,Steel,3);
            }
            Disk(h,91,Ink);Disk(h,87,Orange);Disk(h,81,Sun);Hoop(h,78,Butter,3);Disk(h,71,Ink);
            for(int i=0;i<6;i++){
                int b=60*i-a/2;
                Line(At(h,b,41),At(h,b,65),Steel,19);
                Line(At(h,b,42),At(h,b,62),Tone,11);
                Arc(h,74,b-4,9,Ink,5);
                Disk(At(h,b,79),4,Ink);Disk(At(h,b,79),2,Chalk);
                Arc(h,62,b+14,32,Cyan,5);
                Arc(h,57,b+14,25,CyanD,2);
            }
            Disk(h,49,Ink);Disk(h,45,Chalk);Hoop(h,41,Blue,3);Disk(h,36,Night);Disk(h,31,CyanD);Hoop(h,28,Cyan,4);
            Disk(h,20,Ink);Disk(h,12,Ice);Star(h,23,Snow);
            Star(h+new P(-64,-74),15,Chalk);Star(h+new P(68,81),10,Chalk);
        }
        public Color32[] Cover(int t){
            if(paper==null)Skyline();else Array.Copy(paper,page,paper.Length);
            Freight(535-t/3%150+144,45,1,Night,Chalk);
            P p=new P(594,164+Spin(t*2,5).y);Wheel(p,t);
            if(t/27%2==0)Tip(new P(330,228),0,5,Sun);
            Bevel(542,331,112,33,5,Ink);Txt(554,338,"RECALL SERVICE",Chalk);Txt(554,349,"TRACK  0 3",Ice);
            return page;
        }
    }
}
