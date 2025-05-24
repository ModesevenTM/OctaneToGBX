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
            GoldTime = new TimeInt32(0);
            SilverTime = new TimeInt32(0);
            BronzeTime = new TimeInt32(0);
            string goldPath = loc + "\\gold.bin";
            string silverPath = loc + "\\silver.bin";
            string bronzePath = loc + "\\bronze.bin";
            if (File.Exists(goldPath))
            {
                using (FileStream fs = File.OpenRead(goldPath))
                {
                    fs.Seek(0x0c, SeekOrigin.Begin);
                    byte[] buffer = new byte[4];
                    fs.Read(buffer, 0, 4);
                    buffer = buffer.Reverse().ToArray();
                    double time = BitConverter.ToSingle(buffer, 0);
                    GoldTime = new TimeInt32((int)(time * 1000));
                }
            }
            if (File.Exists(silverPath))
            {
                using (FileStream fs = File.OpenRead(silverPath))
                {
                    fs.Seek(0x0c, SeekOrigin.Begin);
                    byte[] buffer = new byte[4];
                    fs.Read(buffer, 0, 4);
                    buffer = buffer.Reverse().ToArray();
                    double time = BitConverter.ToSingle(buffer, 0);
                    SilverTime = new TimeInt32((int)(time * 1000));
                }
            }
            if (File.Exists(bronzePath))
            {
                using (FileStream fs = File.OpenRead(bronzePath))
                {
                    fs.Seek(0x0c, SeekOrigin.Begin);
                    byte[] buffer = new byte[4];
                    fs.Read(buffer, 0, 4);
                    buffer = buffer.Reverse().ToArray();
                    double time = BitConverter.ToSingle(buffer, 0);
                    BronzeTime = new TimeInt32((int)(time * 1000));
                }
            }
        }
    }
}
