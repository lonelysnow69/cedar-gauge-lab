using System;
using System.Collections.Generic;

namespace Tidedial
{
    // Replay may seek in either direction. A seek always replays the same input from zero.
    public sealed class Projector
    {
        public Clockwork Model {get;private set;}=new Clockwork();
        public int Index {get;private set;}
        public bool Frozen;
        public bool End {get{return Index>=Tape.Sequence.Length;}}
        public Pad Last {get{return Index==0?Pad.None:Tape.Sequence[Index-1];}}
        public void Step(){
            if(End||Frozen)return;
            Model.Step(Tape.Sequence[Index++]);
        }
        public void Seek(int at){
            int goal=Math.Max(0,Math.Min(at,Tape.Sequence.Length));
            Model=new Clockwork();Index=0;Frozen=false;
            while(Index<goal)Step();
            Frozen=true;
        }
        public void Mark(int oneBased){
            if(oneBased<1||oneBased>5)throw new ArgumentOutOfRangeException("oneBased");
            int[] list={30,281,580,849,1184};Seek(list[oneBased-1]);
        }
    }
    public static class Tape
    {
        public const string Data="2:5 6:22 5:3 2:5 6:22 5:3 2:7 6:16 14:8 13:3 2:8 6:16 14:8 13:3 2:6 6:22 5:3 2:5 6:16 14:8 13:3 0:54 2:10 6:22 5:3 2:1 6:22 5:3 2:1 6:34 4:2 2:5 6:16 14:8 13:3 2:4 6:22 5:3 2:7 6:16 14:8 13:3 0:54 1:6 5:22 6:3 1:4 5:22 6:3 1:6 5:16 13:8 14:3 1:6 5:16 13:8 14:3 1:4 5:22 6:3 0:2 5:22 6:3 0:2 5:16 12:14 0:54 2:2 6:22 5:3 2:7 6:22 5:3 2:2 6:16 14:8 13:3 2:4 6:22 4:2 2:12 6:16 14:8 13:3 2:7 6:16 14:8 13:3 0:54 1:5 5:22 6:3 1:5 5:22 6:3 1:8 5:16 13:8 14:3 0:2 5:22 6:3 1:2 5:16 13:8 14:3 0:2 5:16 13:8 14:3 0:1 5:16 13:3 14:4";
        public static readonly Pad[] Sequence=Unroll(Data);
        public static Pad[] Unroll(string source){
            var output=new List<Pad>();
            foreach(var field in source.Split(' ')){
                string[] pair=field.Split(':');
                int k=int.Parse(pair[0]),n=int.Parse(pair[1]);
                if(k>=16||k<0||n<1||n>1000)throw new FormatException(field);
                for(int i=0;i<n;i++)output.Add((Pad)k);
            }
            return output.ToArray();
        }
    }
}
