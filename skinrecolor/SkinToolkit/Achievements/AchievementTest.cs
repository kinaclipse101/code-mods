using System.Collections;
using System.Collections.Generic;
using On.RoR2;
using AchievementDef = RoR2.AchievementDef;

namespace SkinToolkit.Achievements;

public class AchievementTest
{
    public static void SetupJsonAchievements()
    {
        On.RoR2.AchievementManager.CollectAchievementDefs += AchievementManagerOnCollectAchievementDefs;
    }

    private static IEnumerator AchievementManagerOnCollectAchievementDefs(AchievementManager.orig_CollectAchievementDefs orig, Dictionary<string, AchievementDef> map)
    {
        yield return orig(map);
        
        Log.Debug("running achievement manager colelcti !!");
        foreach (var kvp in map)
        {
            Log.Debug($"key {kvp.Key} value {kvp.Value}");
        }
    }
}