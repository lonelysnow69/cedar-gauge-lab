using System;
namespace Skyrill
{
    // All dimensions use a 400 by 225 drawing board. Coordinates point downwards.
    public enum Material { Iron, Amber, Azure }
    public struct Deck
    {
        public readonly int X,Y,W,Range;
        public readonly Material Kind;
        public readonly bool Breaks;
        public Deck(int x,int y,int width,Material kind=Material.Iron,int motion=0,bool fragile=false) {
            X=x;Y=y;W=width;Kind=kind;Range=motion;Breaks=fragile;
        }
        // A triangle wave, half a pixel per tick for the 24-unit rail.
        public int Left(int tick) {
            int k=(tick+48)%192;
            return X*16 + Range*(48-Math.Abs(k-96))/3;
        }
        public int Mid(int tick) {return Left(tick)+W*8;}
        public bool Holds(bool blue) {
            return Kind==Material.Iron || (Kind==Material.Azure)==blue;
        }
    }
    public struct Teeth
    {
        public readonly int X,Y,W;
        public Teeth(int x,int y,int w){X=x;Y=y;W=w;}
    }
#if UNITY_6000_6_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    public sealed class Plan
    {
        public readonly string Name;
        public readonly int StartX, Flag, Door;
        public readonly Deck[] Platforms;
        public readonly int[] Bolts;
        public readonly Teeth[] Spikes;
        public Plan(string name,int start,int flag,Deck[] platforms,int[] bolts,params Teeth[] hazards) {
            Name=name;StartX=start;Flag=flag;Door=platforms.Length-1;
            Platforms=platforms;Bolts=bolts;Spikes=hazards;
        }
        static Deck Bar(int x,int y,int length,Material kind=Material.Iron,int rail=0,bool breaks=false) {
            return new Deck(x,y,length,kind,rail,breaks);
        }
        public static readonly Plan[] Rooms={
            new Plan("THE INTAKE",27,2,new[]{
                Bar(0,200,83),Bar(96,161,62),Bar(173,127,64),
                Bar(252,96,54),Bar(320,65,80)
            },new[]{1,2,3},new Teeth(67,200,15),new Teeth(139,218,129)),
            new Plan("BLUE VEIN",371,2,new[]{
                Bar(317,200,83),Bar(267,158,53,Material.Amber),Bar(181,125,68),
                Bar(105,90,54,Material.Azure),Bar(1,62,86,Material.Amber)
            },new[]{1,2,3},new Teeth(317,200,14),new Teeth(2,62,13),new Teeth(53,218,240)),
            new Plan("FERRY FORGE",35,2,new[]{
                Bar(0,200,84),Bar(95,162,57,Material.Iron,24),Bar(178,128,64),
                Bar(254,104,55,Material.Iron,0,true),Bar(330,63,70,Material.Azure)
            },new[]{1,2,3},new Teeth(76,218,224),new Teeth(387,63,12)),
            new Plan("SKY ENGINE",27,2,new[]{
                Bar(0,202,65),Bar(85,172,56,Material.Azure,18),Bar(165,139,52),
                Bar(242,155,55,Material.Amber,0,true),Bar(322,104,67,Material.Azure),
                Bar(244,64,52,Material.Amber,15),Bar(143,55,75)
            },new[]{1,3,5},new Teeth(0,218,400),new Teeth(378,104,11),new Teeth(143,55,10))
        };
    }
}
