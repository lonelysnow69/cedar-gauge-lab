using System;
using UnityEngine;

namespace Moonfold
{
    public sealed class House : MonoBehaviour
    {
        public readonly Director Play=new Director();
        public readonly Theatre Ink=new Theatre();
        public bool Ready=>texture!=null&&texture.width==Theatre.W&&texture.height==Theatre.H;
        public int Prints {get;private set;}
        public Key Hover {get;private set;}=Key.None;
        Texture2D texture;
        Foil effects;
        bool dirty,offstage;
        double carry;
        static readonly KeyCode[] picks={
            KeyCode.Escape,KeyCode.H,KeyCode.M,KeyCode.C,KeyCode.P,KeyCode.Z,KeyCode.Y,KeyCode.R,
            KeyCode.J,KeyCode.G,KeyCode.F,KeyCode.V,KeyCode.Return,KeyCode.KeypadEnter,
            KeyCode.Alpha1,KeyCode.Alpha2,KeyCode.Alpha3,KeyCode.Alpha4,KeyCode.Alpha5,
            KeyCode.Alpha6,KeyCode.Alpha7,KeyCode.Alpha8,
            KeyCode.UpArrow,KeyCode.W,KeyCode.RightArrow,KeyCode.D,
            KeyCode.DownArrow,KeyCode.S,KeyCode.LeftArrow,KeyCode.A,KeyCode.Space
        };
        public static Key Convert(KeyCode code)
        {
            if(code>=KeyCode.Alpha1 && code<=KeyCode.Alpha8)return Key.First+((int)code-(int)KeyCode.Alpha1);
            switch(code)
            {
                case KeyCode.Escape:return Key.Back;
                case KeyCode.H:return Key.Help;
                case KeyCode.M:return Key.Audio;
                case KeyCode.C:return Key.Cards;
                case KeyCode.P:return Key.Pause;
                case KeyCode.Z:return Key.Undo;
                case KeyCode.Y:return Key.Redo;
                case KeyCode.R:return Key.Restart;
                case KeyCode.J:return Key.Hint;
                case KeyCode.G:return Key.Show;
                case KeyCode.F:return Key.Single;
                case KeyCode.V:return Key.Flat;
                case KeyCode.Return:case KeyCode.KeypadEnter:return Key.Enter;
                case KeyCode.UpArrow:case KeyCode.W:return Key.North;
                case KeyCode.RightArrow:case KeyCode.D:return Key.East;
                case KeyCode.DownArrow:case KeyCode.S:return Key.South;
                case KeyCode.LeftArrow:case KeyCode.A:return Key.West;
                case KeyCode.Space:return Key.Rest;
                default:return Key.None;
            }
        }
        public static Rect Gate(int w,int h)
        {
            float z=Mathf.Min(w/(float)Theatre.W,h/(float)Theatre.H);
            return new Rect((w-z*Theatre.W)/2,(h-z*Theatre.H)/2,z*Theatre.W,z*Theatre.H);
        }
        public Key Pick(float x,float y,int w,int h)
        {
            if(w<=0||h<=0)return Key.None;
            Rect a=Gate(w,h);
            return Theatre.Hit(Play,(x-a.x)*Theatre.W/a.width,(y-a.y)*Theatre.H/a.height);
        }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Raise()
        {
            var rig=new GameObject("Moonfold / Paper stage");
            Camera lens=rig.AddComponent<Camera>();
            lens.clearFlags=CameraClearFlags.SolidColor;lens.backgroundColor=new Color32(8,16,30,255);
            lens.cullingMask=0;
            if(!Application.isBatchMode)rig.AddComponent<AudioListener>();
            rig.AddComponent<House>();
        }
        void Awake()
        {
            texture=new Texture2D(Theatre.W,Theatre.H,TextureFormat.RGBA32,false);
            texture.filterMode=FilterMode.Bilinear;texture.wrapMode=TextureWrapMode.Clamp;
            if(!Application.isBatchMode)effects=new Foil(gameObject);
            Paint();
        }
        public void Paint()
        {
            Ink.Paint(Play,Hover);
            texture.SetPixels32(Ink.PageImage);texture.Apply(false,false);
            Prints++;dirty=false;
        }
        public void Send(Key key)
        {
            if(offstage||key==Key.None)return;
            Play.Handle(key);
            effects?.Trigger(Play.Sound,Play.Muted);
            dirty=true;
        }
        public void Press(KeyCode code)=>Send(Convert(code));
        public void Pulse()
        {
            Play.Advance();
            if(Play.Sound!=CueSound.Quiet)effects?.Trigger(Play.Sound,Play.Muted);
            if(!Play.Help&&!Play.Paused&&(Play.Motion>0||Play.Tick%3==0||Play.Sound!=CueSound.Quiet))dirty=true;
        }
        public void Focus(bool present)
        {
            offstage=!present;
            if(!present&&Play.Playing&&!Play.Paused&&!Play.Act.Win&&!Play.Act.Out)
            {Play.Paused=true;dirty=true;}
            carry=0;
        }
        void OnApplicationFocus(bool present){if(!Application.isBatchMode)Focus(present);}
        void Update()
        {
            if(Application.isBatchMode||offstage)return;
            Vector3 pos=Input.mousePosition;
            Key now=Pick(pos.x,Screen.height-pos.y,Screen.width,Screen.height);
            if(Hover!=now){dirty=true;Hover=now;}
            if(Input.GetMouseButtonDown(0))Send(now);
            else foreach(KeyCode code in picks)
            {
                if(!Input.GetKeyDown(code))continue;
                Press(code);break;
            }
            carry=Math.Min(8.0,carry+Time.unscaledDeltaTime*60);
            while(carry>=1){Pulse();carry--;}
            if(dirty)Paint();
        }
        void OnGUI()
        {
            if(Ready&&Event.current.type==EventType.Repaint)
                GUI.DrawTexture(Gate(Screen.width,Screen.height),texture,ScaleMode.StretchToFill,false);
        }
        void OnDestroy(){if(texture!=null)Destroy(texture);effects?.Dispose();}
    }
}
