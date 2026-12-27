using System;
using UnityEngine;
namespace Moonfold
{
    public sealed class Foil
    {
        readonly AudioSource speaker;
        readonly AudioClip[] paper=new AudioClip[9];
        public static float[] Sample(CueSound cue)
        {
            int id=(int)cue,n=1150+id*444;
            float[] v=new float[n];uint noise=(uint)(431+id);
            float lo=0,mid=0;
            for(int i=0;i<n;i++)
            {
                noise=unchecked(noise*1664525+1013904223);
                float roll=(noise>>8)/8388608f-1;
                float k=i/(float)n;
                lo+=.075f*(roll-lo);
                mid+=(.19f+.062f*id)*(roll-mid);
                float pulse=k;
                if(cue==CueSound.Finish||cue==CueSound.Rip)pulse=k*3-(int)(k*3);
                float env=Math.Min(1,pulse*55)*(1-k)*(1-pulse)*(1-pulse);
                v[i]=env*(id==1?.4f*lo:.21f*(mid-lo));
            }
            return v;
        }
        public Foil(GameObject rig)
        {
            speaker=rig.AddComponent<AudioSource>();speaker.playOnAwake=false;speaker.spatialBlend=0;
            for(int i=1;i<paper.Length;i++)
            {
                float[] v=Sample((CueSound)i);
                paper[i]=AudioClip.Create("paper_"+i,v.Length,1,24000,false);
                paper[i].SetData(v,0);
            }
        }
        public void Trigger(CueSound sound,bool mute)
        {
            if(mute){speaker.Stop();return;}
            if(sound!=CueSound.Quiet)speaker.PlayOneShot(paper[(int)sound],.65f);
        }
        public void Dispose(){foreach(AudioClip c in paper)if(c!=null)UnityEngine.Object.Destroy(c);}
    }
}
