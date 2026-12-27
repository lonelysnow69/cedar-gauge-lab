using System;
namespace Tidedial
{
    public sealed partial class Ink
    {
        static readonly int[] Rise={0x0e1738,0x0b2344,0x251d46,0x281432,0x0b2434};
        static readonly int[] Set={0xffa877,0x78d3c8,0xef9caa,0xf57d5d,0xf8d183};
        static readonly int[] Air={0x406194,0x206789,0x735793,0x794058,0x367b75};
        void Harbour(int level){
            int dawn=Set[level],shade=Rise[level],fog=Air[level];
            for(int y=0;y<H;y++){
                int color=y<124?Blend(shade,fog,y*2):y<201?Blend(fog,dawn,(y-124)*255/76):Blend(fog,Deep,(y-201)*4);
                Band(0,y,W,color);
                if(y>111&&y<178)for(int x=(y&1);x<W;x+=6)Dot(x,y,Blend(color,dawn,18));
            }
            for(int i=1;i<=165;i++){
                int n=Hash(i*31+level),x=n%W,y=(n/1024)%115;
                if(i%23==0)Spark(x,y,2,Silver);else Dot(x,y,Blend(fog,Milk,n%220));
            }
            int moon=level%2==0?454:78;
            for(int r=48;r>20;r-=8)Halo(moon,112,r,Blend(fog,dawn,108-r));
            Disk(moon,112,20,Blend(Pearl,dawn,90));
            if(level<4)Disk(moon+13+level*5,105,18,Blend(shade,fog,209));
            for(int i=0;i<33;i++){
                int v=Hash(i+300),x=v%W,y=87+(v/673)%66;
                int tone=Blend(fog,dawn,(y-87)*2);
                int len=8+(v/60742)%22;
                Band(x,y,len+20,tone);Band(x+5,y-1,len,tone);Band(x+14,y-2,len/2,tone);
                Band(x+len+16,y+3,10,Blend(tone,dawn,36));
            }
            for(int layer=0;layer<3;layer++){
                int body=Blend(fog,Deep,65+layer*66);
                int trace=Blend(body,dawn,72-layer*17);
                for(int x=0;x<W;x++){
                    double z=11*layer+x;
                    int top=164+layer*17+(int)(7*Math.Sin(z*0.068)+11*Math.Cos(z*0.0324)+2*Math.Sin(z*0.31));
                    Block(x,top,1,212-top,body);
                    if(x%7<4)Dot(x,top,trace);
                }
            }
            for(int x=-3;x<W;){
                int n=Hash(x+993),w=6+n%17,y=184-(n/32)%35;
                int house=Blend(Deep,Glaze,(n/15)%171);
                Block(x,y,w,218-y,house);
                for(int row=0;row<=w/3;row++)Band(x+row,y-row,w+1-2*row,house);
                Block(x+3,y-8,2,12,house);
                for(int k=3;k<w-2;k+=4)
                    for(int q=y+3;q<=209;q+=6)if(Hash(x*21+q+k)%7<3)
                        Block(x+k,q,2,3,Hash(q+k)%5==0?Gold:Blend(Glaze,dawn,114));
                x+=w;
            }
            for(int j=0;j<2;j++){
                int x=j==0?28:W-36,top=j==0?130:148;
                for(int r=0;r<75;r++){
                    int w=4+r/12;
                    Band(x-w,top+r,2*w,InkBlue);Band(x-w+2,top+r,w/2,r%18<10?Slate:Sunset);
                }
                Block(x-7,top-10,15,11,Deep);Block(x-5,top-9,11,8,Gold);
                Block(x-4,top-9,4,7,Pearl);Block(x+1,top-9,1,8,Brown);
                for(int k=0;k<=7;k++)Band(x-9+k,top-10-k,19-2*k,InkBlue);
                Block(x,top-22,1,8,Deep);Dot(x,top-23,Rose);
                Band(x-10,top,21,Deep);Band(x-10,top+1,21,Mid);
                Block(x+2,top+14,2,4,Gold);
            }
            // Reflections stop at the stone breakwater in the foreground.
            for(int y=206;y<H;y++){
                int col=Blend(0x315572,Deep,(y-206)*5);
                Band(0,y,W,col);
                for(int i=0;i<22;i++){
                    int n=Hash(y*229+i);
                    int px=n%W;
                    Band(px,y,n%12+1,Math.Abs(px-moon)<20&&y<250?
                        Blend(col,dawn,122):Blend(col,Cyan,(n>>5)%48));
                }
            }
            for(int i=0;i<8;i++){
                int x=i%2==0?i*16:W-i*15;
                int y=228+(i*9)%27;
                for(int k=0;k<8;k++)Band(x+k,y+k,32-2*k,Deep);
                Block(x+16,y-25,1,25,Deep);
                Stroke(x+16,y-21,x+4,y-1,InkBlue);
                Stroke(x+16,y-18,x+27,y-1,InkBlue);
                Block(x+18,y-5,3,4,Gold);
            }
            Block(0,0,W,3,Deep);Block(0,H-3,W,3,Deep);
            Band(5,4,W-10,Mid);Band(5,H-5,W-10,Mid);
        }
        void Case(int level)
        {
            Harbour(level);
            int dark=Rise[level],metal=0x946146;
            for(int side=-1;side<=1;side+=2){
                int mx=CX+side*115;
                for(int e=-1;e<=1;e+=2){
                    int my=CY+e*90;
                    Disk(mx,my,14,Deep);Disk(mx,my,12,metal);Disk(mx,my,11,Brown);
                    Halo(mx,my,9,Gold);Disk(mx,my,8,InkBlue);
                    Gem(mx,my,6,Water);Gem(mx,my,4,Cyan);
                    Dot(mx-2,my-1,Milk);
                }
            }
            Disk(CX,CY,146,Deep);Halo(CX,CY,144,0x81563f);
            Halo(CX,CY,143,Gold);Halo(CX,CY,142,Sunset);Halo(CX,CY,140,Brown);
            for(int r=137;r>=0;r--){
                int t=Blend(Deep,dark,(137-r)*2);
                t=Blend(t,Water,Math.Max(0,72-Math.Abs(69-r)));
                Disk(CX,CY,r,t);
            }
            for(int i=0;i<670;i++){
                int h=Hash(1+i),a=h%2880,r=(h/3217)%108+26;
                Dot(X(a,r),Y(a,r),h%11==0?Slate:Mid);
            }
            for(int a=0;a<2880;a+=24){
                bool major=a%240==0;
                Ray(a,major?130:135,139,major?Gold:a%120==0?Sunset:Slate);
                if(major){Gem(X(a,130),Y(a,130),2,Pearl);Gem(X(a,138),Y(a,138),2,Sunset);}
            }
            for(int a=0;a<2880;a+=240){
                Ray(a,31,112,0x233853);
                if(a%720!=0)continue;
                string hour=a==0?"12":(a/240).ToString();
                MidText(X(a,121),Y(a,121)-3,hour,0x8996a1);
            }
            Halo(CX,CY,113,Glaze);Halo(CX,CY,112,Mid);
            for(int rad=54;rad<=94;rad+=20)
                for(int a=0;a<2880;a+=24)Dot(X(a,rad),Y(a,rad),0x507184);
            for(int i=0;i<12;i++){
                int a=i*240,r=115;
                if(i%3!=0)Gem(X(a,r),Y(a,r),1,Slate);
            }
        }
        void Heart(int t,bool ready,bool reverse){
            int a=t*(reverse?-2:1),light=ready?Pearl:reverse?Lilac:Cyan;
            Disk(CX,CY,29,Deep);Halo(CX,CY,28,Mid);Halo(CX,CY,25,Sunset);
            for(int j=0;j<12;j++){
                int n=a+j*240;
                Bow(n,45,24,Brown);Bow(n,45,23,Sunset);
                Gem(X(n,26),Y(n,26),2,Gold);
            }
            Disk(CX,CY,21,Brown);Halo(CX,CY,21,Gold);
            Disk(CX,CY,19,InkBlue);Halo(CX,CY,17,Water);
            for(int j=0;j<10;j++){
                int b=j*288-a*2;Dot(X(b,15),Y(b,15),Gold);
            }
            // A tiny physical bell with a swinging clapper.
            int wave=ready?(int)Math.Round(Math.Sin(t*0.18)*3):0;
            Gem(CX,CY-9,2,Sunset);
            Disk(CX,CY-1,6,Blend(light,Water,120));
            Block(CX-6,CY-1,13,6,Blend(light,Water,103));Block(CX-4,CY-4,3,8,light);
            Block(CX-8,CY+4,17,2,ready?Gold:Aqua);
            Band(CX-9,CY+6,19,light);Disk(CX+wave,CY+9,2,Gold);
            if(ready){Spark(CX+9,CY-7,3,Milk);Spark(CX-10,CY-3,2,Pearl);}
        }
    }
}
