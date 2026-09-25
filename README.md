# OctaneToGBX

**OctaneToGBX** is a tool for converting tracks from *TrackMania: Build To Race* to *TrackMania United Forever*.
It is currently in a proof-of-concept state and only supports Stadium environment. It is FAR from finished!

## Prerequisites

As this tool relies on script files extracted from the game, you will first have to dump the game and then extract the contents of *vfs.zip* archive somewhere. From there you will need to decompile all the required Lua scripts. For this you can use [unluac](https://sourceforge.net/projects/unluac/) or some other Lua 5.1 decompiler. You can use the decompiler manually or run a script like the one below to decompile every Lua file:

```powershell
Get-ChildItem -Path "path\to\vfs" -Include "*.luac", "*.dcsc" -Recurse -File | ForEach-Object {
    $outputPath = "$($_.DirectoryName)\$($_.BaseName).lua"
    java -jar "path\to\unluac.jar" $_.FullName  | Out-File -FilePath $outputPath -Encoding ascii
}
```

## Usage

```
OctaneToGbx.exe -i"path\to\vfs" -o"output\path"
```
Pass the path to extracted content folder after <code>-i</code> and the output directory (like the Challenges folder in TMF user directory) after <code>-o</code>.

## Compilation

Open the solution file in Visual Studio 2026 and compile the program. The dependencies should be fetched from NuGet automatically.

## Progress

As of now **OctaneToGBX** supports most of the blocks from Stadium included in *TrackMania: Build To Race*,
although some with visible issues yet to be fixed. Clips aren't implemented yet, so the transitions will be rough.
Support for the rest of the blocks, as well as proper ground/air variant detection and the remaining environments, may come in the future, but will require significant amount of work.

## Notes

This utility relies heavily on **[GBX.NET](https://github.com/BigBang1112/gbx-net)** library by *BigBang1112* - huge thanks to him and the other contributors, since without this library my tool wouldn't exist!
The project also uses **[Newtonsoft.Json](https://github.com/jamesnk/newtonsoft.json)** and **[NLua](https://github.com/NLua/NLua)** for parsing JSON and Lua files.

It should be noted that due to limitations of TMUF, the conversion process for some maps will not be 100% accurate.
*TrackMania: Build To Race* has some exclusive blocks that aren't available in TMUF, like the tilted variants of road freewheel blocks on Stadium or UFO on Desert. Most (if not all) of them are available as [TMUnlimiter block packs](https://supercoby.fr/Unlimiter/united). Currently the tool only creates vanilla-friendly maps, however the TMUnlimiter support may be added later, so that more faithful map conversions could be possible.

There are also *composites*, which consist of a few smaller blocks making one macroblock. One such example are the *archstart* and *archend* composites - these are 7 blocks wide in *Bulid to Race*, but the equivalent in TMNF would be 8 blocks wide, visually offset by half a block to either left or right. Composites can be accurately ported for the most part, however examples like this are probably going to be resolved only in TMUnlimiter.

Also, not every track is easily finishable in-game due to vast differences in physics between Octane and GameBox versions of the game. Fixing this in code is beyond the scope of this project.

*TL;DR - **don't** even bother with a project like this yourself. Finding TMUF counterparts for every single block takes a lot of time and the end result is not really pleasant to drive on...*
