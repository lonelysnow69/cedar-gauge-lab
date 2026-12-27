namespace Moonfold
{
    // Shared immutable stage definitions. All play history lives on a Director.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static class Programmes
    {
        public static readonly Stage[] Acts={
            new Stage("WINGS",1,Fold.Mirror,10,"_a_b_/.*_*./A._.B","THE HARE MIRRORS YOU ONE BEAT LATE."),
            new Stage("FOOTLIGHTS",1,Fold.Mirror,12,".._../...A*/_..*_/.Bba./.._..","THE TWO SEALS MUST LIGHT TOGETHER."),
            new Stage("TRAPDOOR",2,Fold.Mirror,16,"_.._Bp/.**g.A/.b__a_/_.._..","THE PLATE MUST BE DOWN BEFORE ENTRY."),
            new Stage("PAPER SKY",1,Fold.Clockwise,18,"_**._/.._~./.B~../.a_b./_*.A_","FRAYED TILES TEAR WHEN LEFT EMPTY."),
            new Stage("INTERVAL",2,Fold.Opposite,22,"_.*_../..Bg../..__._/*p~_*./_aA_.b","A REST ALSO TRAVELS THROUGH THE TAPE."),
            new Stage("CAROUSEL",2,Fold.Clockwise,26,"_A._.__/.*b_.*./~_~g._./Bp*_a../__._.._","THE GATE CAN OPEN MORE THAN ONCE."),
            new Stage("TIGHTROPE",3,Fold.Opposite,26,"_.B___/_.__.*/_p~g*_/..__*~/_Ab__a","FOLLOW INTO A VACATED TILE TO SAVE IT."),
            new Stage("MOONRISE",3,Fold.Mirror,30,"__*_AB_/_.b_~__/~.__.a_/_*~g.__/_*__p._","BOTH MAY STOP. THE STRIP KEEPS MOVING."),
        };
        public static readonly int[] Gold={4,6,8,10,14,17,16,20};
    }
}
