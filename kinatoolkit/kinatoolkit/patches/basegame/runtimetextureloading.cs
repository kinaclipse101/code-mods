using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using BepInEx;
using BepInEx.Bootstrap;
using BepInEx.Configuration;
using DebugToolkit;
using RoR2;
using UnityEngine;
using Path = System.IO.Path;
using Siccity.GLTFUtility;
using SimpleJSON;
using UnityEngine.AddressableAssets;
using KeyItemCatalog = On.RoR2.KeyItemCatalog;
using Object = UnityEngine.Object;

namespace kinatoolkit.patches.basegame;

public class runtimetextureloading : PatchBase<runtimetextureloading>
{
    private static string path;
    private Dictionary<string, Texture2D> loadedTextures = [];
    private static List<string> changedFiles = [];
    private static Dictionary<string, GameObject> loadedModels = [];
    private List<string> deletedFiles = [];
    private FileSystemWatcher watcher;
    public static Material material;
    
    public override void Init()
    {
        if (!enabled.Value) return;
        
        path = Path.Combine(Paths.ConfigPath, "kinaToolkit", "runtimeAssets");
        if(!Directory.Exists(path))
            Directory.CreateDirectory(path);
        
        watcher = new FileSystemWatcher(path);
        watcher.Changed += OnChanged;
        watcher.Created += OnChanged;
        watcher.Deleted += OnChanged;
        watcher.Renamed += OnChanged;

        watcher.Filter = "*.*";
        watcher.IncludeSubdirectories = true;
        watcher.EnableRaisingEvents = true;
        
        CreateDict();
        
        RoR2Application.onFixedUpdate += FixedUpdate;
    }
    
    //we have to use the list as a proxy since filesystemwatcher is weird and if you make a texture or something in it unity kills itself instantly ,.,.
    private void OnChanged(object sender, FileSystemEventArgs e)
    {
        switch (e.ChangeType)
        {
            case WatcherChangeTypes.Created:
            case WatcherChangeTypes.Changed:
                changedFiles.Add(e.FullPath);
                break;
            case WatcherChangeTypes.Deleted:
                deletedFiles.Add(e.FullPath);
                break;
        }
    }
    
