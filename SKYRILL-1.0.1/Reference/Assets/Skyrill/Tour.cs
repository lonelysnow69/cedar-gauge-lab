using System;
using System.Collections.Generic;
namespace Skyrill
{
    public static class Tour
    {
        // Fixed, read-only sequence of held keys. No coordinates or stage skips.
        public const string Tape="2x14 6x31 4x1 5x6 4x1 0x1 2x7 6x28 4x1 5x5 4x1 5x1 4x5 0x1 2x7 6x26 4x2 5x3 4x10 0x1 2x7 6x30 5x8 4x2 5x1 0x32 1x13 5x22 4x1 6x6 4x10 0x1 1x7 5x28 4x2 6x3 4x8 0x1 1x7 5x10 13x1 5x20 6x8 4x1 0x1 1x7 5x10 13x1 5x21 4x1 6x5 4x4 0x32 2x11 6x39 4x1 1x1 2x6 6x23 4x1 5x6 4x11 0x1 2x7 6x25 4x1 5x5 4x1 5x1 4x10 0x1 2x7 6x10 14x1 6x20 5x8 0x32 2x10 6x10 14x1 6x26 4x1 5x4 1x1 2x6 6x22 4x1 5x5 4x13 0x1 2x7 6x10 14x1 6x17 4x2 5x4 4x16 0x1 2x9 6x10 14x1 6x19 5x6 1x8 5x10 13x1 5x15 4x1 6x5 4x7 0x1 1x7 5x37 4x1 6x5 4x3";
        public static readonly Keys[] Demo=Read();
        static Keys[] Read(){
            var seq=new List<Keys>();
            foreach(string pair in Tape.Split(' ')){
                string[] p=pair.Split('x');
                Keys k=(Keys)int.Parse(p[0]);int count=int.Parse(p[1]);
                for(int j=0;j<count;j++)seq.Add(k);
            }
            return seq.ToArray();
        }
    }
}
