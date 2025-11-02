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
                        Direction = (Direction)((7 - Rotation) % 4),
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
                        Direction = (Direction)((5 - Rotation) % 4),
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
                        Name = "StadiumCircuitBorderCornerIn",
                        Direction = (Direction)((7 - Rotation) % 4),
                        Coord = Translate(0, 3),
                        Variant = (byte)DecodeVariant(),
                        IsGround = Y == 0,
                    });
                    TMBlocks.Add(new CGameCtnBlock()
                    {
                        Name = "StadiumCircuitBorderStraight",
                        Direction = (Direction)((4 - Rotation) % 4),
                        Coord = Translate(1, 0),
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
                        Coord = Translate(1, 2),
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
                        Name = "StadiumCircuitBorderGTCurve2Out",
                        Direction = (Direction)((4 - Rotation) % 4),
                        Coord = Translate(2, 0, 2, 2),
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
                        Coord = Translate(2, 3),
                        Variant = (byte)DecodeVariant(),
                        IsGround = Y == 0,
                    });
                    TMBlocks.Add(new CGameCtnBlock()
                    {
                        Name = "StadiumCircuitBorderStraight",
                        Direction = (Direction)((5 - Rotation) % 4),
                        Coord = Translate(3, 2),
                        Variant = (byte)DecodeVariant(),
                        IsGround = Y == 0,
                    });
                    TMBlocks.Add(new CGameCtnBlock()
                    {
                        Name = "StadiumCircuitBorderStraight",
                        Direction = (Direction)((5 - Rotation) % 4),
                        Coord = Translate(3, 3),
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
                        Coord = Translate(0, 0, 4, 6),
                        Variant = (byte)DecodeVariant(),
                        IsGround = Y == 0,
                    });
                    TMBlocks.Add(new CGameCtnBlock()
                    {
                        Name = "StadiumSculptArchRingStartMirror",
                        Direction = (Direction)((4 - Rotation) % 4),
                        Coord = Translate(4, 0, 4, 6),
                        Variant = (byte)DecodeVariant(),
                        IsGround = Y == 0,
                    });
                }
                else if (Name == "archendcomposite")  // Width = 7 on Wii, here it's 8
                {
                    TMBlocks.Add(new CGameCtnBlock()
                    {
                        Name = "StadiumSculptArchRingEnd",
                        Direction = (Direction)((4 - Rotation) % 4),
                        Coord = Translate(-1, 0, 4, 6),
                        Variant = (byte)DecodeVariant(),
                        IsGround = Y == 0,
                    });
                    TMBlocks.Add(new CGameCtnBlock()
                    {
                        Name = "StadiumSculptArchRingEndMirror",
                        Direction = (Direction)((4 - Rotation) % 4),
                        Coord = Translate(3, 0, 4, 6),
                        Variant = (byte)DecodeVariant(),
                        IsGround = Y == 0,
                    });
                }
                else if (Name == "circuitsmallslopestartcomposite")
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
                        Name = "StadiumCircuitBorderSlopeStartRight",
                        Direction = (Direction)((3 - Rotation) % 4),
                        Coord = Translate(0, 2),
                        Variant = (byte)DecodeVariant(),
                        IsGround = Y == 0,
                    });
                }
                else if (Name == "slopesmallcornerrightcomposite")
                {
                    TMBlocks.Add(new CGameCtnBlock()
                    {
                        Name = "StadiumCircuitBorderSlopeStraightLeft",
                        Direction = (Direction)((7 - Rotation) % 4),
                        Coord = Translate3D(0, 0, 0),
                        Variant = (byte)DecodeVariant(),
                        IsGround = Y == 0,
                    });
                    TMBlocks.Add(new CGameCtnBlock()
                    {
                        Name = "StadiumCircuitSlopeStraight",
                        Direction = (Direction)((7 - Rotation) % 4),
                        Coord = Translate3D(0, 0, 1),
                        Variant = (byte)DecodeVariant(),
                        IsGround = Y == 0,
                    });
                    TMBlocks.Add(new CGameCtnBlock()
                    {
                        Name = "StadiumCircuitBorderSlopeCornerInRightBottom",
                        Direction = (Direction)((7 - Rotation) % 4),
                        Coord = Translate3D(0, 0, 2),
                        Variant = (byte)DecodeVariant(),
                        IsGround = Y == 0,
                    });
                    TMBlocks.Add(new CGameCtnBlock()
                    {
                        Name = "StadiumCircuitBorderSlopeGTCurve2OutLeftTop",
                        Direction = (Direction)((7 - Rotation) % 4),
                        Coord = Translate3D(1, 2, 0, 2, 2),
                        Variant = (byte)DecodeVariant(),
                        IsGround = Y == 0,
                    });
                    TMBlocks.Add(new CGameCtnBlock()
                    {
                        Name = "StadiumCircuitSlopeStraight",
                        Direction = (Direction)((7 - Rotation) % 4),
                        Coord = Translate3D(1, 2, 2),
                        Variant = (byte)DecodeVariant(),
                        IsGround = Y == 0,
                    });
                    TMBlocks.Add(new CGameCtnBlock()
                    {
                        Name = "StadiumCircuitBorderSlopeStraightTop",
                        Direction = (Direction)((7 - Rotation) % 4),
                        Coord = Translate3D(2, 4, 2),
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
                if (Name == "gtcurve3out" || Name == "slopegtcurve2outrighttop") Dir = (Direction)((6 - Rotation) % 4);
                else if (Name == "gtcurve2in" || Name == "circuitcornerin" || Name == "gtcurve3in" || Name == "slopegtcurve2outlefttop") Dir = (Direction)((7 - Rotation) % 4);
                Int3 coord;
                if((int)Dir % 2 == 0)
                    coord = new Int3(x - piece.Width, Y + 1, z - 1);
                else
                    coord = new Int3(x - piece.Depth, Y + 1, z - 1);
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

        public Int3 Translate(int offX, int offZ, int w = 1, int d = 1)
        {
            Piece piece = Translator.pieceData[Name];
            var width = piece.Width;
            var depth = piece.Depth;

            if(Name == "archstartcomposite" || Name == "archendcomposite")
            {
                width = 8;
            }

            if (Rotation == 0)
                return new Int3(X - width + 1 + offX - 1, Y + 1, Z + offZ - 1);
            else if (Rotation == 2)
                return new Int3(X - offX - w + 1 - 1, Y + 1, Z + piece.Depth - 1 - offZ - d + 1 - 1);
            else if (Rotation == 1)
                return new Int3(X + depth - 1 - offZ - 1, Y + 1, Z - width + 1 + offX - 1);
            else
                return new Int3(X - offZ - d + 1 - 1, Y + 1, Z - offX - w + 1 - 1);
        }

        public Int3 Translate3D(int offX, int offY, int offZ, int w = 1, int d = 1)
        {
            Piece piece = Translator.pieceData[Name];

            if (Rotation == 0)
                return new Int3(X - piece.Width + 1 + offX - 1, Y + offY + 1, Z + offZ - 1);
            else if (Rotation == 2)
                return new Int3(X - offX - w + 1 - 1, Y + offY + 1, Z + piece.Depth - 1 - offZ - d + 1 - 1);
            else if (Rotation == 1)
                return new Int3(X + piece.Depth - 1 - offZ - 1, Y + offY + 1, Z - piece.Width + 1 + offX - 1);
            else
                return new Int3(X - offZ - d + 1 - 1, Y + offY + 1, Z + offX - 1);
        }
    }
}
