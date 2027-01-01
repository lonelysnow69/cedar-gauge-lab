using UnityEditor;
using UnityEditor.SceneManagement;
namespace Coilwake
{
    public static partial class Rigger
    {
        internal const string Dock = "Assets/Customs.unity";
        public static void Setup()
        {
            if(!System.IO.File.Exists(Dock)){
                var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
                if(!EditorSceneManager.SaveScene(scene,Dock)) throw new System.IO.IOException(Dock);
            }
            EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(Dock,true)};
            UnityEngine.Debug.Log("COILWAKE: setup "+UnityEngine.Application.unityVersion);
        }
    }
}
