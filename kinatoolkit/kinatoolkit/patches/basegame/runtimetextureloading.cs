using System;
using System.Collections.Generic;
using System.IO;
using BepInEx;
using BepInEx.Bootstrap;
using BepInEx.Configuration;
using RoR2;
using UnityEngine;
using Path = System.IO.Path;

namespace kinatoolkit.patches.basegame;

public class runtimetextureloading : PatchBase<runtimetextureloading>
{
    private string path;
    private Dictionary<string, Texture2D> loadedTextures = [];
    private List<string> changedFiles = [];
    private List<string> deletedFiles = [];
    private FileSystemWatcher watcher;
    
    public override void Init()
    {
        if (!enabled.Value) return;
        
        path = Path.Combine(Paths.ConfigPath, "kinaToolkit", "runtimeTextures");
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
                    
                if (loadedTextures.TryGetValue(file, out Texture2D texture))
                {
                    byte[] bytes = File.ReadAllBytes(filePath);
                    texture.LoadImage(bytes);
                }
                else
                {
                    loadedTextures.TryAdd(file, LoadTextureFromFile(filePath, file));
                }
            }
                
            changedFiles.Clear();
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
            "Load textures from kinaToolkit/runtimeTextures in your config folder.",
            true,
            "");
        Utils.CheckboxConfig(enabled);
    }

    private ConfigEntry<bool> enabled;
}