using System;
namespace Moonfold
{
    public sealed partial class Theatre
    {
        public static float Cell(Stage b)=>Math.Min(88f,718f/(b.Width+b.Height));
        static float Mid(Stage b)=>(b.Width-1)*.5f;
        public static float X(Stage b,int k)=>640+Cell(b)*(k%b.Width-Mid(b)-k/b.Width+(b.Height-1)*.5f);
        public static float Y(Stage b,int k)=>371+Cell(b)*.54f*(k%b.Width-Mid(b)+k/b.Width-(b.Height-1)*.5f);
        void Ticket(float x,float y,float u,float v,int side,int lid,int band)
        {
            float rise=v*.64f;
            Shape(Jet,x-u,y,x+u,y,x+u,y+rise+4,x,y+rise+v+4,x-u,y+rise+4);
            Shape(side,x-u,y,x,y+v,x,y+v+rise,x-u,y+rise);
            Shape(Mix(side,Jet,.36f),x+u,y,x,y+v,x,y+v+rise,x+u,y+rise);
            Trace(band,1.4f,x-u,y+rise-4,x,y+rise+v-4,x+u,y+rise-4);
            for(int i=0;i<2;i++)
            {
                float p=i==0?-u*.72f:u*.72f;
                Dot(x+p,y+.28f*v+.45f*rise,2,band);
            }
            Rhomb(x,y,u,v,band);Rhomb(x,y,u-3,v-2,lid);
            Trace(Mix(lid,Milk,.42f),1.4f,x-u+7,y,x,y-v+3,x+u-7,y);
        }
        void Tile(Director d,int i,float x,float y,float u,float v)
        {
            Stage st=d.Board;Pose m=d.Act.Now;
            bool even=(i%st.Width+i/st.Width)%2==0;
            int body=even?0xF9DFA1:0xE6BD79,lid=even?0xFCE7BA:0xF5D697,baseColor=0xA8583D,band=0xFFE9B6;
            char kind=st.Map[i];
            switch(kind)
            {
                case 'p':baseColor=0x9E484B;lid=0xCD8858;band=Butter;break;
                case 'g':baseColor=0x44314C;lid=st.Open(m)?0x55C796:0x542D47;band=st.Open(m)?Ice:0xFFAA6A;break;
                case 'a':baseColor=0x923849;lid=Coral;band=0xFFDF85;break;
                case 'b':baseColor=0x214C6A;lid=0x3DA5AC;band=Ice;break;
                case '~':baseColor=0x7E544E;lid=0xC09373;band=0xFFDFC2;break;
            }
            Ticket(x,y,u,v,baseColor,lid,band);
            if(kind=='a'||kind=='b')
            {
                bool fox=kind=='a',good=fox?m.Fox==i:m.Hare==i;
                Oval(x,y,u*.53f,v*.56f,fox?Rust:Petrel);Oval(x,y,u*.46f,v*.45f,lid);
                if(fox)Shape(Cream,x-.29f*u,y-.27f*v,x,y-.13f*v,x+.29f*u,y-.27f*v,x+.22f*u,y+.09f*v,x,y+.29f*v,x-.22f*u,y+.09f*v);
                else
                {
                    Oval(x,y+.09f*v,u*.19f,v*.17f,Cream);
                    for(int a=-1;a<=1;a+=2)Oval(x+a*u*.1f,y-.14f*v,u*.059f,v*.227f,Cream);
                }
                for(int a=-1;a<=1;a+=2){Lamp(x+a*u*.7f,y,good?9:5,good?Milk:Butter);}
                if(good)Trace(Cream,2,x-7,y+v+7,x-3,y+v+11,x+6,y+v+4);
            }
            else if(kind=='p')
            {
                float z=y-(st.Open(m)?0:6);
                Oval(x,y+3,u*.53f,v*.56f,Plum);Oval(x,z+2,u*.49f,v*.51f,Bronze);
                Oval(x,z-1,u*.48f,v*.5f,st.Open(m)?Tea:Butter);
                Oval(x,z-1,u*.36f,v*.37f,st.Open(m)?0x256F64:Coral);
                Rhomb(x,z,u*.15f,v*.19f,Cream);
                for(int a=-1;a<=1;a+=2)Rhomb(x+a*u*.7f,y,6,4,st.Open(m)?Ice:Butter);
            }
            else if(kind=='g')
            {
                bool open=st.Open(m);
                for(int j=-2;j<=2;j++){
                    float q=j*u*.137f;
                    Line(x-u*.4f+q,y+(.4f+.137f*j)*v,x+u*.4f+q,y+(-.4f+.137f*j)*v,4,open?0x238271:0x301F3B);
                }
                for(int side=-1;side<=1;side+=2)
                {
                    float a=x+side*u*.65f;
                    Box(a-5,y-21,10,24,Bronze);Box(a-4,y-22,5,23,Gold);
                    Oval(a,y-23,8,5,Butter);Dot(a,y-29,5,open?Ice:Coral);
                }
                if(!open)
                {
                    if(!m.On(i))
                    {
                        Round(x-15,y-16,30,21,4,Gold);
                        Arc(x,y-16,9,11,Pi,2*Pi,4,Butter,15);
                        Dot(x,y-8,3.8f,Plum);Box(x-1.5f,y-8,3,8,Plum);
                    }
                    Trace(Sorbet,3,x-.65f*u,y-22,x,y-10,x+.65f*u,y-22);
                }
                else{Trace(Milk,3,x-10,y,x-1,y+5,x+12,y-6);}
            }
            else if(kind=='~')
            {
                Trace(0x764143,3,x-u*.24f,y-v*.72f,x+.18f*u,y-.25f*v,x-.2f*u,y+.1f*v,x+.13f*u,y+v*.29f,x-.03f*u,y+v*.83f);
                Trace(0x865248,2,x-.2f*u,y+.1f*v,x-.46f*u,y+.08f*v,x-.65f*u,y-.26f*v);
                Trace(0xFFE7BC,1.5f,x-u*.24f,y-v*.72f+3,x+.18f*u-6,y-.25f*v,x-.2f*u-4,y+.1f*v);
                Dot(x+.5f*u,y,2,0xFFF0CD);
            }
            else
            {
                Rhomb(x,y,.72f*u,.7f*v,body);
                Rhomb(x,y,.66f*u,.62f*v,lid);
                Lamp(x,y,u*.12f,body);
                if((kind=='A'||kind=='B')&&!m.On(i))
                    Dot(x,y,4,kind=='A'?Coral:Petrel);
            }
        }
        void StageFloor(Director d)
        {
            Stage b=d.Board;Pose m=d.Act.Now;
            float s=Cell(b),u=s-1.7f,v=.54f*s-1;
            float tick=d.Tick;
            // Tiles are back-to-front. A missing paper tile gets four empty rivets.
            for(int layer=0;layer<b.Width+b.Height-1;layer++)
            for(int j=0;j<b.Height;j++)
            {
                int col=layer-j;if(col<0||col>=b.Width)continue;
                int i=j*b.Width+col;
                if(b.Map[i]=='_')continue;
                float x=X(b,i),y=Y(b,i);
                if(!b.Hole(m,i))Tile(d,i,x,y,u,v);
                else{
                    for(int q=0;q<4;q++)
                        Dot(x+u*.73f*Cos(.5f*Pi*q),y+v*.73f*Sin(.5f*Pi*q),2.4f,Butter,180);
                    if(d.Motion>0&&!b.Hole(d.From,i))
                    {
                        float time=(Director.Span-d.Motion)/(float)Director.Span;
                        for(int f=-1;f<=1;f+=2)
                        {
                            float yy=y+52*time*time;float k=(1-time)*.8f;
                            Shape(0xDBA570,x+u*k*f,yy,x+9*f,yy+v*k,x+12*f,yy-v*k);
                        }
                    }
                }
            }
            // Keep the gold star distinct from a floor seal and from a decoration.
            for(int i=0;i<b.Map.Length;i++)
            {
                if(d.Flat || !b.Star(m,i))continue;
                float x=X(b,i),y=Y(b,i);
                float t=Sin(.062f*tick+i*3.24f);
                Oval(x,y+2,u*.265f,v*.16f,Bronze,148);
                float a=y-v*.6f+2.8f*t;
                Halo(x,a,42,39,Butter,122,9);
                Star(x,a+3,u*.35f,0xB74C1D,5,t*.13f);
                Star(x,a,u*.341f,0xF7911D,5,t*.13f);
                Star(x,a-1,u*.3f,0xFFDA41,5,t*.13f);
                Star(x-1,a-3,u*.206f,0xFFF6A0,5,t*.13f);
                Lamp(x-4,a-6,u*.13f,Milk);
            }
            if(d.Flat){Plan(d);return;}
            if(Y(b,m.Fox)>Y(b,m.Hare)){Actor(d,false);Actor(d,true);}
            else{Actor(d,true);Actor(d,false);}
        }
        void Plan(Director d)
        {
            Stage b=d.Board;Pose p=d.Act.Now;
            for(int i=0;i<b.Map.Length;i++)
            {
                if(b.Map[i]=='_'||b.Hole(p,i))continue;
                float x=X(b,i),y=Y(b,i);
                bool occupied=p.On(i);
                if(occupied)
                {
                    int hue=p.Fox==i?Coral:Petrel;
                    Dot(x,y-3,17,Jet);Dot(x,y-4,15,hue);Type(p.Fox==i?"F":"H",x,y-4,14,Milk);
                }
                if(b.Star(p,i))
                {
                    Star(x,y,19,Bronze);Star(x,y-2,17,Gold);Star(x,y-2,12,Cream);
                }
                string mark=b.Map[i]=='g'?(b.Open(p)?"OPEN":"GATE"):b.Map[i]=='p'?"PLATE":b.Map[i]=='~'?"TEAR":b.Map[i]=='a'?"FOX":b.Map[i]=='b'?"HARE":"";
                if(mark.Length!=0)
                {
                    Round(x-24,y+13,48,15,5,Jet);Type(mark,x,y+20,8.3f,Cream);
                }
                float shift=Cell(b)*.58f;
                string num=i.ToString();
                Type(num,x-shift,y,7.5f,b.Map[i]=='g'?Cream:Jet,.24f);
            }
        }
        void Actor(Director d,bool fox)
        {
            Stage b=d.Board;Pose before=d.From,now=d.Act.Now;
            int k=fox?now.Fox:now.Hare,old=fox?before.Fox:before.Hare;
            float t=1-d.Motion/(float)Director.Span;
            float q=t*t*(3-2*t),lift=Sin(Pi*t);
            float s=Cell(b),z=s*(fox?.0131f:.01185f);
            float x=X(b,old)*(1-q)+X(b,k)*q,y=Y(b,old)*(1-q)+Y(b,k)*q;
            bool jam=(d.Act.Last&(Beat.Meet|Beat.Exchange))!=0;
            float jump=old==k?(jam?6:1):s*.46f;
            float w=Sin(d.Tick*.075f+(fox?0:2));
            int face=x<618?1:x>662?-1:fox?1:-1;
            Oval(x,y,z*31,z*9,Jet,65);Oval(x,y,z*22,z*6,Jet,90);
            Puppet(x+(jam?Sin(4*Pi*t)*3:0),y-lift*jump,z,fox,face,lift,w+lift*2,((d.Tick+(fox?46:114))%199)<5);
            if(d.Motion>0&&b.Star(before,k)&&!b.Star(now,k))
                for(int i=0;i<8;i++)
                {
                    float a=i*Pi*.25f;
                    Lamp(X(b,k)+Cos(a)*t*48,Y(b,k)-t*33+Sin(a)*t*22,6*(1-t)+1,Milk);
                }
        }
    }
}
