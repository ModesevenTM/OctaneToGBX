using GBX.NET;
using GBX.NET.Engines.Game;
using GBX.NET.LZO;
using System.IO;
using TmEssentials;
using OctaneToGbx;
using NLua;

Gbx.LZO = new MiniLZO();

var wiiMap = new Map("C:\\Users\\ctrah\\Desktop\\vfs\\Scenes\\sta\\easy\\3.lua");
var map = Gbx.ParseNode<CGameCtnChallenge>("C:\\Users\\ctrah\\Documents\\TrackMania\\Tracks\\Challenges\\My Challenges\\template_sta.Challenge.Gbx");

var time = new TimeInt32((int)(wiiMap.AuthorTime * 1000));
map.MapName = "Conversion Test";
map.AuthorTime = time;
map.GoldTime = time;
map.SilverTime = time;
map.BronzeTime = time;
foreach (var block in wiiMap.Blocks)
{
    map.PlaceBlock(new CGameCtnBlock()
    {
        Name = block.DecodeName(),
        Direction = (Direction)((4 - block.Rotation) % 4),
        Coord = new Int3(block.X, block.Y + 1, block.Z),
        Variant = (byte)block.DecodeVariant(),
        IsGround = block.Y == 0 ? true : false,
    });
}
map.Save("C:\\Users\\ctrah\\Documents\\TrackMania\\Tracks\\Challenges\\Wii\\dled\\Stadium_B+++4.Challenge.Gbx", new()
{
    PackDescVersion = 2
});