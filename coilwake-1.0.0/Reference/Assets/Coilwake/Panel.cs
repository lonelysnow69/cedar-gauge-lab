using System;
using UnityEngine;
namespace Coilwake
{
    public sealed partial class Press
    {
        void Readout(Mast m,bool slow,bool muted,bool refs){
            Rect(0,0,W,40,Ink);Rect(0,396,W,36,Ink);
            Bevel(-8,4,195,31,6,Night);
            for(int j=0;j<3;j++)Line(9+4*j,27,14+4*j,12,Sun,2);
            Txt(29,12,"0"+m.yard.id,Chalk,2);
            Txt(65,9,Cargo.Banner[m.yard.id],Ice);
            Txt(65,22,m.Remaining+(m.Remaining==1?" TARGET":" TARGETS"),Blue);
            Txt(205,9,"HULL",Chalk);Txt(277,9,m.hp+"/6",Sun);
            for(int i=0;i<6;i++)Bevel(205+16*i,21,14,8,1,i<m.hp?Sun:Steel);
            Rect(319,6,1,26,Steel);
            Txt(335,9,"SHIFT",Chalk);
            Right(418,9,m.rest>0?m.rest.ToString():"READY",m.rest>0?Blue:Cyan);
            Rect(335,22,83,6,Steel);Rect(335,22,83*(78-m.rest)/78,6,m.rest==0?Cyan:Blue);
            Rect(435,6,1,26,Steel);
            for(int i=0;i<3;i++){
                var st=m.rotors[i].way;int x=462+i*27;
                if(st==Way.Ready)Cog(new P(x,19),8,10,Sun);
                else{
                    Hoop(new P(x,19),10,Steel,2);
                    Mid(x,16,st==Way.Back?"<":st==Way.Pinned?"+":">",st==Way.Back?Cyan:Butter);
                }
            }
            Txt(545,9,"CUT "+m.cut,Cyan);Txt(545,22,"X"+m.combo,Sun);
            Rect(596,6,1,26,Steel);
            string clock=(180-m.t/60).ToString("000");
            Txt(612,9,"TIME",Blue);Txt(612,22,clock,m.t>9900?Red:Chalk);
            Right(749,12,m.Total.ToString("000000"),Chalk,2);
            if(refs)return;
            Key(18,406,"WASD",Blue);Txt(62,410,"MOVE",Chalk);
            Key(108,406,"LMB",Sun);Txt(146,410,"FIRE",Chalk);
            Key(192,406,"RMB",Cyan);Txt(230,410,"RECALL",Chalk);
            Key(289,406,"SPACE",Blue);Txt(339,410,"DASH",Chalk);
            Key(386,406,"J",Blue);Txt(410,410,"AUTO AIM",Chalk);
            Key(479,406,"H",Blue);Txt(504,410,"GUIDE",Chalk);
            Right(750,410,(muted?"MUTE  ":"")+(slow?"HALF  ":"")+"T "+m.t.ToString("00000"),Blue);
        }
        public Color32[] Play(Mast m,bool scans=false,bool slow=false,bool muted=false,bool refs=false){
            Field(m,scans);Readout(m,slow,muted,refs);return page;
        }
    }
}
