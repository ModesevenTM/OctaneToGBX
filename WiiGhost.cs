using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TmEssentials;

namespace OctaneToGbx
{
    class WiiGhost
    {
        public TimeInt32 GoldTime { get; set; }
        public TimeInt32 SilverTime { get; set; }
        public TimeInt32 BronzeTime { get; set; }

        public WiiGhost()
        {
            GoldTime = new TimeInt32(0);
            SilverTime = new TimeInt32(0);
            BronzeTime = new TimeInt32(0);
        }

        public WiiGhost(string loc)
        {
            GoldTime = ParseTimeFromGhost(loc + @"\gold.bin");
            SilverTime = ParseTimeFromGhost(loc + @"\silver.bin");
            BronzeTime = ParseTimeFromGhost(loc + @"\bronze.bin");
        }

        static private TimeInt32 ParseTimeFromGhost(string loc)
        {
            if(!File.Exists(loc))
            {
                return new TimeInt32(0);
            }
            using FileStream fs = File.OpenRead(loc);
            fs.Seek(0x0c, SeekOrigin.Begin);
            byte[] buffer = new byte[4];
            fs.Read(buffer, 0, 4);
            buffer = [.. buffer.Reverse()];
            double time = BitConverter.ToSingle(buffer, 0);
            return new TimeInt32((int)(time * 1000));
        }
    }
}
