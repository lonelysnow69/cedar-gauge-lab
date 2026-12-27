namespace Moonfold
{
    public sealed partial class Theatre
    {
        void Tickets(Director d,Key over)
        {
            Backdrop(false);
            Plaque(640,95,562,104,Dark);
            Type("CHOOSE AN ACT",640,76,26,Butter,2);
            Type("1 TO 8   /   ARROWS AND ENTER",640,117,12,Cream,.8f);
            for(int j=0;j<8;j++)
            {
                Stage b=Programmes.Acts[j];
                float x=298+j%4*228,y=293+j/4*217;
                bool hot=d.Choice==j||over==Key.First+j;
                Plaque(x,y,205,197,hot?0x21485A:Jet,hot?Butter:Bronze);
                Cap("0"+(j+1)+" "+b.Title,x,y-72,164,12.4f,hot?Butter:Cream,.65f);
                float k=155/(float)(b.Width+b.Height);
                for(int i=0;i<b.Map.Length;i++)
                {
                    char c=b.Map[i];if(c=='_')continue;
                    float a=x+(X(b,i)-640)*k/Cell(b),v=y-7+(Y(b,i)-371)*k/Cell(b);
                    int light=c=='g'?Plum:c=='*'?Gold:c=='a'||c=='A'?Coral:c=='b'||c=='B'?Tea:c=='p'?Rust:c=='~'?Bronze:Cream;
                    Rhomb(a,v,k-.6f,k*.55f-.45f,light);
                    if(c=='A'||c=='B'){Dot(a,v,5,Ink);Dot(a,v-1,4,light);}
                    if(c=='*')Star(a,v-3,4.5f,Milk);
                }
                Cap(RuleName[(int)b.Rule]+" +"+b.Delay,x,y+56,165,10,Tea,.75f);
                bool clear=d.Best[j]>0;
                Type(clear?"BEST "+d.Best[j]:"GOLD "+Programmes.Gold[j],x,y+76,10,Butter,.75f);
                if(clear)Star(x+66,y+73,9,d.Best[j]==Programmes.Gold[j]?Gold:Tea);
            }
            Type("SESSION  "+d.Count+" / 8   CLEARED WITHOUT HINTS",640,646,11,Milk,1.5f);
            Button("ENTER   START",640,731,256,48,over==Key.Enter,true);
            Button("ESC   TITLE",364,731,232,44,over==Key.Back);
            Button("G   WATCH",916,731,232,44,over==Key.Show);
        }
        void Instructions()
        {
            Box(0,0,W,H,Jet,180);
            Plaque(640,395,1005,633,Dark);
            Type("THE PROMPT BOOK",640,133,26,Butter,3);
            Type("LIGHT EACH STAR. FINISH TOGETHER ON MATCHING SEALS.",640,184,12,Cream,1.3f);
            void Section(int side,int j,string t,string a,string b,string c)
            {
                float x=640+side*233,y=246+128*j;
                Type(t,x,y,15,side<0?Sorbet:Tea,1);
                Cap(a,x,y+29,426,12,Cream,.32f);
                Cap(b,x,y+53,426,12,Cream,.32f);
                Cap(c,x,y+77,426,12,Cream,.32f);
            }
            Section(-1,0,"01  MOVE THE FOX","W  UP-RIGHT      D  DOWN-RIGHT","A  UP-LEFT       S  DOWN-LEFT","ARROWS WORK TOO. SPACE WAITS.");
            Section(-1,1,"02  READ THE HARE","HARE NEXT SHOWS ITS ACTUAL MOVES.","LEFT BOX FIRST. TWO DOTS MEAN WAIT.","EVEN A BLOCKED CUE GOES ON THE TAPE.");
            Section(-1,2,"03  FOLD THE CUE","MIRROR FLIPS A AND D. REVERSE","FLIPS BOTH AXES. TURN 90 TAKES","W TO D TO S TO A TO W.");
            Section(1,0,"04  SHARE THE STAGE","MEET OR SWAP AND BOTH STAY.","FOLLOW INTO A SPACE AS IT EMPTIES.","LAST TO LEAVE A CRACK BREAKS IT.");
            Section(1,1,"05  OPEN THE GATE","STAND ON THE ROUND PLATE FIRST.","ENTER AS THE OTHER LEAVES IT.","A SHUT GATE STILL ALLOWS EXIT.");
            Section(1,2,"06  TRAVEL BACK","Z UNDO. Y REDO. R START OVER.","V PLAN. P PAUSE. F STEPS A DEMO.","HINTS AND DEMOS NEVER SET A BEST.");
            Button("H   CLOSE",640,650,233,46,true);
        }
        void Finale(Director d,Key over)
        {
            Poster(d,over);
            Plaque(640,264,832,254,Jet);
            Star(640,164,22,Butter);
            Type("CURTAIN CALL",640,225,39,Butter,2);
            Type("THE NIGHT BELONGS TO BOTH OF YOU.",640,280,15,Cream,1.5f);
            Type("SOLO "+d.Count+" / 8       GOLD "+d.Perfect+" / 8",640,339,17,Tea,1);
        }
    }
}
