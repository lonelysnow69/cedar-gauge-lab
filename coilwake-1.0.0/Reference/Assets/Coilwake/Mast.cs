// All gameplay, including interactive aim and the acceptance flights, goes through Tick.
using System;
namespace Coilwake
{
    public enum Way { Ready, Cast, Pinned, Back }
    public struct Rotor
    {
        public P p,v,last;
        public Way way;
        public int seen;
    }
    public struct Spark
    {
        public P p,v;
        public int source;
        public bool live;
    }
    public enum Mark { Launch, Clamp, Recall, Catch, Slice, Damage, Shatter, Volley, Burn, Shift, Repel, Knock }
    public struct Stamp
    {
        public Mark tag;public P p;public int tick,slot,id,value;
        public override string ToString()=>tick+","+tag+","+slot+","+id+","+value+","+p;
    }
    public enum Result { Flying, Cleared, Wreck, Time }
    public sealed class Mast
    {
        public const int Max=10800, Life=6, Slots=160;
        public Cargo yard;
        public P pilot,aim,dash;
        public Foe[] foes;
        public Rotor[] rotors=new Rotor[Cargo.Capacity];
        public Spark[] sparks=new Spark[Slots];
        public Stamp[] log=new Stamp[128];
        public Result state;
        public int t,hp=Life,hurt,grace,burst,rest,delay,prev,points,combo,cut,casts,taken,shots,sent,returns,stamps,strikes;
        public int BestChain,Shields,Bounced;
        public int Total=>Math.Max(0,points + (state==Result.Cleared?hp*75+Math.Max(0,1800-t)/2:0));
        public bool CoreLocked{get{foreach(var f in foes)if(f.kind==Kind.Relay&&f.hp>0)return true;return false;}}
        public int Loaded{get{int n=0;foreach(var r in rotors)if(r.way==Way.Ready)n++;return n;}}
        public int Remaining{get{int n=0;foreach(var f in foes)if(f.hp>0)n++;return n;}}
        public Mast(int stage)
        {
            yard=new Cargo(stage);pilot=yard.origin;aim=new P(1,0);
            foes=(Foe[])yard.roster.Clone();
            for(int i=0;i<rotors.Length;i++)rotors[i].last=rotors[i].p=pilot;
        }
        public Mast Copy()
        {
            var m=(Mast)MemberwiseClone();
            m.foes=(Foe[])foes.Clone();m.rotors=(Rotor[])rotors.Clone();
            m.sparks=(Spark[])sparks.Clone();m.log=(Stamp[])log.Clone();
            return m;
        }
        public Stamp At(int i)=>log[i%log.Length];
        void Note(Mark tag,P where,int slot=-1,int id=-1,int value=0)
        {
            log[stamps%log.Length]=new Stamp{tag=tag,p=where,tick=t,slot=slot,id=id,value=value};stamps++;
        }
        public int Closest()
        {
            int pick=-1,d=int.MaxValue;bool lockOn=CoreLocked;
            for(int i=0;i<foes.Length;i++){
                Foe f=foes[i];if(f.hp==0||(lockOn&&f.kind==Kind.Engine))continue;
                int n=(pilot-f.pos).Sqr;
                if(n<d){pick=i;d=n;}
            }
            return pick;
        }
        void Move(P vec)
        {
            int n=Math.Max(Math.Abs(vec.x),Math.Abs(vec.y));P old=default;
            for(int k=1;k<=n;k++){
                P to=vec.Slice(k,n);P p=new P(pilot.x+to.x-old.x,pilot.y);
                if(!yard.Stone(p,Cargo.Hull))pilot=p;
                p=new P(pilot.x,pilot.y+to.y-old.y);
                if(!yard.Stone(p,Cargo.Hull))pilot=p;
                old=to;
            }
        }
        void Helm(Keys input)
        {
            bool shift=input.Has(Keys.Dash)&&(prev&Keys.Dash)==0&&rest==0;
            if(shift){
                dash=(input.move.Zero?(input.aim.Zero?aim:input.aim):input.move).Speed(12);
                rest=78;burst=7;grace=Math.Max(grace,10);Note(Mark.Shift,pilot);
            }
            if(burst>0){Move(dash);burst--;}
            else Move(input.move.Speed(3));
            if(!input.aim.Zero)aim=input.aim;
            if(input.Has(Keys.Assist)){
                int i=Closest();
                if(i>=0&&!foes[i].pos.Equals(pilot))aim=foes[i].pos-pilot;
            }
            bool pull=input.Has(Keys.Recall)&&(prev&Keys.Recall)==0;
            if(pull){
                combo=0;
                for(int i=0;i<rotors.Length;i++){
                    ref var r=ref rotors[i];
                    if(r.way!=Way.Cast&&r.way!=Way.Pinned)continue;
                    r.way=Way.Back;r.seen=0;returns++;Note(Mark.Recall,r.p,i);
                }
            }else if(input.Has(Keys.Fire)&&delay==0){
                for(int i=0;i<rotors.Length;i++)if(rotors[i].way==Way.Ready){
                    rotors[i]=new Rotor{p=pilot,last=pilot,v=aim.Speed(18),way=Way.Cast};
                    delay=10;casts++;Note(Mark.Launch,pilot,i);break;
                }
            }
            prev=input.bits;
        }
        void Shoot(int id,P v)
        {
            if(v.Zero)v=new P(-4,0);
            for(int j=0;j<sparks.Length;j++)if(!sparks[j].live){
                sparks[j]=new Spark{source=id,p=foes[id].pos,v=v,live=true};
                shots++;return;
            }
            throw new InvalidOperationException("projectile capacity");
        }
        void Watch()
        {
            for(int i=0;i<foes.Length;i++){
                ref Foe f=ref foes[i];
                if(f.tint>0)f.tint--;if(f.glint>0)f.glint--;
                if(f.hp==0)continue;
                f.age++;
                int phase=f.age%240;
                f.pos=f.root+f.track.Slice(phase<=120?phase:240-phase,120);
                if(f.alarm>18)f.target=pilot;
                if(--f.alarm>0)continue;
                f.volleys++;
                P line=f.target-f.pos;
                if(line.Zero)line=new P(-64,0);
                P cross=new P(-line.y,line.x);
                bool engine=f.kind==Kind.Engine,hot=engine&&f.hp<=24;
                int speed=f.kind==Kind.Rail||hot?5:4;
                Shoot(i,line.Speed(speed));
                if(f.kind==Kind.Brace||engine){
                    Shoot(i,(line*3+cross).Speed(speed));
                    Shoot(i,(line*3-cross).Speed(speed));
                }
                if(engine){
                    Shoot(i,(line+cross).Speed(speed));Shoot(i,(line-cross).Speed(speed));
                    if(hot){
                        Shoot(i,cross.Speed(speed));Shoot(i,(cross*(-1)).Speed(speed));
                    }
                }
                f.alarm=hot?70:f.period;f.active=t;Note(Mark.Volley,f.pos,-1,i,f.volleys);
            }
        }
        void Wound(P p,int who)
        {
            if(grace>0||hp<=0)return;
            hp--;hurt=13;grace=60;taken++;combo=0;
            Note(Mark.Burn,p,-1,who,hp);
        }
        void Strike(int i,ref Rotor r,bool shield)
        {
            for(int j=0;j<foes.Length;j++){
                ref Foe f=ref foes[j];
                if(f.hp==0||(r.seen&(1<<j))!=0||!r.p.Near(f.pos,f.Radius+Cargo.Disc))continue;
                r.seen|=1<<j;
                bool returning=r.way==Way.Back;
                if((f.kind==Kind.Engine&&shield)||(!returning&&f.Armored)){
                    f.glint=9;Bounced++;Note(Mark.Repel,r.p,i,j);continue;
                }
                int dealt=Math.Min(f.hp,returning?2:1);
                f.hp-=dealt;f.tint=7;strikes++;
                if(returning){combo++;BestChain=Math.Max(BestChain,combo);}
                points+=10*dealt+(returning?5*Math.Min(combo,10):0);
                Note(Mark.Damage,r.p,i,j,dealt);
                if(f.hp==0){points+=100;Note(Mark.Shatter,f.pos,i,j);}
            }
        }
        void Fly()
        {
            // All rotors see the same relay state throughout this tick.
            bool shield=CoreLocked;
            for(int i=0;i<rotors.Length;i++){
                ref Rotor r=ref rotors[i];r.last=r.p;
                if(r.way==Way.Ready)r.last=r.p=pilot;
                if(r.way==Way.Back){
                    P d=pilot-r.p;r.v=d.Sqr<=24*24?d:d.Speed(24);
                }
            }
            int active=sparks.Length;
            while(active>0&&!sparks[active-1].live)active--;
            for(int step=1;step<=Cargo.Phases;step++){
                for(int i=0;i<rotors.Length;i++){
                    ref Rotor r=ref rotors[i];
                    if(r.way==Way.Ready||r.way==Way.Pinned)continue;
                    P next=r.last+r.v.Slice(step,Cargo.Phases);
                    if(r.way==Way.Cast&&yard.Stone(next,Cargo.Disc)){
                        r.way=Way.Pinned;r.v=default;Note(Mark.Clamp,r.p,i);continue;
                    }
                    r.p=next;Strike(i,ref r,shield);
                }
                for(int j=0;j<active;j++){
                    ref Spark s=ref sparks[j];if(!s.live)continue;
                    s.p+=s.v.Slice(step,Cargo.Phases)-s.v.Slice(step-1,Cargo.Phases);
                    if(yard.Stone(s.p,Cargo.Shot)){s.live=false;continue;}
                    for(int i=0;i<rotors.Length;i++){
                        Rotor r=rotors[i];
                        if(r.way!=Way.Back||!r.p.Near(s.p,Cargo.Disc+Cargo.Shot))continue;
                        s.live=false;cut++;points+=25;rest=Math.Max(0,rest-12);
                        Note(Mark.Slice,s.p,i,s.source,cut);break;
                    }
                    if(s.live&&s.p.Near(pilot,Cargo.Hull+Cargo.Shot)){
                        if(grace>0){Shields++;Note(Mark.Knock,s.p,-1,s.source);}
                        Wound(s.p,s.source);s.live=false;
                    }
                }
            }
            for(int i=0;i<rotors.Length;i++){
                ref Rotor r=ref rotors[i];
                if(r.way==Way.Back&&r.p.Equals(pilot)){
                    sent++;Note(Mark.Catch,pilot,i);r=new Rotor{p=pilot,last=pilot};
                }
            }
        }
        public void Tick(Keys input)
        {
            if(state!=Result.Flying)return;
            t++;if(hurt>0)hurt--;if(rest>0)rest--;if(grace>0)grace--;if(delay>0)delay--;
            Watch();Helm(input);Fly();
            for(int i=0;i<foes.Length;i++){
                var f=foes[i];if(f.hp>0&&pilot.Near(f.pos,Cargo.Hull+f.Radius))Wound(pilot,i);
            }
            if(hp==0)state=Result.Wreck;
            else if(Remaining==0)state=Result.Cleared;
            else if(t>=Max)state=Result.Time;
        }
    }
}
