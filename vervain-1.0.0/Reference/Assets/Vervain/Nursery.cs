using UnityEngine;
using System;
namespace Vervain
{
    public sealed class Nursery : MonoBehaviour
    {
        public readonly Route Active=new Route();
        public Parade Show {get;private set;}
        public Glass Lab {get;private set;}
        public bool Still {get;private set;}
        public bool Half {get;private set;}
        readonly Woodcut carve=new Woodcut();
        Texture2D ink;
        int time;
        double elapsed;
        Pad previously,queued;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Load(){
            var room=new GameObject("Vervain");
            var lens=room.AddComponent<Camera>();
            lens.clearFlags=CameraClearFlags.SolidColor;lens.cullingMask=0;
            lens.backgroundColor=new Color32(16,31,42,255);
            room.AddComponent<Nursery>();
        }
        void Awake(){
            ink=new Texture2D(Woodcut.Width,Woodcut.Height,TextureFormat.RGBA32,false);
            ink.filterMode=FilterMode.Point;
            ink.wrapMode=TextureWrapMode.Clamp;
            Draw();
        }
        void Draw(){
            var data=Lab!=null?carve.Sheet(Lab):Show!=null?carve.Print(Show.Game,Show.Index,Show.Index,Half,Still):carve.Print(Active,time,-1,Half);
            ink.SetPixels32(data);ink.Apply(false,false);
        }
        void ResetInput(){
            previously=queued=Pad.Idle;elapsed=0;Draw();
        }
        public void Watch(){
            Lab=null;
            Show=Show==null?new Parade():null;
            Still=false;ResetInput();
        }
        public void FieldGuide(){
            Route example=Show==null?Active:Show.Game;
            Lab=Lab==null?new Glass(example.Page,example.Step):null;
            ResetInput();
        }
        public void Pick(int page,int leg){
            if(Lab!=null)Lab.Read(page,leg);
            else if(Show!=null){Show.Move(Script.Entry[3*page+leg]);Still=true;}
            ResetInput();
        }
        public void Change(int delta){
            if(Lab!=null)Lab.Choose(Lab.Drop+delta);
            else if(Show!=null){Show.Move(Show.Index+delta);Still=true;}
            ResetInput();
        }
        static bool Down(KeyCode c){return Input.GetKeyDown(c);}
        static bool Hold(KeyCode c){return Input.GetKey(c)||Down(c);}
        static Pad Poll(){
            Pad p=Pad.Idle;
            if(Hold(KeyCode.A)||Hold(KeyCode.LeftArrow))p|=Pad.West;
            if(Hold(KeyCode.D)||Hold(KeyCode.RightArrow))p|=Pad.East;
            if(Hold(KeyCode.Space)||Hold(KeyCode.UpArrow))p|=Pad.Jump;
            if(Hold(KeyCode.E))p|=Pad.Hook;
            if(Hold(KeyCode.W))p|=Pad.Trim;
            if(Hold(KeyCode.Return)||Hold(KeyCode.KeypadEnter))p|=Pad.Go;
            if(Hold(KeyCode.R))p|=Pad.Retry;
            if(Hold(KeyCode.N))p|=Pad.Again;
            return p;
        }
        public void Advance(Pad input){
            if(Lab!=null)Lab.Go();
            else if(Show!=null){if(!Still)Show.Next();}
            else if(!Active.Frozen){Active.Act(input);time++;}
        }
        void Update(){
            if(Down(KeyCode.Tab)){FieldGuide();return;}
            if(Lab==null && Down(KeyCode.T)){Watch();return;}
            if(Lab==null && Down(KeyCode.L)){Half=!Half;Draw();}
            if(Down(KeyCode.P)||Down(KeyCode.Escape)){
                if(Lab!=null)Lab.Play();
                else if(Show!=null)Still=!Still;
                else Active.Toggle();
                ResetInput();return;
            }
            if(Lab!=null||Show!=null){
                for(int j=0;j<6;j++)if(Down((KeyCode)((int)KeyCode.Alpha1+j))){Pick(j,0);return;}
                if(Down(KeyCode.LeftArrow)){Change(-1);return;}
                if(Down(KeyCode.RightArrow)){Change(1);return;}
            }
            if(Lab!=null){
                if(Down(KeyCode.Space)){Lab.Choose(Lab.Plan.Release);Draw();return;}
                if(Down(KeyCode.J)){Pick(Lab.Stage,0);return;}
                if(Down(KeyCode.K)){Pick(Lab.Stage,1);return;}
                if(Down(KeyCode.L)){Pick(Lab.Stage,2);return;}
                if(Down(KeyCode.A)||Down(KeyCode.D)){
                    Lab.Seek(Lab.Tick+(Down(KeyCode.A)?-1:1));Draw();return;
                }
                if(Lab.Pause)return;
            }else if(Show!=null&&(Still||Show.Finished))return;
            else if(Show==null&&Active.Frozen)return;
            Pad sampled=Lab==null&&Show==null?Poll():Pad.Idle;
            queued|=sampled&~previously;previously=sampled;
            elapsed+=Math.Min(0.16,Time.unscaledDeltaTime)*(Half?30:60);
            bool dirty=false;
            while(elapsed>=1){
                elapsed--;
                Advance(sampled|queued);queued=Pad.Idle;dirty=true;
            }
            if(dirty)Draw();
        }
        void OnGUI(){
            if(Event.current.type!=EventType.Repaint)return;
            float zoom=Math.Min(Screen.width/(float)Woodcut.Width,Screen.height/(float)Woodcut.Height);
            float w=zoom*Woodcut.Width,h=zoom*Woodcut.Height;
            GUI.DrawTexture(new Rect((Screen.width-w)*.5f,(Screen.height-h)*.5f,w,h),ink);
        }
        void OnApplicationFocus(bool focused){
            if(!focused&&Show==null&&Lab==null&&Active.Mode==ScreenMode.Run){
                Active.Frozen=true;
                if(ink!=null)Draw();
            }
            previously=queued=Pad.Idle;elapsed=0;
        }
        void OnDestroy(){if(ink!=null)Destroy(ink);}
    }
}
