namespace Vervain
{
#if UNITY_6000_0_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    public static class Terraces
    {
        static Flower F(int x,int h,int r=24){return new Flower(x,h,r);}
        static Stem L(int x,int y,int max,int sx,int sy,int r,int d=0,int period=140,int phase=0,int breeze=0){
            return new Stem(x,y,max,sx,sy,r,d,period,phase,breeze);
        }
        public static readonly Bed[] All={
          new Bed("LIMESTONE",new[]{F(36,40,33),F(212,40,32),F(388,40,32),F(564,40,31)},
              new[]{L(124,174,105,124,91,24),L(300,174,105,300,91,24),L(476,174,105,476,91,24)}),
          new Bed("GLASS LEAF",new[]{F(36,38),F(204,62,28),F(391,44,27),F(564,58)},
              new[]{L(119,185,100,126,102,23),L(293,185,108,298,103,22),L(473,186,103,478,101,22)}),
          new Bed("MOTH ORCHARD",new[]{F(36,49),F(218,41),F(380,60),F(564,43)},
              new[]{L(129,179,105,124,98,20,18,148,12),L(296,190,107,297,100,22,21,164,90),L(476,187,110,482,104,21,19,132,58)}),
          new Bed("WIND GARDEN",new[]{F(36,58),F(208,37,23),F(394,55),F(564,44)},
              new[]{L(117,191,112,124,100,21,8,164,58,1),L(298,190,103,292,101,19,8,144,92,-1),L(476,187,107,488,104,20,14,148,11,1)}),
          new Bed("SILK QUARRY",new[]{F(36,40,21),F(219,57,22),F(389,31,21),F(564,57,22)},
              new[]{L(127,195,116,125,122,18,16,128,95),L(300,188,114,305,125,20,22,160,6),L(477,190,116,479,121,17,18,152,64)}),
          new Bed("MOONWELL",new[]{F(36,42,22),F(205,59,20),F(397,42,20),F(564,57,18)},
              new[]{L(121,190,111,128,112,17,19,140,108,-1),L(296,189,111,293,119,16,22,124,39,1),L(483,195,116,478,123,15,21,116,64,-1)})
        };
    }
}
