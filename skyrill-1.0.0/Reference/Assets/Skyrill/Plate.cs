using System;
using UnityEngine;
namespace Skyrill
{
    public partial class Press
    {
        static string Stamp(int frames){
            return (frames/3600).ToString("00")+":"+((frames/60)%60).ToString("00")+"."+(frames%60*100/60).ToString("00");
        }
        void Legend(Run r){
            Box(0,0,W,17,Night);Box(0,17,W,1,Steel);
            var a=r.Blue?Azure:Amber;
            Box(0,0,3,17,a);
            Write(9,4,"0"+(r.Chamber+1),a,2);
            Write(30,6,r.Room.Name,White);
            Box(89,3,1,11,Edge);
            for(int i=0;i<3;i++)Bolt(102+15*i,9,(r.Collected&(1<<i))!=0);
            Write(145,6,r.TotalBolts.ToString("00")+"/12",Light);
            Box(173,3,1,11,Edge);
            Bevel(182,4,39,9,a);Center(202,6,r.Blue?"I BLUE":"- AMBER",Night);
            Box(184,14,35*(Run.FlipTicks-r.Cooldown)/Run.FlipTicks,1,a);
            Write(235,6,"FALLS",Silent);Write(259,6,r.Deaths.ToString("00"),White);
            Write(282,6,Stamp(r.Clock),Light);Write(335,6,"P  HELP",Silent);
            Write(370,6,"T DEMO",a);
        }
        void Panel(int x,int y,int w,int h,Color32 rim){
            Bevel(x+2,y+3,w,h,Night);Bevel(x,y,w,h,Dark);Frame(x+2,y+2,w-4,h-4,Edge);
            Box(x+2,y+2,19,1,rim);Box(x+2,y+2,1,9,rim);
            Box(x+w-21,y+h-3,19,1,rim);Box(x+w-3,y+h-11,1,9,rim);
        }
        static string Name(Signal s){
            switch(s){
                case Signal.Locked:return "GATE NEEDS 3 BOLTS";
                case Signal.Miss:return "LOST PRESSURE";
                case Signal.Clear:return "SHAFT RESTORED";
                case Signal.Flag:return "FLAG LIT";
                case Signal.Bolted:return "BOLT FITTED";
                case Signal.Shift:return "PHASE SHIFT";
                case Signal.Cooldown:return "RECHARGING";
                case Signal.Break:return "SLAB BROKEN";
                case Signal.Return:return "BACK ON LINE";
                default:return "";
            }
        }
        void Overlay(Run r,bool demo,Keys keys){
            if(r.Finished){
                Panel(87,61,226,105,Mint);
                Center(200,74,"THE FURNACE IS ALIVE",Mint,2);
                Center(200,96,"12 BOLTS    /    4 SHAFTS",White);
                Center(200,109,Stamp(r.Clock)+"   FALLS "+r.Deaths,Gold,2);
                Center(200,133,demo?"T  LEAVE DEMO":"ENTER  NEW RUN",Azure);
                Center(200,147,r.Deaths==0?"CLEAN ASCENT":"ALL STATIONS ONLINE",Light);
            }else if(r.Paused){
                Panel(75,32,250,171,Azure);
                Center(200,46,"SERVICE STOP",Azure,2);
                string[] lines={
                    "A D / ARROWS      MOVE", "SPACE / W         HOLD FOR HIGH JUMP",
                    "DOWN + JUMP       DROP THROUGH A DECK", "X                 AMBER / BLUE",
                    "R                 RESTART THIS SHAFT","T                 DEMO / RETURN",
                    "LAND BELOW EACH BOLT. FIT ALL THREE.",
                    "DASHED DECK = GHOST. CRACKS = SHORT FUSE.",
                    "RED STEAM KILLS. WAIT FOR A CLEAR GAP."
                };
                for(int j=0;j<lines.Length;j++)Write(98,69+j*12,lines[j],j>=6?Gold:White);
                Center(200,184,"P / ESC   RESUME",Mint);
            }else if(!r.Started){
                Panel(15,34,153,79,Amber);
                Write(26,44,"SKYRILL",Amber,3);
                Write(26,67,"FIT 3 BOLTS. REACH THE LIFT.",Light);
                Write(26,80,"A D   MOVE    SPACE   JUMP",White);
                Write(26,91,"X   SHIFT     R   RETRY",White);
                Write(26,101,"T   WATCH     P   HELP",Azure);
                int px=r.X/16,py=r.Y/16-33+Wave(r.Tick/6,3);
                Line(px-3,py,px,py+3,White);Line(px,py+3,px+3,py,White);
            }else if(demo){
                Bevel(67,201,266,14,Night);
                Write(74,205,"DEMO   T BACK",Gold);
                Write(145,205,"TICK "+r.Clock.ToString("0000"),White);
                string[] button={"<",">","JUMP","X"};
                for(int j=0;j<4;j++){
                    bool lit=(((int)keys)&(1<<j))!=0;
                    Bevel(202+31*j,203,28,9,lit?Light:Edge);
                    Center(216+31*j,205,button[j],lit?Night:Silent);
                }
            }else if(r.Show>0){
                string s=Name(r.Note);
                if(s.Length>0){
                    int len=s.Length*4+16;Bevel(200-len/2,201,len,12,Night);
                    Center(200,204,s,r.Note==Signal.Miss?Red:r.Note==Signal.Flag?Mint:Light);
                }
            }
        }
        public Color32[] Draw(Run r,bool demo=false,Keys keys=Keys.None){
            Scenery(r);Jet(r);
            for(int i=0;i<r.Room.Platforms.Length;i++)Platform(r,i);
            Landmark(r);
            int lift=r.Recovering>0?0:Math.Min(65,Math.Max(0,44-r.Y/16));
            if(lift>0){
                Array.Copy(Pixels,lift*W,Pixels,0,W*(H-lift));
                for(int j=1;j<=lift;j++)Array.Copy(Pixels,(H-lift-1)*W,Pixels,(H-lift-1+j)*W,W);
            }
            Player(r,lift);Legend(r);Overlay(r,demo,keys);
            return Pixels;
        }
    }
}
