// Standalone adapter for the pure Unity rule sources. Pass a Kit directory as argument 1.
// stdout contains only the verdict table. --cube instead enumerates the act 3 opening.
using System;
using System.IO;
using System.Collections.Generic;
using Moonfold;

public static class Probe
{
    static int I(bool x){return x?1:0;}
    static void Verdict(string id,Stage board,string tape)
    {
        var r=new Rehearsal(board);
        foreach(char ch in tape)
        {
            if(ch=='!')r.Reset();
            else if(ch=='<')r.Back();
            else if(ch=='>')r.Forward();
            else r.Push(Stage.Parse(ch));
        }
        Pose p=r.Now;
        Console.WriteLine(string.Join(",",id,r.BeatNo,p.Fox,p.Hare,board.Strip(p),p.Dark,p.Gone,
                             I(board.Open(p)),I(r.Win),I(r.Out),I(r.CanRedo)));
    }
    static string[] Lines(string folder,string file)
    {
        string[] lines=File.ReadAllLines(Path.Combine(folder,file+".csv"));
        return new List<string>(lines).GetRange(1,lines.Length-1).ToArray();
    }
    public static void Main(string[] args)
    {
        Console.OutputEncoding=new System.Text.UTF8Encoding(false);
        var maps=new Dictionary<string,Stage>();
        foreach(string row in Lines(args[0],"acts"))
        {
            string[] c=row.Split(',');
            Fold f=c[3]=="M"?Fold.Mirror:c[3]=="C"?Fold.Clockwise:Fold.Opposite;
            maps.Add(c[0],new Stage(c[1],int.Parse(c[2]),f,int.Parse(c[4]),c[5],""));
        }
        Console.WriteLine("id,beat,fox,hare,tape,dark,gone,opened,win,out,redo");
        if(args.Length>1 && args[1]=="--cube")
        {
            foreach(char a in Stage.Legend)
            foreach(char b in Stage.Legend)
            foreach(char c in Stage.Legend)
            foreach(char d in Stage.Legend)
            {
                string word=new string(new char[]{a,b,c,d});
                Verdict(word,maps["3"],word);
            }
            return;
        }
        string[] cases;
        if(args.Length==3 && args[1]=="--cases")
        {
            string[] lines=File.ReadAllLines(args[2]);
            if(lines.Length<2||lines[0]!="id,act,input")
                throw new FormatException("expected id,act,input");
            cases=new List<string>(lines).GetRange(1,lines.Length-1).ToArray();
        }
        else if(args.Length==1)cases=Lines(args[0],"probes");
        else throw new ArgumentException("Kit [--cube | --cases inputs.csv]");
        foreach(string row in cases)
        {
            string[] c=row.Split(',');
            if(c.Length!=3 || c[2].Length==0 || c[2].Length>256)
                throw new FormatException("invalid case");
            Verdict(c[0],maps[c[1]],c[2]);
        }
    }
}
