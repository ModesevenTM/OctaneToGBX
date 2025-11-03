using NLua;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TmEssentials;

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
        public string TimeOfDay { get; set; }
        public TimeInt32 AuthorTime { get; set; }
        public int LapCount { get; set; }
        public List<Block> Blocks { get; set; } = [];

        public Map() { }
        public Map(int environment, string timeOfDay, TimeInt32 authorTime, int lapCount)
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
            var track = lua["Track"] as LuaTable ?? throw new Exception("Invalid map file.");
            foreach (LuaTable entry in track.Values)
            {
                switch(entry[1])
                { 
                    case "Environment":
                        Environment = (EnviID)Convert.ToInt32(entry[2]);
                        break;
                    case "TimeOfDay":
                        string[] times = ["Sunrise", "Day", "Sunset"];
                        TimeOfDay = times[Convert.ToInt32(entry[2])];
                        break;
                    case "AuthorTime":
                        AuthorTime = new TimeInt32((int)(Convert.ToDouble(entry[2]) * 1000));
                        break;
                    case "AuthorName":
                        break;
                    case "LapCount":
                        LapCount = Convert.ToInt32(entry[2]);
                        break;
                    default:
                        Blocks.Add(new Block(
                            (string)entry[1],           // name
                            Convert.ToInt32(entry[2]),  // rotation
                            Convert.ToInt32(entry[3]),  // x
                            Convert.ToInt32(entry[4]),  // y
                            Convert.ToInt32(entry[5]))  // z
                        );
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
                Console.WriteLine($"{block.Name}: Rot.: {block.Rotation}, X={block.X}, Y={block.Y}, Z={block.Z}");
            }
        }
    }
}
