# kinatoolkit .,.,

## commands ,.,. 
| commands .,,.       | descriptions ,.,.                                                                                                                                                                                                                                                                                                                              |
|---------------------|------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| ``play_sound``      | similar to debug toolkit's ``post_sound_event`` command but has an autocomplete and prints the aksound event index to use with ``stop_sound`` .,,. note !! since the autocomplete has entries for nearly every playable sound um ,.,. if you open the drop down without typing anything in yet itll freeze a second to load them .,.,          |
| ``stop_sound``      | stops a sound based on its aksound event index .,,. useful for killing looped sounds spawned by **play_sound** !!!                                                                                                                                                                                                                             |
| ``spawn_effectdef`` | spawns an effectdef based on its name ,.,. autocomplete support !! will spawn it at 1 scale by default but can be specified ,..                                                                                                                                                                                                                |
| ``list_effectdef``  | functionally identical to [wolffixes](https://thunderstore.io/c/riskofrain2/p/Wolfo/WolfFixes/) ``list_effectdef`` command but put here in case you want ,.,.                                                                                                                                                                                  |
| ``spawn_dummy``     | spawns a specified character master with 9999999 BoostHp items and ai disabled .,.,                                                                                                                                                                                                                                                            |
| ``reload_json``     | loads the debugPlains.json file as if you were loading into debug plains and clears everything but pickups that were previously created by the json .,, . good for if youre doing edits and want to see how they look in game quickly !!                                                                                                       |
| ``load_model``      | creates an instance of a gltf model from your config/kinaToolkit/runtimeAssets folder .,,. autocomplete should be for any models there from game start .,,. optional first argument for every mesh to share the same material and second argument to add collision ,.,.. model updates when the file the model was loaded from is changed ,.,. |

## features ,., creachers, .,. 
### debug plains ,.,. 
![gif example ..,](https://raw.githubusercontent.com/kinaclipse101/code-mods/refs/heads/main/kinatoolkit/thunderstore/img/debugplains.png)
- straight up ,.,. debugging it .,,. and by it .,., haha .,,. lets just say my plains ,.,. (enabled by default in config ,.,. 
- like debuggingplains but rewritten and it doesnt kick you back into itself constantly when you try to go to character select or main menu ,..,. 
- also has sots and dlc3 interactables ,. ,.
- also also doesnt use legacy resources in json unlike another debugging plains , .,
- also also also dummy is spawned on a new team so doing kill_all doesnt effect it ., ., if this affects you in literally any way ping me in modcord and ill add a config or something ,. .

### low fps in background .,. 
- lowers your fps while the game isnt focused so your gpu doesnt melt when trying to test things .,,. set to 30 by default !! 

### cursor free er ., .,
![gif example ..,](https://raw.githubusercontent.com/kinaclipse101/code-mods/refs/heads/main/kinatoolkit/thunderstore/img/cursorfree.gif)
- adds a keybind to free the cursor whenever you want ,.., no more opening console then dragging it off while in runtime inspector :face_holding_back_tears: ., ., (default mouse 4 side button.,, .

### runtime asset loading .,.,
![gif example ..,](https://raw.githubusercontent.com/kinaclipse101/code-mods/refs/heads/main/kinatoolkit/thunderstore/img/runtimetexture.gif)
- load textures from ``config/kinaToolkit/runtimeAssets`` folder during runtime ,.,. and changed when the file is edited .,., helpful for working with like color ramps and stuff ,.., meant for use with runtime material inspector ,..,
![gif example ..,](https://raw.githubusercontent.com/kinaclipse101/code-mods/refs/heads/main/kinatoolkit/thunderstore/img/runtimemodel.gif)
- also works with gtlf format models .,. should be helpful for stage making/seeing vertex paints in real time or just previewing models in game in general without having to make an asset bundle each time ,..,


## credits .,., 
- [stealthinsane3](https://twitter.com/stealthinsane31) for previous mods icon art .,,.
- [addOns original debugging plains](https://thunderstore.io/c/riskofrain2/p/addOns/DebuggingPlains/) ,..,
- [gltfutility project for gltf loading (its mit so uhh i think its okay to be in here ,.,.](https://github.com/Siccity/GLTFUtility) ,.,.
- acanthi for the preloaded soy.glb  .,,.