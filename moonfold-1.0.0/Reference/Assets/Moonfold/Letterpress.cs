using System;
using System.Collections.Generic;
namespace Moonfold
{
    public sealed partial class Theatre
    {
        // Each pair is a pen position on an eight-unit cap height. Bars are pen lifts.
        static readonly Dictionary<char,int[][]> lettering=Typeface();
        static Dictionary<char,int[][]> Typeface()
        {
            var font=new Dictionary<char,int[][]>();
            string[] rows={
            "A 08 30 68/1555","B 08 00 40 51 62 53 44"+"04/44 65 67 48 08","C 61 50 10 01 07 18 58 67",
            "D 08 00 40 61 67 48 08","E 60 00 08 68/0454","F 60 00 08/0454","G 61 50 10 01 07 18 58 67 64 34",
            "H 0008/6068/0464","I 1050/3038/1858","J 10 60 67 48 18 07 05","K 0008/0560/2468",
            "L 00 08 68","M 08 00 34 60 68","N 08 00 68 60","O 10 50 61 67 58 18 07 01 10",
            "P 08 00 50 61 63 54 04","Q 10 50 61 67 58 18 07 01 10/4568","R 08 00 50 61 63 54 04/3468",
            "S 61 50 10 01 03 14 54 65 67 58 18 07","T 0060/3038","U 00 07 18 58 67 60",
            "V 00 28 48 60","W 00 08 34 68 60","X 0068/0860","Y 00 34 60/3438","Z 00 60 08 68",
            "0 10 50 61 67 58 18 07 01 10/1662","1 12 30 38/1858","2 01 10 50 61 63 08 68",
            "3 00 60 34 54 65 67 58 18 07","4 40 06 66/5058","5 60 00 03 53 64 67 58 18 07",
            "6 50 50 20 01 07 18 58 67 64 53 13 04","7 00 60 28","8 10 50 61 63 54 14 03 01 10/14 05 07 18 58 67 65 54",
            "9 64 54 14 03 01 10 50 61 67 48 18","? 01 10 50 61 63 34 35/3738",". 3738",": 3233/3637",
            "- 1454","+ 0464/3137","/ 0860","! 3035/3738","> 10 64 18","< 50 04 58",
            "[ 50 10 18 58","] 10 50 58 18","' 3032","= 0363/0565","| 3038","( 50 12 17 58",") 10 52 57 18",
            ", 3729","% 00 30 33 03 00/35 55 58 38 35/0860","* 0167/6107/3038"
            };
            foreach(string row in rows)
            {
                string[] parts=row.Substring(2).Replace(" ","").Split('/');
                if(row[0]=='/')parts=new[]{"0860"};
                var paths=new int[parts.Length][];
                for(int i=0;i<parts.Length;i++)
                {
                    int n=parts[i].Length;
                    if((n&1)!=0)throw new Exception("glyph "+row);
                    paths[i]=new int[n];for(int j=0;j<n;j++)paths[i][j]=parts[i][j]-'0';
                }
                font.Add(row[0],paths);
            }
            return font;
        }
        static float Advance(char ch)=>ch==' '?4:(ch=='.'||ch=='!'||ch==':'||ch==','||ch=='\''||ch=='|')?4.4f:8.55f;
        static float Measure(string s,float height,float tracking=0)
        {
            if(s.Length==0)return 0;
            float n=-2.55f;
            foreach(char c in s)n+=Advance(c);
            return n*height/8+(s.Length-1)*tracking;
        }
        void Type(string txt,float x,float y,float h,int c,float tracking=0,float weight=1.32f,int align=0)
        {
            float u=h/8;
            if(align<=0)x-=Measure(txt,h,tracking)*(align==0?.5f:1);
            y-=h*.5f;
            foreach(char ch in txt)
            {
                float jump=Advance(ch);
                if(lettering.TryGetValue(ch,out int[][] lines))
                {
                    float a=x+(jump-8.55f)*u*.5f;
                    foreach(int[] v in lines)
                        for(int j=2;j<v.Length;j+=2)Line(a+v[j-2]*u,y+v[j-1]*u,a+v[j]*u,y+v[j+1]*u,Math.Max(1.12f,u*weight),c);
                }
                x+=jump*u+tracking;
            }
        }
        void Cap(string t,float x,float y,float max,float h,int c,float space=0)
        {
            float n=Measure(t,h,space);
            float u=n>max?max/n:1;
            Type(t,x,y,h*u,c,space*u);
        }
        void Title(float x,float y,float unit,int c,int inner)
        {
            float u=unit;
            void Rect(float a,float b,float w,float h)=>Box(x+a*u,y+b*u,w*u,h*u,c);
            void Stem(float a)
            {
                Rect(a,0,12,76);Rect(a-5,0,21,4);Rect(a-5,72,22,4);
            }
            void Ring(float a)
            {
                Oval(x+a*u,y+38*u,30*u,40*u,c);
                Oval(x+a*u,y+38*u,16*u,34*u,inner);
                Oval(x+(a+4)*u,y+38*u,10*u,30*u,inner);
            }
            void Stroke(float a,float b,float j,float k,float t)=>Line(x+a*u,y+b*u,x+j*u,y+k*u,t*u,c,255,false);
            Rect(4,0,5,76);Rect(0,0,15,4);Rect(0,72,15,4);Stem(57);
            Stroke(12,2,35,72,12);Stroke(35,72,59,2,5);
            Ring(111);Ring(178);
            Rect(221,0,5,76);Rect(217,0,18,4);Rect(217,72,14,4);Rect(272,0,5,76);
            Rect(267,0,15,4);Stroke(228,3,272,73,11);
            Stem(299);Rect(308,0,36,5);Rect(308,35,25,5);
            Rect(340,1,4,16);Rect(330,27,4,21);
            Ring(383);
            Stem(427);Rect(437,71,35,5);Rect(468,57,4,17);
            Stem(486);Rect(495,0,11,76);
            for(int i=First(y);i<First(y+76*u);i++)
            {
                float a=(i+.5f-y)/u-38;
                float edge=x+505*u;
                Row(i,edge,edge+36*u*Root(Math.Max(0,1-a*a/1444)),c);
                if(Math.Abs(a)<=33)Row(i,x+498*u,edge+22*u*Root(1-a*a/1089),inner);
            }
            Rect(486,0,12,76);
        }
    }
}
