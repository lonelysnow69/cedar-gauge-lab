using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace Moonfold
{
    public static partial class Checks
    {
        public const string House="Assets/Playhouse.unity";
        public static void Setup()
        {
            if(!File.Exists(House))
            {
                var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
                if(!EditorSceneManager.SaveScene(scene,House))throw new IOException("cannot save theatre");
            }
            EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(House,true)};
            Debug.Log("MOONFOLD: ready "+Application.unityVersion);
        }
    }
}
