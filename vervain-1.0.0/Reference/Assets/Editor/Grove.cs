using UnityEditor;
using UnityEditor.SceneManagement;

namespace Vervain
{
    public static partial class Trials
    {
        public const string FileName="Assets/Conservatory.unity";
        public static void Setup(){
            if(!System.IO.File.Exists(FileName)){
                var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
                if(!EditorSceneManager.SaveScene(scene,FileName))throw new System.Exception("Cannot create conservatory");
            }
            EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(FileName,true)};
            UnityEngine.Debug.Log("VERVAIN: project "+UnityEngine.Application.unityVersion);
        }
    }
}
