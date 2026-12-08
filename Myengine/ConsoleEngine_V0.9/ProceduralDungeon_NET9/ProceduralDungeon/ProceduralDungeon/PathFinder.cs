namespace ProceduralDungeon;
public static class PathFinder
{
    public static int[,] Distances(TileMap map,Pos start)
    {
        var d=new int[map.Width,map.Height];
        for(int y=0;y<map.Height;y++) for(int x=0;x<map.Width;x++) d[x,y]=-1;
        if(!map.Walkable(start)) return d;
        Queue<Pos> q=new(); q.Enqueue(start); d[start.X,start.Y]=0;
        while(q.TryDequeue(out var p)) foreach(var v in Pos.Directions)
        {
            var n=p+v; if(!map.Walkable(n)||d[n.X,n.Y]>=0) continue;
            d[n.X,n.Y]=d[p.X,p.Y]+1; q.Enqueue(n);
        }
        return d;
    }
    public static List<Pos>? Route(Pos a,Pos b,Func<Pos,bool> allowed)
    {
        if(!allowed(a)||!allowed(b)) return null;
        // First try straight, L and Z polylines. Fall back to A* when rooms obstruct them.
        Pos[] corners=[new(b.X,a.Y),new(a.X,b.Y)];
        int mx=(a.X+b.X)/2,my=(a.Y+b.Y)/2;
        Pos[][] options=[[a,b],[a,corners[0],b],[a,corners[1],b],
            [a,new(mx,a.Y),new(mx,b.Y),b],[a,new(a.X,my),new(b.X,my),b]];
        foreach(var option in options)
        {
            List<Pos> line=[a]; bool ok=true;
            for(int i=1;i<option.Length&&ok;i++)
            {
                var p=line[^1]; var t=option[i];
                if(p.X!=t.X&&p.Y!=t.Y){ok=false;break;}
                var step=new Pos(Math.Sign(t.X-p.X),Math.Sign(t.Y-p.Y));
                while(p!=t){p+=step;if(!allowed(p)){ok=false;break;}line.Add(p);}
            }
            if(ok)return line;
        }
        PriorityQueue<Pos,int> open=new(); Dictionary<Pos,int> cost=new(){{a,0}};
        Dictionary<Pos,Pos> previous=new(); open.Enqueue(a,a.Distance(b));
        while(open.TryDequeue(out var p,out var priority))
        {
            if(priority!=cost[p]+p.Distance(b))continue;
            if(p==b){List<Pos> result=[p];while(p!=a){p=previous[p];result.Add(p);}result.Reverse();return result;}
            foreach(var v in Pos.Directions){var n=p+v;if(!allowed(n))continue;int g=cost[p]+1;
                if(cost.TryGetValue(n,out int old)&&old<=g)continue;cost[n]=g;previous[n]=p;open.Enqueue(n,g+n.Distance(b));}
        }
        return null;
    }
}
