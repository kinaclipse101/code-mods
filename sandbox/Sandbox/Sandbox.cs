using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using BepInEx;
using BepInEx.Bootstrap;
using R2API;
using Sandbox.Bases;
using UnityEngine;

namespace Sandbox
{
    [BepInDependency("iDeathHD.UnityHotReload", BepInDependency.DependencyFlags.SoftDependency)]
    [BepInPlugin(PluginGUID, PluginName, PluginVersion)]
    public class Sandbox : BaseUnityPlugin
    {
        private const string PluginGUID = PluginAuthor + "." + PluginName;
        private const string PluginAuthor = "kina";
        private const string PluginName = "Sandbox";
        private const string PluginVersion = "1.0.0";

        private static bool UHRInstalled => Chainloader.PluginInfos.ContainsKey("iDeathHD.UnityHotReload");
        
        public void Awake()
        {
            Log.Init(Logger);
            
            IEnumerable<Type> itemTypes = Assembly.GetExecutingAssembly().GetTypes().Where(type => !type.IsAbstract && type.IsSubclassOf(typeof(ItemBase)));
            foreach (Type itemType in itemTypes)
            {
                ItemBase item = (ItemBase)Activator.CreateInstance(itemType);
                item.Init(Config);
            }
            
            IEnumerable<Type> equipTypes = Assembly.GetExecutingAssembly().GetTypes().Where(type => !type.IsAbstract && type.IsSubclassOf(typeof(EquipmentBase)));
            foreach (Type itemType in equipTypes)
            {
                EquipmentBase equipment = (EquipmentBase)Activator.CreateInstance(itemType);
                equipment.Init(Config);
            }
        }
        
        private void Update()
        {
#if DEBUG
            if (Input.GetKeyUp(KeyCode.F3))
            {
                if (UHRInstalled)
                {
                    Log.Debug(nameof(Sandbox) + ".dll");
                    UHRSupport.hotReload(typeof(Sandbox).Assembly, System.IO.Path.Combine(System.IO.Path.GetDirectoryName(Info.Location)!, nameof(Sandbox) + ".dll"));
                }
                else
                {
                    Log.Debug("couldnt finds unity hot reload !!");
                }
            }
#endif  
        }
    }
}
