namespace Moonfold
{
    public sealed partial class Theatre
    {
        // Local origin is between the actor's feet. Only the tail, scarf and ears trail the beat.
        void Puppet(float x,float y,float z,bool fox,int side,float gait,float wind,bool wink=false)
        {
            float X(float a)=>x+a*z*side;
            float Y(float b)=>y+b*z;
            void F(int c,params float[] pts){
                for(int i=0;i<pts.Length;i+=2){pts[i]=X(pts[i]);pts[i+1]=Y(pts[i+1]);}
                Shape(c,pts);
            }
            void O(int c,float a,float b,float u,float v){Oval(X(a),Y(b),z*u,z*v,c);}
            void Pin(float a,float b){O(Bronze,a,b,3.4f,3.4f);O(Butter,a-.6f,b-.7f,1.8f,1.8f);}
            void Edge(int c,float a,float b,float u,float v,float w){Line(X(a),Y(b),X(u),Y(v),z*w,c);}
            float t=wind*3;
            int coat=fox?0xBD3529:0x277985,sidecoat=fox?0x8D2B2D:0x164968,hem=fox?0xF1472A:0x44B4B5;
            if(fox)
            {
                F(Rust,-9,-11,-36,-8,-60,-20,-68,-51+t,-38,-43+t,-19,-24);
                F(Coral,-26,-20,-60,-20,-68,-51+t,-39,-43+t);
                F(0xFF9354,-62,-48+t,-38,-43+t,-19,-24,-33,-28);
                F(Cream,-68,-51+t,-43,-44+t,-45,-38,-39,-34,-52,-33,-61,-23);
                F(0xE5B187,-68,-51+t,-52,-33,-61,-23);
                F(0xB73B32,-60,-20,-18,-22,-35,-9);
            }
            else
            {
                O(0xEED5B7,-22,-17,13,13);
                O(Milk,-23,-19,12,11);
                O(0xE8D8BA,-26,-21,4,4);
            }
            for(int f=-1;f<=1;f+=2)
            {
                float q=9*f+gait*f*4,h=f<0?-gait*3:0;
                F(Dark,q-4,-21,q+5,-21,q+6,-3+h,q-6,-2+h);
                F(0x14233D,q-6,-7+h,q+9,-8+h,q+14,-4+h,q+13,h,q-6,h);
                Edge(Bronze,q-4,-2+h,q+11,-2+h,1.5f);
            }
            F(sidecoat,-25,-14,-15,-43,15,-43,25,-12,-2,-8);
            F(coat,-20,-14,-14,-42,14,-38,14,-12,-4,-9);
            F(hem,-15,-43,2,-42,-12,-12,-22,-14);
            F(Milk,-11,-41,16,-42,5,-23);
            F(Butter,-23,-15,5,-11,24,-15,25,-12,4,-8,-25,-12);
            Edge(Gold,4,-25,4,-12,1.2f);Pin(9,-17);
            F(sidecoat,16,-40,28,-24,20,-20,10,-34);
            F(hem,-16,-39,-8,-34,-23,-20,-29,-24);
            O(fox?Dark:Milk,-25,-21,5,5);O(fox?Dark:Milk,25,-22,4.9f,5);
            Pin(-13,-31);
            int scarf=fox?0x177180:0xDF462F;
            F(scarf,-19,-43,-34,-41,-48,-45+t,-41,-36,-46,-31+t,-30,-31,-8,-39);
            F(fox?Tea:Sorbet,-15,-43,-31,-39,-48,-45+t,-32,-35+t);
            int shell=fox?0xF56831:0xFFF2D5,mask=fox?0xFFA052:Milk,shade=fox?0xCF3E24:0xE0BEA2;
            if(fox)
            {
                F(shade,-27,-53,-36,-90,-2,-70,9,-69,33,-89,28,-50);
                F(Dark,-25,-62,-31,-82,-11,-68);
                F(Dark,13,-68,29,-82,24,-59);
                F(Pink,-23,-64,-28,-77,-16,-67);
                F(Pink,17,-68,27,-77,24,-62);
                F(0xF38349,-36,-90,-10,-76,-26,-76);
            }
            else
            {
                float a=-7+t;
                F(shade,-23,-65,-33+a,-100,-30+a,-112,-18+a,-111,-5,-78,-6,-63);
                F(shell,-19,-64,-30+a,-100,-27+a,-112,-16+a,-110,-5,-81,-4,-64);
                F(Pink,-18,-71,-26+a,-101,-23+a,-106,-19+a,-103,-10,-76);
                F(shell,4,-71,11-t,-107,20-t,-117,31-t,-114,33-t,-103,21,-71);
                F(0xF69386,10,-74,16-t,-105,22-t,-111,27-t,-109,24-t,-91,16,-73);
                F(Cream,9,-74,21,-98,13,-73);
            }
            F(shade,-33,-62,-15,-74,13,-74,31,-62,34,-46,20,-38,-3,-32,-37,-46);
            F(shell,-34,-59,-19,-72,14,-75,30,-64,34,-48,13,-39,-24,-39,-37,-46);
            F(mask,-20,-71,14,-75,29,-63,5,-55);
            F(fox?0xFF8040:0xFFF9DF,5,-73,29,-63,34,-48,5,-47);
            F(fox?Cream:0xF4DBBE,-37,-46,-24,-54,4,-44,27,-54,34,-46,5,-34,-17,-38);
            F(Milk,-24,-54,5,-44,28,-54,18,-42,5,-35,-13,-42);
            for(int k=-1;k<=1;k+=2)
            {
                float a=k<0?-12:21;
                if(wink)Edge(Dark,a-3,-55,a+3,-55,2);
                else{O(Jet,a,-55,3.45f,4.7f);O(Milk,a+.9f,-57,1.1f,1.3f);}
                O(fox?0xFF957A:0xF7A999,a,-48,4.4f,1.9f);
            }
            F(fox?Jet:0xA3534C,1,-47,10,-47,6,-42);
            Edge(0x80323A,6,-43,6,-41,1);Edge(0x80323A,6,-41,9,-40,1);
            Edge(0x80323A,6,-41,3,-40,1);
            F(scarf,-20,-39,3,-35,20,-39,17,-32,6,-30,-18,-33);
            O(scarf,2,-33,5,5);Pin(3,-33);
            if(fox)
            {
                F(Dark,-16,-75,-14,-86,4,-93,17,-84,17,-74);
                F(Petrel,-14,-86,4,-93,8,-82,-16,-80);
                F(Gold,-21,-76,20,-79,23,-73,-22,-71);
                Star(X(1),Y(-83),z*6,Butter);
            }
            else
            {
                F(Coral,-22,-71,-27,-85,-12,-78,0,-85,-2,-70);
                Star(X(-14),Y(-77),z*7,Gold);
            }
        }
    }
}
