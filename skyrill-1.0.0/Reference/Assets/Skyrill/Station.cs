using System;
using UnityEngine;
namespace Skyrill
{
    public sealed class Station : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Launch(){
            var node=new GameObject("SKYRILL • survey desk");
            var cam=node.AddComponent<Camera>();
            cam.clearFlags=CameraClearFlags.SolidColor;
            cam.backgroundColor=new Color(.035f,.045f,.083f);
            cam.orthographic=true;
            cam.cullingMask=0;
            node.AddComponent<Station>();
        }
        readonly Run player=new Run();
        Run demonstration;
        Press printer;
        Texture2D sheet;
        double seconds;
        Keys taps,shown;
        int demoAt;
        void Awake(){
            printer=new Press();
            sheet=new Texture2D(Run.Width,Run.Height,TextureFormat.RGBA32,false);
            sheet.filterMode=FilterMode.Point;
            sheet.wrapMode=TextureWrapMode.Clamp;
            Refresh();
        }
        void OnDestroy(){if(sheet!=null)Destroy(sheet);}
        void Refresh(){
            sheet.SetPixels32(printer.Draw(demonstration??player,demonstration!=null,shown));
            sheet.Apply(false,false);
        }
        static bool Key(KeyCode key,bool edge){return edge?Input.GetKeyDown(key):Input.GetKey(key);}
        static Keys Read(bool edge){
            Keys k=Keys.None;
            if(Key(KeyCode.A,edge)||Key(KeyCode.LeftArrow,edge))k|=Keys.Left;
            if(Key(KeyCode.D,edge)||Key(KeyCode.RightArrow,edge))k|=Keys.Right;
            if(Key(KeyCode.S,edge)||Key(KeyCode.DownArrow,edge))k|=Keys.Down;
            if(Key(KeyCode.Space,edge)||Key(KeyCode.W,edge)||Key(KeyCode.UpArrow,edge))k|=Keys.Jump;
            if(Key(KeyCode.X,edge))k|=Keys.Flip;
            if(Key(KeyCode.R,edge))k|=Keys.Restart;
            if(Key(KeyCode.Escape,edge)||Key(KeyCode.P,edge))k|=Keys.Pause;
            if(Key(KeyCode.Return,edge)||Key(KeyCode.KeypadEnter,edge))k|=Keys.New;
            return k;
        }
        public Run WatchedRun {get{return demonstration;}}
        public int PlayedFrames {get{return demoAt;}}
        public int PlayerTicks {get{return player.Clock;}}
        public void ToggleTour(){
            demonstration=demonstration==null?new Run():null;
            demoAt=0;seconds=0;taps=shown=Keys.None;Refresh();
        }
        void Update(){
            if(Input.GetKeyDown(KeyCode.T)){ToggleTour();return;}
            seconds+=Math.Min(.15,Time.unscaledDeltaTime);
            Keys held=Read(false);
            taps|=Read(true);
            bool redraw=false;
            while(seconds>=1.0/60){
                seconds-=1.0/60;
                if(demonstration!=null){
                    if(demoAt<Tour.Demo.Length){
                        shown=Tour.Demo[demoAt++];demonstration.Step(shown);
                    }
                }
                else player.Step(taps|held);
                taps=Keys.None;redraw=true;
            }
            if(redraw)Refresh();
        }
        void OnApplicationFocus(bool active){
            if(!active&&player.Started&&!player.Finished&&!player.Paused&&demonstration==null){
                player.Paused=true;taps=Keys.None;seconds=0;
            }
        }
        void OnGUI(){
            if(Event.current.type!=EventType.Repaint||sheet==null)return;
            float scale=Math.Min(Screen.width/(float)Run.Width,Screen.height/(float)Run.Height);
            float w=Run.Width*scale,h=Run.Height*scale;
            GUI.DrawTexture(new Rect((Screen.width-w)*.5f,(Screen.height-h)*.5f,w,h),sheet,ScaleMode.StretchToFill,false);
        }
    }
}
