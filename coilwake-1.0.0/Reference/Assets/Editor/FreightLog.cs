using System;
using System.IO;
using System.Collections.Generic;
using System.Text;
namespace Coilwake
{
    public sealed class FreightLog
    {
        static readonly string[] flags={"ok","clear","wreck","timeout"};
        public static string Snapshot(Mast m)
        {
            var sb=new StringBuilder();
            sb.Append(string.Join(",",m.pilot.x,m.pilot.y,m.aim.x,m.aim.y,m.hp,m.hurt,m.grace,m.burst,m.rest,m.delay,m.prev,m.points,m.Total,m.combo,m.BestChain,m.cut,m.casts,m.taken,m.shots,m.sent,m.returns,m.strikes,m.Shields,m.Bounced,m.stamps,(int)m.state,m.dash.x,m.dash.y));
            foreach(var r in m.rotors)sb.Append("|"+string.Join(",",(int)r.way,r.p.x,r.p.y,r.v.x,r.v.y,r.seen));
            foreach(var f in m.foes)sb.Append("|"+string.Join(",",f.hp,f.pos.x,f.pos.y,f.alarm,f.target.x,f.target.y,f.volleys,f.age,f.tint,f.glint,f.active));
            sb.Append("|");
            for(int j=0;j<m.sparks.Length;j++){
                var s=m.sparks[j];if(s.live)sb.Append(j+","+s.source+","+s.p+","+s.v+";");
            }
            return sb.ToString();
        }
        static StreamWriter Book(string dir,string name){
            var file=new StreamWriter(Path.Combine(dir,name),false,new UTF8Encoding(false));file.NewLine="\n";return file;
        }
        public static void Run(string dir)
        {
            Directory.CreateDirectory(dir);
            using(var data=Book(dir,"flight.tsv"))
            using(var events=Book(dir,"marks.csv"))
            using(var totals=Book(dir,"arrival.csv")){
                data.WriteLine("run\tyard\ttick\tkeys\tstate");
                events.WriteLine("run,yard,tick,tag,slot,target,value,x,y");
                totals.WriteLine("run,yard,ticks,hull,casts,caught,cuts,best,score,status");
                foreach(int gold in new[]{0,1})for(int stage=1;stage<=5;stage++){
                    var m=new Mast(stage);
                    foreach(var k in Route.Read(stage,m,gold==1)){
                        int evt=m.stamps;m.Tick(k);
                        data.WriteLine(gold+"\t"+stage+"\t"+m.t+"\t"+k+"\t"+Snapshot(m));
                        while(evt<m.stamps)events.WriteLine(gold+","+stage+","+m.At(evt++));
                        if(m.state!=Result.Flying)break;
                    }
                    totals.WriteLine(string.Join(",",gold,stage,m.t,m.hp,m.casts,m.sent,m.cut,m.BestChain,m.Total,flags[(int)m.state]));
                }
            }
            using(var grid=Book(dir,"recall.csv")){
                grid.WriteLine("recall,wait,armor,score,caught,closest_tick,step,slot,x,y,d2");
                for(int r=Gauge.First;r<=Gauge.Last;r++)for(int d=0;d<=Gauge.Wait;d++){
                    var m=new Mast(1);int best=int.MaxValue,a=0,b=0,c=0;P spot=default;
                    for(int i=1;i<=Gauge.Until;i++){
                        m.Tick(Gauge.Act(i,r,d));
                        for(int j=0;j<3;j++){
                            Rotor disc=m.rotors[j];if(disc.way!=Way.Back)continue;
                            for(int q=1;q<=24;q++){
                                P p=disc.last+disc.v.Slice(q,24);int dd=(p-m.foes[2].pos).Sqr;
                                if(dd>=best)continue;
                                best=dd;spot=p;a=i;b=q;c=j;
                            }
                        }
                    }
                    if(m.foes[2].hp!=(r<37?4:r<47?2:r<58+d?0:6)||m.sent!=3)throw new Exception("grid "+r+" "+d+" hp "+m.foes[2].hp+" sent "+m.sent);
                    grid.WriteLine(string.Join(",",r,d,m.foes[2].hp,m.Total,m.sent,a,b,c,spot.x,spot.y,best));
                }
            }
        }
    }
}