    private void FixedUpdate()
    {
        if (deletedFiles.Count > 0)
        {
            foreach (var filePath in changedFiles)
            {
                string file = Path.GetRelativePath(path, filePath);
                loadedTextures.Remove(file);
            }
                
            deletedFiles.Clear();
        }
            
        if (changedFiles.Count > 0)
        {
            foreach (var filePath in changedFiles)
            {
                string file = Path.GetRelativePath(path, filePath);

                Log.Debug($"file type {file.Split(".")[^1]}");
                switch (file.Split(".")[^1])
                {
                    case "png":
                        if (loadedTextures.TryGetValue(file, out Texture2D texture))
                        {
                            byte[] bytes = File.ReadAllBytes(filePath);
                            texture.LoadImage(bytes);
                        }
                        else
                        {
                            loadedTextures.TryAdd(file, LoadTextureFromFile(filePath, file));
                        }
                        break;
                    case "glb":
                    case "gltf":
                        List<string> removeKeys = [];
                        removeKeys.AddRange(from kvp in loadedModels where !kvp.Value select kvp.Key);
                        foreach (string key in removeKeys)
                            loadedModels.Remove(key);
                        removeKeys = [];
                        removeKeys.AddRange(from kvp in skinRenderers where !kvp.Value select kvp.Key);
                        foreach (string key in removeKeys)
                            skinRenderers.Remove(key);

                        if (skinRenderers.TryGetValue(file, out CharacterBody characterBody))
                        {
                            changedFiles.Remove(file);
                            var model = characterBody.modelLocator.modelTransform.gameObject.GetComponent<CharacterModel>();
                            GameObject newSkin = Importer.LoadFromFile(filePath, new ImportSettings() { unitScale = 1 });
                            newSkin.transform.position = characterBody.corePosition;
                            newSkin.name = file;
                            var meshRenderers = newSkin.GetComponentsInChildren<Renderer>();
                            //loadedModels.Add(file, gltf);

                            //model.baseRendererInfos
                            
                            var skinController = characterBody.modelLocator.modelTransform.gameObject.GetComponent<ModelSkinController>();
                            var skinParams = skinController.skins[skinController.currentSkinIndex].GetSkinParams().directRef;
                            if (skinController.skins[skinController.currentSkinIndex].GetSkinParams().assetRef != null)
                                skinParams = Addressables.LoadAssetAsync<SkinDefParams>(skinController.skins[skinController.currentSkinIndex].GetSkinParams().assetRef.AssetGUID).WaitForCompletion();

                            foreach (Renderer renderer in meshRenderers)
                            {
                                for (int i = 0; i < skinParams.meshReplacements.Length; i++)
                                {
                                    Log.Debug($"mesh replacement {skinParams.meshReplacements[i].mesh} - {skinParams.meshReplacements[i].renderer}");
                                    if (skinParams.meshReplacements[i].renderer.name == renderer.name)
                                    {
                                        //skinParams.meshReplacements[i].renderer = renderer;
                                        switch (renderer)
                                        {
                                            case MeshRenderer mr:
                                                skinParams.meshReplacements[i].mesh = mr.GetComponent<MeshFilter>().sharedMesh;
                                                break;
                                            case SkinnedMeshRenderer smr:
                                                skinParams.meshReplacements[i].mesh = smr.sharedMesh;
                                                break;
                                        }
                                    }
                                }

                                foreach (var rendererInfo in model.baseRendererInfos)
                                {
                                    Log.Debug($"mesh replacement 2 {rendererInfo.renderer.name}");
                                    if (rendererInfo.renderer.name != renderer.name) continue;

                                    switch (rendererInfo.renderer)
                                    {
                                        case SkinnedMeshRenderer baseSmr:
                                            Transform[] newBones = new Transform[baseSmr.bones.Length];
                                            for (int i = 0; i < baseSmr.bones.Length; i++)
                                            {
                                                var bone = baseSmr.bones[i];
                                                Log.Debug($"bone orig {i} = {bone.name}");
                                                for (int j = 0; j < ((SkinnedMeshRenderer)renderer).bones.Length; j++)
                                                {
                                                    var bonenew = ((SkinnedMeshRenderer)renderer).bones[j];
                                                    if(bone.name != bonenew.name) continue;
                                                    newBones[j] = bone;
                                                }
                                            }
                                            
                                            baseSmr.sharedMesh = ((SkinnedMeshRenderer)renderer).sharedMesh;
                                            baseSmr.bones = newBones;
                                            break;
                                        case MeshRenderer baseMesh:
                                            //baseMesh.gameObject.transform.rotation = renderer.gameObject.transform.rotation;
                                            baseMesh.GetComponent<MeshFilter>().mesh = renderer.GetComponent<MeshFilter>().mesh;
                                            break;
                                    }
                                }
                            }
                            
                            Object.Destroy(newSkin);

                        }
                        else
                        {
                            if(!loadedModels.TryGetValue(file, out GameObject gltf))
                            {
                                /*
                                   gltf = Importer.LoadFromFile(filePath);
                                   gltf.transform.position = LocalUserManager.GetFirstLocalUser().cachedBody.corePosition;
                                   gltf.name = file;
                                   loadedModels.Add(file, gltf);
                                 */
                            }
                            else
                            {
                                Log.Debug("mdel existed .,.,");
                                GameObject newMeshes = Importer.LoadFromFile(filePath);
                                newMeshes.name = gltf.name;
                                newMeshes.transform.position = gltf.transform.position;
                                newMeshes.transform.rotation = gltf.transform.rotation;
                                newMeshes.transform.localScale = gltf.transform.localScale;
                                var oldSkinnedMeshes = gltf.GetComponentsInChildren<SkinnedMeshRenderer>();
                                var newSkinnedMeshes = newMeshes.GetComponentsInChildren<SkinnedMeshRenderer>();
                                var oldMeshRenderers = gltf.GetComponentsInChildren<MeshRenderer>();
                                var newMeshRenderers = newMeshes.GetComponentsInChildren<MeshRenderer>();
                                foreach (var mesh in newSkinnedMeshes)
                                {
                                    var path = new StringBuilder(mesh.name);
                                    Transform pathTransform = mesh.transform;
                                    while (pathTransform.parent != null)
                                    {
                                        pathTransform = pathTransform.parent;
                                        path.Insert(0, pathTransform.name + "/");
                                    }

                                    
                                    bool applied = false;
                                    //Log.Debug($"mew path .,., {path}");
                                    foreach (var oldMesh in oldSkinnedMeshes)
                                    {
                                        var pathOld = new StringBuilder(oldMesh.name);
                                        Transform pathTransformOld = oldMesh.transform;
                                        while (pathTransformOld.parent != null)
                                        {
                                            pathTransformOld = pathTransformOld.parent;
                                            pathOld.Insert(0, pathTransformOld.name + "/");
                                        }

                                        if (path.ToString() == pathOld.ToString())
                                        {
                                            Log.Debug($"replacing mat {path}");
                                            mesh.sharedMaterial = oldMesh.sharedMaterial;
                                            applied = true;
                                        }
                                        //Log.Debug($"old path .,., {pathOld}");
                                    }
                                    
                                    if (!applied && gltf.name.Contains("sharedMat"))
                                    {
                                        if(oldSkinnedMeshes.Length > 0)
                                            mesh.sharedMaterial = oldSkinnedMeshes[0].sharedMaterial;
                                        else if (oldMeshRenderers.Length > 0)
                                            mesh.sharedMaterial = oldMeshRenderers[0].sharedMaterial;
                                    }
                                }
                                
                                
                                foreach (var mesh in newMeshRenderers)
                                {
                                    var path = new StringBuilder(mesh.name);
                                    Transform pathTransform = mesh.transform;
                                    while (pathTransform.parent != null)
                                    {
                                        pathTransform = pathTransform.parent;
                                        path.Insert(0, pathTransform.name + "/");
                                    }

                                    //Log.Debug($"mew path .,., {path}");
                                    bool applied = false;
                                    foreach (var oldMesh in oldMeshRenderers)
                                    {
                                        var pathOld = new StringBuilder(oldMesh.name);
                                        Transform pathTransformOld = oldMesh.transform;
                                        while (pathTransformOld.parent != null)
                                        {
                                            pathTransformOld = pathTransformOld.parent;
                                            pathOld.Insert(0, pathTransformOld.name + "/");
                                        }

                                        if (path.ToString() == pathOld.ToString())
                                        {
                                            Log.Debug($"replacing mat {path}");
                                            mesh.sharedMaterial = oldMesh.sharedMaterial;
                                            applied = true;
                                        }
                                        //Log.Debug($"old path .,., {pathOld}");
                                    }

                                    if (!applied && gltf.name.Contains("sharedMat"))
                                    {
                                        if (oldMeshRenderers.Length > 0)
                                            mesh.sharedMaterial = oldMeshRenderers[0].sharedMaterial;
                                        else if(oldSkinnedMeshes.Length > 0)
                                            mesh.sharedMaterial = oldSkinnedMeshes[0].sharedMaterial;
                                    }
                                }

                                if (gltf.name.Contains("hasCollision"))
                                {
                                    foreach (var smr in newMeshes.GetComponentsInChildren<SkinnedMeshRenderer>())
                                    {
                                        smr.gameObject.layer = (int)LayerIndex.world;
                                        MeshCollider collider = smr.gameObject.AddComponent<MeshCollider>();
                                        collider.sharedMesh = smr.sharedMesh;
                                    }

                                    foreach (var mr in newMeshes.GetComponentsInChildren<MeshRenderer>())
                                    {
                                        mr.gameObject.layer = (int)LayerIndex.world;
                                        MeshCollider collider = mr.gameObject.AddComponent<MeshCollider>();
                                        collider.sharedMesh = mr.GetComponent<MeshFilter>().mesh;
                                    }
                                }
                                
                                Object.Destroy(gltf);
                                loadedModels[file] = newMeshes;
                            }
                        }
                        
                        
                        
                        //MeshRenderer renderer = meshObj.AddComponent<MeshRenderer>();
                        //MeshFilter filter = meshObj.AddComponent<MeshFilter>();
                        //filter.mesh = holderMesh;
                        break;
                }
               
            }
                
            changedFiles.Clear();
        }
    }

