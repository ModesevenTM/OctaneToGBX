# OctaneToGBX

**OctaneToGBX** is a tool for converting tracks from *TrackMania: Build To Race* to *TrackMania United Forever*.
It is currently in a proof-of-concept state and only supports Stadium environment.

## Progress

As of now **OctaneToGBX** supports most of the blocks from Stadium included in *TrackMania: Build To Race*, 
although some with visible issues yet to be fixed. Clips aren't implemented yet, so some transitions will be rough.
Support for the rest of the blocks, as well as proper ground/air variant detection and 5 other environments, should come in the future.

## Notes

It should be noted that due to limitations of TMUF, the conversion process for some maps will not be 100% accurate.
This is either due to lack of proper blocks in United (like the tilted variant of an Freewheel block, available from TM2 Stadium) or the nature of so called "composites", which consist of a few smaller blocks making one macroblock. One such example is "archstart" and "archend composites - these are 7 blocks wide in TMWii, but the equivalent in TMNF would be 8 blocks wide, visually offset by half a block to either left or right.

Also, not every track would be easily finishable in-game due to vast differences in physics between Octane and GameBox versions of the game. Fixing this would be beyond the scope of this project.
