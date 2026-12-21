using BepInEx.Configuration;
using R2API;
using RoR2;
using RoR2.ContentManagement;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace kinatoolkit.patches.basegame;

public class testscene2 : PatchBase<testscene2>
{
    private SceneDef testsceneDef;
    
    public override void Init()
    {
        applyHooks();
    }

    private void applyHooks()
    {
        if (enabled.Value)
        {
            Log.Debug("adding test scene def !!");
            AssetReferenceT<SceneDef> sceneDef = new AssetReferenceT<SceneDef>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Junk_testscene.testscene_asset);
            AssetAsyncReferenceManager<SceneDef>.LoadAsset(sceneDef).Completed += (x) =>
            {
                testsceneDef = x.Result;
                StageRegistration.AddSceneDef(testsceneDef, kinatoolkit.instance.Info);
                
                CreateSceneDef("solutionalhauntOriginal", RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC3_solutionalhaunt.solutionalhauntOriginal_unity);
                CreateSceneDef("slice2", RoR2BepInExPack.GameAssetPathsBetter.RoR2_Junk_slice2.slice2_unity);
                CreateSceneDef("slice1", RoR2BepInExPack.GameAssetPathsBetter.RoR2_Junk_slice1.slice1_unity);
                CreateSceneDef("stage1", RoR2BepInExPack.GameAssetPathsBetter.RoR2_Junk_stage1.stage1_unity);
                CreateSceneDef("val", RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC3_ironalluvium2.val_unity);
                CreateSceneDef("space", RoR2BepInExPack.GameAssetPathsBetter.RoR2_Junk_space.space_unity);
            };
        }
        else
        {
        }
    }

    private static void CreateSceneDef(string name, string guid)
    {
        SceneDef sceneDef2 = ScriptableObject.CreateInstance<SceneDef>();
        sceneDef2.cachedName = name;
        sceneDef2.nameToken = name;
        sceneDef2.stageOrder = 9999;
        sceneDef2.sceneType = SceneType.Intermission;
        sceneDef2.shouldIncludeInLogbook = false;
        sceneDef2.validForRandomSelection = false;
        sceneDef2.suppressPlayerEntry = false;
        sceneDef2.sceneAddress = new AssetReferenceScene(guid)
        {
            m_AssetGUID = guid
        };
        StageRegistration.AddSceneDef(sceneDef2, kinatoolkit.instance.Info);
    }

    public override void Config(ConfigFile config)
    {
        enabled = config.Bind("kinaToolkit - testscene",
            "Bring back testscene.",
            true,
            "");
        Utils.CheckboxConfig(enabled);
        enabled.SettingChanged += (_, _) => { applyHooks(); };
    }

    private ConfigEntry<bool> enabled;
}