    [ConCommand(commandName = "load_model", flags = ConVarFlags.None)]
    [AutoComplete("Requires 1 argument: {model} {useSameMatForAllMeshes} {addCollision}")]
    public static void loadmodel(ConCommandArgs args)
    {
        string? modelName = args.TryGetArgString(0);
        bool? sameMat = args.TryGetArgBool(1);
        bool? addCollision = args.TryGetArgBool(2);
        if (modelName != null)
        {
            foreach (var filePath in Directory.GetFiles(path, "*.*"))
            {
                string file = Path.GetRelativePath(path, filePath);
                if (file == modelName)
                {
                    if (loadedModels.Remove(file, out GameObject loadedModel))
                    {
                        Object.Destroy(loadedModel);
                    }
                    
                    GameObject gltf = Importer.LoadFromFile(filePath);
                    gltf.transform.position = LocalUserManager.GetFirstLocalUser().cachedBody.corePosition;
                    gltf.name = file;
                    loadedModels.Add(file, gltf);

                    if (sameMat == true)
                    {
                        gltf.name += "_sharedMat";
                        material = new Material(Shader.Find("Hopoo Games/Deferred/Standard"));
                        
                        foreach (var smr in gltf.GetComponentsInChildren<SkinnedMeshRenderer>())
                        {
                            smr.material = material;
                        }

                        foreach (var mr in gltf.GetComponentsInChildren<MeshRenderer>())
                        {
                            mr.material = material;
                        }
                    }

                    if (addCollision == true)
                    {
                        gltf.name += "_hasCollision";
                        foreach (var smr in gltf.GetComponentsInChildren<SkinnedMeshRenderer>())
                        {
                            smr.gameObject.layer = (int)LayerIndex.world;
                            MeshCollider collider = smr.gameObject.AddComponent<MeshCollider>();
                            collider.sharedMesh = smr.sharedMesh;
                        }

                        foreach (var mr in gltf.GetComponentsInChildren<MeshRenderer>())
                        {
                            mr.gameObject.layer = (int)LayerIndex.world;
                            MeshCollider collider = mr.gameObject.AddComponent<MeshCollider>();
                            collider.sharedMesh = mr.GetComponent<MeshFilter>().mesh;
                        }
                    }
                }
            }
        }
        else
        {
            Debug.Log("Model name was invalid. Possible model names below.");

            foreach (var filePath in Directory.GetFiles(path, "*.*"))
            {
                string file = Path.GetRelativePath(path, filePath);
                if(file.EndsWith(".gltf") || file.EndsWith(".glb"))
                    Debug.Log(file);
            }
        }
    }

