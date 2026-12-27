using System;
namespace Moonfold
{
    public enum Page { Marquee, Cards, Stage, Curtain }
    public enum Key
    {
        North, East, South, West, Rest, Undo, Redo, Restart, Hint, Show, Enter, Back,
        Help, Audio, Cards, Previous, Next, Pause, Single, First, Second, Third, Fourth,
        Fifth, Sixth, Seventh, Eighth, Flat, None
    }
    public enum CueSound { Quiet, Click, Tap, Star, Jam, Rip, Open, Finish, Last }

    public sealed class Director
    {
        public const int Span=12; // fixed sixtieths for a hop
        public readonly int[] Best=new int[Programmes.Acts.Length];
        public int Index {get;private set;}
        public int Choice {get;private set;}
        public Page Screen {get;private set;}
        public bool Help,Paused,Muted,Flat;
        public bool Guided {get;private set;}
        public bool Watch {get;private set;}
        public int Guide=-1;
        public string Message="";
        public int TimeLeft;
        public Rehearsal Act {get;private set;}
        public Pose From {get;private set;}
        public int Motion {get;private set;}
        public int Tick {get;private set;}
        public CueSound Sound {get;private set;}
        public int Count {get{int s=0;foreach(int n in Best)if(n>0)s++;return s;}}
        public int Perfect {get{int s=0;for(int i=0;i<Best.Length;i++)if(Best[i]==Programmes.Gold[i])s++;return s;}}
        public bool Playing=>Screen==Page.Stage;
        public Stage Board=>Programmes.Acts[Index];
        public bool Running=>Playing&&!Paused&&!Help;
        string demo;
        int timer;
        public Director(){Screen=Page.Marquee;Act=new Rehearsal(Board);From=Act.Now;}
        void ClearTip(){Message="";TimeLeft=0;Guide=-1;}
        void Say(string text){Message=text;TimeLeft=195;}
        void Open(int index,bool showing=false)
        {
            Index=Choice=index;Screen=Page.Stage;Help=Paused=Guided=false;
            Watch=showing;Act=new Rehearsal(Board);From=Act.Now;
            Motion=0;ClearTip();timer=36;demo="";
            if(showing)
            {
                Route r=Act.Suggest();
                if(r.Found)demo=r.Word;
                else{Watch=false;Say("NO ROUTE. CHECK THE STAGE.");}
            }
        }
        void Leave(Page screen)
        {
            Screen=screen;Watch=Help=Paused=false;Motion=0;ClearTip();
        }
        void Move(Cue key)
        {
            From=Act.Now;
            if(!Act.Push(key))return;
            ClearTip();
            Motion=Span;
            Beat e=Act.Last;
            if(Act.Win)
            {
                if(!Watch&&!Guided && (Best[Index]==0||Best[Index]>Act.BeatNo))Best[Index]=Act.BeatNo;
                Sound=CueSound.Finish;
            }
            else if(Act.Out)Sound=CueSound.Last;
            else if((e&Beat.Light)!=0)Sound=CueSound.Star;
            else if((e&Beat.GateEntry)!=0)Sound=CueSound.Open;
            else if((e&Beat.Tear)!=0)Sound=CueSound.Rip;
            else if((e&(Beat.Meet|Beat.Exchange|Beat.Shut|Beat.Gap))!=0)Sound=CueSound.Jam;
            else Sound=CueSound.Tap;
        }
        void HelpMove()
        {
            Route rt=Act.Suggest();
            ClearTip();
            if(rt.Cut){Say("SEARCH LIMIT. UNDO A BEAT.");return;}
            if(!rt.Found){Say("NO FINISH IN TIME. TRY UNDO.");return;}
            if(rt.Word.Length==0)return;
            Guided=true;Guide=(int)Stage.Parse(rt.Word[0]);
            Say("HINT   "+(Guide==4?"SPACE":"WDSA"[Guide].ToString())+"    "+rt.Word.Length+" BEATS LEFT TO SOLVE");
        }
        public void Handle(Key key)
        {
            Sound=CueSound.Quiet;
            if(key==Key.None)return;
            Sound=CueSound.Click;
            if(key==Key.Audio){Muted=!Muted;return;}
            if(key==Key.Help){Help=!Help;return;}
            if(Help){if(key==Key.Enter||key==Key.Back)Help=false;return;}
            if(key>=Key.First&&key<=Key.Eighth){Open((int)key-(int)Key.First);return;}
            if(key==Key.Cards){Leave(Page.Cards);return;}
            if(Screen==Page.Marquee||Screen==Page.Curtain)
            {
                if(key==Key.Back)Leave(Page.Marquee);
                if(key==Key.Enter||key==Key.Rest)Open(0);
                if(key==Key.Show)Open(0,true);
                return;
            }
            if(Screen==Page.Cards)
            {
                if(key==Key.Back)Leave(Page.Marquee);
                if(key==Key.East||key==Key.Next)Choice=(Choice+1)%Best.Length;
                if(key==Key.West||key==Key.Previous)Choice=(Choice+Best.Length-1)%Best.Length;
                if(key==Key.North||key==Key.South)Choice=(Choice+4)%Best.Length;
                if(key==Key.Enter||key==Key.Rest||key==Key.Show)Open(Choice,key==Key.Show);
                return;
            }
            if(key==Key.Flat){Flat=!Flat;return;}
            if(key==Key.Back){if(Watch)Open(Index);else if(Paused)Paused=false;else Leave(Page.Cards);return;}
            if(key==Key.Restart){Open(Index);return;}
            if(key==Key.Show){Open(Index,!Watch);return;}
            if(key==Key.Pause){if(!Act.Win&&!Act.Out)Paused=!Paused;return;}
            // ENTER PLAY takes control even if the last action was a demo single step.
            if(key==Key.Enter&&Paused&&!Watch){Paused=false;return;}
            if(Watch)
            {
                if(key==Key.Single&&Act.BeatNo<demo.Length)
                {
                    Paused=true;Move(Stage.Parse(demo[Act.BeatNo]));Motion=0;timer=36;if(Act.Win)Paused=false;
                }
                if(key==Key.Enter)Open(Index);
                return;
            }
            if(Paused)return;
            if(key==Key.Redo||key==Key.Undo)
            {
                From=Act.Now;ClearTip();
                bool moved=key==Key.Undo?Act.Back():Act.Forward();
                Motion=moved?Span:0;
                if(!moved)Say(key==Key.Undo?"ALREADY AT THE FIRST BEAT.":"NOTHING TO REDO.");
                return;
            }
            if(Act.Win||Act.Out)
            {
                if(key==Key.Enter)
                {
                    if(Act.Out)Open(Index);
                    else if(Index==Best.Length-1)Leave(Page.Curtain);
                    else Open(Index+1);
                }
                return;
            }
            if(key==Key.Hint){HelpMove();return;}
            if((int)key<5)Move((Cue)key);
        }
        public void Advance()
        {
            Sound=CueSound.Quiet;
            if(Help||Paused)return;
            Tick=(Tick+1)%36000;
            if(!Playing)return;
            if(TimeLeft>0 && --TimeLeft==0)ClearTip();
            if(Motion>0)Motion--;
            if(Watch&&Act.BeatNo<demo.Length&&--timer<=0)
            {
                Move(Stage.Parse(demo[Act.BeatNo]));timer=42;
            }
        }
    }
}
