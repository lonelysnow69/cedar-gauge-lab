using System;
namespace Coilwake
{
    public static class Gauge
    {
        public const int First=32,Last=92,Until=124,Wait=32;
        public static Keys Act(int t,int signal,int wait)
        {
            // Start moving north a few ticks after all three rotors launch.
            return new Keys(0,t>21+wait&&t<=71+wait?-1:0,1,0,(t==signal?2:0)|(t<=21?1:0));
        }
        public static Mast[] Experiment(int signal,int wait)
        {
            var slices=new Mast[Until+1];
            var m=new Mast(1);
            for(int t=1;t<=Until;t++){m.Tick(Act(t,signal,wait));slices[t]=m.Copy();}
            slices[0]=new Mast(1);
            return slices;
        }
    }
}
