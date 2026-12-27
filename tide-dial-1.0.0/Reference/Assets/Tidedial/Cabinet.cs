using System;
using UnityEngine;

namespace Tidedial
{
    public sealed class Cabinet : MonoBehaviour
    {
        readonly Ink artist=new Ink();
        readonly Clockwork player=new Clockwork();
        Projector cinema;
        bool slow;
        Texture2D surface;
        double carry;
        int frames;
        Pad active,pending,previous;
        public Clockwork Player {get{return player;}}
        public Clockwork Cinema {get{return cinema==null?null:cinema.Model;}}
        public int Steps {get{return cinema==null?0:cinema.Index;}}
        public bool Still {get{return cinema!=null&&cinema.Frozen;}}
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            var go=new GameObject("The Tide Dial");
            var cam=go.AddComponent<Camera>();
            cam.clearFlags=CameraClearFlags.SolidColor;
            cam.backgroundColor=new Color32(5,12,25,255);
            cam.cullingMask=0;
            go.AddComponent<Cabinet>();
        }
        void Awake(){
            surface=new Texture2D(Ink.W,Ink.H,TextureFormat.RGBA32,false);
            surface.filterMode=FilterMode.Point;surface.wrapMode=TextureWrapMode.Clamp;
            Refresh();
        }
        public void Toggle(){
            cinema=cinema==null?new Projector():null;
            pending=previous=active=Pad.None;carry=0;
            Refresh();
        }
        public void Mark(int number){
            if(cinema==null)return;
            cinema.Mark(number);active=cinema.Last;carry=0;Refresh();
        }
        public void Nudge(int direction){
            if(cinema==null)return;
            cinema.Seek(cinema.Index+direction);active=cinema.Last;carry=0;Refresh();
        }
        public void Freeze(){
            if(cinema==null)return;
            cinema.Frozen=!cinema.Frozen;carry=0;Refresh();
        }
        static bool Is(KeyCode code){return Input.GetKey(code)||Input.GetKeyDown(code);}
        static Pad Read()
        {
            Pad p=Pad.None;
            if(Is(KeyCode.A)||Is(KeyCode.LeftArrow))p|=Pad.CCW;
            if(Is(KeyCode.D)||Is(KeyCode.RightArrow))p|=Pad.CW;
            if(Is(KeyCode.Space)||Is(KeyCode.UpArrow)||Is(KeyCode.W))p|=Pad.Jump;
            if(Is(KeyCode.S)||Is(KeyCode.DownArrow))p|=Pad.Dive;
            if(Is(KeyCode.R))p|=Pad.Back;
            if(Is(KeyCode.N))p|=Pad.Reset;
            if(Is(KeyCode.P)||Is(KeyCode.Escape))p|=Pad.Pause;
            if(Is(KeyCode.Return)||Is(KeyCode.KeypadEnter))p|=Pad.Start;
            return p;
        }
        void Update()
        {
            if(Input.GetKeyDown(KeyCode.T)){Toggle();return;}
            if(Input.GetKeyDown(KeyCode.L)){slow=!slow;Refresh();}
            if(cinema!=null){
                if(Input.GetKeyDown(KeyCode.P)){Freeze();return;}
                for(int i=0;i<5;i++)if(Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1+i))){Mark(i+1);return;}
                if(Input.GetKeyDown(KeyCode.LeftArrow)){Nudge(-1);return;}
                if(Input.GetKeyDown(KeyCode.RightArrow)){Nudge(1);return;}
                if(cinema.Frozen)return;
            }
            Pad sample=cinema==null?Read():Pad.None;
            pending|=sample&~previous;previous=sample;
            carry+=Math.Min(0.2,Time.unscaledDeltaTime)*(slow?0.5:1.0);
            bool changed=false;
            while(carry>=1.0/60.0){
                carry-=1.0/60.0;
                if(cinema==null){
                    active=sample|pending;pending=Pad.None;
                    player.Step(active);
                }else{
                    if(cinema.End)continue;
                    cinema.Step();active=cinema.Last;
                }
                frames++;
                changed=true;
            }
            if(changed)Refresh();
        }
        void Refresh(){
            surface.SetPixels32(artist.Print(Cinema??player,frames,cinema!=null,active,Steps,Still,slow));
            surface.Apply(false,false);
        }
        void OnGUI(){
            if(Event.current.type!=EventType.Repaint)return;
            float s=Math.Min(Screen.width/(float)Ink.W,Screen.height/(float)Ink.H);
            float width=Ink.W*s,height=Ink.H*s;
            GUI.DrawTexture(new Rect((Screen.width-width)*0.5f,(Screen.height-height)*0.5f,width,height),surface);
        }
        void OnApplicationFocus(bool visible){
            if(!visible&&cinema==null&&player.Running&&!player.Finished)player.Paused=true;
            previous=pending=Pad.None;
        }
        void OnDestroy(){if(surface!=null)Destroy(surface);}
    }
}
