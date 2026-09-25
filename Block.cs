using GBX.NET;
using GBX.NET.Engines.Game;
using GBX.NET.Serialization.Chunking;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static GBX.NET.Engines.Game.CGameCtnBlockSkin;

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

            var Token = Translator.wiiPieceData[Name];
            if (Token["type"]!.ToString()! == "block")
            {
                if (Token["gbxName"]!.ToString()! != "")
                {
                    Piece piece = Translator.pieceData[Name];
                    Direction Dir = (Direction)((4 - Rotation) % 4);
                    if (Token["rotationOffset"] != null)
                    {
                        Dir = (Direction)(((int)Dir + Convert.ToInt32(Token["rotationOffset"])) % 4);
                    }

                    Int3 coord;
                    if ((int)Dir % 2 == 0)
                        coord = new Int3(x - piece.Width, Y + 1, z - 1);
                    else
                        coord = new Int3(x - piece.Depth, Y + 1, z - 1);

                    CGameCtnBlockSkin? blockSkin = null;
                    if (Token["skin"] != null)
                    {
                        string skin = Token["skin"]!.ToString()!;
                        blockSkin = new()
                        {
                            PackDesc = new PackDesc(skin),
                            ParentPackDesc = new PackDesc(""),
                            Text = ""
                        };
                        blockSkin.CreateChunk<Chunk03059002>();
                    }

                    CGameCtnBlock block = new()
                    {
                        Name = Token["gbxName"]!.ToString()!,
                        Direction = Dir,
                        Coord = coord,
                        Variant = (byte)(Token["variant"] != null ? Convert.ToInt32(Token["variant"]) : 0),
                        IsGround = Y == 0,
                    };

                    if(blockSkin != null)
                    {
                        block.Skin = blockSkin;
                        block.Author = "Nadeo";
                    }

                    TMBlocks.Add(block);
                }
                else
                {
                    Console.WriteLine($"Block {Name} not implemented");
                }
            } else if(Token["type"]!.ToString()! == "composite")
            {
                foreach(var block in Token["blocks"]!)
                {
                    Direction Dir = (Direction)((4 - Rotation) % 4);
                    if (block["rotationOffset"] != null)
                    {
                        Dir = (Direction)(((int)Dir + Convert.ToInt32(block["rotationOffset"])) % 4);
                    }

                    int[] coordOffset = block["coordOffset"]!.ToObject<int[]>()!;
                    int w = 1, d = 1;
                    if(block["width"] != null)
                        w = Convert.ToInt32(block["width"]);
                    if (block["depth"] != null)
                        d = Convert.ToInt32(block["depth"]);

                    TMBlocks.Add(new CGameCtnBlock()
                    {
                        Name = block["gbxName"]!.ToString()!,
                        Direction = Dir,
                        Coord = Translate(coordOffset[0], coordOffset[1], coordOffset[2], w, d),
                        Variant = (byte)(block["variant"] != null ? Convert.ToInt32(block["variant"]) : 0),
                        IsGround = (Y + coordOffset[1]) == 0,
                    });
                }
            } else
            {
                Console.WriteLine($"Block {Name} not implemented");
            }
        }

        public Int3 Translate(int offX, int offY, int offZ, int w = 1, int d = 1)
        {
            Piece piece = Translator.pieceData[Name];
            var width = piece.Width;
            var depth = piece.Depth;

            if (Name == "archstartcomposite" || Name == "archendcomposite")
            {
                width = 8;
            }

            if (Rotation == 0)
                return new Int3(X - width + 1 + offX - 1, Y + offY + 1, Z + offZ - 1);
            else if (Rotation == 2)
                return new Int3(X - offX - w + 1 - 1, Y + offY + 1, Z + depth - 1 - offZ - d + 1 - 1);
            else if (Rotation == 1)
                return new Int3(X - depth + 1 + offZ - 1, Y + offY + 1, Z + offX - 1);
            else
                return new Int3(X - offZ - d + 1 - 1, Y + offY + 1, Z + offX - 1);
        }
    }
}
