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
        readonly Playback desk=new Playback();
        Press printer;
        Texture2D sheet;
        void Awake(){
            printer=new Press();
            sheet=new Texture2D(Run.Width,Run.Height,TextureFormat.RGBA32,false);
            sheet.filterMode=FilterMode.Point;
            sheet.wrapMode=TextureWrapMode.Clamp;
            Refresh();
        }
        void OnDestroy(){if(sheet!=null)Destroy(sheet);}
        void Refresh(){
            sheet.SetPixels32(printer.Draw(desk.Active,desk.Demo!=null,desk.Displayed,desk.Index,desk.Held));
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
        public Run WatchedRun {get{return desk.Demo;}}
        public int PlayedFrames {get{return desk.Index;}}
        public int PlayerTicks {get{return desk.Player.Clock;}}
        public void ToggleTour(){
            desk.Toggle();Refresh();
        }
        void Update(){
            if(Input.GetKeyDown(KeyCode.T)){ToggleTour();return;}
            if(desk.Advance(Time.unscaledDeltaTime,Read(false),Read(true),Input.GetKeyDown(KeyCode.N)))Refresh();
        }
        void OnApplicationFocus(bool active){
            if(!active && !Application.isBatchMode && desk.LoseFocus() && sheet!=null)Refresh();
        }
        public static Rect View(int width,int height){
            float scale=Math.Min(width/(float)Run.Width,height/(float)Run.Height);
            float w=Run.Width*scale,h=Run.Height*scale;
            return new Rect((width-w)*.5f,(height-h)*.5f,w,h);
        }
        void OnGUI(){
            if(Event.current.type!=EventType.Repaint||sheet==null)return;
            GUI.DrawTexture(View(Screen.width,Screen.height),sheet,ScaleMode.StretchToFill,false);
        }
    }
}
