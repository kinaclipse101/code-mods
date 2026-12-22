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
                        foreach (var kvp in loadedModels)
                        {
                            if (!kvp.Value)
                            {
                                removeKeys.Add(kvp.Key);
                            }
                        }
                        foreach (var key in removeKeys)
                        {
                            loadedModels.Remove(key);
                        }
                        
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