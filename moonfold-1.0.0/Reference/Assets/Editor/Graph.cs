using UnityEditor;
using UnityEngine;
using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using System.Security.Cryptography;
namespace Moonfold
{
    public static partial class Checks
    {
        static string Dir(string leaf)=>Path.Combine(Directory.GetParent(Application.dataPath).FullName,leaf);
        [MenuItem("Moonfold/Verify, record and print")]
        public static void Verify()
        {
            if(EditorApplication.isPlaying||!File.Exists(House))throw new InvalidOperationException("open the project in Edit mode");
            Debug.Log("MOONFOLD: verify on "+Application.unityVersion);
            var book=new Book();
            string info=book.Audit(Dir("LocalChecks"));
            Render();
            Debug.Log("MOONFOLD: Verify OK "+info);
        }
    }
    public sealed partial class Book
    {
        int assertions,turns,layers,edges,walks,changes,jams;
        readonly StringBuilder graph=new StringBuilder("act,depth,fresh,tests,children,sha256\n");
        readonly StringBuilder scores=new StringBuilder("act,word,optimal,count,first_seen\n");
        readonly StringBuilder steps=new StringBuilder("act,beat,fox_key,hare_key,fox,hare,queue,dark,gone,flags,win\n");
        readonly StringBuilder stress=new StringBuilder("act,serial,command,position,fox,hare,queue,dark,gone,note,win,spent,redo\n");
        readonly string[] optimal={"URUU","URDLDD","DRURRDLD","UDLLUURRRD","DUL.DLRUULULRD",
            "UUDRDRRURLDLLUURD","RULUUURRRURLDDRD","RDRRDDRRDRDUUULUDUUR"};
        readonly int[] solutions={8,1,1,9,1,3,1,9};
        void Need(bool condition,string caption)
        {
            assertions++;
            if(!condition)throw new InvalidOperationException("Moonfold proof failed at "+caption);
        }
        static string Hex(byte[] a)=>BitConverter.ToString(a).Replace("-","").ToLowerInvariant();
        static int Flag(bool ok)=>ok?1:0;
        static int Code(Pose p)=>((((p.Fox*64+p.Hare)*125+p.Tape)*16+p.Dark)*16+p.Gone);
        void Matrix(Stage b,int id)
        {
            // For every state first reached at depth strictly below the optimum, enumerate all five commands.
            // Each per-depth block contains source state then destination and flags for U,R,D,L,wait.
            var front=new List<Pose>{b.Start};
            var reached=new HashSet<Pose>{b.Start};
            int stop=Programmes.Gold[id];
            for(int depth=0;depth<stop;depth++)
            {
                front.Sort((x,y)=>Code(x).CompareTo(Code(y)));
                var after=new List<Pose>();
                using(var stream=new MemoryStream(44*front.Count))
                using(var writer=new BinaryWriter(stream))
                using(var digest=SHA256.Create())
                {
                    foreach(Pose p in front)
                    {
                        Need(!b.Won(p),"early goal");
                        writer.Write(Code(p));
                        for(int j=0;j<5;j++)
                        {
                            Pose q=b.Step(p,(Cue)j,out Beat events);
                            Need(q.Fox!=q.Hare&&b.Map[q.Fox]!='_'&&b.Map[q.Hare]!='_',"occupancy");
                            Need(!b.Hole(q,q.Fox)&&!b.Hole(q,q.Hare),"standing gap");
                            Need((q.Dark|p.Dark)==p.Dark&&(q.Gone|p.Gone)==q.Gone,"irreversibility inside a turn");
                            Need(q.Tape% (b.Delay==1?1:b.Delay==2?5:25)==p.Tape/5,"shift");
                            if((events&(Beat.Meet|Beat.Exchange))!=0){
                                Need(q.Fox==p.Fox&&q.Hare==p.Hare,"collision moved");jams++;
                            }
                            if((events&Beat.GateEntry)!=0)Need(b.Open(p),"gate sampling");
                            if(reached.Add(q))after.Add(q);
                            writer.Write(Code(q));writer.Write((int)events);
                            edges++;
                        }
                    }
                    writer.Flush();
                    Need(stream.Length==44*front.Count,"record width");
                    stream.Position=0;
                    graph.Append(id+1).Append(',').Append(depth).Append(',').Append(front.Count).Append(',')
                      .Append(front.Count*5).Append(',').Append(after.Count).Append(',').Append(Hex(digest.ComputeHash(stream))).Append('\n');
                }
                front=after;layers++;
            }
            Need(front.Exists(p=>b.Won(p)),"no goal on target layer");
            // reached comes from the independently enumerated per-depth graph.
            var exact=new Route(b,b.Start,b.Limit,reached.Count);
            Need(exact.Found&&!exact.Cut&&exact.Size==reached.Count&&exact.Word==optimal[id]&&
                 exact.Count==solutions[id],"exact first-winning-layer cap "+id);
            var shortCap=new Route(b,b.Start,b.Limit,reached.Count-1);
            Need(shortCap.Cut&&!shortCap.Found&&shortCap.Size==reached.Count-1,"cap signal "+id);
            scores.Append(id+1).Append(',').Append(optimal[id]).Append(',').Append(stop).Append(',').Append(solutions[id]).Append(',').Append(reached.Count).Append('\n');
        }
        void Script(Stage b,int id)
        {
            var act=new Rehearsal(b);Route route=act.Suggest();
            Need(!route.Cut&&route.Found&&route.Word==optimal[id]&&route.Count==solutions[id],"optimal route or multiplicity "+id);
            Need(!new Route(b,b.Start,route.Word.Length-1).Found,"shorter possible");
            var checkpoints=new List<Pose>{act.Now};
            foreach(char key in route.Word)
            {
                char echo=Stage.Legend[(int)b.Turn(b.Old(act.Now))];
                Need(act.Push(Stage.Parse(key)),"refused input");
                Pose a=act.Now;
                checkpoints.Add(a);
                steps.Append(id+1).Append(',').Append(act.BeatNo).Append(',').Append(key).Append(',').Append(echo)
                  .Append(',').Append(a.Fox).Append(',').Append(a.Hare).Append(',').Append(b.Strip(a)).Append(',')
                  .Append(a.Dark).Append(',').Append(a.Gone).Append(',').Append((int)act.Last).Append(',').Append(Flag(act.Win)).Append('\n');
                turns++;
            }
            Need(act.Win&&!act.Push(Cue.Rest)&&!act.Out,"victory is terminal");
            for(int j=route.Word.Length-1;j>=0;j--)Need(act.Back()&&act.Now.Equals(checkpoints[j]),"history back");
            Need(!act.Back(),"undo origin");
            for(int j=1;j<checkpoints.Count;j++)Need(act.Forward()&&act.Now.Equals(checkpoints[j]),"history forward");
            Need(!act.Forward()&&act.Win,"redo end");
            Need(act.Back()&&act.CanRedo&&act.Push(Cue.West)&&!act.CanRedo,"branch truncates");
            act.Reset();
            for(int i=0;i<b.Limit;i++)Need(act.Push(Cue.Rest),"time allowance");
            Need(act.Out&&!act.Push(Cue.East)&&act.Back()&&!act.Out&&act.Forward()&&act.Out,"out of turns");
        }
        void Walk(Stage b,int id)
        {
            var a=new Rehearsal(b);
            uint seed=unchecked((uint)(48203+id));
            for(int i=1;i<=1200;i++){
                seed=unchecked(seed*1664525+1013904223);
                int key=(int)(seed>>28);
                char command=key==15?'!':key==14?'>':key>=11?'<':Stage.Legend[key%5];
                if(a.Win||a.Out)command=key<9?'<':'!';
                bool branch=false;
                if(command=='!')a.Reset();
                else if(command=='<')a.Back();
                else if(command=='>')a.Forward();
                else{branch=a.CanRedo;a.Push(Stage.Parse(command));}
                if(branch)changes++;
                Pose p=a.Now;
                Need(a.BeatNo<=b.Limit&&a.Score.Length==a.BeatNo&&!p.Equals(default(Pose)),"walk");
                stress.Append(id+1).Append(',').Append(i).Append(',').Append(command).Append(',').Append(a.BeatNo)
                    .Append(',').Append(p.Fox).Append(',').Append(p.Hare).Append(',').Append(b.Strip(p))
                    .Append(',').Append(p.Dark).Append(',').Append(p.Gone).Append(',').Append((int)a.Last)
                    .Append(',').Append(Flag(a.Win)).Append(',').Append(Flag(a.Out)).Append(',').Append(Flag(a.CanRedo)).Append('\n');
                walks++;
            }
        }
        public string Audit(string path)
        {
            Directory.CreateDirectory(path);Witnesses();Modes();
            for(int i=0;i<Programmes.Acts.Length;i++)
            {
                Stage stage=Programmes.Acts[i];
                Script(stage,i);Matrix(stage,i);Walk(stage,i);
            }
            foreach(var pair in new[]{("graph",graph),("scores",scores),("steps",steps),("walk",stress)})
                File.WriteAllText(Path.Combine(path,pair.Item1+".csv"),pair.Item2.ToString(),new UTF8Encoding(false));
            return "checks="+assertions+" goldSteps="+turns+" depths="+layers+" edges="+edges+" conflicts="+jams+" walk="+walks+" forks="+changes;
        }
    }
}
