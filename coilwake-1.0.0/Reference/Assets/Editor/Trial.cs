using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using System;
using System.Collections.Generic;
namespace Coilwake
{
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static partial class Rigger
    {
        const string InSession="Coilwake.Editor.Acceptance";
        static bool live;
        static double watch;
        static int ticks,act;
        static IEnumerator<Keys> tape;
        public static void Play(){
            if(!Application.isBatchMode||EditorApplication.isPlaying)throw new InvalidOperationException("batch only");
            watch=EditorApplication.timeSinceStartup;EditorApplication.update+=Arm;
        }
        static void Arm(){
            double seconds=EditorApplication.timeSinceStartup-watch;
            if(seconds>180){End(false,"startup timed out");return;}
            if(seconds<3||EditorApplication.isCompiling||EditorApplication.isUpdating)return;
            EditorApplication.update-=Arm;
            EditorSceneManager.OpenScene(Dock,OpenSceneMode.Single);
            SessionState.SetBool(InSession,true);Wire();
            EditorApplication.EnterPlaymode();
        }
        [InitializeOnLoadMethod]
        static void Wire(){
            if(!Application.isBatchMode||!SessionState.GetBool(InSession,false))return;
            live=false;ticks=0;watch=EditorApplication.timeSinceStartup;
            EditorApplication.update-=CheckPlay;
            EditorApplication.update+=CheckPlay;
        }
        static void End(bool pass,string note){
            EditorApplication.update-=CheckPlay;SessionState.EraseBool(InSession);
            Debug.Log("COILWAKE: Play "+(pass?"OK ":"FAIL ")+note);
            EditorApplication.Exit(pass?0:1);
        }
        static void Must(bool v,string note){if(!v)throw new InvalidOperationException(note);}
        static void CheckPlay(){
            if(EditorApplication.timeSinceStartup-watch>215){End(false,"play timed out");return;}
            if(!Application.isPlaying||!EditorApplication.isPlaying)return;
            var helm=UnityEngine.Object.FindAnyObjectByType<Helm>();
            if(helm==null||!helm.Ready)return;
            try{
                var a=helm.route;
                if(!live){
                    Must(a.play==null,"opening");
                    helm.Accept();helm.Tick(new Keys(1,0,1,0,1));
                    Must(a.play.t==1&&a.play.pilot.x==121&&a.play.Loaded==2,"ship launch");
                    helm.Examine();helm.Paint();helm.Tick(default);
                    Must(a.play.t==1&&helm.lab.nearest==509&&helm.lab.final==0,"lab hold");
                    helm.lab.Set(58,0,63);helm.Paint();
                    Must(helm.lab.nearest==554&&helm.lab.final==6,"lab miss");
                    helm.Back();helm.Review();helm.film.Seek(0);helm.Accept();helm.Paint();
                    Must(a.inputs.Count==0&&a.paused&&a.play.pilot.x==118,"branch");
                    helm.Back();helm.Demo(3,true);helm.Tick(default);helm.Accept();
                    Must(a.practice&&a.play.t==1&&a.paused,"practice");
                    helm.Back();helm.Accept();act=1;ticks=0;live=true;tape=null;
                    Debug.Log("COILWAKE: Play active "+Application.unityVersion+" screen 768x432");
                    return;
                }
                var m=a.play;
                if(tape==null)tape=Route.Read(act,m,true).GetEnumerator();
                // Several fixed inputs per Editor update. Rendering is sampled, not timed.
                for(int i=0;i<12&&m.state==Result.Flying;i++){
                    Must(tape.MoveNext(),"input ended early");helm.Tick(tape.Current);ticks++;
                }
                helm.Paint();
                if(m.state==Result.Flying)return;
                Must(m.state==Result.Cleared&&m.hp==6&&!a.practice,"yard "+act);
                Debug.Log("COILWAKE: yard "+act+" ticks "+m.t+" hull "+m.hp+" cuts "+m.cut+" score "+m.Total);
                if(act==5){
                    Must(a.Whole&&ticks==2351&&a.Earned==11229,"campaign totals");
                    helm.Accept();Must(a.play.t==0&&a.banked==0&&a.play.yard.id==1,"reopen");
                    End(true,"five yards, "+ticks+" ticks, 11229 points, all hull intact");
                }else{
                    helm.Accept();act++;tape.Dispose();tape=null;
                    Must(a.play.t==0&&a.play.yard.id==act,"next yard");
                }
            }catch(Exception e){End(false,e.Message);}
        }
    }
}
