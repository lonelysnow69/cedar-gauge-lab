using UnityEngine;
using System;
namespace Coilwake
{
    // Short, aperiodic foley cues, generated in memory.
    public sealed class Air
    {
        readonly AudioSource channel;
        readonly AudioClip[] clips=new AudioClip[6];
        public static float[] Sample(int type)
        {
            int duration=new[]{1130,2140,3510,1840,3980,2060}[type];
            var samples=new float[duration];uint seed=(uint)(7109+type*37);
            float low=0,mid=0,echo=0;
            for(int i=0;i<duration;i++){
                unchecked{seed=seed*1664525u+1013904223u;}
                float t=(float)i/duration,white=(seed>>8)/8388608f-1;
                float s=type==1?.08f+.67f*t:.81f-.66f*t;
                low=low*(1-s)+white*s;mid=.91f*mid+.09f*low;echo=.95f*echo+.05f*mid;
                float src=type==0?low-mid:type==1?low:type==2?2*mid:type==3?white-low:type==4?echo*3:mid-echo;
                float env=(1-t)*(1-t)*Math.Min(i/9f,1);
                if(type==1)env=4*t*(1-t);
                if(type==3&&t>.37f)env*=.12f;
                samples[i]=Math.Max(-.9f,Math.Min(.9f,src*env));
            }
            return samples;
        }
        public Air(GameObject root){
            root.AddComponent<AudioListener>();
            channel=root.AddComponent<AudioSource>();channel.playOnAwake=false;channel.spatialBlend=0;
            for(int i=0;i<clips.Length;i++){
                var v=Sample(i);clips[i]=AudioClip.Create("hoist-"+i,v.Length,1,22050,false);clips[i].SetData(v,0);
            }
        }
        public void Chirp(Mast m,int before,bool mute){
            if(mute||before==m.stamps)return;
            int heard=0;
            for(int i=before;i<m.stamps;i++){
                Mark a=m.At(i).tag;int kind=a==Mark.Launch?0:a==Mark.Recall?1:a==Mark.Shatter?2:a==Mark.Slice||a==Mark.Damage?3:a==Mark.Burn?4:a==Mark.Shift?5:-1;
                if(kind<0||(heard&(1<<kind))!=0)continue;
                heard|=1<<kind;channel.PlayOneShot(clips[kind],kind==4?.55f:.28f);
            }
        }
        public void Release(){foreach(var c in clips)UnityEngine.Object.Destroy(c);}
    }
}
