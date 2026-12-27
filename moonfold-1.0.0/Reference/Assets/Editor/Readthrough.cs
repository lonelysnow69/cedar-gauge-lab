using UnityEngine;
namespace Moonfold
{
    public static partial class Checks
    {
        public static void Build()
        {
            var box=new Director();
            box.Handle(Key.Enter);
            for(int i=0;i<8;i++)
            {
                Route route=box.Act.Suggest();
                if(!route.Found)throw new System.Exception("no route "+box.Board.Title);
                foreach(char c in route.Word)box.Handle((Key)Stage.Parse(c));
                if(!box.Act.Win || box.Best[i]!=Programmes.Gold[i])throw new System.Exception("not gold "+i);
                Debug.Log("MOONFOLD: "+box.Board.Title+" "+route.Word+" "+route.Count+" shortest, search "+route.Size);
                box.Handle(Key.Enter);
            }
            if(box.Screen!=Page.Curtain || box.Perfect!=8)throw new System.Exception("end");
            Debug.Log("MOONFOLD: curtain call, gold="+box.Perfect);
        }
    }
}
