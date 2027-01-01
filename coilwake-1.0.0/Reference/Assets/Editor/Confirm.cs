using UnityEditor;
using UnityEngine;
using System;
using System.IO;
namespace Coilwake
{
    public static partial class Rigger
    {
        [MenuItem("Coilwake/Run acceptance")]
        public static void Verify(){
            Debug.Log("COILWAKE: editor "+Application.unityVersion+" geometry, flight, replay assertions "+new Exam().Run());
            for(int i=0;i<6;i++){
                var samples=Air.Sample(i);float peak=0;
                foreach(float a in samples){
                    if(float.IsNaN(a)||Math.Abs(a)>1)throw new Exception("bad sample");
                    peak=Math.Max(peak,Math.Abs(a));
                }
                if(peak<.004)throw new Exception("silent cue "+i);
            }
            string dir=Path.Combine(Directory.GetParent(Application.dataPath).FullName,"LocalProof");
            FreightLog.Run(dir);
            Debug.Log("COILWAKE: six cues in range, ten flights, 2013 recall trials");
            Render();
        }
    }
}
