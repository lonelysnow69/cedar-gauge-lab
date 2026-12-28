namespace Vervain
{
    public sealed partial class Woodcut
    {
        static int[] Colors(int id){
            switch(id){
                case 0:return new[]{0x85c6ae,0xffedaf,0x85b49a,0x609981,0x397463,0x206056,0x193f41};
                case 1:return new[]{0x8498b0,0xffc69e,0xb59994,0x956f8a,0x725581,0x504465,0x30324f};
                case 2:return new[]{0x3b6e86,0xf2deb8,0x77979d,0x4a7584,0x376172,0x214556,0x162f40};
                case 3:return new[]{0xf7a255,0xffe796,0xe89162,0xbf6557,0x904554,0x653b4a,0x393743};
                case 4:return new[]{0x4a9e9a,0xd4eeb8,0x6bbba6,0x3b9784,0x206c6d,0x185257,0x103b47};
                default:return new[]{0x262454,0xcc9dc8,0x7665a8,0x504980,0x37346a,0x252950,0x151938};
            }
        }
        void Pine(int x,int y,int h,int c,int seed){
            Bar(x-1,y-h,2,h,c);
            for(int n=2;n<h-2;n+=3){
                int k=R(seed+n);
                int arm=(2+n/5)*(6+k%5)/10,side=(n%2==0?1:-1);
                Stroke(x,y-h+n-3,x+side*arm,y-h+n+2,c,2);
                Stroke(x,y-h+n-4,x+side*arm/2,y-h+n+3,c,2);
            }
        }
        void Leaflet(int x,int y,int d,int length,int shade){
            Stroke(x,y,x+d*length,y-length,shade,2);
            Stroke(x+2*d,y-1,x+d*(length+1),y-length*2/3,shade,2);
            Stroke(x+2*d,y-3,x+d*(length-2),y-length,shade);
        }
        void Background(int level){
            if(level==cached){System.Array.Copy(behind,ink,behind.Length);return;}
            cached=level;
            var p=Colors(level);
            for(int y=0;y<River;y+=2)Bar(0,y,Width,2,Shade(p[0],p[1],System.Math.Min(y,184),184));
            int sx=380-level*36,sy=96;
            Oval(sx,sy,65,65,Shade(p[0],p[1],3,4));
            Oval(sx,sy,55,55,Shade(p[0],p[1],4,5));
            Oval(sx,sy,46,46,0xfff6ca);
            if(level==5)Oval(sx+17,sy-17,36,36,Shade(p[0],p[1],1,3));
            for(int j=0;j<14;j++){
                int q=R(j+4009*level),x=q%Width,y=48+q%90;
                int c=Shade(p[1],Lily,3,5);
                Bar(x-28,y,55,2,c);Bar(x-15,y-3,34,4,c);
                Bar(x-7,y-5,14,3,c);Bar(x-39,y+4,18,1,c);
            }
            for(int layer=0;layer<3;layer++){
                int z=layer+2;
                for(int x=0;x<Width;x++){
                    int line=256;
                    for(int j=0;j<8;j++){
                        int seed=R(j+43*level+257*layer);
                        int y=88+layer*40+seed%61;
                        int gap=System.Math.Abs(x-(j*88-30+seed%44));
                        int cliff=System.Math.Max(0,gap-8);
                        int tilt=(layer==0?cliff*cliff/16:cliff*2/3);
                        int h=y+tilt+R(x/3+seed)%4;
                        if(h<line)line=h;
                    }
                    int c=Shade(p[z],p[1],(x/3%37<4&&layer==0)?2:0,12);
                    Bar(x,line,1,River-line,c);
                    if(x%7==0&&line>104)Pine(x,line+3,9+R(x+level+layer)%22,p[z],x);
                }
                if(layer<2)for(int n=0;n<22;n++){
                    int seed=R(n+layer*63);
                    Bar(seed%Width-54,173+34*layer+seed%42,24+seed%67,1+seed%3,Shade(p[z],p[1],1,4));
                }
            }
            for(int j=0;j<6;j++){
                int baseX=j*134-34+R(level+j*6)%46;
                int height=(j==0||j==5?242:78+R(j*48+level)%66);
                int c=p[5],y=River-height;
                Bar(baseX-6,y,13,height,c);
                Bar(baseX-4,y,2,height,p[4]);
                for(int k=0;k<8;k++){
                    int side=k%2==0?1:-1;
                    int dy=k*8,dx=9+R(k+j)%27;
                    Stroke(baseX,y+dy+20,baseX+side*dx,y+dy-7,c,3);
                    Oval(baseX+side*dx,y+dy-11,17,8,c);
                    Oval(baseX+side*(dx-3),y+dy-17,12,7,p[4]);
                    if(k%3==0)Bar(baseX+side*dx,y+dy-3,1,12,c);
                }
            }
            for(int j=0;j<135;j++){
                int q=R(401*level+j),x=q%Width;
                int y=30+q%10;
                Oval(x,y,8+q%19,3+q%12,p[5]);
                if(j%4==0){
                    int length=8+q%27;
                    Bar(x,y+4,1,length,p[5]);
                    for(int k=6;k<=length;k+=5)Leaflet(x,y+k,k%2==0?1:-1,4,p[5]);
                    if(j%8==0)Oval(x,y+length+3,2,4,0xffa369);
                }
            }
            for(int k=0;k<72;k++){
                int s=R(k+140*level);
                int x=s%Width;
                Bar(x,River-4-s%17,2,16,p[6]);
                Leaflet(x,River-1,k%2==0?1:-1,4+s%15,p[6]);
            }
            System.Array.Copy(ink,behind,ink.Length);
        }
        void Breath(int level,int frame){
            var p=Colors(level);
            Bar(0,River,Width,30,p[6]);
            Bar(0,River,Width,1,Blue);
            for(int k=0;k<112;k++){
                int q=R(2929+k*6+level);
                int x=(q%Width+frame/(2+k%7))%Width;
                Bar(x,River+1+q%19,3+q%18,1,k%9==0?Muted:p[4]);
            }
            for(int i=0;i<49;i++){
                int k=R(level+i*3);
                int x=(k%Width+frame/8)%Width,y=255-(k%188+frame/(6+i%7))%188;
                if((i+frame/10)%17==0)Star(x,y,2,Lemon);else D(x,y,Lily);
            }
        }
        void Rock(Flower f,int index,bool used,bool wanted,int frame){
            int x=f.X,y=River-f.Y,r=f.R;
            int top=used?Sun:wanted?Blue:Muted;
            int shade=used?Sand:wanted?Fern:Leaf;
            for(int i=-r;i<=r;i++){
                int h=6+(r-System.Math.Abs(i))*3/4+R((i+91*index)/3)%8;
                Bar(x+i,y+1,1,h,Black);
                if(i>-r && i<r)Bar(x+i,y+2,1,h-4,i/5%2==0?Dim:Coal);
                if(i%13==0)Bar(x+i,y+4,1,h+6,Leaf);
                if(i%5==0)Oval(x+i,y+2,3,3+R(i)%4,shade);
                if(i%8==0)Oval(x+i,y+4,2,2,top);
            }
            Bar(x-r,y-1,r*2+1,2,Black);Bar(x-r+1,y-1,r*2-1,1,top);
            for(int k=-r+3;k<r-2;k+=8)Leaflet(x+k,y-1,k%3==1?1:-1,3+R(k+12)%4,shade);
            int Y=y+12;
            Star(x,Y,9,Black);Star(x,Y,7,top);Star(x,Y,6,Black);
            Head(x,Y-2,(index+1).ToString(),top);
            if(wanted){
                int lift=(frame/10)%3;
                for(int j=0;j<4;j++)Bar(x-4+j,y-22+lift+j,9-2*j,1,Black);
                Bar(x-2,y-21+lift,5,1,Blue);
            }
        }
        void Petal(int x,int y,int col,int inside,int tilt){
            for(int n=0;n<6;n++){
                double a=(n*60+tilt)*System.Math.PI/180;
                int dx=(int)System.Math.Round(7*System.Math.Cos(a)),dy=(int)System.Math.Round(7*System.Math.Sin(a));
                Oval(x+dx,y+dy,4,4,Black);
                Oval(x+dx,y+dy-1,3,3,n%2==0?col:inside);
            }
            Oval(x,y,6,6,Black);Oval(x,y,4,4,inside);Oval(x,y,2,2,Black);
        }
        void Vine(Stem s,Moth a,int state,int time){
            bool live=state==0;
            int x=s.Tip(live?a.Clock:0),y=River-s.Y;
            int shade=live?Coal:Dim;
            Stroke(x,32,x,y,shade,3);
            for(int n=42;n<y-12;n+=10)Leaflet(x,n,n%20==2?-1:1,5,shade);
            if(live&&s.Slide!=0){
                Bar(s.X-s.Slide,44,2*s.Slide+1,4,Coal);
                Bar(s.X-s.Slide,45,2*s.Slide+1,1,Blue);
                Bar(x-3,42,7,7,Coal);Star(x,45,2,Sun);
            }
            Petal(x,y,live?Red:Leaf,live?Lemon:Muted,live?time/4%60:0);
            if(state>0||(state==0&&a.Charged))return;
            int u=s.BudX,v=River-s.BudY;
            for(int k=0;k<20;k++){
                double f=(18*k+(live?time%18:0))*System.Math.PI/180;
                int dx=(int)System.Math.Round(s.Radius*System.Math.Cos(f)),dy=(int)System.Math.Round(s.Radius*System.Math.Sin(f));
                Star(u+dx,v+dy,1,shade);D(u+dx,v+dy,live?Lemon:Muted);
            }
            Star(u,v,9,shade);Star(u,v,7,live?Sun:Muted);Star(u,v,4,live?Lemon:Leaf);D(u,v,Black);
        }
    }
}
