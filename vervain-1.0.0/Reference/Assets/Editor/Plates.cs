using UnityEngine;
using UnityEditor;
using System.IO;
using System;
namespace Vervain
{
    public static partial class Trials
    {
        [MenuItem("Vervain/Draw field guide plates")]
        public static void Render(){
            string root=Path.Combine(Directory.GetParent(Application.dataPath).FullName,"LocalFrames");
            Directory.CreateDirectory(root);
            Texture2D tex=new Texture2D(Woodcut.Width,Woodcut.Height,TextureFormat.RGBA32,false);
            var cut=new Woodcut();
            int count=0;
            void Save(Color32[] surface,string label){
                tex.SetPixels32(surface);tex.Apply(false,false);
                byte[] b=ImageConversion.EncodeToPNG(tex);
                if(b.Length<2800)throw new Exception("too small");
                File.WriteAllBytes(Path.Combine(root,"vine-"+label+".png"),b);count++;
            }
            try{
                var r=new Parade();
                foreach(int i in new[]{0,18,38,44,66,235,333,556,768,910,1020,1162,1297,1445,1582,1720,1910,1950,1980,2100,2135}){
                    r.Move(i);Save(cut.Print(r.Game,i,i==0||i==38?-1:i),i.ToString("0000"));
                }
                if(!r.Finished||r.Game.Mode!=ScreenMode.Grove||r.Game.Pollen!=18)throw new Exception("bad parade");
                var test=new Glass(5,1);
                foreach(int d in new[]{28,29,30,55,56,57,58}){
                    test.Choose(d);Save(cut.Sheet(test),(6000+d).ToString());
                }
                test.Read(0,0);test.Choose(36);test.Seek(37);Save(cut.Sheet(test),"wrong");
                test.Choose(37);test.Seek(37);Save(cut.Sheet(test),"easy");
                Debug.Log("VERVAIN: plates="+count+" grove=6 leg=2 first=10 last=72");
            }finally{UnityEngine.Object.DestroyImmediate(tex);}
        }
    }
}
