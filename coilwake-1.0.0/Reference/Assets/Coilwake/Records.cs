using UnityEngine;
using System;
namespace Coilwake
{
    public sealed partial class Press
    {
        void Card(int x,int y,int w,int h,int col){
            Bevel(x+4,y+6,w,h,9,Ink);Bevel(x,y,w,h,9,col);Bevel(x+2,y+2,w-4,h-4,8,Ink);
        }
        public Color32[] Bench(Scope lab,bool scan){
            Play(lab.View,scan,false,false,true);
            int col=lab.final==0?Cyan:Sun;
            Card(59,71,328,294,col);
            Txt(77,88,"RETURN WINDOW",Chalk,2);
            Right(371,92,"1 UNIT = 4 PX",Blue);
            Rect(76,112,293,1,Steel);
            P h=new P(196,226);
            for(int y=-100;y<=100;y+=20)Rect(h.x-100,h.y+y,201,1,Night);
            for(int x=-100;x<=100;x+=20)Rect(h.x+x,h.y-100,1,201,Night);
            // Expand the 15 px target by the 8 px radius of a rotor.
            Disk(h,60,Night);Hoop(h,60,Red,2);Hoop(h,92,Sun);
            for(int i=0;i<4;i++)Arc(h,54,45+i*90,51,Ash,4);
            Kite(h,19,Ink);Kite(h,16,Red);Kite(h,11,Ink);Cross(h,6,Sun);
            P centre=new P(597,218);
            for(int i=lab.recall;i<=Gauge.Until;i++){
                Rotor r=lab.frames[i].rotors[lab.nearSlot];
                if(r.way!=Way.Back)continue;
                for(int k=1;k<=24;k++){
                    P off=r.last+r.v.Slice(k,24)-centre;
                    if(Math.Abs(off.x)>26||Math.Abs(off.y)>26)continue;
                    P z=h+off*4;
                    Rect(z.x-1,z.y-1,3,3,i<=lab.tick?Ice:Tone);
                }
            }
            P u=h+(lab.spot-centre)*4;
            Line(h,u,0x6f94b4);
            Kite(u,5,Ink);Kite(u,3,col);
            Rotor focus=lab.View.rotors[lab.nearSlot];
            if(focus.way==Way.Back&&(focus.p-centre).Sqr<=23*23+300)Hoop(h+(focus.p-centre)*4,32,Cyan,2);
            Txt(308,133,"RECALL",Blue);Txt(308,146,lab.recall.ToString(),Chalk,2);
            Txt(308,175,"WAIT",Blue);Txt(308,188,lab.delay.ToString(),Chalk,2);
            Txt(308,217,"MIN D2",Blue);Txt(308,230,lab.nearest.ToString(),col,2);
            Txt(308,259,"LIMIT",Blue);Txt(308,272,"529",Sun,2);
            Txt(308,301,"FINAL HP",Blue);Txt(308,314,lab.final+"/6",col,2);
            Txt(80,342,"CLOSEST  T"+lab.nearTick+"  "+lab.nearStep+"/24   AT "+lab.spot,Chalk);
            Bevel(454,335,238,23,4,Ink);
            Mid(573,343,"T "+lab.tick+"   /   PLATE HP "+lab.View.foes[2].hp+"   /   "+(lab.final==0?"CLEAR":"HELD"),col);
            Txt(24,410,"LAB",Cyan);Txt(67,410,"LEFT RIGHT  RECALL",Chalk);Txt(202,410,"UP DOWN  WAIT",Chalk);
            Txt(309,410,"A D  TICK",Chalk);Txt(398,410,"C  CLOSEST",Chalk);Txt(490,410,"R  RESET",Chalk);Txt(577,410,"TAB  EXIT",Chalk);
            Right(748,410,"1 / 60 S",Cyan);
            return page;
        }
        public Color32[] Playback(Reel r,bool scan,bool slow,bool muted,bool running){
            Play(r.View,scan,slow,muted,true);
            int col=r.personal?Blue:r.gold?Sun:Cyan;
            Bevel(33,400,696,2,0,Steel);Rect(33,400,696*r.Cursor/Math.Max(1,r.Count),2,col);
            Txt(26,411,r.personal?"LOCAL":r.gold?"CLEAN":"TRIAL",col);
            Txt(82,411,"T "+r.Cursor+"/"+r.Count,Chalk);
            Txt(188,411,"A D  STEP",Chalk);Txt(265,411,"J K  EVENT",Chalk);
            Txt(350,411,running?"P  HOLD":"P  GO",Chalk);
            Txt(420,411,"ENTER  TAKE OVER",r.View.state==Result.Flying?Cyan:Tone);
            if(!r.personal)Txt(545,411,"G  SWAP",Chalk);
            Right(740,411,"ESC  BACK",Chalk);
            return page;
        }
        public Color32[] Label(Manifest run,bool scan,bool slow,bool muted){
            Mast m=run.play;
            Play(m,scan,slow,muted);
            if(m.state!=Result.Flying||run.paused){
                int col=m.state==Result.Cleared?Sun:m.state==Result.Flying?Cyan:Red;
                Card(217,144,334,148,col);
                string title=run.Whole?"LINE COMPLETE":m.state==Result.Cleared?"YARD CLEAR":m.state==Result.Time?"TIME UP":m.state==Result.Wreck?"HULL LOST":"ON HOLD";
                Mid(384,161,title,col,3);
                Mid(384,198,(run.practice?"PRACTICE":"CAMPAIGN")+"   /   "+run.Earned+" PTS   /   "+m.cut+" CUTS   /   "+m.hp+" HULL",Chalk);
                Mid(384,218,"YARD "+m.yard.id+"     CAST "+m.casts+"     BEST CHAIN "+m.BestChain,Blue);
                Rect(235,237,297,1,Steel);
                Mid(384,247,m.state==Result.Flying?"P  RESUME    R  RETRY":m.state!=Result.Cleared||run.practice?"ENTER  RETRY":run.Whole?"ENTER  NEW RUN":"ENTER  NEXT YARD",col);
                Mid(384,267,"V  REVIEW        ESC  MENU",Chalk);
            }else if(m.t<158&&m.yard.id<=2){
                int y=350;
                Bevel(216,y,336,20,4,Night);
                Mid(384,y+6,m.yard.id==1?"YELLOW PLATES TAKE DAMAGE ON RETURN ONLY":"TURN A CORNER THEN RECALL THROUGH CARGO",Butter);
            }
            if(run.practice)Txt(79,42,"PRACTICE",Butter);
            return page;
        }
        public Color32[] Manual(){
            Clear(Ink);
            Txt(35,28,"FLIGHT CARD",Sun,3);Right(731,37,"COILWAKE  /  H OR ESC TO RETURN",Blue);
            Rect(34,65,697,1,Steel);
            string[] heads={"01  AIM AND LAUNCH","02  RECALL ALL THREE","03  GET OUT ALIVE","04  TRACK THE LINE","05  INPUT FILM","06  TIMING LAB"};
            string[][] words={
                new[]{"WASD   MOVE     MOUSE OR ARROWS   AIM","LEFT MOUSE OR ARROWS   FIRE     J   AUTO AIM","HOLD TO CAST EVERY 10 TICKS. ONLY 3 DISCS.","A SHOT STOPS AT A WALL AND PIERCES RED FOES."},
                new[]{"RIGHT MOUSE OR K   RECALL ON A NEW PRESS","MOVE TO BEND THE PATH. RETURN CROSSES WALLS.","CAST DEALS 1. RETURN DEALS 2 AND CUTS SHELLS.","GOLD PLATES ONLY TAKE RETURN DAMAGE."},
                new[]{"SPACE   DASH FOR 7 TICKS. SAFE FOR 10.","A CUT SHAVES 12 TICKS OFF DASH RECOVERY.","DODGE THE AIM LINE BEFORE THE GUN FIRES.","DIRECT CONTACT ALSO COSTS 1 HULL."},
                new[]{"DESTROY ALL TARGETS WITHIN 180 SECONDS.","IN YARD 5 BREAK BOTH PINK LINKS BEFORE CORE.","R   RETRY     P   HOLD     L   HALF SPEED","U   MUTE      B   HIT RADII     ESC   MENU"},
                new[]{"T   CLEAN DEMO    1-5   YARD    G   OTHER RUN","V   PLAY YOUR INPUTS    A D   STEP    P   GO","J K   SKIP EVENTS    ENTER   TAKE CONTROL","A DEMO BRANCH IS ALWAYS PRACTICE. ESC EXITS."},
                new[]{"TAB   OPEN LAB    LEFT RIGHT   RECALL TICK","UP DOWN   WAIT BEFORE CLIMB    C   NEAREST","A D   STEP     R   RESET     TAB   RETURN","A HIT NEEDS SQUARED DISTANCE AT MOST 529."}
            };
            for(int j=0;j<6;j++){
                int x=33+(j%2)*356,y=85+j/2*107;
                Bevel(x,y,341,94,6,Night);
                Txt(x+13,y+12,heads[j],j%2==0?Cyan:Sun);
                for(int k=0;k<4;k++)Txt(x+13,y+31+14*k,words[j][k],Chalk);
            }
            return page;
        }
    }
}
