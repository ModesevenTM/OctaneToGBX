using GBX.NET;
using GBX.NET.Engines.Game;
using GBX.NET.LZO;
using System.IO;
using TmEssentials;
using OctaneToGbx;
using NLua;
using Newtonsoft.Json.Linq;

string tmwiiPath = null, outputPath = null;
foreach (var arg in Environment.GetCommandLineArgs())
{
    if (arg.StartsWith("-i"))
    {
        tmwiiPath = arg["-i".Length..];
    }
    else if (arg.StartsWith("-o"))
    {
        outputPath = arg["-o".Length..];
    }
}

if (tmwiiPath == null)
{
    Console.WriteLine("Please provide the path to the TMWii directory using --input=PATH");
    Environment.Exit(1);
}

if (outputPath == null)
{
    Console.WriteLine("Please provide the path to the output directory using --output=PATH");
    Environment.Exit(2);
}

Gbx.LZO = new MiniLZO();

Lua lua = new();

string[] levels = ["practice", "easy", "medium", "hard", "extreme", "bonus"];
string[] envis = ["Stadium"];

foreach(string envi in envis)
{
    Console.WriteLine($"--- Processing {envi} environment ---");

    Translator.pieceData.Clear();
    Translator.wiiPieceData.Clear();

    lua.DoFile($@"{tmwiiPath}\Scripts\PieceData\{envi[..3].ToLower()}\PieceData.lua");
    var pieces = lua["PieceData"] as LuaTable;
    foreach (LuaTable piece in pieces.Values)
    {
        Translator.pieceData.Add(piece["Name"] as string, new Piece(Convert.ToInt32(piece["Width"]), Convert.ToInt32(piece["Height"]), Convert.ToInt32(piece["Depth"])));
        //Console.WriteLine($"{piece["Name"]} {piece["Width"]} {piece["Height"]} {piece["Depth"]}");
    }

    var wiiPieceDataTxt = File.ReadAllText($@"pieces\{envi.ToLower()}.json");
    var wiiPieceData = JArray.Parse(wiiPieceDataTxt);
    foreach (var piece in wiiPieceData)
    {
        string name = piece["name"]!.ToString()!;
        Translator.wiiPieceData.Add(name, piece);
    }

    foreach (string level in levels)
    {
        for (int i = 0; i < 5; i++)
        {
            if (level == "extreme" && i > 0)
                continue;

            Console.WriteLine(envi + Convert.ToChar(Array.IndexOf(levels, level) + 0x41) + (i + 1));

            var wiiMap = new Map($@"{tmwiiPath}\Scenes\{envi[..3].ToLower()}\" + level + @"\" + i + ".lua");
            var map = Gbx.ParseNode<CGameCtnChallenge>($@"templates\template_{envi[..3].ToLower()}.Challenge.Gbx");

            //foreach (var piece in pieceData)
            //{
            //    Console.WriteLine($"{piece.Key} {piece.Value.Width} {piece.Value.Height} {piece.Value.Depth}");
            //}

            var ghost = new WiiGhost($@"{tmwiiPath}\ghosts\{envi[..3].ToLower()}\" + level + @"\" + i);

            map.MapName = "TMWii " + envi + Convert.ToChar(Array.IndexOf(levels, level) + 0x41) + (i + 1) + " (conversion)";
            map.AuthorTime = wiiMap.AuthorTime;
            map.GoldTime = ghost.GoldTime;
            map.SilverTime = ghost.SilverTime;
            map.BronzeTime = ghost.BronzeTime;
            foreach (var block in wiiMap.Blocks)
            {
                if (!block.Name.StartsWith("pooledge"))
                {
                    foreach (var tmBlock in block.TMBlocks)
                        map.PlaceBlock(tmBlock);
                }
            }

            string collection = envi;
            if (collection == "Desert")
                collection = "Speed";
            map.Decoration = new Ident(wiiMap.TimeOfDay, collection, "Nadeo");
            map.Save($@"{outputPath}\{envi}{Convert.ToChar(Array.IndexOf(levels, level) + 0x41)}{i + 1} Wii.Challenge.Gbx", new()
            {
                PackDescVersion = 2
            });
        }
    }
}