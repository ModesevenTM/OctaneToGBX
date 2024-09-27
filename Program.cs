using GBX.NET;
using GBX.NET.Engines.Game;
using GBX.NET.LZO;
using System.IO;
using TmEssentials;
using OctaneToGbx;
using NLua;

Gbx.LZO = new MiniLZO();

var wiiMap = new Map("C:\\Users\\ctrah\\Desktop\\f\\tm\\vfs\\Scenes\\sta\\easy\\3.lua");
var map = Gbx.ParseNode<CGameCtnChallenge>("C:\\Users\\ctrah\\Documents\\TrackMania\\Tracks\\Challenges\\My Challenges\\template_sta.Challenge.Gbx");

Translator.ToJSON();

Lua lua = new();
lua.DoFile("C:\\Users\\ctrah\\Desktop\\f\\tm\\vfs\\Scripts\\PieceData\\sta\\PieceData.lua");
var pieces = lua["PieceData"] as LuaTable;
var pieceData = new Dictionary<string, Piece>();
foreach (LuaTable piece in pieces.Values)
{
    pieceData.Add(piece["Name"] as string, new Piece(Convert.ToInt32(piece["Width"]), Convert.ToInt32(piece["Height"]), Convert.ToInt32(piece["Depth"])));
}

foreach(var piece in pieceData)
{
    Console.WriteLine($"{piece.Key} {piece.Value.Width} {piece.Value.Height} {piece.Value.Depth}");
}

    var time = new TimeInt32((int)(wiiMap.AuthorTime * 1000));
map.MapName = "Conversion Test";
map.AuthorTime = time;
map.GoldTime = time;
map.SilverTime = time;
map.BronzeTime = time;
foreach (var block in wiiMap.Blocks)
{
    int x = block.X;
    int z = block.Z;
    /*if(block.Rotation == 0)
    {*/
        /*x -= (pieceData[block.Name].Width) / 2;
        z -= (pieceData[block.Name].Depth - 1) / 2;*/
    /*}
    else if(block.Rotation == 3) {
        x -= (pieceData[block.Name].Width - 1) / 2;
        z += (pieceData[block.Name].Depth - 1) / 2;
    }
    else if(block.Rotation == 2)
        {
        x += (pieceData[block.Name].Width - 1) / 2;
        z += (pieceData[block.Name].Depth - 1) / 2;
    }*/
    /*else if(block.Rotation == 1)
    {
        x += (pieceData[block.Name].Depth - 1) / 2;
        z -= (pieceData[block.Name].Width - 1) / 2;
    }*/
    map.PlaceBlock(new CGameCtnBlock()
    {
        Name = block.DecodeName(),
        Direction = (Direction)((4 - block.Rotation) % 4),
        Coord = new Int3(x, block.Y + 1, z),
        Variant = (byte)block.DecodeVariant(),
        IsGround = block.Y == 0 ? true : false,
    });
}
map.Save("C:\\Users\\ctrah\\Documents\\TrackMania\\Tracks\\Challenges\\Wii\\dled\\Stadium_B+++4.Challenge.Gbx", new()
{
    PackDescVersion = 2
});