using UnityEngine;
using System;
namespace Coilwake
{
    public sealed class Helm : MonoBehaviour
    {
        public Manifest route{get;}=new Manifest();
        public Reel film{get;private set;}
        public Scope lab{get;private set;}
        public bool manual,rolling,slow,show,muted;
        readonly Press tv=new Press();
        Texture2D tex;
        Air noise;
        int pending,age;
        double time;
        public bool Ready=>tex!=null&&tex.width==Press.W&&tex.height==Press.H;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Bootstrap(){
            var bus=new GameObject("Coilwake / flight desk");
            var camera=bus.AddComponent<Camera>();
            camera.clearFlags=CameraClearFlags.SolidColor;
            camera.cullingMask=0;
            camera.backgroundColor=new Color32(16,25,43,255);
            bus.AddComponent<Helm>();
        }
        void Awake(){
            tex=new Texture2D(Press.W,Press.H,TextureFormat.RGBA32,false);
            tex.filterMode=FilterMode.Point;tex.wrapMode=TextureWrapMode.Clamp;
            if(!Application.isBatchMode)noise=new Air(gameObject);
            Paint();
        }
        public void Paint(){
            Color32[] px=manual?tv.Manual():lab!=null?tv.Bench(lab,show):
                film!=null?tv.Playback(film,show,slow,muted,rolling):
                route.play==null?tv.Cover(age):tv.Label(route,show,slow,muted);
            tex.SetPixels32(px);tex.Apply(false,false);
        }
        void ResetClock(){pending=0;time=0;}
        public void Examine(){lab=lab==null?new Scope():null;ResetClock();}
        public void Demo(int stage,bool expert){film=new Reel(stage,expert);rolling=true;ResetClock();}
        public void Review(){
            if(route.play==null)return;
            film=new Reel(route.play.yard.id,false,route.inputs);film.Seek(film.Count);
            rolling=false;ResetClock();
        }
        public void Back(){
            if(manual)manual=false;
            else if(lab!=null)lab=null;
            else if(film!=null){film=null;rolling=false;}
            else route.Close();
            ResetClock();
        }
        public void Accept(){
            if(manual||lab!=null)return;
            if(film!=null){
                if(film.View.state!=Result.Flying)return;
                route.Take(film);film=null;rolling=false;
            }else route.Advance();
            ResetClock();
        }
        public void Tick(Keys key){
            if(manual||lab!=null)return;
            if(film!=null){
                if(rolling){
                    film.Seek(film.Cursor+1);
                    if(film.Cursor>=film.Count)rolling=false;
                }
            }else if(route.play==null)age++;
            else{
                int a=route.play.stamps;route.Drive(key);
                noise?.Chirp(route.play,a,muted);
            }
        }
        static bool Pressed(KeyCode k)=>Input.GetKeyDown(k);
        static bool Down(KeyCode k)=>Input.GetKey(k);
        static bool Enter=>Pressed(KeyCode.Return)||Pressed(KeyCode.KeypadEnter);
        static int Axis(KeyCode a,KeyCode b)=>(Down(b)?1:0)-(Down(a)?1:0);
        static int Tap(KeyCode a,KeyCode b)=>(Pressed(b)?1:0)-(Pressed(a)?1:0);
        static int Digits(){
            for(int k=1;k<=5;k++)if(Pressed((KeyCode)((int)KeyCode.Alpha0+k))||Pressed((KeyCode)((int)KeyCode.Keypad0+k)))return k;
            return 0;
        }
        static Rect View(){
            float s=Math.Min((float)Screen.width/Press.W,(float)Screen.height/Press.H);
            return new Rect((Screen.width-s*Press.W)/2,(Screen.height-s*Press.H)/2,s*Press.W,s*Press.H);
        }
        Keys Read(){
            var pos=Input.mousePosition;Rect rc=View();
            int x=Axis(KeyCode.LeftArrow,KeyCode.RightArrow),y=Axis(KeyCode.UpArrow,KeyCode.DownArrow);
            int bits=0,ax=x,ay=y;
            if(x==0&&y==0){
                if(rc.width>0&&rc.height>0){
                    int mx=Mathf.Clamp((int)((pos.x-rc.x)*Press.W/rc.width),0,Press.W-1);
                    int my=Mathf.Clamp((int)((Screen.height-1-pos.y-rc.y)*Press.H/rc.height),0,Press.H-1);
                    ax=mx-route.play.pilot.x;ay=my-route.play.pilot.y;
                }
            }else bits|=Keys.Fire;
            if(Input.GetMouseButton(0)||Input.GetMouseButtonDown(0))bits|=Keys.Fire;
            if(Down(KeyCode.J)||Pressed(KeyCode.J))bits|=Keys.Fire|Keys.Assist;
            if(Input.GetMouseButton(1)||Input.GetMouseButtonDown(1)||Down(KeyCode.K)||Pressed(KeyCode.K))bits|=Keys.Recall;
            if(Down(KeyCode.Space)||Pressed(KeyCode.Space))bits|=Keys.Dash;
            return new Keys(Axis(KeyCode.A,KeyCode.D),Axis(KeyCode.W,KeyCode.S),ax,ay,bits);
        }
        bool Navigation(){
            if(Pressed(KeyCode.Escape)){Back();return true;}
            if(Pressed(KeyCode.H)){manual=!manual;ResetClock();return true;}
            if(manual)return false;
            if(Pressed(KeyCode.Tab)){Examine();return true;}
            if(Pressed(KeyCode.B)){show=!show;return true;}
            if(Pressed(KeyCode.U)){muted=!muted;return true;}
            if(Pressed(KeyCode.L)){slow=!slow;return true;}
            if(lab!=null){
                int a=Tap(KeyCode.LeftArrow,KeyCode.RightArrow);
                int b=Tap(KeyCode.DownArrow,KeyCode.UpArrow);
                int step=Tap(KeyCode.A,KeyCode.D);
                if(a!=0||b!=0){lab.Set(lab.recall+a,lab.delay+b,lab.tick);lab.Seek(lab.nearTick);}
                else if(step!=0)lab.Seek(lab.tick+step);
                else if(Pressed(KeyCode.C))lab.Seek(lab.nearTick);
                else if(Pressed(KeyCode.R))lab.Set(57,0,62);
                else return false;
                return true;
            }
            int n=Digits();
            if(Enter){Accept();return true;}
            if(film!=null){
                if(n>0){Demo(n,film.personal||film.gold);return true;}
                if(Pressed(KeyCode.G)&&!film.personal){Demo(film.Level,!film.gold);return true;}
                if(Pressed(KeyCode.P)){
                    if(!rolling&&film.Cursor==film.Count)film.Seek(0);
                    rolling=!rolling;ResetClock();return true;
                }
                int a=Tap(KeyCode.A,KeyCode.D)+Tap(KeyCode.LeftArrow,KeyCode.RightArrow);
                int b=Tap(KeyCode.J,KeyCode.K);
                if(a!=0||b!=0){
                    rolling=false;
                    if(a!=0)film.Seek(film.Cursor+P.Sign(a));else film.Skip(b);
                    ResetClock();return true;
                }
                return false;
            }
            if(Pressed(KeyCode.T)){Demo(route.play==null?1:route.play.yard.id,true);return true;}
            if(route.play==null){
                if(n==0)return false;
                route.Open(n,true);ResetClock();return true;
            }
            if(Pressed(KeyCode.V)){Review();return true;}
            if(Pressed(KeyCode.R)){route.Retry();ResetClock();return true;}
            if(Pressed(KeyCode.P)&&route.play.state==Result.Flying){
                route.paused=!route.paused;ResetClock();return true;
            }
            return false;
        }
        void Update(){
            if(Application.isBatchMode)return;
            if(Navigation()){Paint();return;}
            if(manual||lab!=null||(film!=null&&!rolling))return;
            if(film==null&&route.play!=null&&(route.paused||route.play.state!=Result.Flying))return;
            Keys input=film==null&&route.play!=null?Read():default;
            if(film==null&&route.play!=null)pending|=input.bits;
            time+=(slow?30:60)*Math.Min(Time.unscaledDeltaTime,.15f);
            bool dirty=false;
            while(time>=1){
                Keys q=input;q.bits|=pending;pending=0;
                Tick(q);time-=1;dirty=true;
            }
            if(dirty)Paint();
        }
        void OnGUI(){
            if(Event.current.type==EventType.Repaint&&tex!=null)GUI.DrawTexture(View(),tex);
        }
        void OnApplicationFocus(bool focus){
            ResetClock();
            if(!focus&&!Application.isBatchMode){
                if(film!=null)rolling=false;
                if(route.play!=null&&route.play.state==Result.Flying)route.paused=true;
                if(tex!=null)Paint();
            }
        }
        void OnDestroy(){
            noise?.Release();if(tex!=null)Destroy(tex);
        }
    }
}
