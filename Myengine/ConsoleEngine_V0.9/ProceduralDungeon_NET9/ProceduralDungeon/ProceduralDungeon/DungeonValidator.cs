namespace ProceduralDungeon;
public static class DungeonValidator
{
    public static bool Validate(Dungeon d,out string reason)
    {
        reason="";var m=d.Map;var dist=PathFinder.Distances(m,d.Spawn);
        if(d.Rooms.Count<2||d.Spawn==d.Exit||m[d.Spawn].Type!=TileType.Spawn||m[d.Exit].Type!=TileType.Exit||dist[d.Exit.X,d.Exit.Y]<0){reason="Invalid spawn/exit";return false;}
        int max=-1;
        foreach(var r in d.Rooms)
        {
            if(r.Width is <15 or >40||r.Height is <15 or >40||r.X<1||r.Y<1||r.X+r.Width>=m.Width||r.Y+r.Height>=m.Height||r.Doors.Count==0||r.ConnectedRooms.Count==0||dist[r.CenterPosition.X,r.CenterPosition.Y]<0){reason=$"Invalid room {r.Id}";return false;}
            foreach(var s in d.Rooms.Where(s=>s.Id>r.Id))
                if(r.X<s.X+s.Width+3&&r.X+r.Width+3>s.X&&r.Y<s.Y+s.Height+3&&r.Y+r.Height+3>s.Y){reason="Room spacing";return false;}
            foreach(var p in r.Doors)if(m[p].Type!=TileType.Door||dist[p.X,p.Y]<0){reason="Invalid door";return false;}
            foreach(var id in r.ConnectedRooms)if(!d.Rooms[id].ConnectedRooms.Contains(r.Id)){reason="Asymmetric link";return false;}
            max=Math.Max(max,dist[r.CenterPosition.X,r.CenterPosition.Y]);
        }
        if(dist[d.Exit.X,d.Exit.Y]!=max){reason="Exit not farthest room";return false;}
        for(int y=0;y<m.Height;y++)for(int x=0;x<m.Width;x++)if(m.Walkable(new(x,y))&&dist[x,y]<0){reason=$"Unreachable tile {x},{y}";return false;}
        if(d.Corridors.Count<d.Rooms.Count){reason="No extra link";return false;}
        return true;
    }
}
