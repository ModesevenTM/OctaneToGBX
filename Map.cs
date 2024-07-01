using NLua;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OctaneToGbx
{
    public enum EnviID
    {
        Stadium = 0,
        Desert = 1,
        Rally = 2,
        Island = 3,
        Snow = 4,
        Coast = 5
    }

    class Map
    {
        public EnviID Environment { get; set; }
        public int TimeOfDay { get; set; }
        public double AuthorTime { get; set; }
        public int LapCount { get; set; }
        public List<Block> Blocks { get; set; } = new();

        public Map() { }
        public Map(int environment, int timeOfDay, double authorTime, int lapCount)
        {
            Environment = (EnviID)environment;
            TimeOfDay = timeOfDay;
            AuthorTime = authorTime;
            LapCount = lapCount;
        }
        public Map(string path)
        {
            Lua lua = new();
            lua.DoFile(path);
            var track = lua["Track"] as LuaTable;
            foreach (LuaTable test in track.Values)
            {
                switch(test[1])
                { 
                    case "Environment":
                        Environment = (EnviID)Convert.ToInt32(test[2]);
                        break;
                    case "TimeOfDay":
                        TimeOfDay = Convert.ToInt32(test[2]);
                        break;
                    case "AuthorTime":
                        AuthorTime = Convert.ToDouble(test[2]);
                        break;
                    case "LapCount":
                        LapCount = Convert.ToInt32(test[2]);
                        break;
                    default:
                        Blocks.Add(new Block((string)test[1], Convert.ToInt32(test[2]), Convert.ToInt32(test[3]), Convert.ToInt32(test[4]), Convert.ToInt32(test[5])));
                        break;
                }
            }
        }

        public void Print()
        {
            Console.WriteLine($"Environment: {Environment}");
            Console.WriteLine($"Time of Day: {TimeOfDay}");
            Console.WriteLine($"Author Time: {AuthorTime}");
            Console.WriteLine($"Lap Count: {LapCount}");
            foreach (var block in Blocks)
            {
                Console.WriteLine($"{block.Name}: {block.Rotation} {block.X} {block.Y} {block.Z}");
            }
        }
    }
}
