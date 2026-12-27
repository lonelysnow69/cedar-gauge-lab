using System;
using UnityEngine;

namespace Moonfold
{
    // Cut paper drawing primitives. Screen coordinates are in the 1280 x 800 design plane.
    // Rows are kept bottom-first so the same image can go to a Texture2D or the editor printer.
    // Static data is limited to pen paths, button names and colour constants. No session state.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public sealed partial class Theatre
    {
        public const int W=1280,H=800;
        public readonly Color32[] PageImage=new Color32[W*H];
        static readonly float Pi=(float)Math.PI;
        const int Jet=0x101831, Ink=0x172440, Dark=0x172C46, Sky=0x285272, Petrel=0x357C8F;
        const int Coral=0xF46840, Rust=0xB63731, Sorbet=0xFF9760, Pink=0xF79C83, Tea=0x83D4C9, Ice=0xBAF4EA;
        const int Cream=0xFFF0CA, Milk=0xFFFBEC, Butter=0xFFDE8A, Gold=0xECB256, Bronze=0x9E5D40, Plum=0x632341;
        static float Sin(float a)=>(float)Math.Sin(a);
        static float Cos(float a)=>(float)Math.Cos(a);
        static float Root(float a)=>(float)Math.Sqrt(a);
        static float Clip(float t)=>t>1?1:t<0?0:t;
        static int Mix(int a,int b,float u)
        {
            int k=(int)(256*Clip(u)),n=256-k;
            return ((((a>>16)*n+(b>>16)*k)>>8)<<16) |
                   (((((a>>8)&255)*n+((b>>8)&255)*k)>>8)<<8) |
                   (((a&255)*n+(b&255)*k)>>8);
        }
        static Color32 RGB(int c)=>new Color32((byte)(c>>16),(byte)(c>>8),(byte)c,255);
        static int First(float a)=>(int)Math.Ceiling(a-.5f);
        void Pixel(int at,Color32 c,int a)
        {
            if(a<=0)return;
            if(a>=255){PageImage[at]=c;return;}
            Color32 v=PageImage[at];int b=256-a;
            v.r=(byte)((b*v.r+a*c.r)>>8);
            v.g=(byte)((b*v.g+a*c.g)>>8);
            v.b=(byte)((b*v.b+a*c.b)>>8);
            PageImage[at]=v;
        }
        void Row(int y,float l,float r,int c,int opacity=255)
        {
            if(y<0||y>=H||l>=W||r<=0||r<=l||opacity<=0)return;
            if(l<0)l=0;if(r>W)r=W;
            int i=(int)l,j=(int)r;
            int start=(H-1-y)*W;
            Color32 co=RGB(c);
            if(i==j){Pixel(start+i,co,(int)((r-l)*opacity));return;}
            if(i<l){Pixel(start+i,co,(int)((i+1-l)*opacity));i++;}
            if(j<r)Pixel(start+j,co,(int)((r-j)*opacity));
            if(opacity>=255){for(int t=start+i;t<start+j;t++)PageImage[t]=co;}
            else for(int t=start+i;t<start+j;t++)Pixel(t,co,opacity);
        }
        void Box(float x,float y,float w,float h,int c,int a=255)
        {
            int top=Math.Max(0,First(y)),bottom=Math.Min(H,First(y+h));
            for(int i=top;i<bottom;i++)Row(i,x,x+w,c,a);
        }
        void Fade(int y0,int y1,int a,int b)
        {
            for(int y=y0;y<y1;y++)Row(y,0,W,Mix(a,b,(y-y0)/(float)(y1-y0)));
        }
        void Oval(float x,float y,float w,float h,int c,int a=255)
        {
            if(w<=0||h<=0)return;
            int top=Math.Max(0,First(y-h)),bottom=Math.Min(H,First(y+h));
            for(int i=top;i<bottom;i++){
                float u=(i+.5f-y)/h;
                float d=w*Root(Math.Max(0,1-u*u));
                Row(i,x-d,x+d,c,a);
            }
        }
        void Dot(float x,float y,float r,int c,int a=255){Oval(x,y,r,r,c,a);}
        void Halo(float x,float y,float w,float h,int c,int a,int steps=18)
        {
            for(int i=steps;i>=1;i--)
            {
                float q=i/(float)steps;
                Oval(x,y,w*q,h*q,c,(int)(a*2.2f/steps*(1.1f-q)));
            }
        }
        void Round(float x,float y,float w,float h,float r,int c,int a=255)
        {
            r=Math.Min(r,Math.Min(w,h)/2);
            int top=Math.Max(0,First(y)),bottom=Math.Min(H,First(y+h));
            for(int i=top;i<bottom;i++){
                float u=Math.Max(0,Math.Abs(i+.5f-y-h/2)-h/2+r);
                float d=u<=0?0:r-Root(Math.Max(0,r*r-u*u));
                Row(i,x+d,x+w-d,c,a);
            }
        }
        readonly float[] cuts=new float[384];
        void Shape(int c,params float[] v){Poly(c,255,v);}
        void Poly(int c,int opacity,params float[] v)
        {
            float t=v[1],b=t;
            for(int k=3;k<v.Length;k+=2){if(v[k]<t)t=v[k];if(v[k]>b)b=v[k];}
            int end=Math.Min(H,First(b));
            for(int i=Math.Max(0,First(t));i<end;i++)
            {
                float y=i+.5f;int n=0;
                for(int k=0,p=v.Length-2;k<v.Length;p=k,k+=2)
                {
                    if((v[k+1]>y)==(v[p+1]>y))continue;
                    float x=v[k]+(v[p]-v[k])*(y-v[k+1])/(v[p+1]-v[k+1]);
                    int q=n++;
                    while(q>0&&cuts[q-1]>x){cuts[q]=cuts[q-1];q--;}
                    cuts[q]=x;
                }
                for(int j=0;j+1<n;j+=2)Row(i,cuts[j],cuts[j+1],c,opacity);
            }
        }
        readonly float[] stick=new float[8];
        void Line(float x,float y,float u,float v,float width,int c,int a=255,bool cap=true)
        {
            float r=width*.5f;
            if(Math.Abs(x-u)<.001f)Box(x-r,Math.Min(y,v),width,Math.Abs(v-y),c,a);
            else if(Math.Abs(v-y)<.001f)Box(Math.Min(x,u),y-r,Math.Abs(x-u),width,c,a);
            else
            {
                float unit=r/Root((x-u)*(x-u)+(y-v)*(y-v));
                float dx=(v-y)*unit,dy=(x-u)*unit;
                stick[0]=x-dx;stick[1]=y-dy;stick[2]=x+dx;stick[3]=y+dy;
                stick[4]=u+dx;stick[5]=v+dy;stick[6]=u-dx;stick[7]=v-dy;
                Poly(c,a,stick);
            }
            if(cap){Dot(x,y,r,c,a);Dot(u,v,r,c,a);}
        }
        void Trace(int c,float width,params float[] v)
        {for(int i=2;i<v.Length;i+=2)Line(v[i-2],v[i-1],v[i],v[i+1],width,c);}
        void Arc(float x,float y,float rx,float ry,float from,float to,float width,int c,int count=32)
        {
            float a=x+rx*Cos(from),b=y+ry*Sin(from);
            for(int i=1;i<=count;i++)
            {
                float p=from+(to-from)*i/count;
                float u=x+rx*Cos(p),v=y+ry*Sin(p);
                Line(a,b,u,v,width,c);a=u;b=v;
            }
        }
        void Rhomb(float x,float y,float w,float h,int c)
        {Shape(c,x-w,y,x,y-h,x+w,y,x,y+h);}
        void Star(float x,float y,float r,int c,int n=5,float p=0,float core=.49f)
        {
            var v=new float[4*n];
            for(int j=0;j<2*n;j++){
                float q=r*((j&1)==1?core:1),a=p+j*Pi/n;
                v[2*j]=x+q*Sin(a);v[2*j+1]=y-q*Cos(a);
            }
            Shape(c,v);
        }
        void Lamp(float x,float y,float r,int c){Star(x,y,r,c,4,0,.31f);}
        // Opaque stock with tiny fixed flecks. One pass when making a reusable set.
        void Grain(int seed,int amount)
        {
            uint z=(uint)seed;
            for(int k=0;k<PageImage.Length;k++)
            {
                z=unchecked(z*1664525+1013904223);
                int f=((int)(z>>24)*amount>>7)-amount;
                Color32 c=PageImage[k];
                c.r=(byte)Math.Max(0,Math.Min(255,c.r+f));c.g=(byte)Math.Max(0,Math.Min(255,c.g+f));
                c.b=(byte)Math.Max(0,Math.Min(255,c.b+f));PageImage[k]=c;
            }
        }
    }
}