    public static int index;
    public static void evilrecursion(int[] array, JSONNode json, JSONNode origJson)
    {
        for (int i = 0; i < origJson["nodes"].Count; i++)
        {
            if (origJson["nodes"][i] != json) continue;
            
            bool has = false;
            for (int j = 0; j < origJson["skins"][0]["joints"].AsArray.Count; j++)
            {
                if (origJson["skins"][0]["joints"].AsArray[j] == i)
                {
                    has = true;
                    break;
                }
            }
            if (!has)
                break;

            Log.Debug($"setting {index} to {json["name"]} {i} !");
            array[index] = i;
            index++;
            break;
        }
        
        /*for (int j = 0; j < origJson["skins"][0]["joints"].AsArray.Count; j++)
        {
            Log.Debug($"is {json["children"][i].AsInt} = {origJson["skins"][0]["joints"].AsArray[j].AsInt} ?");
            Log.Debug(origJson["nodes"][origJson["skins"][0]["joints"].AsArray[j].AsInt]);
                
            if (origJson["skins"][0]["joints"].AsArray[j].AsInt != json["children"][i].AsInt) continue;
                
            Log.Debug($"setting {index} to {json["name"]} {json["children"][i].AsInt} !");
            array[index] = json["children"][i].AsInt;
            index++;
            break;
        }*/
        
        if (json["children"] == null) return;
        Log.Debug("target " + json["name"] + "children = " + json["children"].ToString());
        for (int i = 0; i < json["children"].AsArray.Count; i++)
        {
            Log.Debug($"child {json["children"].AsArray[i]} = {origJson["nodes"][json["children"].AsArray[i].AsInt]["name"]}");
        }

        for (int i = 0; i < json["children"].Count; i++)
        {
            
            //Log.Debug($"setting {index} to {json["children"][i]} {i} !");
            //array[index] = json["children"][i].AsInt;
            //index++;
            //Log.Debug($"sending {origJson["nodes"][json["children"][i].AsInt]} to evil recursion loop");
        }
        
        for (int i = 0; i < json["children"].Count; i++)
        {
            evilrecursion(array, origJson["nodes"][json["children"][i].AsInt], origJson);
            //Log.Debug($"sending {origJson["nodes"][json["children"][i].AsInt]} to evil recursion loop");
        }
    }
    
