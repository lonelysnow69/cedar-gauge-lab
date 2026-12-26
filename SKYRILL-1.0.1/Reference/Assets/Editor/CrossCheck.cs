using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Skyrill;
#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
#endif

// SKYRILL 1.0.1. All three end-to-end cases start with a new Run and only
// send keys. Edge fixtures are kept separate. No Unity code is required for logic.
namespace SkyrillReview
{
    public static class CrossCheck
    {
        const int U = 16;
        const string Second =
            "64x1 6x181 64x1 0x1 2x19 0x28 2x9 6x36 4x3 0x7 2x9 6x26 4x15 0x7 20x1 0x51 " +
            "2x9 6x24 4x17 0x7 2x9 6x28 4x13 0x32 1x9 5x26 4x13 0x7 32x1 0x1 " +
            "1x9 5x26 4x13 0x7 1x9 5x26 4x15 0x7 1x9 5x17 13x1 5x10 4x12 0x7 1x9 5x17 13x1 5x13 4x11 0x32 " +
            "2x10 6x40 0x10 2x9 6x24 4x17 0x7 2x9 6x23 4x20 0x7 2x9 6x17 14x1 6x11 4x10 0x32 " +
            "2x9 6x17 14x1 6x19 4x5 0x10 2x9 6x22 4x19 0x7 2x9 6x17 14x1 6x8 4x24 0x7 " +
            "2x9 6x17 14x1 6x12 4x6 0x7 1x10 5x17 13x1 5x10 4x11 0x7 1x10 5x28 4x18";
        static Keys[] Expand(string tape)
        {
            var result = new List<Keys>();
            foreach (string block in tape.Split(' ')) {
                string[] pair = block.Split('x');
                for(int n = int.Parse(pair[1]); n > 0; n--) result.Add((Keys)int.Parse(pair[0]));
            }
            return result.ToArray();
        }
        static void Check(bool ok, string test)
        {
            if (!ok) throw new Exception("REVIEW FAIL " + test);
        }
        static string Px(int units) { return (units / 16m).ToString("0.####", CultureInfo.InvariantCulture); }
        static void Snapshot(Run r, string folder, string label, bool demo, Keys keys, bool held=false)
        {
#if UNITY_EDITOR
            var target = new Texture2D(400, 225, TextureFormat.RGBA32, false);
            try {
                int frame = int.Parse(label.Substring(label.LastIndexOf('-')+1));
                target.SetPixels32(new Press().Draw(r, demo, keys,frame,held));
                target.Apply(false, false);
                File.WriteAllBytes(Path.Combine(folder, label + ".png"), ImageConversion.EncodeToPNG(target));
            } finally { UnityEngine.Object.DestroyImmediate(target); }
#endif
        }
        static Keys[] FractureTape()
        {
            // Release all controls at the first fragile landing. Let the deck
            // collapse, fall on the spikes, then cross again after it recovers.
            var keys = new List<Keys>();
            for (int i=0;i<613;i++) keys.Add(Tour.Demo[i]);
            for (int i=0;i<149;i++) keys.Add(Keys.None);
            for (int i=563;i<Tour.Demo.Length;i++) keys.Add(Tour.Demo[i]);
            return keys.ToArray();
        }

