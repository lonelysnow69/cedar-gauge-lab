using UnityEngine;
using UnityEditor;
using System.IO;
namespace Moonfold
{
    public static partial class Checks
    {
        [MenuItem("Moonfold/Print the plates")]
        public static void Render()
        {
            string dir=Path.Combine(Directory.GetParent(Application.dataPath).FullName,"LocalFrames");
            Directory.CreateDirectory(dir);
            var d=new Director();
            var stage=new Theatre();
            var sheet=new Texture2D(Theatre.W,Theatre.H,TextureFormat.RGBA32,false);
            void Capture(int n)
            {
                stage.Paint(d);
                sheet.SetPixels32(stage.PageImage);sheet.Apply(false,false);
                string file=Path.Combine(dir,"fold-"+n.ToString("D4"));
                File.WriteAllBytes(file+".png",sheet.EncodeToPNG());
                File.WriteAllBytes(file+".jpg",sheet.EncodeToJPG(72));
            }
            try
            {
                Capture(0);
                d.Handle(Key.Help);Capture(1);d.Handle(Key.Help);
                d.Handle(Key.Cards);Capture(2);
                for(int a=0;a<8;a++)
                {
                    d.Handle((Key)((int)Key.First+a));
                    Capture(100*(a+1));
                    string route=d.Act.Suggest().Word;
                    for(int j=0;j<route.Length;j++)
                    {
                        d.Handle((Key)Stage.Parse(route[j]));
                        for(int t=0;t<16;t++)d.Advance();
                        if(a==6&&j==7){d.Handle(Key.Flat);Capture(1708);d.Handle(Key.Flat);}
                        if(a==6 && j>=4 && j<=7 || a==2 && (j==2||j==3) || a==7 && j==route.Length-1 || a==3&&j==5)
                            Capture(100*(a+1)+j+1);
                    }
                }
                d.Handle(Key.Enter);Capture(9);
                d.Handle(Key.Third);d.Handle(Key.Hint);Capture(11);
                d.Handle(Key.First);for(int j=0;j<10;j++)d.Handle(Key.Rest);Capture(12);
                d.Handle(Key.Show);d.Handle(Key.Single);Capture(13);
            }
            finally{Object.DestroyImmediate(sheet);}
            Debug.Log("MOONFOLD: print OK");
        }
    }
}
