using System;
using UnityEngine;
namespace Moonfold
{
    public sealed partial class Theatre
    {
        Color32[] day,night;
        void Backdrop(bool poster)
        {
            Color32[] saved=poster?day:night;
            if(saved!=null){Array.Copy(saved,PageImage,saved.Length);return;}
            var r=new System.Random(202612);
            Fade(0,320,0x0E1934,0x214766);
            Fade(320,510,0x214766,0x598295);
            Fade(510,675,0x598295,0xF5AB7F);
            Fade(675,800,0xF5AB7F,0x0C1A34);
            int mx=poster?641:945,my=poster?327:188,rad=poster?232:70;
            Halo(mx,my,rad*2,rad*2,0xFFEAB5,70);
            for(int i=0;i<205;i++)
            {
                int x=r.Next(W),y=r.Next(0,530),a=r.Next(160,251);
                if(i%8==0)Lamp(x,y,r.Next(3,7),Mix(Butter,Ice,(float)r.NextDouble()));
                else Dot(x,y,i%7==0?1.7f:1,Cream,a);
            }
            Arc(mx,my,rad+17,rad+17,0,2*Pi,1.3f,0xBD9973,112);
            Arc(mx,my,rad+28,rad+28,0,2*Pi,1.1f,0x7A8687,128);
            Dot(mx,my,rad+1,0xF6CE83);
            for(int y=-rad;y<rad;y++)
            {
                float rx=Root(rad*rad-(y+.5f)*(y+.5f));
                Row(my+y,mx-rx,mx+rx,Mix(0xFFF8CC,0xF3B973,.5f+.5f*y/rad));
            }
            if(!poster)
            {
                for(int i=0;i<13;i++)Dot(mx+r.Next(-44,45),my+r.Next(-46,47),r.Next(3,12),0xF1B679,48);
            }
            for(int i=0;i<6;i++)
            {
                float u=26+r.Next(30);
                int x=new int[]{370,944,965,836,186,518}[i];
                int y=new int[]{203,249,430,380,306,484}[i];
                for(int j=0;j<3;j++)Oval(x+(j-1)*u,y-j*3,2*u,3+(j%3)*2,0xFFE4C0,65);
                Round(x-3*u,y+11,2.8f*u,2.5f,1,0xFFE0C2,82);
            }
            for(int k=0;k<3;k++)
            {
                int y=578+k*47;
                int color=new int[]{0x49687D,0x324962,0x23354F}[k];
                int p=-260;
                while(p<W)
                {
                    int b=r.Next(132,302);
                    float high=y-r.Next(45,165)-Math.Abs(p-620)*.13f;
                    Shape(color,p-50,y+60,p+b*.63f,high,p+b+40,y+65);
                    Shape(Mix(color,0x192942,.25f),p+b*.63f,high,p+b*.52f,y+54,p+b+40,y+65);
                    Shape(Mix(color,0xB5D4CB,.55f),p+b*.63f,high,p+b*.54f,high+28,p+b*.62f,high+19,p+b*.68f,high+29,p+b*.71f,high+20,p+b*.77f,high+42);
                    p+=b*2/3;
                }
                Box(0,y+42,W,H-y-42,color);
            }
            for(int i=0;i<42;i++)
            {
                int x=r.Next(W),y=615-r.Next(-15,48)-(int)(Math.Abs(x-640)*.07f),h=r.Next(29,110),w=r.Next(11,28);
                Tower(x,y,w,h,r.Next(2)==1);
            }
            for(int i=0;i<52;i++)
            {
                int x=r.Next(W),depth=Math.Abs(x-640);
                Spruce(x,680,r.Next(40,104)+depth/6,0x132638,i);
            }
            for(int i=0;i<8;i++)Oval(i*188-35,721,136,63+i%4*15,0x101B32);
            Box(0,682,W,118,Jet);
            for(int i=0;i<34;i++)
            {
                int u=r.Next(W);
                Halo(u,675+r.Next(-10,21),35,18,0xFF8741,52,8);
            }
            // Loops of golden thread and punched paper ornaments.
            for(int side=-1;side<=1;side+=2)
            {
                int x=640+side*404;
                for(int i=0;i<5;i++)
                {
                    int k=x+i*side*41-side*82;
                    int bottom=new int[]{110,164,89,119,177}[i]+(side<0?11:0);
                    Line(k,0,k,bottom,1,0xE3B570);
                    Dot(k,bottom-15,3,Gold);Dot(k,bottom,7,0x9C523D);
                    Star(k,bottom+9,14+i%2*5,Butter,i%2==1?5:4,.15f,.5f);
                    Star(k,bottom+9,9+i%2*5,Gold,i%2==1?5:4,.15f,.5f);
                }
                Curtain(side);
            }
            Box(0,0,W,15,0x28152C);
            Box(0,8,W,3,0xC7854A);
            Box(0,679,W,4,Bronze);Box(0,679,W,1,Butter);Box(0,687,W,2,0x694039);
            Box(0,H-13,W,13,0x2B1829);
            Box(0,H-9,W,2,0xB27B4C);
            for(int x=20;x<W;x+=31){Dot(x,683,2,Gold);}
            Grain(303,5);
            saved=(Color32[])PageImage.Clone();if(poster)day=saved;else night=saved;
        }
        void Spruce(int x,int baseY,int h,int color,int i)
        {
            Box(x-3,baseY-h,6,h,color);
            for(int j=0;j<4;j++)
            {
                float y=baseY-h+h*j*.17f,w=h*(.10f+j*.026f);
                Shape(color,x,y,x-w,y+h*.36f,x+1,y+h*.31f,x+w,y+h*.33f);
            }
            if((i%5)==0)Dot(x,baseY-h,2.5f,Gold);
        }
        void Tower(int x,int y,int w,int h,bool color)
        {
            int c=color?0x313653:0x213551;
            Box(x-w,y-h,2*w,h+98,c);
            Box(x+3,y-h,w-3,h+89,0x1F2B43);
            Shape(0x202643,x-w-5,y-h,x+6,y-h-2*w,x+w+4,y-h);
            Line(x-w-4,y-h,x+6,y-h-2*w,1.5f,0xE0A466);
            if((w&3)==0)
            {
                Line(x+6,y-h-2*w,x+6,y-h-2*w-14,2,c);Dot(x+6,y-h-2*w-15,3,Butter);
            }
            for(int i=0;i<h/19;i++)for(int j=0;j<2;j++)
            {
                int u=x-w/2+j*(w-3)-1,v=y-h+11+i*19;
                Round(u,v,5,8,2,(x+i+21*j)%5<=2?0xEEB470:0x182B44);
            }
        }
        void Curtain(int side)
        {
            int[] palette={0x611733,0xA32E3B,0xD44840,0x852038,0x541734};
            for(int yy=0;yy<680;yy++)
            {
                float t=1-yy/446f;
                float w=t>0?66+225*t*t*t*t:63+t*t*173;
                float x=side<0?0:W-w;
                for(int j=0;j<28;j++)
                {
                    float q=j/28f;
                    float a=x+q*w,b=x+(j+1)*w/28;
                    int c=palette[(side>0?27-j:j)%5];
                    Row(yy,a,b+.25f,Mix(c,0x36182C,yy/1280f));
                }
                float e=side<0?w:W-w;
                Row(yy,e-4,e+4,0x7A3A33);Row(yy,e-1.5f,e+1.5f,Gold);
            }
            for(int i=0;i<5;i++)
            {
                float w=232-i*43;
                float y=6+i*4;
                float edge=side<0?0:W;
                int c=palette[i];
                Oval(edge,y,w,113-i*9,c);
                Arc(edge,y,w,113-i*9,0,Pi,2,0xE49956,64);
            }
            for(int i=0;i<8;i++)
            {
                float x=side<0?i*26:W-i*26;
                float y=6+113*Root(1-i*i/80f);
                Dot(x,y+6,4,Gold);
            }
            float left=side<0?0:W-69;
            for(int i=0;i<4;i++)Line(left,427+i*6,left+69,441-i*3,5,Gold);
            Dot(left+34,434,14,Bronze);Dot(left+34,434,11,Butter);Star(left+34,434,8,Bronze);
            Line(left+34,438,left+36,474,4,Gold);
            Shape(Gold,left+36,469,left+21,513,left+49,513);Dot(left+36,473,6,Butter);
        }
    }
}
