using System;
using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using Object=UnityEngine.Object;

namespace Tidedial
{
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static partial class Proof
    {
        [MenuItem("Tide Dial/Run checks and print frames")]
        public static void Verify()
        {
            Debug.Log("TIDEDIAL: "+new Judge().Verify());Render();
        }
        [MenuItem("Tide Dial/Print frames")]
        public static void Render()
        {
            string folder=Path.Combine(Directory.GetParent(Application.dataPath).FullName,"LocalFrames");
            Directory.CreateDirectory(folder);
            int[] marks={0,19,30,113,263,420,580,819,849,850,872,1034,1094,1165,1184,1208};
            int index=0;
            var flow=new Clockwork();var plate=new Ink();
            Texture2D surface=new Texture2D(Ink.W,Ink.H,TextureFormat.RGBA32,false);
            try{
                for(int frame=0;frame<=Tape.Sequence.Length;frame++){
                    Pad press=frame==0?Pad.None:Tape.Sequence[frame-1];
                    if(frame>0)flow.Step(press);
                    if(frame!=marks[index])continue;
                    Capture(plate,flow,frame,frame>0,press,surface,folder,frame.ToString("0000"));
                    index++;
                }
                var once=new Clockwork();
                for(int f=0;f<850;f++)once.Step(Tape.Sequence[f]);
                once.Step(Pad.Back);
                if(once.Actor.Pier!=3||once.Actor.Tick!=88||once.Cost!=1)throw new Exception("reverse");
                Capture(plate,once,851,false,Pad.Back,surface,folder,"rewind");
                once.Step(Pad.Pause);
                Capture(plate,once,852,false,Pad.Pause,surface,folder,"keys");
            }finally{Object.DestroyImmediate(surface);}
            if(index!=marks.Length||!flow.Finished||flow.Lit!=22||flow.Falls!=0)throw new Exception("incomplete");
            Debug.Log("TIDEDIAL: frames="+index+" extra=2 lit="+flow.Lit+" age="+flow.Age+" reverse=1");
        }
        static void Capture(Ink pen,Clockwork clock,int anim,bool demo,Pad input,Texture2D surface,string folder,string id){
            var pixels=pen.Print(clock,anim,demo,input,demo?anim:0,id=="0849"||id=="0850");
            if(pixels.Length!=Ink.W*Ink.H)throw new Exception("canvas");
            surface.SetPixels32(pixels);surface.Apply(false,false);
            var bytes=ImageConversion.EncodeToPNG(surface);
            if(bytes.Length<1200)throw new Exception("empty");
            File.WriteAllBytes(Path.Combine(folder,"dial-"+id+".png"),bytes);
        }
        const string Session="Tidedial.Command.Play";
        static bool observing;
        static double timer;
        public static void Play(){
            if(!Application.isBatchMode||EditorApplication.isPlaying)throw new Exception("Batch use only");
            timer=EditorApplication.timeSinceStartup;
            EditorApplication.update+=Open;
        }
        static void Open(){
            if(EditorApplication.timeSinceStartup-timer>120){Exit(false,"busy");return;}
            if(EditorApplication.isUpdating||EditorApplication.isCompiling||EditorApplication.timeSinceStartup-timer<5)return;
            EditorApplication.update-=Open;
            EditorSceneManager.OpenScene("Assets/Orrery.unity",OpenSceneMode.Single);
            SessionState.SetBool(Session,true);Listen();
            EditorApplication.EnterPlaymode();
        }
        [InitializeOnLoadMethod]
        static void Listen(){
            if(!Application.isBatchMode||!SessionState.GetBool(Session,false))return;
            observing=false;timer=EditorApplication.timeSinceStartup;
            EditorApplication.update-=Poll;
            EditorApplication.update+=Poll;
        }
        static void Exit(bool success,string details){
            EditorApplication.update-=Poll;SessionState.EraseBool(Session);
            Debug.Log("TIDEDIAL: Play "+(success?"pass ":"fail ")+details);
            EditorApplication.Exit(success?0:1);
        }
        static void Poll(){
            if(EditorApplication.timeSinceStartup-timer>135){Exit(false,"timeout");return;}
            if(!EditorApplication.isPlaying||!Application.isPlaying)return;
            var box=Object.FindAnyObjectByType<Cabinet>();if(box==null)return;
            if(!observing){
                for(int i=0;i<30;i++)box.Player.Step(Tape.Sequence[i]);
                if(box.Player.Lit!=1||box.Player.Actor.Angle!=427){Exit(false,"player setup");return;}
                box.Toggle();observing=true;
                Debug.Log("TIDEDIAL: Play Unity "+Application.unityVersion+" player=30 lit=1");
                return;
            }
            if(box.Steps<Tape.Sequence.Length)return;
            int frames=box.Steps;
            var f=box.Cinema;
            bool ok=f!=null&&f.Finished&&f.Lit==22&&f.Age==992&&f.Falls==0;
            box.Mark(4);
            ok=ok&&box.Still&&box.Steps==849&&box.Cinema.Actor.Pier==3&&box.Cinema.Actor.Tick==88;
            box.Nudge(1);
            ok=ok&&box.Steps==850&&box.Cinema.Actor.Pier<0&&box.Cinema.Actor.Tick==89;
            box.Nudge(-1);
            ok=ok&&box.Steps==849&&box.Cinema.Actor.Pier==3&&box.Cinema.Cost==0;
            box.Toggle();var p=box.Player;
            Exit(ok&&box.Cinema==null&&p.Actor.Angle==427&&p.Lit==1&&p.Age==30,
                "inputs="+frames+" seek=849-850-849 originalAge="+p.Age+" originalLights="+p.Lit+" originalAngle="+p.Actor.Angle+"/8");
        }
    }
}
