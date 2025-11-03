using GBX.NET;
using GBX.NET.Engines.Game;
using GBX.NET.LZO;
using System.IO;
using TmEssentials;
using OctaneToGbx;
using NLua;
using Newtonsoft.Json.Linq;

Gbx.LZO = new MiniLZO();

Lua lua = new();
lua.DoFile(@"C:\Users\ctrah\Desktop\Piekło\vfs\Scripts\PieceData\sta\PieceData.lua");
var pieces = lua["PieceData"] as LuaTable;
foreach (LuaTable piece in pieces.Values)
{
    Translator.pieceData.Add(piece["Name"] as string, new Piece(Convert.ToInt32(piece["Width"]), Convert.ToInt32(piece["Height"]), Convert.ToInt32(piece["Depth"])));
    Console.WriteLine($"{piece["Name"]} {piece["Width"]} {piece["Height"]} {piece["Depth"]}");
}

var wiiPieceDataTxt = File.ReadAllText(@"C:\Users\ctrah\Documents\GitHub\OctaneToGbx\pieces\stadium.json");
var wiiPieceData = JArray.Parse(wiiPieceDataTxt);
foreach (var piece in wiiPieceData)
{
    string name = piece["name"]!.ToString()!;
    Translator.wiiPieceData.Add(name, piece);
}

string[] levels = ["practice", "easy", "medium", "hard", "extreme", "bonus"];
foreach (string level in levels)
{
    for (int i = 0; i < 5; i++)
    {
        if (level == "extreme" && i > 0)
            continue;

        Console.WriteLine("TMWii Stadium" + Convert.ToChar(Array.IndexOf(levels, level) + 0x41) + (i + 1));

        var wiiMap = new Map(@"C:\Users\ctrah\Desktop\Piekło\vfs\Scenes\sta\" + level + @"\" + i + ".lua");
        var map = Gbx.ParseNode<CGameCtnChallenge>(@"C:\Users\ctrah\Documents\Trackmania\Tracks\Challenges\My Challenges\template_sta.Challenge.Gbx");

        //foreach (var piece in pieceData)
        //{
        //    Console.WriteLine($"{piece.Key} {piece.Value.Width} {piece.Value.Height} {piece.Value.Depth}");
        //}

        var ghost = new WiiGhost(@"C:\Users\ctrah\Desktop\Piekło\vfs\ghosts\sta\" + level + @"\" + i);

        map.MapName = "TMWii Stadium" + Convert.ToChar(Array.IndexOf(levels, level) + 0x41) + (i + 1) + " (conversion)";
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

        map.Decoration = new Ident(wiiMap.TimeOfDay, "Stadium", "Nadeo");
        map.Save($@"C:\Users\ctrah\Documents\TrackMania\Tracks\Challenges\My Challenges\Stadium{Convert.ToChar(Array.IndexOf(levels, level) + 0x41)}{i + 1} Wii.Challenge.Gbx", new()
        {
            PackDescVersion = 2
        });
    }
}