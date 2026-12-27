using System;

namespace Tidedial
{
    public sealed partial class Ink
    {
        void Cartouche(int x,int y,int w,int h,int line){
            Block(x,y+5,w,h-10,Deep);Block(x+5,y,w-10,h,Deep);
            for(int j=0;j<5;j++){
                Band(x+5-j,y+j,w-10+2*j,Deep);Band(x+5-j,y+h-1-j,w-10+2*j,Deep);
                if(j>0){
                    Dot(x+6-j,y+j,line);Dot(x+w-7+j,y+j,line);
                    Dot(x+6-j,y+h-1-j,line);Dot(x+w-7+j,y+h-1-j,line);
                }
            }
            Band(x+5,y+1,w-10,line);Band(x+5,y+h-2,w-10,line);
            Block(x+1,y+5,1,h-10,line);Block(x+w-2,y+5,1,h-10,line);
            for(int i=0;i<4;i++){
                int px=x+((i&1)==0?6:w-7),py=y+((i&2)==0?6:h-7);
                Dot(px,py,Gold);
            }
        }
        void Key(int x,int y,string key,string caption,bool on=false){
            int len=key.Length*6+8;
            Block(x-1,y-1,len,12,on?Cyan:Glaze);
            Band(x-1,y+10,len,on?Milk:Slate);
            Text(x+3,y+1,key,on?Deep:Milk);
            Text(x+len+5,y+1,caption,on?Cyan:Silver);
        }
        static string Watch(int t){
            return ((t/3600)%100).ToString("00")+":"+((t/60)%60).ToString("00")+"."+((t%60)*100/60).ToString("00");
        }
        void Cards(Clockwork c,int tick,bool demo,Pad k,int index,bool frozen,bool slow)
        {
            int left=65,right=W-65;
            bool ready=c.Actor.Mask==c.Chart.All;
            int lamp=Dial.Count(c.Actor.Mask),limit=Dial.Count(c.Chart.All);
            Cartouche(9,12,113,91,0xb57a51);
            MidText(left,20,"THE",Gold,1,3);
            Band(26,23,20,Sunset);Band(85,23,20,Sunset);
            Gem(26,23,2,Gold);Gem(104,23,2,Gold);
            MidText(left,34,"TIDE",Brown,3,5);
            MidText(left,32,"TIDE",Milk,3,5);
            MidText(left,60,"DIAL",Brown,3,5);
            MidText(left,58,"DIAL",Gold,3,5);
            MidText(left,87,"A LUNAR VOYAGE",Silver);
            Cartouche(9,214,113,80,Water);
            MidText(left,223,"DIAL 0"+(c.Level+1)+" / 05",Cyan);
            MidText(left,237,c.Chart.Title,Milk,1,2);
            for(int i=0;i<5;i++){
                int x=left-34+17*i;
                if(i<4)Band(x,257,17,Mid);
                Gem(x,257,i==c.Level?5:3,i<c.Level?Gold:i==c.Level?Cyan:Slate);
                if(i>=c.Level)Gem(x,257,i==c.Level?2:1,Deep);
            }
            MidText(left,271,Watch(c.Age),Milk,2);
            Cartouche(W-122,12,113,82,Water);
            MidText(right,21,"LANTERNS",Gold,1,3);
            for(int i=0;i<limit;i++){
                int u=right+(i*2-limit+1)*8;
                bool lit=(c.Actor.Mask&(1<<i))!=0;
                Gem(u,41,6,lit?Cyan:Slate);Gem(u,41,4,lit?Water:InkBlue);
                if(lit)Spark(u,41,2,Pearl);
            }
            MidText(right,53,ready?"GO TO FLAG":lamp+" / "+limit+" LIT",ready?Cyan:Milk);
            MidText(right,67,"TOTAL "+c.Lit.ToString("00")+" / 22",Silver);
            MidText(right,79,"FALLS "+c.Falls.ToString("00"),c.Falls>0?Rose:Silver);
            Cartouche(W-122,210,113,84,c.Reversing?Lilac:Water);
            MidText(right,219,c.Reversing?"REWINDING":"R  REWIND",c.Reversing?Lilac:Silver);
            Block(right-47,232,95,6,Glaze);
            int fuel=95*c.Credit/Clockwork.RewindLimit;
            Block(right-47,232,fuel,6,c.Reversing?Lilac:Aqua);
            Block(right-47,232,95*c.Possible/Clockwork.RewindLimit,2,Milk);
            for(int i=1;i<6;i++)Block(right-47+i*95/6,232,1,6,Deep);
            MidText(right,244,c.Credit.ToString("000")+" / 180",Milk);
            if(demo){
                Key(right-46,258,"A","",(k&Pad.CCW)!=0);
                Key(right-27,258,"D","",(k&Pad.CW)!=0);
                Key(right-7,258,"JUMP","",(k&Pad.Jump)!=0);
                Key(right+32,258,"S","",(k&Pad.Dive)!=0);
                MidText(right,278,"T  END DEMO",Gold);
            }else{
                Key(right-45,258,"T","WATCH ROUTE");
                Key(right-45,276,"P","KEYS / PAUSE");
            }
            Cartouche(11,115,110,38,0x995f54);
            MidText(left,123,demo?"P  FREEZE":"A / D  ORBIT",Milk);
            MidText(left,136,demo?"< >  ONE FRAME":"SPACE  LEAP",Gold);
            Cartouche(W-121,111,110,38,Mid);
            MidText(right,119,demo?"1 - 5  BOOKMARKS":"S  DIVE",Silver);
            MidText(right,132,demo?"LOCAL "+c.Actor.Tick.ToString("0000"):"N  RETRY",Milk);
            Cartouche(14,168,104,25,slow?Lilac:Mid);
            MidText(left,177,slow?"L   HALF SPEED":"L   SLOW MODE",slow?Lilac:Silver);
            if(c.Actor.Lost>0&&!c.Reversing){
                Cartouche(W-120,162,108,31,Cherry);
                MidText(right,168,"LOST AT SEA",Rose);
                MidText(right,180,"R  GO BACK",Milk);
            }else if(demo){
                Cartouche(W-120,162,108,31,frozen?Gold:Sunset);MidText(right,168,frozen?"STILL":"REPLAY",Gold);
                MidText(right,180,"FRAME "+index.ToString("0000"),Milk);
            }else if(!c.Running){
                Cartouche(W-120,162,108,31,Sunset);
                MidText(right,168,"LIGHT EACH GEM",Gold);
                MidText(right,180,"RETURN TO FLAG",Milk);
            }
            if(c.Interlude>0){
                Cartouche(CX-79,CY-23,159,46,Gold);MidText(CX,CY-14,"BELL "+(c.Level+1),Gold,2);
                MidText(CX,CY+7,Charts.Atlas[c.Level+1].Title+" NEXT",Milk);
            }
            if(c.Paused&&!c.Finished){
                Cartouche(CX-107,CY-87,215,174,Cyan);
                MidText(CX,CY-73,"PAUSED",Gold,2,4);
                MidText(CX,CY-49,c.Chart.Hint,Milk);
                MidText(CX,CY-34,"A   ANTICLOCKWISE     D   CLOCKWISE",Silver);
                MidText(CX,CY-21,"SPACE   HOLD FOR A HIGHER LEAP",Silver);
                MidText(CX,CY-8,"S   DIVE TOWARD THE CENTRE",Silver);
                MidText(CX,CY+5,"R   REWIND UP TO 3 SECONDS",Lilac);
                MidText(CX,CY+18,"N   RESTART THIS DIAL",Silver);
                MidText(CX,CY+31,"LIGHT GEMS THEN TOUCH THE FLAG",Gold);
                MidText(CX,CY+44,"T   SEE THE FULL ROUTE",Cyan);
                MidText(CX,CY+65,"P   RESUME",Milk,1,3);
            }
            if(c.Finished){
                Cartouche(CX-100,CY-60,201,120,Gold);
                MidText(CX,CY-47,"ALL BELLS",Gold,2,3);
                MidText(CX,CY-24,"22 LIGHTS   /   5 DIALS",Cyan);
                MidText(CX,CY-7,"TIME "+Watch(c.Age),Milk);
                MidText(CX,CY+6,"FALLS "+c.Falls+"    REWOUND "+c.Cost,Silver);
                MidText(CX,CY+19,"RESTARTS "+c.Restarts,Silver);
                MidText(CX,CY+38,demo?"T   RETURN TO PLAY":"ENTER   NEW VOYAGE",Gold);
            }
        }
    }
}
