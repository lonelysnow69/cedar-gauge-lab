using System;
using System.Collections.Generic;

namespace Moonfold
{
    // Explore by depth. First encounter fixes one parent, not the number of ways to reach it.
    public sealed class Route
    {
        struct Mark
        {
            public Pose State;
            public int From,Depth;
            public char Key;
            public long Ways;
            public Mark(Pose p,int index,int depth,char key,long ways)
            {State=p;From=index;Depth=depth;Key=key;Ways=ways;}
        }
        public readonly string Word;
        public readonly int Size;
        public readonly long Count;
        public readonly bool Cut;
        public bool Found { get { return Word!=null; } }
        public Route(Stage stage,Pose at,int budget,int cap=360000)
        {
            var ids=new Dictionary<Pose,int>(1024);
            var list=new List<Mark>(1024){new Mark(at,-1,0,'-',1)};
            ids.Add(at,0);
            // Complete the parents of every shortest solution before summing multiplicities.
            // Never enqueue the next layer past a known finish. It could consume the cap.
            int goal=-1,finishDepth=stage.Won(at)?0:int.MaxValue;
            for(int i=0;i<list.Count;i++)
            {
                Mark cur=list[i];
                if(cur.Depth>finishDepth)break;
                if(stage.Won(cur.State))
                {
                    if(goal<0)goal=i;
                    Count=Sum(Count,cur.Ways);
                    continue;
                }
                if(cur.Depth>=finishDepth||cur.Depth>=budget)continue;
                for(int j=0;j<5;j++)
                {
                    Pose p=stage.Step(cur.State,(Cue)j,out _);
                    if(!ids.TryGetValue(p,out int k))
                    {
                        if(list.Count>=cap){Cut=true;Size=list.Count;return;}
                        ids.Add(p,list.Count);
                        list.Add(new Mark(p,i,cur.Depth+1,Stage.Legend[j],cur.Ways));
                        if(stage.Won(p))finishDepth=cur.Depth+1;
                    }
                    else
                    {
                        Mark other=list[k];
                        if(other.Depth==cur.Depth+1)
                        {
                            other.Ways=Sum(other.Ways,cur.Ways);
                            list[k]=other;
                        }
                    }
                }
            }
            Size=list.Count;
            if(goal<0)return;
            char[] word=new char[list[goal].Depth];
            for(int i=word.Length-1;i>=0;i--){word[i]=list[goal].Key;goal=list[goal].From;}
            Word=new string(word);
        }
        static long Sum(long a,long b){return a>long.MaxValue-b?long.MaxValue:a+b;}
    }

    public sealed class Rehearsal
    {
        public readonly Stage Map;
        readonly List<Pose> states=new List<Pose>();
        readonly List<Beat> events=new List<Beat>();
        readonly List<char> keys=new List<char>();
        public int BeatNo {get;private set;}
        public bool CanRedo { get { return BeatNo<keys.Count; } }
        public bool Win { get { return Map.Won(Now); } }
        public bool Out { get { return BeatNo==Map.Limit && !Win; } }
        public Pose Now { get { return states[BeatNo]; } }
        public Beat Last { get { return events[BeatNo]; } }
        public string Score { get { return new string(keys.ToArray(),0,BeatNo); } }
        public char Prev { get {return BeatNo==0?'-':keys[BeatNo-1];} }
        public Rehearsal(Stage map){Map=map;Reset();}
        public void Reset()
        {
            BeatNo=0;keys.Clear();states.Clear();events.Clear();
            states.Add(Map.Start);events.Add(Beat.None);
        }
        public bool Push(Cue c)
        {
            if(Win||Out)return false;
            Pose next=Map.Step(Now,c,out Beat action);
            if(CanRedo)
            {
                keys.RemoveRange(BeatNo,keys.Count-BeatNo);
                states.RemoveRange(BeatNo+1,states.Count-BeatNo-1);
                events.RemoveRange(BeatNo+1,events.Count-BeatNo-1);
            }
            keys.Add(Stage.Legend[(int)c]);events.Add(action);states.Add(next);BeatNo++;
            return true;
        }
        public bool Back(){if(BeatNo==0)return false;BeatNo--;return true;}
        public bool Forward(){if(!CanRedo)return false;BeatNo++;return true;}
        public Route Suggest(){ return new Route(Map,Now,Map.Limit-BeatNo); }
    }
}
