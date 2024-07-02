using GBX.NET;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OctaneToGbx
{
    class Block
    {
        public string Name { get; set; }
        public int Rotation { get; set; }
        public int X { get; set; }
        public int Y { get; set; }
        public int Z { get; set; }
        public int Variant { get; set; }
        public Block(string name, int rotation, int x, int y, int z, int var = 0)
        {
            Name = name;
            Rotation = rotation;
            X = x;
            Y = y;
            Z = z;
            Variant = var;
        }
        public string DecodeName()
        {
            if(Translator.staDict[Name] == "")
                return "StadiumRoadMain";
            return Translator.staDict[Name];
        }
        public int DecodeVariant()
        {
            if (Translator.staVariants.ContainsKey(Name))
                return Translator.staVariants[Name];
            return 0;
        }
    }
}
