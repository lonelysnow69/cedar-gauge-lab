using System;
namespace Coilwake
{
    public sealed partial class Press
    {
        static int Angle(P p)=>(int)Math.Round(Math.Atan2(p.y,p.x)*180/Math.PI);
        static P Dock(P p,int a,int x,int y)=>p+Spin(a,x)+Spin(a+90,y);
        void Tug(P p,int a,int frame,bool hit,bool boost,int ghost){
            int plate=hit?Snow:Sun,edge=hit?Red:Orange,light=hit?Chalk:Butter;
            Oval(p.x+2,p.y+7,15,11,0x142438);
            for(int j=-1;j<=1;j+=2){
                P q=Dock(p,a,-10,7*j);
                Line(q,Dock(p,a,-16-(frame&3)-(boost?21:0),7*j),CyanD,5);
                Line(q,Dock(p,a,-14-(frame&3)-(boost?15:0),7*j),Ice,2);
                Line(Dock(p,a,-12,8*j),Dock(p,a,4,10*j),Ink,9);
                Line(Dock(p,a,-12,8*j),Dock(p,a,4,10*j),edge,6);
                Line(Dock(p,a,-11,8*j),Dock(p,a,3,10*j),plate,4);
                Line(Dock(p,a,-10,7*j),Dock(p,a,-5,8*j),light,2);
                Line(Dock(p,a,-4,9*j),Dock(p,a,-3,9*j),Ink,3);
            }
            Disk(p,12,Ink);Disk(p,10,edge);Disk(p+new P(0,-1),9,plate);
            Line(p,At(p,a,19),Ink,8);Line(p,At(p,a,18),Tone,5);Line(p,At(p,a,17),Chalk,2);
            Line(At(p,a,15),At(p,a,18),Ink,6);Line(At(p,a,16),At(p,a,17),Cyan,5);
            Disk(p,8,Ink);Disk(p,6,Cobalt);Disk(At(p,a,1),5,Sea);
            Line(Dock(p,a,3,-3),Dock(p,a,3,3),Cyan,3);Line(Dock(p,a,3,-2),Dock(p,a,3,1),Ice,2);
            Dot(p.x-2,p.y-3,Chalk);
            if(ghost>0)for(int i=0;i<4;i++)Arc(p,18,i*90+frame*4,51,(frame/4)%2==0?Cyan:Chalk,2);
        }
        void Remote(Foe f,int frame,bool locked){
            P o=f.pos;int a=Angle(f.target-f.pos),x=o.x,y=o.y,r=f.Radius;
            bool main=f.kind==Kind.Engine,ready=f.alarm<=18;
            int cap=f.tint>0?Snow:f.glint>0?Ice:f.kind==Kind.Relay?0xed72ec:Red;
            int fl=f.tint>0?Chalk:main?0x8f2744:0xb3284b;
            Oval(x+3,y+6,r+3,r,0x172337);
            if(main){
                for(int j=0;j<8;j++){
                    int b=j*45+frame/2;
                    P pt=At(o,b,24);Line(At(o,b,15),pt,Ink,15);
                    Line(At(o,b,16),pt,j%2==0?Red:Tone,10);Disk(pt,4,Ink);Disk(pt,2,f.hp<=24?Sun:Chalk);
                }
                Disk(o,26,Ink);Disk(o,23,fl);Disk(o,20,Night);
                for(int i=0;i<6;i++)Arc(o,23,frame*2+60*i,33,cap,3);
                if(locked){
                    for(int i=0;i<6;i++)Arc(o,35,60*i-frame,49,0xef91fc,2);
                }
            }else if(f.kind==Kind.Brace){
                for(int i=0;i<4;i++){
                    int b=45+90*i;
                    P q=At(o,b,14);Disk(q,6,Ink);Disk(q,4,cap);Disk(q,2,Chalk);
                }
                Disk(o,17,Ink);Disk(o,15,Steel);Disk(o,12,fl);
                for(int i=0;i<4;i++)Arc(o,14,90*i-24,48,cap,3);
            }else if(f.kind==Kind.Lookout){
                Kite(o,20,Ink);Kite(o,17,cap);Kite(o,12,Chalk);
                Disk(o,14,Ink);Disk(o,12,fl);
                Arc(o,12,180,110,cap,3);
            }else if(f.kind==Kind.Rail){
                Bevel(x-17,y-13,35,26,4,Ink);Bevel(x-15,y-11,31,21,3,cap);
                for(int i=0;i<4;i++)Rect(x-11+i*6,y-8,3,17,fl);
                for(int j=-1;j<=1;j+=2)Line(new P(x+j*14,y-6),new P(x+j*14,y+6),Chalk,2);
            }else{
                Kite(o,22,Ink);Kite(o,19,cap);Kite(o,16,Night);
                for(int i=0;i<4;i++){P b=At(o,i*90,15);Disk(b,4,Ink);Disk(b,2,Ice);}
                Hoop(o,12,0xda59ed,2);
            }
            int tube=r+6-(f.active>0&&frame-f.active<6?4:0);
            Line(o,At(o,a,tube),Ink,9);Line(o,At(o,a,tube-1),Chalk,5);
            Line(o,At(o,a,tube-2),fl,3);Line(At(o,a,tube-4),At(o,a,tube-2),Ink,7);
            Disk(o,main?16:10,Ink);Disk(o,main?13:8,cap);Disk(o,main?10:6,fl);Disk(o,main?8:5,Night);
            P eye=At(o,a,2);Kite(eye,main?7:4,ready?Sun:cap);Disk(eye,ready?3:2,Chalk);
            if(main)for(int i=0;i<3;i++)Arc(o,13,-frame*3+120*i,58,Chalk,2);
            if(ready){
                P q=At(o,a,tube);
                Star(q,5+(18-f.alarm)/3,Butter);
                Arc(o,r+9,-90,20*(18-f.alarm),Orange,2);
            }
            int w=main?67:31;
            int yy=y-r-10;
            Rect(x-w/2,yy,w,5,Ink);
            Rect(x-w/2+1,yy+1,Math.Max(1,(w-2)*f.hp/f.max),3,f.Armored?Sun:cap);
            if(f.Armored){
                for(int j=-1;j<=1;j+=2){Rect(x+j*2-2,yy-3,5,5,Ink);Kite(new P(x+j*3,yy-2),2,Sun);}
            }
            if(f.kind==Kind.Relay)Kite(new P(x,yy-1),3,0xef9cfc);
        }
        void Cog(P p,int radius,int phase,int rim,bool home=false){
            int s=radius;
            Disk(p,s+2,Ink);Disk(p,s+1,home?CyanD:Rust);
            for(int k=0;k<6;k++){
                int a=60*k+phase;
                Poly(Chalk,At(p,a,s+2),At(p,a+16,s),At(p,a+35,s-3),At(p,a-2,s-3));
            }
            Disk(p,s-1,rim);Disk(p,Math.Max(2,s-3),Ink);
            Hoop(p,Math.Max(2,s-4),home?Cyan:Butter);Disk(p,Math.Max(1,s-6),Snow);
        }
        void Haloes(Mast m){
            for(int j=Math.Max(0,m.stamps-128);j<m.stamps;j++){
                Stamp a=m.At(j);int age=m.t-a.tick;
                if(age>19)continue;
                P p=a.p;int z=19-age;
                if(a.tag==Mark.Shatter||a.tag==Mark.Burn){
                    if(age<11)Hoop(p,10+age*2,age<4?Chalk:Orange,age<4?3:1);
                    for(int i=0;i<15;i++){
                        int h=Grain(i*19+j);P v=Spin(h%360,5+(age+1)*(1+h%3));
                        P q=p+v+new P(0,age*age/26);
                        Line(q,q+Spin(h%360,1+z/4),i%3==0?Ink:i%3==1?Sun:Red,1+z/7);
                    }
                    if(age<=3)Star(p,26-4*age,Chalk);
                }
                if(a.tag==Mark.Slice||a.tag==Mark.Damage||a.tag==Mark.Repel){
                    int col=a.tag==Mark.Repel?0xef9cfc:Cyan;
                    if(age<10){
                        for(int i=0;i<5;i++)Line(At(p,72*i+j,age+2),At(p,72*i+j,12+age),i%2==0?col:Chalk,2);
                        if(age<4)Star(p,9-2*age,Chalk);
                    }
                    if(a.tag!=Mark.Damage){
                        bool recent=false;
                        for(int q=j+1;q<m.stamps;q++){
                            Stamp later=m.At(q);
                            if(later.tag==a.tag&&(later.id==a.id||later.p.Near(p,38)))recent=true;
                        }
                        if(recent||a.tag==Mark.Repel&&(age>7||m.foes[a.id].hp==0))continue;
                        string call=a.tag==Mark.Slice?"CUT +25":"PLATE";
                        p.x=Math.Min(733,Math.Max(p.x,35));p.y=Math.Max(p.y,68+age);
                        Mid(p.x+1,p.y-age-11,call,Ink);Mid(p.x,p.y-age-12,call,col);
                    }
                }
                if(a.tag==Mark.Catch&&age<8)Hoop(p,8+age*2,Cyan);
                if(a.tag==Mark.Shift&&age<12)Hoop(p,10+age,Ice);
            }
        }
        void Field(Mast m,bool scans){
            Backdrop(m.yard);
            if(m.CoreLocked){
                foreach(Coilwake.Foe f in m.foes)if(f.hp>0&&f.kind==Kind.Relay){
                    P p=m.foes[0].pos;
                    Dash(f.pos,p,0x552561,8,13,m.t%13,3);Dash(f.pos,p,0xe58afb,8,13,m.t%13);
                }
            }
            foreach(var f in m.foes)if(f.hp>0&&f.alarm<=18){
                P d=f.target-f.pos;
                P end=f.pos;
                for(int k=0;k<250;k++){end+=d.Speed(4);if(m.yard.Stone(end,5))break;}
                Dash(f.pos,end,0x992849,6,11,m.t%11,3);
                Dash(f.pos,end,Butter,6,11,m.t%11);
            }
            foreach(var r in m.rotors){
                if(r.way==Way.Ready)continue;
                if(r.way==Way.Pinned){
                    Dash(r.p,m.pilot,0x8bc6c6,2,8,m.t%8);
                    for(int k=0;k<3;k++)Arc(r.p,13,k*120+m.t*3,65,Sun,2);
                }else{
                    bool ret=r.way==Way.Back;int a=Angle(r.v);
                    if(ret)Dash(r.p,m.pilot,Ice,2,8,m.t%8);
                    Line(r.p,At(r.p,a,ret?-48:-31),ret?CyanD:Rust,6);
                    Line(r.p,At(r.p,a,ret?-42:-27),ret?Cyan:Sun,4);
                    Line(r.p,At(r.p,a,-22),Chalk,2);
                }
            }
            foreach(var f in m.foes)if(f.hp>0)Remote(f,m.t,m.CoreLocked);
            int drift=Angle(m.aim);
            P tip=At(m.pilot,drift,51);
            Dash(At(m.pilot,drift,21),tip,Chalk,2,6,m.t%6);
            Hoop(tip,4,Ink,2);Cross(tip,5,Butter);
            Tug(m.pilot,drift,m.t,m.hurt>6,m.burst>0,m.grace);
            foreach(var s in m.sparks)if(s.live){
                P p=s.p;Line(p,p-s.v*3,Ash,6);Line(p,p-s.v*2,Red,3);
                Disk(p,7,Ink);Disk(p,6,Red);Disk(p,4,Orange);Disk(p,3,Chalk);
            }
            foreach(var r in m.rotors)if(r.way!=Way.Ready)Cog(r.p,Cargo.Disc,m.t*(r.way==Way.Back?-21:21),r.way==Way.Back?Cyan:Sun,r.way==Way.Back);
            Haloes(m);
            if(scans){
                foreach(var b in m.yard.blocks)Boxed(b.x,b.y,b.w+1,b.h+1,Red);
                foreach(var s in m.sparks)if(s.live)Hoop(s.p,Cargo.Shot,Snow);
                foreach(var f in m.foes)if(f.hp>0)Hoop(f.pos,f.Radius,Green);
                foreach(var r in m.rotors)if(r.way!=Way.Ready){Hoop(r.p,Cargo.Disc,Ice);Line(r.last,r.p,Cyan);}
                Hoop(m.pilot,Cargo.Hull,Sun);Dot(m.pilot,Red);
            }
            if(m.hurt>=8)for(int j=0;j<3;j++)Boxed(36+j,54+j,697-2*j,329-2*j,Red);
        }
    }
}
