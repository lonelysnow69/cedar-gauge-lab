using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace Moonfold
{
    // SessionState and the reload hook carry this opt-in, one-shot play test across the domain reload.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static partial class Checks
    {
        const string Session="Moonfold.RunOnce.Live";
        static int act,steps,positions,taps;
        static bool begun;
        static double since;
        public static void Play()
        {
            if(!Application.isBatchMode||EditorApplication.isPlaying)throw new InvalidOperationException("batch only");
            since=EditorApplication.timeSinceStartup;
            EditorApplication.update+=StartWhenReady;
        }
        static void StartWhenReady()
        {
            double delta=EditorApplication.timeSinceStartup-since;
            if(delta>180){Done(false,"editor startup timeout");return;}
            if(delta<3||EditorApplication.isCompiling||EditorApplication.isUpdating)return;
            EditorApplication.update-=StartWhenReady;
            EditorSceneManager.OpenScene(House,OpenSceneMode.Single);
            SessionState.SetBool(Session,true);
            Wire();
            EditorApplication.EnterPlaymode();
        }
        [InitializeOnLoadMethod]
        static void Wire()
        {
            if(!Application.isBatchMode||!SessionState.GetBool(Session,false))return;
            begun=false;act=steps=positions=taps=0;since=EditorApplication.timeSinceStartup;
            EditorApplication.update-=RunFrame;
            EditorApplication.update+=RunFrame;
        }
        static void Done(bool ok,string message)
        {
            EditorApplication.update-=RunFrame;SessionState.EraseBool(Session);
            Debug.Log("MOONFOLD: Play "+(ok?"OK ":"FAIL ")+message);
            EditorApplication.Exit(ok?0:1);
        }
        static void Require(bool truth,string where)
        {if(!truth)throw new InvalidOperationException(where);}
        static void Entrance(global::Moonfold.House app)
        {
            var d=app.Play;
            Require(d.Screen==Page.Marquee&&!d.Watch,"front");
            Require(app.Pick(640,731,1280,800)==Key.Enter,"title button");
            app.Send(app.Pick(371,731,1280,800));
            Require(d.Screen==Page.Cards,"cards");
            for(int i=0;i<8;i++)
                Require(app.Pick(298+i%4*228,293+i/4*217,1280,800)==Key.First+i,"card pointer");
            app.Press(KeyCode.Alpha3);
            Require(d.Index==2&&d.Playing,"jump");
            app.Press(KeyCode.H);app.Press(KeyCode.UpArrow);app.Pulse();app.Paint();
            Require(d.Help&&d.Act.BeatNo==0,"read help");app.Press(KeyCode.Escape);
            app.Press(KeyCode.M);Require(d.Muted,"mute");app.Press(KeyCode.M);
            foreach(int width in new[]{640,800,1280,1440,2560})
            foreach(int height in new[]{480,800,1080,1440})
            {
                Rect r=global::Moonfold.House.Gate(width,height);
                for(int k=0;k<=4;k++)
                {
                    Key at=app.Pick(r.x+Theatre.PadX(k)*r.width/1280,r.y+Theatre.PadY(k)*r.height/800,width,height);
                    Require(at==(Key)k,"pad projection");positions++;
                }
                for(int k=0;k<7;k++)
                {
                    Key at=app.Pick(r.x+(640+(k-3)*169)*r.width/1280,r.y+731*r.height/800,width,height);
                    Require(at==Theatre.Dock[k],"dock projection");positions++;
                }
                Require(app.Pick(-1,1,width,height)==Key.None,"letterbox");
                positions++;
            }
            app.Press(KeyCode.DownArrow);app.Press(KeyCode.RightArrow);app.Press(KeyCode.UpArrow);
            Require(d.Act.Now.Fox==5&&d.Act.Now.Hare==10&&d.Board.Open(d.Act.Now),"turn 3");
            app.Press(KeyCode.D);Pose cross=d.Act.Now;
            Require(cross.Hare==9,"echo enters");
            app.Press(KeyCode.Z);app.Press(KeyCode.Y);Require(cross.Equals(d.Act.Now),"gate redo");
            app.Press(KeyCode.Z);app.Press(KeyCode.Z);app.Press(KeyCode.Z);
            app.Press(KeyCode.Space);app.Press(KeyCode.W);app.Press(KeyCode.D);
            Require(d.Act.Now.Hare==10&&!d.Act.CanRedo,"empty echo");
            app.Press(KeyCode.V);app.Paint();Require(d.Flat,"plan toggle");app.Press(KeyCode.V);
            app.Focus(false);app.Press(KeyCode.R);app.Pulse();app.Focus(true);
            Require(d.Paused&&d.Act.BeatNo==4,"ignore while unfocused");
            app.Press(KeyCode.P);Require(!d.Paused,"resume");
            app.Press(KeyCode.R);app.Press(KeyCode.J);Require(d.Guided&&d.Guide==2,"hint");
            app.Press(KeyCode.Alpha1);
            for(int j=0;j<10;j++)app.Press(KeyCode.Space);
            Require(d.Act.Out,"lost");app.Press(KeyCode.Z);Require(!d.Act.Out,"undo after loss");
            app.Press(KeyCode.Y);Require(d.Act.Out,"redo after loss");
            app.Press(KeyCode.Return);Require(d.Act.BeatNo==0,"fresh");
            app.Press(KeyCode.G);app.Press(KeyCode.F);app.Paint();
            Require(d.Paused&&d.Watch&&d.Act.BeatNo==1,"single step");
            Key enter=app.Pick(640,731,1280,800);
            Require(enter==Key.Enter,"paused demo ENTER PLAY button");
            app.Send(enter);
            Require(!d.Watch&&!d.Paused&&!d.Guided&&d.Act.BeatNo==0,"demo button gives control");
            app.Press(KeyCode.G);app.Press(KeyCode.F);
            app.Press(KeyCode.P);for(int i=0;i<180;i++)app.Pulse();
            Require(d.Act.Win&&d.Best[0]==0,"spectator cannot win a medal");
            app.Focus(false);app.Press(KeyCode.Return);app.Focus(true);
            Require(d.Watch&&!d.Paused&&d.Act.Win,"focus preserves last demo frame");
            app.Press(KeyCode.Return);
            app.Press(KeyCode.Alpha7);
            foreach(char c in "RULUUURR")app.Send((Key)Stage.Parse(c));
            Pose final=d.Act.Now;
            Require(final.Fox==15&&final.Hare==19&&final.Gone==1&&!d.Board.Open(final),"act 7 plate released");
            app.Send(app.Pick(160,642,1280,800));app.Paint();
            Require(d.Flat&&final.Equals(d.Act.Now)&&d.Act.BeatNo==8,"inspection cannot act");
            app.Press(KeyCode.Z);
            Require(d.Act.Now.Fox==14&&d.Act.Now.Hare==13&&d.Board.Open(d.Act.Now)&&
                    d.Act.Now.Gone==0&&d.Act.CanRedo,"act 7 undo restores plate");
            app.Press(KeyCode.Y);Require(final.Equals(d.Act.Now)&&!d.Act.CanRedo,"act 7 redo restores crossing");
            app.Press(KeyCode.V);app.Press(KeyCode.Alpha1);
            Debug.Log("MOONFOLD: demo to live, focus after win, plan inspection and act 7 round trip OK");
        }
        static void RunFrame()
        {
            if(EditorApplication.timeSinceStartup-since>240){Done(false,"Play timeout");return;}
            if(!Application.isPlaying||!EditorApplication.isPlaying)return;
            var app=UnityEngine.Object.FindAnyObjectByType<global::Moonfold.House>();
            if(app==null||!app.Ready)return;
            try
            {
                var d=app.Play;
                if(!begun)
                {
                    Entrance(app);begun=true;
                    Debug.Log("MOONFOLD: Unity "+Application.unityVersion+" pointers="+positions+" gate=9 vs 10 rollback, pause, audio switch, demo, retry OK");
                }
                Require(d.Index==act&&d.Playing&&d.Act.BeatNo==0,"act entry");
                string route=d.Act.Suggest().Word;
                var keypad=new[]{KeyCode.W,KeyCode.D,KeyCode.S,KeyCode.A,KeyCode.Space};
                var arrows=new[]{KeyCode.UpArrow,KeyCode.RightArrow,KeyCode.DownArrow,KeyCode.LeftArrow,KeyCode.Space};
                foreach(char c in route)
                {
                    int j=Stage.Legend.IndexOf(c);
                    if(steps%3==0)
                    {
                        Key k=app.Pick(Theatre.PadX(j),Theatre.PadY(j),1280,800);
                        Require(k==(Key)j,"touch");app.Send(k);taps++;
                    }else app.Press(steps%3==1?keypad[j]:arrows[j]);
                    for(int tick=0;tick<15;tick++){app.Pulse();if(tick==5)app.Paint();}
                    app.Paint();steps++;
                }
                Require(d.Act.Win&&d.Act.Score==route&&d.Perfect==act+1,"full score");
                Debug.Log("MOONFOLD: "+(act+1)+" "+route+" "+d.Act.Now);
                app.Press(KeyCode.Return);app.Paint();act++;
                if(act<8)return;
                Require(d.Screen==Page.Curtain&&d.Count==8&&steps==95,"curtain");
                Done(true,"8 gold, "+steps+" cues, "+taps+" clicks, "+(steps-taps)+" keys, "+app.Prints+" frames");
            }
            catch(Exception e){Done(false,e.ToString());}
        }
    }
}