        static string Replay(string folder, string route)
        {
            var r = new Run();
            bool recovery = route=="recovery", fracture = route=="fracture";
            Keys[] tape = fracture ? FractureTape() : recovery ? Expand(Second) : Tour.Demo;
            int[] gates = fracture ? new[]{200,399,795,1100} : recovery ? new[]{318,593,817,1165} : new[]{200,399,596,901};
            int[] doorFrames = fracture ? new[]{200,431,859,1196} : recovery ? new[]{502,810,1066,1446} : new[]{200,431,660,997};
            Check(tape.Length == doorFrames[3], route + " tape length");
            var rows = new StringBuilder();
            rows.AppendLine("input_step,keys_mask,clock,room,room_tick,feet_x,feet_y,platform,phase,local_mask,total_bolts,flag,falls,respawn_wait,transition,paused,finished,fragile_age,fragile_solid,cooldown,jet,loss");
            int count = 0;
            for(int i = 1; i <= tape.Length; i++) {
                Keys key = tape[i-1];
                r.Step(key);
                string id = route + " input " + i;
                rows.AppendLine(string.Join(",", new object[]{i,(int)key,r.Clock,r.Chamber+1,r.Tick,Px(r.X),Px(r.Y),r.Ground,r.Blue?"blue":"amber",r.Collected,r.TotalBolts,r.Checkpoint,r.Deaths,r.Recovering,r.StageDelay,r.Paused?1:0,r.Finished?1:0,r.Damage[3],r.Chamber<2?-1:r.Solid(3)?1:0,r.Cooldown,r.JetLive?"live":r.JetWarning?"warn":"off",r.Loss}));
                if (r.StageDelay == 32 || r.Finished) {
                    Check(count < 4 && r.Chamber == count && i == doorFrames[count] &&
                          r.Clock == gates[count] && r.Ground == r.Room.Door && r.Collected == 7, id + " gate");
                    count++;
                }
                if (fracture) {
                    Check(r.Deaths==(i<670 ? 0:1),id+" fall count");
                    if(i>=613 && i<=761) {
                        Check(r.Chamber==2 && r.Damage[3]==i-612 && r.Solid(3)==(i<642),id+" fracture clock");
                        Check(r.TotalBolts==9 && r.Checkpoint==2,id+" preserve bolts and flag");
                    }
                    if(i==641) Check(r.Ground==3 && r.Damage[3]==29,id+" last step");
                    if(i==642) Check(r.Ground<0 && r.Damage[3]==30,id+" break");
                    if(i>=670 && i<698) Check(r.Recovering==698-i && r.Loss==Hazard.Spikes,id+" cause and delay");
                    if(i==698) Check(r.Ground==2 && r.X==210*U && r.Y==128*U && r.Recovering==0 &&
                        !r.Solid(3) && r.Damage[3]==86,id+" respawn must not restore deck");
                    if(i==762) Check(r.Solid(3)&&r.Damage[3]==0&&r.Tick==299,id+" 120 ticks");
                    if(i==812) Check(r.Ground==3 && r.TotalBolts==9 && r.Damage[3]==1,id+" land again");
                    if(i==613 || i==641 || i==642 || i==670 || i==698 || i==761 || i==762 || i==812 || i==1196)
                        Snapshot(r,folder,"fracture-"+i,false,key);
                } else if (!recovery) {
                    Check(r.Deaths == 0 && !r.Paused, id + " clean");
                    if (i == 53) Check(r.X == 2039 && r.Y == 161*U && r.Ground == 1 && r.TotalBolts == 1, id + " first landing");
                    if (i == 819) Check(r.Clock == 723 && r.TotalBolts == 10 && !r.Blue, id + " exhibit");
                    if (i == 821) Check(r.Clock == 725 && r.Ground == -1 && r.Collected == 1, id + " no pickup in air");
                    if (i == 850) Check(r.Clock == 754 && r.Ground == 3 && r.Collected == 3, id + " lower deck");
                    if (i == 943) Check(r.Clock == 847 && r.Ground == 5 && r.Collected == 7, id + " upper rail");
                    if (i == 53 || i == 200 || i == 821 || i == 850 || i == 943) Snapshot(r,folder,"baseline-"+i,true,key);
                } else {
                    int expectedDeaths = i < 203 ? 0 : i < 367 ? 1 : 2;
                    Check(r.Deaths == expectedDeaths, id + " loss count");
                    if (i == 182) Check(r.Paused && r.X == 27*U && r.Clock == 0 && r.Tick == 0, id + " initial pause");
                    if (i == 203 || i == 367) Check(r.Recovering == 28 && r.Note == Signal.Miss, id + " feedback");
                    if (i == 230 || i == 394) Check(r.Recovering == 1, id + " last recovery step");
                    if (i == 231) Check(r.X == 27*U && r.Ground == 0 && r.Clock == 47 && r.TotalBolts == 0, id + " start");
                    if (i == 343) Check(r.Checkpoint == 2 && r.Collected == 3, id + " flag");
                    if (i == 395) Check(r.Checkpoint == 2 && r.Ground == 2 && r.Collected == 3 && r.Clock == 211 && r.X == 205*U, id + " flag respawn");
                    if (i == 589) Check(r.TotalBolts == 4 && r.Clock == 373 && r.Chamber == 1, id + " before R");
                    if (i == 590) Check(r.TotalBolts == 3 && r.Clock == 373 && r.Tick == 0 && r.Chamber == 1 && r.Ground == 0 && r.Checkpoint == 0, id + " after R");
                    if (i == 182 || i == 211 || i == 343 || i == 375 || i == 395 || i == 589 || i == 590 || i == 1446)
                        Snapshot(r,folder,"recovery-"+i,false,key);
                }
            }
            Check(count == 4 && r.Finished && r.TotalBolts == 12,route+" complete");
            int endClock = r.Clock, falls = r.Deaths;
            r.Step(Keys.None);
            r.Step(Keys.New);
            Check(r.Clock == 0 && r.Chamber == 0 && r.Deaths == 0 && r.TotalBolts == 0 && !r.Finished && !r.Started,route+" Enter");
            File.WriteAllText(Path.Combine(folder,route+".csv"),rows.ToString(),new UTF8Encoding(false));
            return route + " inputs=" + tape.Length + " gates=" + string.Join(",", gates) +
                " ticks=" + endClock + " bolts=12 falls=" + falls + " enter=reset";
        }
        // Fixtures below are isolated from Replay. They deliberately construct
        // edge cases, including states that would be awkward to reach by hand.
        static Run Fixture(int chamber, int ground)
        {
            var r = new Run { Started=true, Chamber=chamber, Ground=ground };
            Deck deck = r.Room.Platforms[ground];
            r.X = deck.Mid(0);
            r.Y = deck.Y * U;
            r.Blue = deck.Kind == Skyrill.Material.Azure;
            r.Coyote = 0;
            return r;
        }
        static void Advance(Run r, int steps, Keys key=Keys.None)
        {
            while(steps-- > 0) r.Step(key);
        }
        static void Limits()
        {
            // Check both sides at one sixteenth of a pixel inside/on/outside.
            for(int room=0;room<4;room++) {
                Plan plan = Plan.Rooms[room];
                for(int k=0;k<3;k++) foreach(int side in new[]{-1,1}) foreach(int delta in new[]{-1,0,1}) {
                    int deck = plan.Bolts[k];
                    var r = Fixture(room,deck);
                    r.X += side * (11*U+delta);
                    r.Step(Keys.None);
                    Check(r.Collected == (delta < 0 ? 1<<k : 0), "R3 strict bolt radius " + room + "/" + k);
                    if(delta < 0) {
                        Advance(r,10);
                        Check(r.CurrentBolts == 1 && r.Collected == (1<<k),"R3 duplicate bolt");
                    }
                }
                for(int mask=0;mask<8;mask++) foreach(int side in new[]{-1,1}) foreach(int delta in new[]{-1,0,1}) {
                    var r = Fixture(room,plan.Door);
                    r.X += side*(14*U+delta);
                    r.Collected = mask;
                    r.Step(Keys.None);
                    bool allow = mask == 7 && delta <= 0;
                    Check((r.StageDelay>0 || r.Finished) == allow, "R3 gate " + room + "/" + mask + "/" + delta);
                    if(mask != 7 && delta <= 0) Check(r.Note == Signal.Locked,"R3 locked feedback");
                }
                var flag = Fixture(room,plan.Flag);
                flag.Step(Keys.None);
                int progress=flag.Collected, x=flag.X;
                Check(flag.Checkpoint == plan.Flag && plan.Platforms[plan.Flag].Range == 0,"R6 fixed flag");
                flag.Ground=-1; flag.Y=235*U; flag.Step(Keys.None);
                Advance(flag,28);
                Check(flag.X==x && flag.Ground==plan.Flag && flag.Collected==progress && flag.Deaths==1,"R6 fall recovery "+room);
            }
            var overlap=Fixture(0,1);
            overlap.Ground=-1; overlap.X=(96-4)*U; overlap.Y=161*U-1; overlap.Step(Keys.None);
            Check(overlap.Ground < 0,"R2 side touch");
            overlap.X+=2; overlap.Step(Keys.None);
            Check(overlap.Ground < 0 && overlap.Y>161*U,"R2 no vertical snap");
            for(int offset=6;offset<=7;offset++){
                var r=Fixture(0,1); r.Ground=-1;
                r.Y-=2*offset*(offset+1);
                Advance(r,offset,Keys.Jump);
                Check(r.Ground==1,"R2 landing step "+offset);
                r.Step(Keys.Jump);
                Check((r.Vy<0)==(offset==6),"R2 buffer duration");
            }
            foreach(int gap in new[]{9,10}){
                var r=Fixture(0,0);
                r.Step(Keys.Flip);Advance(r,gap-1);r.Step(Keys.Flip);
                Check(r.Blue==(gap==9),"R4 cooldown "+gap);
            }
            for(int room=2;room<=3;room++) {
                int phaseOffset = room==2 ? 16 : 20;
                for(int phase=0;phase<144;phase++) {
                    var r = Fixture(room,2);
                    r.Tick=(phase+144-phaseOffset-1)%144;
                    r.Ground=-1; r.X=r.JetX*U; r.Y=100*U;
                    r.Step(Keys.None);
                    Check(r.JetPhase==phase && r.JetWarning==(phase>=123) && r.JetLive==(phase<48) &&
                        r.Deaths==(phase<48?1:0),"R6 jet "+room+"/"+phase);
                }
            }
            var rail=Plan.Rooms[2].Platforms[1];
            Check(rail.Left(0)==95*U && rail.Left(48)==119*U && rail.Left(144)==71*U,"R5 rail endpoints");
            for(int tick=0;tick<192;tick++)
                Check(rail.Left(tick)==rail.Left(tick+192) && Math.Abs(rail.Left(tick+1)-rail.Left(tick))==8,"R5 period");
            var paused=Fixture(2,3);
            paused.Ground=-1;paused.Y-=1;paused.Step(Keys.Flip);
            paused.Step(Keys.Pause);
            Advance(paused,181,Keys.Right|Keys.Restart|Keys.Jump);
            Check(paused.Paused && paused.Tick==1 && paused.Clock==1 && paused.Damage[3]==1 &&
                paused.Cooldown==10 && paused.Ground==3 && paused.Blue,"R7 all paused");
            paused.Step(Keys.Pause); paused.Step(Keys.None);
            Check(!paused.Paused && paused.Tick==2 && paused.Damage[3]==2 && paused.Cooldown==9, "R7 resume");
        }
        static void PlaybackTests(string folder)
        {
            foreach(int fps in new[]{5,24,30,60,90,120,144,240}) {
                var desk=new Playback();
                desk.Toggle();
                for(int i=1; i<=17*fps; i++) {
                    desk.Advance(1.0/fps,Keys.None,Keys.None);
                    Check(desk.Index==Math.Min(997,60*i/fps),"R5 playback cadence "+fps+"/"+i);
                }
                Check(desk.Demo.Finished && desk.Demo.TotalBolts==12 && desk.Demo.Clock==901 &&
                      desk.Demo.Deaths==0 && desk.Player.Clock==0,"R8 playback at "+fps);
                // Check actual player advancement, not just the demo readout.
                desk.Toggle();
                for(int i=0;i<fps;i++)desk.Advance(1.0/fps,Keys.Jump,i==0?Keys.Jump:Keys.None);
                Check(desk.Player.Clock==60 && desk.Player.Ground==0,"R5 player cadence "+fps);
            }
            var d=new Playback();
            d.Advance(1.0/240,Keys.Jump,Keys.Jump);
            d.Advance(3.0/240,Keys.None,Keys.None);
            Check(d.Player.Clock==1 && d.Player.Vy==-92,"R1 retain tap");
            d.Advance(1.0/60,Keys.Flip,Keys.Flip);
            d.Advance(1.0/60,Keys.Pause,Keys.Pause);
            int y=d.Player.Y,clock=d.Player.Clock;
            Check(d.Player.Blue && d.Player.Paused,"R1 live state");
            d.Toggle();
            d.Advance(0,Keys.None,Keys.Pause);
            d.Advance(0.4,Keys.Restart,Keys.Restart);
            Check(d.Held && d.Index==0 && d.Demo.Clock==0,"R8 hold");
            for(int i=1;i<=53;i++)d.Advance(0,Keys.None,Keys.None,true);
            Check(d.Index==53 && d.Demo.X==2039 && d.Demo.TotalBolts==1 && !d.Demo.Paused,"R8 single step");
#if UNITY_EDITOR
            Snapshot(d.Demo,folder,"held-53",true,d.Displayed,true);
#endif
            d.Advance(0,Keys.None,Keys.Pause);
            d.Advance(1.0/60,Keys.None,Keys.None);
            Check(!d.Held && d.Index==54,"R8 demo resume");
            d.LoseFocus(); d.Advance(0.2,Keys.None,Keys.None);
            Check(d.Held && d.Index==54,"R8 focus demo");
            d.Toggle();
            Check(d.Demo==null && d.Player.Paused && d.Player.Clock==clock && d.Player.Y==y && d.Player.Blue,"R8 restore user");
            d.Advance(1.0/60,Keys.None,Keys.None);
            d.Advance(1.0/60,Keys.Pause,Keys.Pause);
            d.Advance(1.0/60,Keys.None,Keys.None);
            Check(!d.Player.Paused && d.Player.Clock==clock+1,"R7 resume on return");
            d.LoseFocus();
            Check(d.Player.Paused,"R7 focus player");
            // Pause in the middle of a real death, resume, then manually reset.
            var r=new Run();
            foreach(Keys key in FractureTape()){
                r.Step(key); if(r.Deaths==1)break;
            }
            int age=r.Damage[3],ticks=r.Clock;
            r.Step(Keys.Pause);Advance(r,181,Keys.Restart);
            Check(r.Paused && r.Recovering==28 && r.Clock==ticks && r.Damage[3]==age,"R5/R7 freeze recovery");
            r.Step(Keys.Pause);Advance(r,28);
            Check(r.Ground==2 && r.Damage[3]==86 && !r.Solid(3),"R6 recovery after pause");
            r.Step(Keys.Restart);
            Check(r.Chamber==2 && r.TotalBolts==6 && r.Checkpoint==0 && r.Tick==0 &&
                  r.Damage[3]==0 && r.Solid(3) && r.Deaths==1 && r.Clock==ticks+28,"R6 fresh room");
#if UNITY_EDITOR
            foreach(var size in new[]{new[]{320,180},new[]{800,600},new[]{1920,1080},new[]{1080,1920},new[]{2560,1080},new[]{1365,767}}) {
                Rect view=Station.View(size[0],size[1]);
                Check(view.x>=-0.001f && view.y>=-0.001f && view.xMax<=size[0]+0.001f && view.yMax<=size[1]+0.001f &&
                      Math.Abs(view.width/view.height-16f/9)<0.0001f && Math.Abs(view.center.x-size[0]*.5f)<.01f &&
                      Math.Abs(view.center.y-size[1]*.5f)<.01f,"R7 viewport "+size[0]);
            }
#endif
        }
        public static string RunChecks(string folder)
        {
            Directory.CreateDirectory(folder);
            string baseline=Replay(folder,"baseline");
            string recovery=Replay(folder,"recovery");
            string fracture=Replay(folder,"fracture");
            Limits();
            PlaybackTests(folder);
            return "REVIEW PASS "+baseline+"\nREVIEW PASS "+recovery+"\nREVIEW PASS "+fracture+
                   "\nREVIEW PASS break=642 respawn=698 still_broken=761 restored=762 re_landed=812"+
                   "\nREVIEW PASS cadence=5/24/30/60/90/120/144/240 step=53 restore=paused input=tap focus=paused"+
#if UNITY_EDITOR
                   "\nREVIEW PASS viewport=6 aspect=16/9"+
#endif
                   "\nREVIEW PASS bolt_boundaries=72 gate_cases=192 jet_phases=288 flag_respawns=4 rail_period=192 cooldown=9/10 pause=181";
        }
#if UNITY_EDITOR
        // Optional documentary export. Each frame comes from the same Press
        // renderer as the player. Rows are written top first. A run is an
        // unsigned LEB128 gap+1, unsigned LEB128 length, and three RGB bytes.
        // A zero gap field ends the frame. Frame 0 is an opaque full frame.
        static void Variable(BinaryWriter w,int n)
        {
            while(n>=128){w.Write((byte)((n&127)|128));n>>=7;}
            w.Write((byte)n);
        }
        static void ExportRoute(string folder,string route,Keys[] tape)
        {
            var run=new Run();
            var printer=new Press();
            int total=Run.Width*Run.Height;
            int[] last=new int[total],now=new int[total];
            using(var file=File.Create(Path.Combine(folder,route+".rgbd")))
            using(var writer=new BinaryWriter(new BufferedStream(file,65536))) {
                writer.Write(Run.Width);writer.Write(Run.Height);writer.Write(tape.Length+1);
                for(int at=0;at<=tape.Length;at++){
                    Keys key=at==0?Keys.None:tape[at-1];
                    if(at!=0)run.Step(key);
                    var pixels=printer.Draw(run,at!=0 && route=="baseline",key,at);
                    int k=0;
                    for(int row=Run.Height-1;row>=0;row--) {
                        int start=row*Run.Width;
                        for(int col=0;col<Run.Width;col++){
                            Color32 px=pixels[start+col];
                            now[k++]=px.r|(px.g<<8)|(px.b<<16);
                        }
                    }
                    int cursor=0;
                    for(int j=0;j<total;){
                        if(at>0 && now[j]==last[j]){j++;continue;}
                        int begin=j,ink=now[j++];
                        while(j<total && now[j]==ink && (at==0 || last[j]!=ink))j++;
                        Variable(writer,begin-cursor+1);Variable(writer,j-begin);
                        writer.Write((byte)ink);writer.Write((byte)(ink>>8));writer.Write((byte)(ink>>16));
                        cursor=j;
                    }
                    writer.Write((byte)0);
                    var swap=last;last=now;now=swap;
                }
            }
            Check(run.Finished && run.TotalBolts==12,"export "+route);
        }
        [MenuItem("Skyrill/Export full replay data")]
        public static void ExportFrames()
        {
            string folder=Path.GetFullPath(Path.Combine(Application.dataPath,"..","ReplayLocal"));
            Directory.CreateDirectory(folder);
            ExportRoute(folder,"baseline",Tour.Demo);
            ExportRoute(folder,"recovery",Expand(Second));
            ExportRoute(folder,"fracture",FractureTape());
            UnityEngine.Debug.Log("SKYRILL: EXPORT PASS initial=3 input_frames=3639");
        }
        [MenuItem("Skyrill/Extra acceptance checks")]
        public static void Verify()
        {
            string folder=Path.GetFullPath(Path.Combine(Application.dataPath,"..","ExtraProof"));
            UnityEngine.Debug.Log(RunChecks(folder));
        }
#else
        public static int Main(string[] args)
        {
            Console.WriteLine(RunChecks(args[0]));
            return 0;
        }
#endif
    }
}
