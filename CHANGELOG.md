# v1.3.3
- Bugfix: Texture casing
- Bugfix: Collection modification error in tick function
- Update Chinese Simplified translation. Courtesy of [HakuyaNiji](https://github.com/HakuyaNiji) and [O狗^剩O](https://steamcommunity.com/sharedfiles/filedetails/?id=3386505564)

# v1.3.2
- Bugfix: Prevent legacy game versions from trying to patch for clean gates  

# v1.3.1
- Added Clean Gate: a powered door that clears filth when entities pass though it
- Added compatibility code attempt relocating any under-door doormats on load. This should prevent minified doormats from previous code change from wedging doors open unexpectedly.  
- Bugfix: doormat comp now applies for all cells in the occupied rect

# v1.3.0
- 1.7 update
- Converted patches on the games movement code to properties of the object itself. This has the side effect of preventing doormats from being installed under doors (and other furniture), any existing under-door mats will be minified on load. 
- Added mod setting to only apply slowdown when a pawn has filth to drop
- Changed filth logic to drop all filth stacks instead of just one piece of one stack

# v1.2.2
- Bugfix: Wrong xpath for legacy patching

# v1.2.1
- 1.6 update
- Optimized harmony patches to fail out faster if a doormat isn't present
- All non-hostiles now use doormats (no more disrespectful visitors dragging dirt into your dining room)
- Added mod setting to allow animals to use doormats

# v1.2.0
- 1.5 update
- Slaves now use doormats
- Added compressed textures
- Mats are now paint-able (removed hard-coded color variants)
- Removed the quality comp (no more legendary doormats)
- Removed research gate and folded cloth and leather mats together
