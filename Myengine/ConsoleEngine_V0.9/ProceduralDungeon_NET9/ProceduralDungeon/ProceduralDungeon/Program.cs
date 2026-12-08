namespace ProceduralDungeon;
public static class Program
{
    public static int Main(string[] args)
    {
        try{
            if(args.Length>0&&args[0]=="--test"){
                int count=args.Length>1?int.Parse(args[1]):20;var gen=new DungeonGenerator();
                for(int seed=0;seed<count;seed++){
                    var a=gen.Generate(seed);if(!DungeonValidator.Validate(a,out var error))throw new Exception(error);
                    var b=gen.Generate(seed);if(a.Spawn!=b.Spawn||a.Exit!=b.Exit||a.Rooms.Count!=b.Rooms.Count)throw new Exception("Non-deterministic metadata");
                    for(int y=0;y<500;y++)for(int x=0;x<500;x++){var p=new Pos(x,y);if(a.Map[p]!=b.Map[p])throw new Exception("Non-deterministic tile");}
                    Console.WriteLine($"PASS seed={seed} rooms={a.Rooms.Count} corridors={a.Corridors.Count} time={a.GenerationMs}ms");
                }return 0;
            }
            int? seedArg=null;if(args.Length>0){if(args.Length!=2||args[0]!="--seed")throw new ArgumentException("Usage: --seed 123 or --test 20");seedArg=int.Parse(args[1]);}
            new GameLoop(new Game(seedArg)).Run();return 0;
        }catch(Exception e){Console.Error.WriteLine(e);return 1;}
    }
}
