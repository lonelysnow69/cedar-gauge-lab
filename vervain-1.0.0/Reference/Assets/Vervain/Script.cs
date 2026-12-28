using System.Collections.Generic;
namespace Vervain
{
#if UNITY_6000_0_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    public static class Script
    {
        public static readonly Gesture[] Steps={
            new Gesture(0,0,0,43,0,0,65),
            new Gesture(0,0,0,43,0,0,65),
            new Gesture(0,0,0,43,0,0,65),
            new Gesture(0,4,21,32,0,0,59),
            new Gesture(0,0,28,46,0,0,83),
            new Gesture(0,0,21,41,0,0,66),
            new Gesture(0,0,21,40,7,0,65),
            new Gesture(13,8,21,37,7,0,98),
            new Gesture(0,4,34,45,7,0,84),
            new Gesture(13,0,21,57,7,0,114),
            new Gesture(0,4,14,41,24,6,80),
            new Gesture(27,4,21,55,7,0,126),
            new Gesture(13,4,21,43,24,0,98),
            new Gesture(0,4,14,37,24,0,81),
            new Gesture(42,4,21,36,24,0,117),
            new Gesture(0,4,14,43,24,6,81),
            new Gesture(13,0,28,57,0,6,116),
            new Gesture(0,4,21,36,16,6,76)
        };
        public static readonly int[] Entry=new int[18];
        public static readonly Pad[] Movie=Assemble();
        static Pad[] Assemble(){
            var inputs=new List<Pad>();
            for(int j=0;j<18;j++){
                Gesture g=Steps[j];
                inputs.Add(Pad.Go);Entry[j]=inputs.Count;
                for(int t=1;t<=g.Finish;t++)inputs.Add(g.At(t,g.Release));
                if(j<17)for(int k=0;k<34;k++)inputs.Add(Pad.Idle);
            }
            return inputs.ToArray();
        }
    }
}
