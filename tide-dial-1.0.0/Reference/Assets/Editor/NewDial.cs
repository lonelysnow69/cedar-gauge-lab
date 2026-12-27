using UnityEditor;
using UnityEditor.SceneManagement;

namespace Tidedial
{
    public static partial class Proof
    {
        public static void Setup()
        {
            const string file="Assets/Orrery.unity";
            if(!System.IO.File.Exists(file)){
                var s=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
                if(!EditorSceneManager.SaveScene(s,file))throw new System.Exception("Scene not saved");
            }
            EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(file,true)};
            UnityEngine.Debug.Log("TIDEDIAL: Ready "+UnityEngine.Application.unityVersion);
        }
    }
}
