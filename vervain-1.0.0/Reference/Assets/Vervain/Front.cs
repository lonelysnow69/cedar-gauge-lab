using System;
using UnityEngine;
namespace Vervain
{
    public sealed partial class Woodcut
    {
        static string Reason(Failure f){
            switch(f){
                case Failure.Water:return "IN THE MIST";
                case Failure.NoSwing:return "NO TENSION";
                case Failure.NoPollen:return "SEED MISSED";
                case Failure.TooLate:return "DUSK";
                case Failure.Attached:return "STILL TIED";
                default:return "PLANTED";
            }
        }
        void Mothling(Moth a,Stem s,int time){
            int x=a.X/16,y=River-a.Y/16,f=a.Look;
            int z=y-11;
            if(a.Bound){
                int tx=s.Tip(a.Clock),ty=River-s.Y;
                int mx=(tx+x)/2,my=(ty+z)/2;
                if(!a.Taut)my+=Math.Min(14,Math.Max(0,(a.Cord-Swing.Distance(a,s,a.Clock))/25));
                Stroke(tx,ty,mx,my,Black,3);Stroke(mx,my,x,z,Black,3);
                Stroke(tx,ty,mx,my,a.Taut?Sun:Lily);Stroke(mx,my,x,z,a.Taut?Sun:Lily);
                Star(tx,ty,2,Sun);
            }
            if(a.Charged){
                for(int j=0;j<5;j++){
                    double theta=(time*4+72*j)*Math.PI/180;
                    int px=x+(int)(18*Math.Cos(theta)),py=z+(int)(17*Math.Sin(theta));
                    Star(px,py,j==0?2:1,Lemon);
                }
            }
            // A folded leaf cape opens into two pairs of wings under load.
            int flap=a.Ground?0:(time/4)%4;
            for(int k=-1;k<=1;k+=2){
                int ax=x+k*(a.Ground?7:11+flap);
                int ay=z-(a.Ground?1:6-flap*2);
                Oval(ax,ay,6,7,Black);Oval(ax,ay,5,6,Red);Oval(ax-k,ay-1,4,4,Sand);
                Oval(ax+k*2,ay-3,2,2,Lily);Oval(ax-k*2,ay+4,3,4,Red);
                Stroke(x,z,ax+k*2,ay-2,Black);
                Bar(x+k*3-1,y-5,2,4,Black);Bar(x+k*3-2,y-2,5,2,Black);
            }
            Oval(x,z+3,6,6,Black);Oval(x,z+2,5,5,Fern);
            Bar(x-5,z+4,11,2,Leaf);
            Oval(x,z-5,8,7,Black);Oval(x,z-6,7,6,Lily);
            Stroke(x-4,z-10,x-8,z-15,Black);Stroke(x+4,z-10,x+7,z-16,Black);
            Star(x-8,z-15,2,Sun);Star(x+7,z-16,2,Sun);
            Oval(x+f,z-5,6,4,Coal);
            Bar(x+f*4-1,z-6,2,3,Lemon);Bar(x-f*2-1,z-6,2,3,Lemon);
            Bar(x-5,z-1,11,2,a.Charged?Lemon:Red);
            if(a.Charged)Star(x,z+3,3,Sun);
        }
        void World(int page,int j,Moth a,int time,Glass lab){
            var bed=Terraces.All[page];
            Background(page);Breath(page,time);
            for(int r=0;r<4;r++)Rock(bed.Platforms[r],r,r<=j||a.Planted&&r==j+1,r==j+1&&!a.Planted,time);
            for(int r=0;r<3;r++)Vine(bed.Links[r],a,j-r,time);
            if(lab!=null){
                int end=lab.Outcome[lab.Drop].Clock;
                for(int t=0;t<=end;t+=3){
                    var q=lab.Flight[t];int dx=q.X/16,dy=River-q.Y/16-9;
                    Star(dx,dy,2,Black);Star(dx,dy,1,t<=lab.Tick?Lily:Muted);
                }
                var picked=lab.Outcome[lab.Drop];
                if(picked.Knot>0){
                    var sample=lab.Flight[picked.Knot];
                    Star(sample.X/16,River-sample.Y/16-9,4,Sun);
                }
            }
            Mothling(a,bed.Links[j],time);
        }
        void FrameTop(int page,int leg,int collected,Moth a,string tag){
            Bar(0,0,Width,31,Black);Bar(0,30,Width,1,Sand);
            Star(16,15,9,Leaf);Star(16,15,6,Lemon);Star(16,15,3,Red);
            Write(34,9,Terraces.All[page].Title,Lily,2);
            Write(173,12,"GROVE 0"+(page+1)+" / 06",Muted);
            for(int i=0;i<3;i++){
                int x=272+i*19;
                Star(x,15,7,i==leg?Sun:Dim);
                Star(x,15,4,i<leg||i==leg&&a.Planted?Blue:Black);
            }
            Write(335,12,"SEEDS "+collected.ToString("00")+" / 18",Sun);
            Write(429,12,"TIME "+a.Clock.ToString("000"),Lily);
            Tile(510,5,84,20,Coal,Leaf);Head(552,12,tag,Blue);
        }
        void Label(int x,int y,string s,int c){
            Tile(x-3,y-3,Len(s)+7,13,Black,Dim);Write(x,y,s,c);
        }
        void Instruments(Moth a,Stem s,Pad key){
            Bar(0,291,Width,69,Black);Bar(0,291,Width,1,Leaf);
            string flag=a.Bound?(a.Taut?"TAUT":"SLACK"):a.Spent?"RELEASED":a.Ground?"READY":Swing.Can(a,s,a.Clock)?"IN RANGE":"SEEKING";
            Write(11,302,"VINE",Muted);Write(41,302,flag,Sun);
            int len=a.Bound?a.Cord/16:0;
            Write(98,302,"CORD "+len.ToString("000"),Lily);
            Write(159,302,"PULL "+a.Pulls.ToString("000"),Lily);
            Write(220,302,"WIND "+(s.Wind>0?">":s.Wind<0?"<":"-"),Blue);
            Write(267,302,a.Charged?"SEED OK":"NO SEED",a.Charged?Sun:Muted);
            for(int i=0;i<5;i++){
                string word=i==0?"A":i==1?"D":i==2?"JUMP":i==3?"HOOK":"TRIM";
                bool light=((int)key&(1<<i))!=0;
                int x=357+i*47;
                Tile(x,297,42,16,light?Blue:Coal,light?Lily:Dim);
                Head(x+21,302,word,light?Black:Muted);
            }
        }
        void Banner(string big,string note,string last,int c){
            int w=Math.Max(338,Len(big,3)+46);
            int x=300-w/2,y=113;
            Tile(x+4,y+5,w,86,Black,Black);Tile(x,y,w,86,Coal,c);
            Star(x+12,y+12,4,c);Star(x+w-13,y+12,4,c);
            Head(300,y+12,big,c,3);Head(300,y+43,note,Lily);
            Head(300,y+63,last,Blue);
        }
        void Cover(int t,bool replay){
            Tile(142,84,324,134,Black,Black);Tile(137,79,324,134,Black,Sun);
            Tile(142,84,314,124,Coal,Leaf);
            for(int s=-1;s<=1;s+=2){
                for(int k=0;k<8;k++)Leaflet(299+s*141,121+k*7,s,5+k%2,Fern);
                Star(299+s*139,105,5,Sun);
            }
            Head(300,94,"A  FIELD  GUIDE  TO  SILK  FLIGHT",Blue);
            Head(301,115,"VERVAIN",Red,6);Head(299,112,"VERVAIN",Lemon,6);
            Head(299,158,"SWING THROUGH EACH SEED AND LAND FREE.",Lily);
            Tile(231,175,136,22,(t/45%2==0)?Sun:Lily,Sun);
            Head(299,183,replay?"P   PLAY":"ENTER   BEGIN",Black);
        }
        public Color32[] Print(Route r,int t,int reel=-1,bool slow=false,bool paused=false){
            var a=r.Actor;
            World(r.Page,r.Step,a,t,null);
            bool replay=reel>=0, ended=replay&&reel==Script.Movie.Length;
            FrameTop(r.Page,r.Step,r.Pollen,a,replay?(ended?"LOG END":paused?"LOG PAUSED":slow?"LOG SLOW":"FLIGHT LOG"):r.Frozen?"PAUSED":slow?"SLOW":"LIVE");
            Instruments(a,r.Vine,r.Held);
            if(r.Frozen)Banner("REST","THE GROVE IS STILL","P  CONTINUE",Lily);
            else switch(r.Mode){
                case ScreenMode.Seed:Cover(t,replay);break;
                case ScreenMode.Bloom:Banner(r.Step==2?"GROVE CLEAR":"POLLINATED","CAUGHT "+a.Hand+"   SEED "+a.Knot+"   LANDED "+a.Clock,replay?(paused?"P   CONTINUE":"NEXT FLIGHT   AUTO"):"ENTER   NEXT FLIGHT",Blue);break;
                case ScreenMode.Grove:Banner("IN BLOOM","18 SEEDS    "+r.Lost+" MISSES    "+r.Total+" TICKS",replay?"T   RETURN TO GAME":"ENTER   NEW SEASON",Sun);break;
                case ScreenMode.Dew:Banner(Reason(a.Error),"TRY A DIFFERENT RELEASE. TAB OPENS THE FIELD GUIDE.","ENTER   TRY AGAIN",0xff9360);break;
            }
            if(reel>=0){
                string control=ended?"1 REWIND":paused?"P PLAY":"P PAUSE";
                Write(11,323,"FLIGHT "+reel.ToString("0000")+" / "+Script.Movie.Length+"     "+control+"     < > FRAME     1-6 GROVE     TAB TEST RELEASE     T RETURN",Lemon);
                Write(11,342,"X "+a.X+"   Y "+a.Y+"   VX "+a.Vx+"   VY "+a.Vy+"   R "+a.Cord+"   KEYS "+(int)r.Held,Lily);
            }else{
                string message=r.Page==0?"FIRST JUMP   HOLD D + SPACE + E. WHEN THE SEED LIGHTS UP LET GO.":r.Page==1?"SHORTEN THE SWING BY RELEASING E. LAND BETWEEN THE EDGES.":r.Page==2?"NOTICE THE SLIDING VINE HEAD. WAIT FOR A BETTER APPROACH.":r.Page==3?"WIND PUSHES YOU IN THE AIR. COUNTERSTEER WITH A OR D.":"HOLD W WHILE TIED TO REEL IN. TOUCH THE SEED BEFORE YOU LAND.";
                Write(11,323,message,Lemon);
                Write(11,341,"AD MOVE   SPACE JUMP   E HOOK   W TRIM   R RETRY   N RESET GROVE   P PAUSE   L SPEED   T DEMO   TAB LAB",Lily);
            }
            return ink;
        }
        public Color32[] Sheet(Glass lab){
            int n=lab.Tick,j=lab.Leg;Moth a=lab.Animal;
            World(lab.Stage,j,a,n,lab);
            FrameTop(lab.Stage,j,lab.Stage*3+j+(a.Planted?1:0),a,"FIELD GUIDE");
            var outcome=lab.Outcome[lab.Drop];
            Bar(0,279,600,81,Black);Bar(0,279,600,1,Sun);
            int wins=0;
            for(int i=Glass.First;i<=Glass.Last;i++){
                bool success=lab.Outcome[i].Planted;
                if(success)wins++;
                int x=17+(i-Glass.First)*9;
                Bar(x,304,7,success?11:6,success?Blue:Red);
                if(lab.Drop==i){
                    Bar(x-1,301,9,2,Lemon);Star(x+3,317,3,Lemon);
                }
            }
            Write(12,287,"DROP "+lab.Drop.ToString("00")+"     "+Reason(outcome.Error)+"    "+wins+" / 63 GOOD",outcome.Planted?Blue:0xff9762);
            End(588,287,"T "+n+" / "+outcome.Clock+"    SEED "+outcome.Knot+"    X "+a.X+"   Y "+a.Y,Lily);
            Write(12,326,"10",Muted);Head(300,326,"RELEASE OFFSET   /   GREEN PASSES   /   RED MISSES",Muted);End(588,326,"72",Muted);
            Head(300,344,"1-6 GROVE   J K L LEG   < > DROP   P PLAY   A D STEP   SPACE RESET   TAB RETURN",Lemon);
            return ink;
        }
    }
}