    public static Dictionary<string, CharacterBody> skinRenderers = [];
    [ConCommand(commandName = "load_model_as_skin", flags = ConVarFlags.None)]
    [AutoComplete("Requires 1 argument: {model}")]
    public static void loadmodelasskin(ConCommandArgs args)
    {
        string? modelName = args.TryGetArgString(0);
        if (modelName != null)
        {
            foreach (var filePath in Directory.GetFiles(path, "*.*"))
            {
                string file = Path.GetRelativePath(path, filePath);
                if (file == modelName)
                {
                    if (skinRenderers.Remove(file, out CharacterBody loadedModel))
                    {
                        Object.Destroy(loadedModel);
                    }
                    
                    var model = args.senderBody.modelLocator.modelTransform.gameObject.GetComponent<CharacterModel>();
                    
                    // if (loadedModels.Remove(file, out GameObject loadedModel))
                    // {
                    //     Object.Destroy(loadedModel);
                    // }
                    
                    //var test = JSON.Parse(File.ReadAllText(filePath));
                    //Log.Debug("running json test .. ,");
                    /*if (!test["asset"]["generator"].ToString().EndsWith("fbxFixed\""))
                    {
                        test["asset"]["generator"] += "fbxFixed";

                        Log.Debug("ASDASDFSDFSDFSDFSD " + test["skins"][0]["joints"]);
                        JSONArray array = test["skins"][0]["joints"].AsArray;
                        
                        int rootBoneIndex = array[0];
                        Log.Debug($"rootbone index {rootBoneIndex}");
                        
                        Log.Debug($"nodelgteh {test["nodes"].AsArray.Count}");
                        //evilArray[0] = rootBoneIndex;
                        index = 0;
                        Log.Debug($"root bone {test["nodes"][rootBoneIndex]}");
                        
                        foreach (var rendererInfo in model.baseRendererInfos)
                        {
                            Log.Debug($"mesh replacement 2 {rendererInfo.renderer.name}");
                            //if (rendererInfo.renderer.name != renderer.name) continue;

                            switch (rendererInfo.renderer)
                            {
                                case SkinnedMeshRenderer baseSmr:
                                    for (int i = 0; i < baseSmr.bones.Length; i++)
                                    {
                                        var bone = baseSmr.bones[i];
                                        Log.Debug($"bone orig {i} = {bone.name}");
                                        for (int j = 0; j < test["nodes"].AsArray.Count; j++)
                                        {
                                            if (test["nodes"].AsArray[j]["name"] != bone.name) continue;
                                            Log.Debug($"sewtting bone on gltf {bone.name} to index {i}");
                                            array[i] = j;
                                            for (int child = 0; child < bone.childCount; child++)
                                            {
                                                for (int evil = 0; evil < test["nodes"].AsArray.Count; evil++)
                                                {
                                                    if (test["nodes"].AsArray[evil]["name"] != bone.GetChild(child).name) continue;
                                                    Log.Debug($"sewtting child from parent {bone.GetChild(child).name} on gltf {bone.name} to index {evil}");
                                                    test["nodes"].AsArray[j]["children"].AsArray[child] = evil;
                                                }
                                            }
                                        }
                                    }
                                    break;
                            }
                        }
                        
                        //evilrecursion(evilArray, test["nodes"][rootBoneIndex], test);
                        
                        Log.Debug("sdfsdfsdfsdfsdfds");
                        File.WriteAllText(filePath, test.ToString());
                        
                        for (int i = 0; i < array.Count; i++)
                        {
                            Log.Debug($"new order {array[i]}");
                        }
                    }*/
                    
                    
                    
                    
                    GameObject gltf = Importer.LoadFromFile(filePath, new ImportSettings() { unitScale = 1 });
                    gltf.transform.position = args.senderBody.corePosition;
                    gltf.name = file;
                    var meshRenderers = gltf.GetComponentsInChildren<Renderer>();
                    //loadedModels.Add(file, gltf);

                    //model.baseRendererInfos
                    
                    var skinController = args.senderBody.modelLocator.modelTransform.gameObject.GetComponent<ModelSkinController>();
                    var skinParams = skinController.skins[skinController.currentSkinIndex].GetSkinParams().directRef;
                    if (skinController.skins[skinController.currentSkinIndex].GetSkinParams().assetRef != null)
                        skinParams = Addressables.LoadAssetAsync<SkinDefParams>(skinController.skins[skinController.currentSkinIndex].GetSkinParams().assetRef.AssetGUID).WaitForCompletion();

                    foreach (Renderer renderer in meshRenderers)
                    {
                        for (int i = 0; i < skinParams.meshReplacements.Length; i++)
                        {
                            Log.Debug($"mesh replacement {skinParams.meshReplacements[i].mesh} - {skinParams.meshReplacements[i].renderer}");
                            if (skinParams.meshReplacements[i].renderer.name == renderer.name)
                            {
                                //skinParams.meshReplacements[i].renderer = renderer;
                                switch (renderer)
                                {
                                    case MeshRenderer mr:
                                        skinParams.meshReplacements[i].mesh = mr.GetComponent<MeshFilter>().sharedMesh;
                                        break;
                                    case SkinnedMeshRenderer smr:
                                        skinParams.meshReplacements[i].mesh = smr.sharedMesh;
                                        break;
                                }
                            }
                        }

                        foreach (var rendererInfo in model.baseRendererInfos)
                        {
                            Log.Debug($"mesh replacement 2 {rendererInfo.renderer.name}");
                            if (rendererInfo.renderer.name != renderer.name) continue;

                            switch (rendererInfo.renderer)
                            {
                                case SkinnedMeshRenderer baseSmr:
                                    Transform[] newBones = new Transform[baseSmr.bones.Length];
                                    for (int i = 0; i < baseSmr.bones.Length; i++)
                                    {
                                        var bone = baseSmr.bones[i];
                                        Log.Debug($"bone orig {i} = {bone.name}");
                                        for (int j = 0; j < ((SkinnedMeshRenderer)renderer).bones.Length; j++)
                                        {
                                            var bonenew = ((SkinnedMeshRenderer)renderer).bones[j];
                                            if(bone.name != bonenew.name) continue;
                                            newBones[j] = bone;
                                        }
                                    }
                                    
                                    baseSmr.sharedMesh = ((SkinnedMeshRenderer)renderer).sharedMesh;
                                    baseSmr.bones = newBones;
                                    break;
                                case MeshRenderer baseMesh:
                                    baseMesh.GetComponent<MeshFilter>().mesh = renderer.GetComponent<MeshFilter>().mesh;
                                    //baseMesh.gameObject.transform.rotation = renderer.gameObject.transform.rotation;
                                    //baseMesh.gameObject.transform.localPosition = renderer.gameObject.transform.localPosition;
                                    break;
                            }
                        }
                    }
                    
                    skinRenderers.Add(file, args.senderBody);
                    
                    Object.Destroy(gltf.gameObject);
                }
            }
        }
        else
        {
            Debug.Log("Model name was invalid. Possible model names below.");

            foreach (var filePath in Directory.GetFiles(path, "*.*"))
            {
                string file = Path.GetRelativePath(path, filePath);
                if(file.EndsWith(".gltf") || file.EndsWith(".glb"))
                    Debug.Log(file);
            }
        }
    }
    
    private void CreateDict()
    {
        string [] fileEntries = Directory.GetFiles(path, "*.png", SearchOption.AllDirectories);
        foreach (string filePath in fileEntries)
        {
            string file = Path.GetRelativePath(path, filePath.Trim());
            loadedTextures.TryAdd(file, LoadTextureFromFile(filePath, file));
        }
    }
        
    private static Texture2D LoadTextureFromFile(string path, string name)
    {
        if (string.IsNullOrEmpty(path) || !File.Exists(path)) return null;
            
        byte[] bytes = File.ReadAllBytes(path);
        Texture2D texture = new Texture2D(2, 2, TextureFormat.ARGB32, false);
        texture.LoadImage(bytes);
        texture.name = name;
        return texture;
    }
    
    public override void Config(ConfigFile config)
    {
        enabled = config.Bind("kinaToolkit - runtime texture loading",
            "Enable runtime asset loading.",
            true,
            "if true ,.,. lets you load textures and gtlf models from config/kinaToolkit/runtimeAssets");
        Utils.CheckboxConfig(enabled);
    }

    private ConfigEntry<bool> enabled;
}