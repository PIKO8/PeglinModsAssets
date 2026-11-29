# Peglin Unity assets

This Unity project provides assets for ProfileMod. The plugin code lives in the mods repository, usually checked out at `../PeglinModsProject/ProfileMod/`. [Mods repository](https://github.com/PIKO8/PeglinMods)

Use English for new or revised documentation, code comments, and other repository prose. Follow the target language when editing translations or localized game text.

- Open this directory as a Unity project using the editor version in `ProjectSettings/ProjectVersion.txt` (`2021.3.28f1` at the time of writing).
- The profile selection scene is `Assets/ProfileMod/Scenes/ProfileScene.unity`. Prefabs, sprites, and helper scripts are in `Assets/ProfileMod/Prefabs/`, `Assets/ProfileMod/Sprites/`, and `Assets/ProfileMod/Scripts/`.
- Keep Unity `.meta` files with their assets. When moving an asset, preserve its GUID and check references in scenes, prefabs, and plugin code. During bundle builds, `Assets/Editor/SceneCleaner.cs` processes the `EditorOnlyGameObject` and `EditorOnlyBehaviour` markers.

## Build AssetBundles

- To build manually, choose `Assets > Build AssetBundles` in Unity. The build code in `Assets/Editor/CreateAssetsBundle.cs` targets Windows x64 and writes to `Assets/AssetBundles/`.
- For Thunderstore packaging, the script in the mods repository calls `CreateAssersBundle.BuildThunderstoreBundles` and sets the output directory through `PEGLIN_BUNDLE_OUTPUT`. Close the project in Unity before a batch build.
- The bundle names `profile_mod` and `profile_mod_scenes` come from Unity `.meta` files. The packaging script adds the `.bundle` extension and places them in the `Assets/` folder beside the plugin DLL. When changing the scene, prefabs, or bundle names, check the paths used by ProfileMod and verify the profile selection screen in Peglin with the rebuilt bundles.
