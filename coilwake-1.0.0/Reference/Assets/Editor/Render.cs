using System;
using UnityEditor;
using UnityEngine;
using System.IO;
namespace Coilwake
{
    public static partial class Rigger
    {
        [MenuItem("Coilwake/Print sample frames")]
        public static void Render()
        {
            var printer=new Press();
            var tex=new Texture2D(Press.W,Press.H,TextureFormat.RGBA32,false);
            string folder=Path.Combine(Directory.GetParent(Application.dataPath).FullName,"LocalFrames");
            Directory.CreateDirectory(folder);
            int count=0;
            void Sheet(int n,Color32[] px){
                tex.SetPixels32(px);tex.Apply(false,false);
                File.WriteAllBytes(Path.Combine(folder,"yard-"+n.ToString("0000")+".png"),tex.EncodeToPNG());
                count++;
            }
            try{
                Sheet(0,printer.Cover(17));
                var route=new Manifest();route.Open();route.paused=true;Sheet(2,printer.Label(route,true,false,true));
                route.paused=false;for(int i=0;i<1180;i++)route.Drive(default);
                Sheet(3,printer.Label(route,false,false,false));
                route.Advance();
                for(int i=1;i<=5;i++){
                    foreach(var input in Route.Read(i,route.play,true)){
                        route.Drive(input);if(route.play.state!=Result.Flying)break;
                    }
                    if(i!=5)route.Advance();
                }
                Sheet(4,printer.Label(route,false,false,false));
                Reel movie=new Reel(4,true);movie.Seek(232);
                Sheet(5,printer.Playback(movie,true,false,false,false));
                Sheet(1,printer.Manual());var scope=new Scope();Sheet(6057,printer.Bench(scope,false));scope.Set(58,0,63);Sheet(6058,printer.Bench(scope,true));
                int[] times={1,23,48,63,104,136,182,240,313,417,511,575,643};
                for(int n=1;n<=Cargo.Run;n++){
                    var m=new Mast(n);Sheet(n*1000,printer.Play(m));
                    foreach(var k in Route.Read(n,m,true)){
                        m.Tick(k);
                        if(Array.IndexOf(times,m.t)>=0||m.state!=Result.Flying)Sheet(n*1000+m.t,printer.Play(m));
                        if(m.state!=Result.Flying)break;
                    }
                }
            }finally{UnityEngine.Object.DestroyImmediate(tex);}
            Debug.Log("COILWAKE: printed "+count+" frames");
        }
    }
}
