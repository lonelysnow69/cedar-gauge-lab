using System;
namespace Moonfold
{
    public sealed partial class Theatre
    {
        static readonly string[] RuleName={"MIRROR","TURN 90","REVERSE"};
        public static readonly Key[] Dock={Key.Undo,Key.Redo,Key.Restart,Key.Hint,Key.Show,Key.Help,Key.Cards};
        public static float PadX(int j)=>1098+(j==0||j==1?44:j==2||j==3?-44:0);
        public static float PadY(int j)=>469+(j==0||j==3?-44:j==1||j==2?44:0);
        void Arrow(int j,float x,float y,float r,int c)
        {
            if(j==4){Dot(x-r*.38f,y,r*.22f,c);Dot(x+r*.38f,y,r*.22f,c);return;}
            float a=Pi*(j*.5f-.25f);
            float u=r*Cos(a),v=r*Sin(a);
            Line(x-u*.77f,y-v*.77f,x+u*.86f,y+v*.86f,r*.26f,c);
            Trace(c,r*.26f,x+u*.04f-v*.62f,y+v*.04f+u*.62f,x+.86f*u,y+.86f*v,x+.04f*u+v*.62f,y+.04f*v-u*.62f);
        }
        void ScorePanel(Director d)
        {
            float x=182;
            Stage b=d.Board;Pose s=d.Act.Now;
            Plaque(x,352,189,292,Dark);
            int n=d.Act.BeatNo;
            Type("BEAT",x,237,12,Butter,2);
            Type(n.ToString("D2"),x,285,40,n>=b.Limit-2?Sorbet:Cream,2.5f);
            Type("OF "+b.Limit,x,325,11,Cream,1.45f);
            Line(x-66,347,x+66,347,1,0x98674E);
            for(int i=0;i<b.Stars;i++){
                bool lit=(s.Dark&(1<<i))==0;
                float p=x+(i-(b.Stars-1)*.5f)*42;
                Star(p,382,20,lit?Gold:0x758692);
                Star(p,382,16,lit?Butter:Ink);
                if(lit)Lamp(p,381,8,Milk);
            }
            Type("BOTH SEALS",x,420,10,Tea,1.4f);
            foreach(int j in new[]{-1,1})
            {
                bool active=j==-1?s.Fox==b.TargetF:s.Hare==b.TargetH;
                float a=x+j*39;
                Round(a-32,440,64,33,12,j<0?Coral:Petrel);
                if(!active)Round(a-30,442,60,29,10,Dark);
                Type(j<0?"FOX":"HARE",a,456,10,active?Milk:j<0?Sorbet:Tea);
                if(active)Lamp(a,476,7,Butter);
            }
            Plaque(x,555,184,75,0x2A253E,Bronze);
            Type("GOLD "+Programmes.Gold[d.Index],x,541,13,Butter,1.3f);
            string best=d.Best[d.Index]==0?"--":d.Best[d.Index].ToString();
            Type("BEST "+best,x,571,10,Cream,1.6f);
        }
        void StripPanel(Director d,Key over)
        {
            Stage b=d.Board;Pose s=d.Act.Now;float x=1098;
            Plaque(x,281,189,161,Dark);
            Type("HARE NEXT",x,230,11,Tea,1.3f);
            for(int j=0;j<b.Delay;j++)
            {
                float a=x+(j-(b.Delay-1)*.5f)*50;
                Round(a-21,251,42,45,8,j==0?Tea:0x34556A);
                Arrow((int)b.Turn(b.Old(s,j)),a,273,17,j==0?Jet:Cream);
            }
            Cap(RuleName[(int)b.Rule]+"  +"+b.Delay,x,326,146,12,Butter,1);
            Plaque(x,484,189,213,Dark);
            for(int j=0;j<5;j++)
            {
                bool hot=over==(Key)j||d.Guide==j;
                float a=PadX(j),v=PadY(j);
                Dot(a,v+3,25,Jet);Dot(a,v,25,hot?Milk:0xBD885E);
                Dot(a,v,23,hot?Gold:j==4?Coral:0x2C4860);
                Arrow(j,a,v,19,hot?Jet:Milk);
                if(j<4)
                {
                    float sign=j==0||j==3?-1:1;
                    Type("WDSA"[j].ToString(),a,v+sign*33,10,Cream);
                }
            }
            Type("SPACE  WAIT",x,567,10,Butter,1);
        }
        string Status(Director d)
        {
            if(d.Message!="")return d.Message;
            if(d.Watch&&!d.Paused)return "DEMO   /   P PAUSE     F STEP     G EXIT DEMO";
            if(d.Act.BeatNo==0)return d.Index==0?"W  UP-RIGHT    D  DOWN-RIGHT    A  UP-LEFT    S  DOWN-LEFT":d.Board.Tip;
            Beat r=d.Act.Last;
            if((r&Beat.Exchange)!=0)return "NO SWAPPING. BOTH STAY.";
            if((r&Beat.Meet)!=0)return "COLLISION. THE TAPE STILL MOVES.";
            if((r&Beat.GateEntry)!=0)return "GATE CROSSED. THE PLATE MAY NOW LIFT.";
            if((r&Beat.Gap)!=0)return "TORN PAPER. UNDO TO REPAIR IT.";
            if((r&Beat.Shut)!=0)return "THE PLATE MUST BE DOWN BEFORE ENTRY.";
            if((r&Beat.Follow)!=0)return "ONE LEAVES. THE OTHER FOLLOWS.";
            if((r&Beat.Tear)!=0)return "EMPTY PAPER HAS TORN AWAY.";
            if((r&Beat.Light)!=0)return d.Act.Now.Dark==0?"ALL STARS LIT. REACH BOTH SEALS.":"A STAR IS LIT.";
            if((r&Beat.Upright)!=0)return "PLATE DOWN. ENTER ON THE NEXT BEAT.";
            if((r&(Beat.FoxWall|Beat.HareWall))==(Beat.FoxWall|Beat.HareWall))return "BOTH BLOCKED. THE TAPE STILL MOVES.";
            if((r&Beat.FoxWall)!=0)return "THE FOX STOPS. ITS CUE STILL COUNTS.";
            if((r&Beat.HareWall)!=0)return "THE HARE STOPS AT THE EDGE.";
            return d.Board.Tip;
        }
        // A compact readout for blind play tests. The strip shows the raw, untransformed tape.
        // HARE NEXT stays visible at the right so a tester can compare both without advancing time.
        void Inspection(Director d)
        {
            Rehearsal a=d.Act; Pose s=a.Now;
            Plaque(640,142,630,51,Jet,Bronze);
            Cap("FOX "+s.Fox+"    HARE "+s.Hare+"    RAW TAPE ["+d.Board.Strip(s)+
                "]    DARK "+s.Dark+"    GONE "+s.Gone,640,131,596,12,Butter,.95f);
            string state=a.Win?"WIN":a.Out?"TIME UP":d.Paused?"PAUSED":d.Watch?"DEMO":"LIVE";
            Cap("BEAT "+a.BeatNo+"    GATE "+(d.Board.Open(s)?"1":"0")+"    FLAGS "+(int)a.Last+
                "    REDO "+(a.CanRedo?"1":"0")+"    "+state,640,153,596,10,Tea,1);
        }
        void Pit(Director d,Key over)
        {
            Backdrop(false);
            StageFloor(d);
            Button(d.Flat?"V   STAGE":"V   PLAN",160,642,162,40,over==Key.Flat);
            Button(d.Muted?"M   MUTED":"M   SOUND",1120,642,160,40,over==Key.Audio);
            Plaque(640,69,463,80,Dark);
            Cap("ACT  "+(d.Index+1).ToString("D2")+"    /    "+d.Board.Title,640,57,420,18,Butter,1.7f);
            string top=d.Watch&&d.Paused?"PAUSED   /   F STEP     P RESUME":d.Watch?"REHEARSAL   /   NO SCORE":d.Guided?"PRACTICE   /   NO SCORE":"LIGHT THE STARS AND MATCH BOTH SEALS";
            Cap(top,640,88,412,10,Milk,1.4f);
            ScorePanel(d);StripPanel(d,over);
            if(d.Flat)Inspection(d);
            Plaque(640,642,754,45,Jet,Bronze);Cap(Status(d),640,641,703,12,Cream,.95f);
            string[] labels=d.Watch?new[]{d.Paused?"P  RESUME":"P   PAUSE","F   STEP","R   RETRY","ENTER PLAY","G   EXIT","H   HELP","C   ACTS"}:
            new[]{"Z   UNDO","Y   REDO","R   RETRY","J   HINT","G   DEMO","H   HELP","C   ACTS"};
            for(int i=0;i<7;i++) Button(labels[i],640+(i-3)*169,731,148,43,over==DockKey(d,i));
            if(d.Act.Out||d.Act.Win||d.Paused&&!d.Watch)
            {
                if(d.Motion>0&&!d.Paused)return;
                bool victory=d.Act.Win;
                bool topGold=!d.Guided&&!d.Watch&&victory&&d.Act.BeatNo==Programmes.Gold[d.Index];
                int rim=topGold?Butter:victory?Tea:Sorbet;
                Box(0,5,W,672,Jet,96);Plaque(640,370,520,274,Ink,rim);
                for(int i=-1;i<=1;i++)Star(640+48*i,275+8*Math.Abs(i),i==0?23:15,rim);
                Type(d.Paused?"PAUSED":d.Act.Out?"OUT OF BEATS":d.Watch?"DEMO COMPLETE":topGold?"GOLD BOW":"ACT CLEAR",640,332,23,rim,2);
                Type(d.Paused?(d.Watch?"F   STEP ONE BEAT":"YOUR TAPE IS SAFE"):d.Act.Out?"Z   UNDO ONE STEP":(d.Guided||d.Watch?"PRACTICE":"BRAVO")+"  /  "+d.Act.BeatNo+" BEATS",640,381,13,Cream,1);
                string action=d.Paused?"RESUME":d.Act.Out?"RETRY":d.Watch?"YOUR TURN":d.Index==7?"CURTAIN CALL":"NEXT ACT";
                Button("ENTER    "+action,640,447,330,48,over==Key.Enter,true);
            }
        }
        static Key DockKey(Director d,int j)
        {
            if(d.Watch){if(j==0)return Key.Pause;if(j==1)return Key.Single;if(j==3)return Key.Enter;}
            return Dock[j];
        }
    }
}
