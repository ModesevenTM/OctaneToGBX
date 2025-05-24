using GBX.NET;
using GBX.NET.Engines.Game;
using GBX.NET.LZO;
using System.IO;
using TmEssentials;
using OctaneToGbx;
using NLua;

Gbx.LZO = new MiniLZO();

Lua lua = new();
lua.DoFile(@"C:\Users\ctrah\Desktop\Piekło\vfs\Scripts\PieceData\sta\PieceData.lua");
var pieces = lua["PieceData"] as LuaTable;
foreach (LuaTable piece in pieces.Values)
{
    Translator.pieceData.Add(piece["Name"] as string, new Piece(Convert.ToInt32(piece["Width"]), Convert.ToInt32(piece["Height"]), Convert.ToInt32(piece["Depth"])));
    Console.WriteLine($"{piece["Name"]} {piece["Width"]} {piece["Height"]} {piece["Depth"]}");
}

var wiiMap = new Map(@"C:\Users\ctrah\Desktop\Piekło\vfs\Scenes\sta\practice\0.lua");
var map = Gbx.ParseNode<CGameCtnChallenge>(@"C:\Users\ctrah\Documents\Trackmania\Tracks\Challenges\My Challenges\template_sta.Challenge.Gbx");

//foreach(var piece in pieceData)
//{
//    Console.WriteLine($"{piece.Key} {piece.Value.Width} {piece.Value.Height} {piece.Value.Depth}");
//}

Console.Write(Translator.pieceData);

var ghost = new WiiGhost(@"C:\Users\ctrah\Desktop\Piekło\vfs\ghosts\sta\practice\0");

map.MapName = "Conversion Test";
map.AuthorTime = new TimeInt32((int)(wiiMap.AuthorTime * 1000));
map.GoldTime = ghost.GoldTime;
map.SilverTime = ghost.SilverTime;
map.BronzeTime = ghost.BronzeTime;
foreach (var block in wiiMap.Blocks)
{
    if(!block.Name.StartsWith("pooledge"))
    {
        foreach (var tmBlock in block.TMBlocks)
            map.PlaceBlock(tmBlock);
    }
}
map.Save("C:\\Users\\ctrah\\Documents\\TrackMania\\Tracks\\Challenges\\My Challenges\\StadiumA1 Wii.Challenge.Gbx", new()
{
    PackDescVersion = 2
});