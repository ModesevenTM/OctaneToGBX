using GBX.NET;
using GBX.NET.Engines.Game;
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

        public List<CGameCtnBlock> TMBlocks { get; set; } = [];
        public Block(string name, int rotation, int x, int y, int z, int var = 0)
        {
            Name = name;
            Rotation = rotation;
            X = x;
            Y = y;
            Z = z;
            Variant = var;

            var NativeName = DecodeName();
            if(NativeName == "")
            {
                if (Name == "circuit1composite")
                {
                    TMBlocks.Add(new CGameCtnBlock()
                    {
                        Name = "StadiumCircuitBorderStraight",
                        Direction = (Direction)((4 - Rotation) % 4),
                        Coord = Translate(0, 0),
                        Variant = (byte)DecodeVariant(),
                        IsGround = Y == 0,
                    });
                    TMBlocks.Add(new CGameCtnBlock()
                    {
                        Name = "StadiumCircuitBase",
                        Direction = (Direction)((4 - Rotation) % 4),
                        Coord = Translate(0, 1),
                        Variant = (byte)DecodeVariant(),
                        IsGround = Y == 0,
                    });
                    TMBlocks.Add(new CGameCtnBlock()
                    {
                        Name = "StadiumCircuitBase",
                        Direction = (Direction)((4 - Rotation) % 4),
                        Coord = Translate(0, 2),
                        Variant = (byte)DecodeVariant(),
                        IsGround = Y == 0,
                    });
                    TMBlocks.Add(new CGameCtnBlock()
                    {
                        Name = "StadiumCircuitBorderStraight",
                        Direction = (Direction)((6 - Rotation) % 4),
                        Coord = Translate(0, 3),
                        Variant = (byte)DecodeVariant(),
                        IsGround = Y == 0,
                    });
                }
                else if (Name == "circuitturbocomposite")
                {
                    TMBlocks.Add(new CGameCtnBlock()
                    {
                        Name = "StadiumCircuitBorderStraight",
                        Direction = (Direction)((4 - Rotation) % 4),
                        Coord = Translate(0, 0),
                        Variant = (byte)DecodeVariant(),
                        IsGround = Y == 0,
                    });
                    TMBlocks.Add(new CGameCtnBlock()
                    {
                        Name = "StadiumCircuitTurbo",
                        Direction = (Direction)((4 - Rotation) % 4),
                        Coord = Translate(1, 0),
                        Variant = (byte)DecodeVariant(),
                        IsGround = Y == 0,
                    });
                    TMBlocks.Add(new CGameCtnBlock()
                    {
                        Name = "StadiumCircuitTurbo",
                        Direction = (Direction)((4 - Rotation) % 4),
                        Coord = Translate(2, 0),
                        Variant = (byte)DecodeVariant(),
                        IsGround = Y == 0,
                    });
                    TMBlocks.Add(new CGameCtnBlock()
                    {
                        Name = "StadiumCircuitBorderStraight",
                        Direction = (Direction)((6 - Rotation) % 4),
                        Coord = Translate(3, 0),
                        Variant = (byte)DecodeVariant(),
                        IsGround = Y == 0,
                    });
                }
                else if (Name == "circuitslopestartcomposite")
                {
                    TMBlocks.Add(new CGameCtnBlock()
                    {
                        Name = "StadiumCircuitBorderSlopeStartLeft",
                        Direction = (Direction)((3 - Rotation) % 4),
                        Coord = Translate(0, 0),
                        Variant = (byte)DecodeVariant(),
                        IsGround = Y == 0,
                    });
                    TMBlocks.Add(new CGameCtnBlock()
                    {
                        Name = "StadiumCircuitSlopeStart",
                        Direction = (Direction)((3 - Rotation) % 4),
                        Coord = Translate(0, 1),
                        Variant = (byte)DecodeVariant(),
                        IsGround = Y == 0,
                    });
                    TMBlocks.Add(new CGameCtnBlock()
                    {
                        Name = "StadiumCircuitSlopeStart",
                        Direction = (Direction)((3 - Rotation) % 4),
                        Coord = Translate(0, 2),
                        Variant = (byte)DecodeVariant(),
                        IsGround = Y == 0,
                    });
                    TMBlocks.Add(new CGameCtnBlock()
                    {
                        Name = "StadiumCircuitBorderSlopeStartRight",
                        Direction = (Direction)((3 - Rotation) % 4),
                        Coord = Translate(0, 3),
                        Variant = (byte)DecodeVariant(),
                        IsGround = Y == 0,
                    });
                }
                else if (Name == "circuitslopeendcomposite")
                {
                    TMBlocks.Add(new CGameCtnBlock()
                    {
                        Name = "StadiumCircuitBorderSlopeEndLeft",
                        Direction = (Direction)((3 - Rotation) % 4),
                        Coord = Translate(0, 0),
                        Variant = (byte)DecodeVariant(),
                        IsGround = Y == 0,
                    });
                    TMBlocks.Add(new CGameCtnBlock()
                    {
                        Name = "StadiumCircuitSlopeEnd",
                        Direction = (Direction)((3 - Rotation) % 4),
                        Coord = Translate(0, 1),
                        Variant = (byte)DecodeVariant(),
                        IsGround = Y == 0,
                    });
                    TMBlocks.Add(new CGameCtnBlock()
                    {
                        Name = "StadiumCircuitSlopeEnd",
                        Direction = (Direction)((3 - Rotation) % 4),
                        Coord = Translate(0, 2),
                        Variant = (byte)DecodeVariant(),
                        IsGround = Y == 0,
                    });
                    TMBlocks.Add(new CGameCtnBlock()
                    {
                        Name = "StadiumCircuitBorderSlopeEndRight",
                        Direction = (Direction)((3 - Rotation) % 4),
                        Coord = Translate(0, 3),
                        Variant = (byte)DecodeVariant(),
                        IsGround = Y == 0,
                    });
                }
                else if (Name == "circuitcornercomposite")
                {
                    TMBlocks.Add(new CGameCtnBlock()
                    {
                        Name = "StadiumCircuitBorderGTCurve2Out",
                        Direction = (Direction)((4 - Rotation) % 4),
                        Coord = Translate(3, 0),
                        Variant = (byte)DecodeVariant(),
                        IsGround = Y == 0,
                    });
                    TMBlocks.Add(new CGameCtnBlock()
                    {
                        Name = "StadiumCircuitBase",
                        Direction = (Direction)((4 - Rotation) % 4),
                        Coord = Translate(2, 0),
                        Variant = (byte)DecodeVariant(),
                        IsGround = Y == 0,
                    });
                    TMBlocks.Add(new CGameCtnBlock()
                    {
                        Name = "StadiumCircuitBase",
                        Direction = (Direction)((4 - Rotation) % 4),
                        Coord = Translate(1, 0),
                        Variant = (byte)DecodeVariant(),
                        IsGround = Y == 0,
                    });
                    TMBlocks.Add(new CGameCtnBlock()
                    {
                        Name = "StadiumCircuitBase",
                        Direction = (Direction)((4 - Rotation) % 4),
                        Coord = Translate(0, 0),
                        Variant = (byte)DecodeVariant(),
                        IsGround = Y == 0,
                    });
                    TMBlocks.Add(new CGameCtnBlock()
                    {
                        Name = "StadiumCircuitBorderStraight",
                        Direction = (Direction)((4 - Rotation) % 4),
                        Coord = Translate(3, 1),
                        Variant = (byte)DecodeVariant(),
                        IsGround = Y == 0,
                    });
                    TMBlocks.Add(new CGameCtnBlock()
                    {
                        Name = "StadiumCircuitBase",
                        Direction = (Direction)((4 - Rotation) % 4),
                        Coord = Translate(2, 1),
                        Variant = (byte)DecodeVariant(),
                        IsGround = Y == 0,
                    });
                    TMBlocks.Add(new CGameCtnBlock()
                    {
                        Name = "StadiumCircuitBase",
                        Direction = (Direction)((4 - Rotation) % 4),
                        Coord = Translate(1, 1),
                        Variant = (byte)DecodeVariant(),
                        IsGround = Y == 0,
                    });
                    TMBlocks.Add(new CGameCtnBlock()
                    {
                        Name = "StadiumCircuitBase",
                        Direction = (Direction)((4 - Rotation) % 4),
                        Coord = Translate(0, 1),
                        Variant = (byte)DecodeVariant(),
                        IsGround = Y == 0,
                    });
                    TMBlocks.Add(new CGameCtnBlock()
                    {
                        Name = "StadiumCircuitBorderStraight",
                        Direction = (Direction)((4 - Rotation) % 4),
                        Coord = Translate(3, 2),
                        Variant = (byte)DecodeVariant(),
                        IsGround = Y == 0,
                    });
                    TMBlocks.Add(new CGameCtnBlock()
                    {
                        Name = "StadiumCircuitBase",
                        Direction = (Direction)((4 - Rotation) % 4),
                        Coord = Translate(2, 2),
                        Variant = (byte)DecodeVariant(),
                        IsGround = Y == 0,
                    });
                    TMBlocks.Add(new CGameCtnBlock()
                    {
                        Name = "StadiumCircuitBase",
                        Direction = (Direction)((4 - Rotation) % 4),
                        Coord = Translate(1, 2),
                        Variant = (byte)DecodeVariant(),
                        IsGround = Y == 0,
                    });
                    TMBlocks.Add(new CGameCtnBlock()
                    {
                        Name = "StadiumCircuitBase",
                        Direction = (Direction)((4 - Rotation) % 4),
                        Coord = Translate(0, 2),
                        Variant = (byte)DecodeVariant(),
                        IsGround = Y == 0,
                    });
                    TMBlocks.Add(new CGameCtnBlock()
                    {
                        Name = "StadiumCircuitBorderStraight",
                        Direction = (Direction)((4 - Rotation) % 4),
                        Coord = Translate(3, 3),
                        Variant = (byte)DecodeVariant(),
                        IsGround = Y == 0,
                    });
                    TMBlocks.Add(new CGameCtnBlock()
                    {
                        Name = "StadiumCircuitBase",
                        Direction = (Direction)((4 - Rotation) % 4),
                        Coord = Translate(2, 3),
                        Variant = (byte)DecodeVariant(),
                        IsGround = Y == 0,
                    });
                    TMBlocks.Add(new CGameCtnBlock()
                    {
                        Name = "StadiumCircuitBase",
                        Direction = (Direction)((4 - Rotation) % 4),
                        Coord = Translate(1, 3),
                        Variant = (byte)DecodeVariant(),
                        IsGround = Y == 0,
                    });
                    TMBlocks.Add(new CGameCtnBlock()
                    {
                        Name = "StadiumCircuitBorderCornerIn",
                        Direction = (Direction)((4 - Rotation) % 4),
                        Coord = Translate(0, 3),
                        Variant = (byte)DecodeVariant(),
                        IsGround = Y == 0,
                    });
                }
                else if (Name == "archstartcomposite")  // Width = 7 on Wii, here it's 8
                {
                    TMBlocks.Add(new CGameCtnBlock()
                    {
                        Name = "StadiumSculptArchRingStart",
                        Direction = (Direction)((4 - Rotation) % 4),
                        Coord = Translate(0, 0),
                        Variant = (byte)DecodeVariant(),
                        IsGround = Y == 0,
                    });
                    TMBlocks.Add(new CGameCtnBlock()
                    {
                        Name = "StadiumSculptArchRingStartMirror",
                        Direction = (Direction)((4 - Rotation) % 4),
                        Coord = Translate(4, 0),
                        Variant = (byte)DecodeVariant(),
                        IsGround = Y == 0,
                    });
                }
                else if (Name == "archendcomposite")  // Width = 7 on Wii, here it's 8
                {
                    TMBlocks.Add(new CGameCtnBlock()
                    {
                        Name = "StadiumSculptArchRingEnd",
                        Direction = (Direction)((6 - Rotation) % 4),
                        Coord = Translate(0, 0),
                        Variant = (byte)DecodeVariant(),
                        IsGround = Y == 0,
                    });
                    TMBlocks.Add(new CGameCtnBlock()
                    {
                        Name = "StadiumSculptArchRingEndMirror",
                        Direction = (Direction)((6 - Rotation) % 4),
                        Coord = Translate(4, 0),
                        Variant = (byte)DecodeVariant(),
                        IsGround = Y == 0,
                    });
                }
                else
                    Console.WriteLine($"Block {Name} not found in dictionary");
            }
            else
            {
                Piece piece = Translator.pieceData[Name];
                Direction Dir = (Direction)((4 - Rotation) % 4);
                if (Name == "gtcurve3out") Dir = (Direction)((6 - Rotation) % 4);
                else if (Name == "gtcurve2in" || Name == "circuitcornerin") Dir = (Direction)((7 - Rotation) % 4);
                Int3 coord = new Int3(x, Y + 1, z);
                if((int)Dir % 2 == 0)
                    coord = new Int3(x - piece.Width + 1, Y + 1, z);
                else
                    coord = new Int3(x - piece.Depth + 1, Y + 1, z);
                TMBlocks.Add(new CGameCtnBlock()
                    {
                        Name = DecodeName(),
                        Direction = Dir,
                        Coord = coord,
                        Variant = (byte)DecodeVariant(),
                        IsGround = Y == 0,
                    });
            }
        }
        public string DecodeName()
        {
            return Translator.staDict[Name];
        }
        public int DecodeVariant()
        {
            if (Translator.staVariants.TryGetValue(Name, out int value))
                return value;
            return 0;
        }

        public Int3 Translate(int offX, int offZ)
        {
            Piece piece = Translator.pieceData[Name];
            var width = piece.Width;
            var depth = piece.Depth;

            if(Name == "archstartcomposite" || Name == "archendcomposite")
            {
                width = 8;
            }

            //if(Rotation == 0)
            //    return new Int3(X - piece.Width + 1 + offX, Y + 1, Z + offZ);
            //else if (Rotation == 2)
            //    return new Int3(X - offX, Y + 1, Z + depth - 1 - offZ);
            //else if (Rotation == 1)
            //    return new Int3(X - depth + 1 + offZ, Y + 1, Z - piece.Width + 1 + offX);
            //else
            //    return new Int3(X + offZ, Y + 1, Z + offX);
            if (Rotation == 0)
                return new Int3(X - piece.Width + 1 + offX, Y + 1, Z + offZ);
            else if (Rotation == 2)
                return new Int3(X - offX, Y + 1, Z + depth - 1 - offZ);
            else if (Rotation == 1)
                return new Int3(X - depth + 1 + offZ, Y + 1, Z + offX);
            else
                return new Int3(X + offZ, Y + 1, Z - piece.Width + 1 + offX);
            //return new Int3(X - piece.Width + 1 + offX, Y + 1, Z + offZ);
        }
    }
}
