using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
namespace Skyrill
{
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static class PostCheck
    {
        [MenuItem("Skyrill/Open Quarry scene")]
        public static void OpenQuarry()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode ||
               !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
            EditorSceneManager.OpenScene("Assets/Quarry.unity",OpenSceneMode.Single);
        }
        public static void Setup()
        {
            const string destination = "Assets/Quarry.unity";
            if (!System.IO.File.Exists(destination)) {
                var empty = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                if (!EditorSceneManager.SaveScene(empty, destination)) throw new System.Exception("scene");
            }
            EditorBuildSettings.scenes = new[]{new EditorBuildSettingsScene(destination, true)};
            Debug.Log("SKYRILL: SCENE READY " + Application.unityVersion);
        }
        [MenuItem("Skyrill/Verify all three routes")]
        public static void Verify()
        {
            Debug.Log("SKYRILL: "+Checks.All());
            Render();
            SkyrillReview.CrossCheck.Verify();
            Debug.Log("SKYRILL: SUITE PASS 1.0.1 routes=3 inputs=3639 frames=32");
        }
        [MenuItem("Skyrill/Draw checkpoints")]
        public static void Render()
        {
            string folder=System.IO.Path.GetFullPath(System.IO.Path.Combine(Application.dataPath,"..","ProofLocal"));
            System.IO.Directory.CreateDirectory(folder);
            var printer=new Press();
            var capture=new Texture2D(Run.Width,Run.Height,TextureFormat.RGBA32,false);
            var r=new Run();int photos=0;
            try{
                for(int i=0;i<=Tour.Demo.Length;i++){
                    if(i>0)r.Step(Tour.Demo[i-1]);
                    if(i!=0&&i!=45&&i!=301&&i!=503&&i!=655&&i!=819&&i!=863&&i!=970&&i!=997)continue;
                    var pixels=printer.Draw(r,i>0,i==0?Keys.None:Tour.Demo[i-1],i);
                    if(pixels.Length!=90000)throw new System.Exception("frame size");
                    capture.SetPixels32(pixels);
                    capture.Apply(false,false);
                    var bytes=ImageConversion.EncodeToPNG(capture);
                    if(bytes==null||bytes.Length<600)throw new System.Exception("frame bytes");
                    System.IO.File.WriteAllBytes(System.IO.Path.Combine(folder,"screen-"+i.ToString("000")+".png"),bytes);
                    photos++;
                }
            }finally{Object.DestroyImmediate(capture);}
            if(photos!=9||!r.Finished||r.TotalBolts!=12||r.Deaths!=0||r.Clock!=901)throw new System.Exception("incomplete proof");
            Debug.Log("SKYRILL: RENDER OK screenshots="+photos+" steps="+Tour.Demo.Length+" ticks="+r.Clock+" bolts="+r.TotalBolts);
        }
        const string LiveTest="SKYRILL.ManualBatchPlay";
        static bool started;
        static double since;
        public static void Play()
        {
            if (!Application.isBatchMode||EditorApplication.isPlaying)
                throw new System.Exception("Play is a dedicated batch test only.");
            // Let first-import startup callbacks (including the editor search index) run first.
            since=EditorApplication.timeSinceStartup;
            EditorApplication.update+=StartWhenReady;
        }
        static void StartWhenReady()
        {
            if(EditorApplication.timeSinceStartup-since>120){Finish(false,"editor busy");return;}
            if(EditorApplication.isUpdating||EditorApplication.isCompiling||EditorApplication.timeSinceStartup-since<5)return;
            EditorApplication.update-=StartWhenReady;
            EditorSceneManager.OpenScene("Assets/Quarry.unity",OpenSceneMode.Single);
            SessionState.SetBool(LiveTest,true);
            Connect();
            EditorApplication.EnterPlaymode();
        }
        [InitializeOnLoadMethod]
        static void Connect()
        {
            if(!Application.isBatchMode||!SessionState.GetBool(LiveTest,false))return;
            started=false;since=EditorApplication.timeSinceStartup;
            EditorApplication.update-=Observe;
            EditorApplication.update+=Observe;
        }
        static void Finish(bool ok,string message)
        {
            EditorApplication.update-=Observe;
            SessionState.EraseBool(LiveTest);
            Debug.Log("SKYRILL: PLAY "+(ok?"PASS ":"FAIL ")+message);
            EditorApplication.Exit(ok?0:1);
        }
        static void Observe()
        {
            if(EditorApplication.timeSinceStartup-since>130){Finish(false,"timeout");return;}
            if(!EditorApplication.isPlaying||!Application.isPlaying)return;
            var station=Object.FindAnyObjectByType<Station>();
            if(station==null)return;
            if(!started){
                station.ToggleTour();started=true;
                Debug.Log("SKYRILL: PLAY started Unity "+Application.unityVersion);return;
            }
            if(station.PlayedFrames<Tour.Demo.Length)return;
            var r=station.WatchedRun;
            bool good=r!=null&&r.Finished&&r.TotalBolts==12&&r.Deaths==0&&r.Clock==901;
            station.ToggleTour();
            Finish(good&&station.WatchedRun==null&&station.PlayerTicks==0,"demo=997 userTicks="+station.PlayerTicks+" falls="+(r==null?-1:r.Deaths));
        }
    }
}
