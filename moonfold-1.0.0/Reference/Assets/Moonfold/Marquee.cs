using UnityEngine;
namespace Moonfold
{
    public sealed partial class Theatre
    {
        void Plaque(float x,float y,float w,float h,int c,int rim=Gold)
        {
            float u=x-w/2,v=y-h/2;
            Round(u-3,v+3,w+6,h+7,17,Jet,127);Round(u-1,v-1,w+2,h+2,16,Jet);
            Round(u,v,w,h,15,rim);
            Round(u+2,v+2,w-4,h-4,13,c);
            foreach(int d in new[]{-1,1})foreach(int e in new[]{-1,1})
                Dot(x+d*(w/2-11),y+e*(h/2-11),1.7f,rim);
        }
        void Button(string name,float x,float y,float w,float h,bool on=false,bool main=false)
        {
            int c=on?Cream:main?Gold:Dark,edge=on?Milk:main?Cream:0xBA854F;
            Round(x-w/2,y+5-h/2,w,h,h/2,Bronze);
            Round(x-w/2,y-h/2,w,h,h/2,edge);
            Round(x-w/2+2,y-h/2+2,w-4,h-4,h/2-2,c);
            Cap(name,x,y,w-24,h>47?17:h>39?13:11,main||on?Jet:Cream,1.1f);
        }
        void Proscenium()
        {
            for(int side=-1;side<=1;side+=2)
            {
                float x=640+side*348;
                Line(x,0,x,174,3,0x472444);Line(x+side*3,0,x+side*3,174,1,Gold);
                Dot(x,179,16,Gold);Dot(x,179,11,Bronze);
                for(int j=0;j<20;j++)Dot(x+side*(19+8*Sin(j*.44f)),191+j*10,2.6f,Butter);
                int u=640+side*391;
                Shape(Plum,u,205,u+side*108,263,u+side*72,290,u+side*115,333,u,325);
                Shape(Rust,u,205,u+side*98,263,u+side*58,290,u+side*105,325,u,315);
                Star(u+side*47,269,20,Gold,5,side*.14f);
            }
            const int color=0x162944;
            Plaque(640,263,812,174,color);
            Round(241,183,798,160,13,Bronze);Round(243,185,794,156,11,color);
            for(int i=0;i<9;i++)
            {
                float x=260+i*95;
                Dot(x,179,4,0xFFE6A5);Dot(x,346,4,0xFFE6A5);
            }
            Oval(640,184,169,44,Gold);Oval(640,184,165,40,color);
            Box(484,187,312,45,color);
            Type("THE PAPER THEATRE",640,181,12,Butter,3);
            Star(640,139,18,Bronze);Star(640,136,16,Butter);
            Title(292,225,1.29f,0x984033,color);
            Title(292,219,1.29f,Cream,color);
            Lamp(435,261,12,Gold);Lamp(521.6f,261,9,Gold);
            Lamp(786,261,11,Gold);
            for(int i=-1;i<=1;i+=2)
            {
                Lamp(640+369*i,267,16,Gold);Dot(640+369*i,230,2.1f,Cream);Dot(640+369*i,301,2.1f,Cream);
            }
        }
        void Poster(Director d,Key over)
        {
            Backdrop(true);
            Proscenium();
            int t=d.Tick;
            for(int i=0;i<4;i++){Lamp(430+i*134,435+18*Sin(t*.028f+i*4),6+i,Milk);}
            for(int side=-1;side<2;side+=2)
            {
                int x=640+side*318;
                float y=616;
                Oval(x,y+44,160,37,Jet,128);
                Round(x-146,y-2,292,57,24,Bronze);
                for(int i=-13;i<=13;i++)
                    Box(x+10*i,y+.2f,6,48,(i&1)==0?Rust:0x522642);
                Oval(x,y+29,146,34,0x8D372D);Oval(x,y+21,146,33,0xF0A850);
                Oval(x,y+15,145,33,Rust);
                Oval(x,y,146,34,Butter);Oval(x,y,137,30,side<0?Coral:Petrel);
                Oval(x,y-2,117,23,side<0?Sorbet:Tea);
                Oval(x,y-2,94,18,side<0?0xE7623C:0x35919C);
                Oval(x,y+1,62,12,Jet,103);
                Puppet(x,y-4,side<0?2.45f:2.13f,side<0,-side,0,Sin(t*.047f+side),((t+95+side*51)%190)<6);
                Star(x,y+45,12,Cream);
            }
            // Gold leaf on a suspended ticket.
            float lift=4*Sin(t*.042f);
            int yy=447;
            Halo(640,yy+lift,109,92,Butter,80);
            Star(640,yy+lift,66,0x953938,5,-.07f);
            Star(640,yy-5+lift,65,0xD67A28,5,-.07f);
            Star(640,yy-9+lift,58,0xFFBC3B,5,-.07f);
            Star(640,yy-9+lift,53,Butter,5,-.07f);
            Star(640,yy-10+lift,32,0xF6AF40,5,-.07f);
            Lamp(640,yy-10+lift,20,Milk);
            Plaque(640,559,352,86,Jet);
            Type("ONE STEP. TWO SHADOWS.",640,543,12.4f,Cream,1.6f);
            Type("EIGHT ACTS UNDER ONE MOON",640,576,9.8f,Tea,1.3f);
            Button("ENTER   PLAY",640,731,263,55,over==Key.Enter,true);
            Button("C   ACTS",371,731,196,43,over==Key.Cards);
            Button("H   HOW TO PLAY",909,731,209,43,over==Key.Help);
            Type("G  DEMO",138,733,12,Butter,1);
            Type(d.Muted?"M  MUTED":"M  SOUND",1146,733,12,Butter,1);
        }
        public void Paint(Director d,Key hover=Key.None)
        {
            if(d.Playing)Pit(d,hover);
            else if(d.Screen==Page.Cards)Tickets(d,hover);
            else if(d.Screen==Page.Curtain)Finale(d,hover);
            else Poster(d,hover);
            if(d.Help)Instructions();
        }
    }
}
