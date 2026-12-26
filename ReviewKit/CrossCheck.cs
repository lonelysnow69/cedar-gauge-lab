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

// Independent checks for SKYRILL 1.0.0. Put this file ONLY in a disposable
// copy's Assets/Editor. The two full runs start from new Run() and only send keys.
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
        static void Snapshot(Run r, string folder, string label, bool demo, Keys keys)
        {
#if UNITY_EDITOR
            var target = new Texture2D(400, 225, TextureFormat.RGBA32, false);
            try {
                target.SetPixels32(new Press().Draw(r, demo, keys));
                target.Apply(false, false);
                File.WriteAllBytes(Path.Combine(folder, label + ".png"), ImageConversion.EncodeToPNG(target));
            } finally { UnityEngine.Object.DestroyImmediate(target); }
#endif
        }
        static string Replay(string folder, bool recovery)
        {
            var r = new Run();
            string route = recovery ? "recovery" : "baseline";
            Keys[] tape = recovery ? Expand(Second) : Tour.Demo;
            int[] gates = recovery ? new[]{318,593,817,1165} : new[]{200,399,596,901};
            int[] doorFrames = recovery ? new[]{502,810,1066,1446} : new[]{200,431,660,997};
            Check(tape.Length == doorFrames[3], route + " tape length");
            var rows = new StringBuilder();
            rows.AppendLine("input_step,keys_mask,clock,room,room_tick,feet_x,feet_y,platform,phase,local_mask,total_bolts,flag,falls,respawn_wait,transition,paused,finished");
            int count = 0;
            for(int i = 1; i <= tape.Length; i++) {
                Keys key = tape[i-1];
                r.Step(key);
                string id = route + " input " + i;
                rows.AppendLine(string.Join(",", new object[]{i,(int)key,r.Clock,r.Chamber+1,r.Tick,Px(r.X),Px(r.Y),r.Ground,r.Blue?"blue":"amber",r.Collected,r.TotalBolts,r.Checkpoint,r.Deaths,r.Recovering,r.StageDelay,r.Paused?1:0,r.Finished?1:0}));
                if (r.StageDelay == 32 || r.Finished) {
                    Check(count < 4 && r.Chamber == count && i == doorFrames[count] &&
                          r.Clock == gates[count] && r.Ground == r.Room.Door && r.Collected == 7, id + " gate");
                    count++;
                }
                if (!recovery) {
                    Check(r.Deaths == 0 && !r.Paused, id + " clean");
                    if (i == 53) Check(r.X == 2039 && r.Y == 161*U && r.Ground == 1 && r.TotalBolts == 1, id + " first landing");
                    if (i == 819) Check(r.Clock == 723 && r.TotalBolts == 10 && !r.Blue, id + " exhibit");
                    if (i == 821) Check(r.Clock == 725 && r.Ground == -1 && r.Collected == 1, id + " no pickup in air");
                    if (i == 850) Check(r.Clock == 754 && r.Ground == 3 && r.Collected == 3, id + " lower deck");
                    if (i == 943) Check(r.Clock == 847 && r.Ground == 5 && r.Collected == 7, id + " upper rail");
                    if (i == 53 || i == 821 || i == 850 || i == 943) Snapshot(r,folder,"baseline-"+i,true,key);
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
        static string RunChecks(string folder)
        {
            Directory.CreateDirectory(folder);
            string baseline=Replay(folder,false);
            string recovery=Replay(folder,true);
            Limits();
            return "REVIEW PASS "+baseline+"\nREVIEW PASS "+recovery+
                   "\nREVIEW PASS bolt_boundaries=72 gate_cases=192 jet_phases=288 flag_respawns=4 rail_period=192 cooldown=9/10 pause=181";
        }
#if UNITY_EDITOR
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
