using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using System;
namespace Vervain
{
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static partial class Trials
    {
        [MenuItem("Vervain/Verify all release windows")]
        public static void Verify(){
            Debug.Log("VERVAIN: "+new Exam().Run());
            Render();
        }
        const string Ticket="Vervain.ActiveEditorTrial";
        static bool armed;
        static double mark;
        public static void Play(){
            if(!Application.isBatchMode||EditorApplication.isPlaying)throw new Exception("Batch use only");
            mark=EditorApplication.timeSinceStartup;EditorApplication.update+=Plant;
        }
        static void Plant(){
            double t=EditorApplication.timeSinceStartup-mark;
            if(t>180){Finish(false,"load timeout");return;}
            if(t<4||EditorApplication.isCompiling||EditorApplication.isUpdating)return;
            EditorApplication.update-=Plant;
            EditorSceneManager.OpenScene(FileName,OpenSceneMode.Single);
            SessionState.SetBool(Ticket,true);Attach();
            EditorApplication.EnterPlaymode();
        }
        [InitializeOnLoadMethod]
        static void Attach(){
            if(!Application.isBatchMode || !SessionState.GetBool(Ticket,false))return;
            armed=false;mark=EditorApplication.timeSinceStartup;
            EditorApplication.update-=Sample;EditorApplication.update+=Sample;
        }
        static void Finish(bool yes,string proof){
            EditorApplication.update-=Sample;
            SessionState.EraseBool(Ticket);
            Debug.Log("VERVAIN: play "+(yes?"pass ":"fail ")+proof);
            EditorApplication.Exit(yes?0:1);
        }
        static void Sample(){
            if(EditorApplication.timeSinceStartup-mark>360){Finish(false,"play timeout");return;}
            if(!EditorApplication.isPlaying||!Application.isPlaying)return;
            Nursery n=UnityEngine.Object.FindAnyObjectByType<Nursery>();
            if(n==null)return;
            try{
                if(!armed){
                    for(int i=0;i<38;i++)n.Advance(Script.Movie[i]);
                    if(n.Active.Actor.Clock!=37||n.Active.Actor.Vy!=7||!n.Active.Actor.Charged){Finish(false,"fixture");return;}
                    n.SendMessage("OnApplicationFocus",false,SendMessageOptions.RequireReceiver);
                    n.Advance(Pad.East|Pad.Jump);
                    n.SendMessage("OnApplicationFocus",true,SendMessageOptions.RequireReceiver);
                    n.Advance(Pad.Idle);
                    if(!n.Active.Frozen||n.Active.Actor.Clock!=37||!n.Active.Actor.Charged){Finish(false,"focus pause");return;}
                    n.Active.Toggle();
                    if(n.Active.Frozen){Finish(false,"resume");return;}
                    Debug.Log("VERVAIN: focus loss=paused return=paused resume=manual tick=37");
                    n.Watch();armed=true;
                    Debug.Log("VERVAIN: play started "+Application.unityVersion+" saved=37 pollen=1");
                    return;
                }
                if(!n.Show.Finished)return;
                if(n.Show.Index!=2135||n.Show.Game.Mode!=ScreenMode.Grove||n.Show.Game.Pollen!=18||n.Show.Game.Lost!=0){
                    Finish(false,"last grove");return;
                }
                n.Pick(5,1);
                bool good=n.Still&&n.Show.Index==1908;
                n.FieldGuide();
                good&=n.Lab.Drop==57&&n.Lab.Animal.X==6127&&n.Lab.Animal.Planted;
                n.Change(-28);
                good&=n.Lab.Drop==29&&n.Lab.Animal.X==6494&&n.Lab.Animal.Planted;
                n.Change(1);
                good&=n.Lab.Drop==30&&n.Lab.Animal.Error==Failure.Water&&n.Lab.Tick==72;
                n.Lab.Play();
                for(int k=0;k<42;k++)n.Advance(Pad.Idle);
                good&=n.Lab.Animal.Touched&&n.Lab.Animal.Charged&&n.Lab.Tick==42;
                n.FieldGuide();
                good&=n.Show.Index==1908&&n.Lab==null;
                n.Watch();
                good&=n.Show==null&&n.Active.Actor.Clock==37&&n.Active.Actor.Vy==7&&n.Active.Actor.Charged;
                Finish(good,"polls=2135 seeds=18 d57=6127 d29=6494 d30=water72 guide=42 restored=37");
            }catch(Exception problem){Finish(false,problem.ToString());}
        }
    }
}
