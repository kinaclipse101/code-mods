using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using BepInEx;
using BepInEx.Configuration;
using Newtonsoft.Json;
using RiskOfOptions;
using RiskOfOptions.OptionConfigs;
using RiskOfOptions.Options;
using RoR2;
using SkinToolkit.RecoloredSkins;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Networking;
using Formatting = System.Xml.Formatting;
using Path = System.IO.Path;

namespace SkinToolkit;

public static class Utils
{
    public static void SliderConfig(float min, float max, ConfigEntry<float> config)
    {
        StepSliderConfig stepSliderConfig = new StepSliderConfig
        {
            max = max,
            min = min,
            FormatString = "{0:0}"
        };
        StepSliderOption stepSliderOption = new StepSliderOption(config, stepSliderConfig);
        ModSettingsManager.AddOption(stepSliderOption);
    }

    public static void SliderConfig(int min, int max, ConfigEntry<int> config)
    {
        IntSliderConfig intSliderConfig = new IntSliderConfig
        {
            max = max,
            min = min,
            formatString = "{0:0}"
        };
        IntSliderOption intSliderOption = new IntSliderOption(config, intSliderConfig);
        ModSettingsManager.AddOption(intSliderOption);
    }

    public static void CheckboxConfig(ConfigEntry<bool> config, bool restartRequired = false)
    {
        CheckBoxConfig checkBoxConfig = new CheckBoxConfig();
        checkBoxConfig.restartRequired = restartRequired;
        CheckBoxOption checkBoxOption = new CheckBoxOption(config, checkBoxConfig);
        ModSettingsManager.AddOption(checkBoxOption);
    }

    public static void StringConfig(ConfigEntry<string> config)
    {
        InputFieldConfig inputFieldConfig = new InputFieldConfig();
        StringInputFieldOption stringInputFieldOption = new StringInputFieldOption(config, inputFieldConfig);
        ModSettingsManager.AddOption(stringInputFieldOption);
    }

    public static void KeyboardConfig(ConfigEntry<KeyboardShortcut> config)
    {
        KeyBindConfig keyBindConfig = new KeyBindConfig();
        KeyBindOption keyBindOption = new KeyBindOption(config, keyBindConfig);
        ModSettingsManager.AddOption(keyBindOption);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Color RecolorColor(ReplacementHSV hsv, Color color, bool useValue = true)
    {
        UnityEngine.Color.RGBToHSV(color, out float h, out float s, out float v);
        
        h = (h + hsv.hue / 360f) % 1f;
        if (h < 0f) h += 1f;
        if(useValue)
            v += hsv.value;
        if (hsv.multiplySat)
            s *= hsv.saturation;
        else
            s += hsv.saturation;

        Color newColor = UnityEngine.Color.HSVToRGB(h, s, v);
        newColor.a = color.a;
        return newColor;
    }

    public static RecoloredSkinJson TryGetSkinJson(SkinDef skinDef)
    {
        if (skinDef && RecoloredSkinManager.recoloredSkinDefs.TryGetValue(skinDef, out RecoloredSkinJson recoloredSkinJson))
        {
            return recoloredSkinJson;
        }
        
        return null;
    }

    public static List<Transform> GetObjectsFromPath<Transform>(GameObject parent, string path)
    {
        foreach (var VARIABLE in path.Split("/"))
        {
            
        }

        return null;
    }
    
    public class SkinJsonMats(RecoloredSkinJson skinJson)
    {
        public Dictionary<Material, Material> recoloredMats = [];
        public RecoloredSkinJson skinJson = skinJson;
    }
    
    // public static void RecolorMaterial(ref Material recoloredMat, Material origMat, List<MatTexture> replacementHSV, RecoloredSkinJson recoloredSkinJson, bool dontAdd = false, bool useValue = true)
    // {
    //     foreach (var matReplacement in replacementHSV)
    //     {
    //         RecolorMaterial(ref recoloredMat, origMat, matReplacement, recoloredSkinJson, dontAdd, useValue);
    //     }
    // }
    
    public static void RecolorMaterial(ref Material recoloredMat, Material origMat, ReplacementHSV hsv, RecoloredSkinJson recoloredSkinJson, bool dontAdd = false, bool useValue = true)
    {
        Utils.RecolorMaterial(ref recoloredMat, origMat, new MatReplacement() { baseHSV = hsv }, recoloredSkinJson, dontAdd, useValue);
    }
    
    public static Dictionary<RecoloredSkinJson, SkinJsonMats> recoloredMats = [];
    public static void RecolorMaterial(ref Material recoloredMat, Material origMat, MatReplacement mattest, RecoloredSkinJson recoloredSkinJson, bool dontAdd = false, bool useValue = true, bool adjustValues = true)
    {
        try
        {
            if (!origMat)
            {
                Log.Error("orig mat was null !!");
            }

            if (!recoloredMats.TryGetValue(recoloredSkinJson, out var jsonMats))
            {
                jsonMats = new SkinJsonMats(recoloredSkinJson);
                recoloredMats.Add(recoloredSkinJson, jsonMats);
            }
            
            if (origMat && jsonMats.recoloredMats.ContainsKey(origMat))
            {
                jsonMats.recoloredMats.TryGetValue(origMat, out recoloredMat);
                Log.Debug($"getting cached mat {recoloredMat}");
                return;
            }
            
            Log.Debug($"recoloring mat {origMat.name} on skinjson {recoloredSkinJson.baseSkinBody}");
            Log.Debug($"adjust values ? {adjustValues}");
            
            RecolorTexture(recoloredMat, MainTex, recoloredSkinJson, mattest, dontAdd, useValue, adjustValues);
            RecolorTexture(recoloredMat, EmTex, recoloredSkinJson, mattest, dontAdd, useValue, adjustValues);
            RecolorTexture(recoloredMat, RemapTex, recoloredSkinJson, mattest, dontAdd, useValue, adjustValues);
            RecolorTexture(recoloredMat, FresnelRamp, recoloredSkinJson, mattest, dontAdd, useValue, adjustValues);
            RecolorTexture(recoloredMat, FlowRamp, recoloredSkinJson, mattest, dontAdd, useValue, adjustValues);
            RecolorTexture(recoloredMat, MatCapTexture, recoloredSkinJson, mattest, dontAdd, useValue, adjustValues);
            RecolorTexture(recoloredMat, PrimaryMistTexture, recoloredSkinJson, mattest, dontAdd, useValue, adjustValues);
            RecolorTexture(recoloredMat, SecondaryMistTexture, recoloredSkinJson, mattest, dontAdd, useValue, adjustValues);
            RecolorTexture(recoloredMat, CausticsTextureA, recoloredSkinJson, mattest, dontAdd, useValue, adjustValues);
            RecolorTexture(recoloredMat, CausticsTextureB, recoloredSkinJson, mattest, dontAdd, useValue, adjustValues);
            RecolorTexture(recoloredMat, PrintRamp, recoloredSkinJson, mattest, dontAdd, useValue, adjustValues);
        
            TryRecolorColor(recoloredMat, Color, recoloredSkinJson, mattest, useValue);
            TryRecolorColor(recoloredMat, EmColor, recoloredSkinJson, mattest, useValue);
            TryRecolorColor(recoloredMat, TintColor, recoloredSkinJson, mattest, useValue);
            TryRecolorColor(recoloredMat, WireframeColor, recoloredSkinJson, mattest, useValue);
            TryRecolorColor(recoloredMat, VertColor, recoloredSkinJson, mattest, useValue);
            TryRecolorColor(recoloredMat, MainColor, recoloredSkinJson, mattest, useValue);
            TryRecolorColor(recoloredMat, GlowColor, recoloredSkinJson, mattest, useValue);
            TryRecolorColor(recoloredMat, MatCapColor, recoloredSkinJson, mattest, useValue);
            TryRecolorColor(recoloredMat, PrimaryColor, recoloredSkinJson, mattest, useValue);
            TryRecolorColor(recoloredMat, SecondaryColor, recoloredSkinJson, mattest, useValue);
            TryRecolorColor(recoloredMat, CausticsColor, recoloredSkinJson, mattest, useValue);
            TryRecolorColor(recoloredMat, FresnelColor, recoloredSkinJson, mattest, useValue);
            TryRecolorColor(recoloredMat, InnerGlowColor, recoloredSkinJson, mattest, useValue);
            TryRecolorColor(recoloredMat, FlashColor, recoloredSkinJson, mattest, useValue);
            
            jsonMats.recoloredMats.Add(origMat, recoloredMat);
        }
        catch (Exception e)
        {
            Log.Error("error while recoloring recoloredMat !!");
            Log.Error(e);
        }
    }

    private static async Task RecolorTexture(Material mat, int nameID, RecoloredSkinJson skinJson, MatReplacement mattest, bool dontAdd, bool useValue = true, bool adjustValues = true)
    {
        if (!mat.HasTexture(nameID) || !mat.GetTexture(nameID)) return;
        Texture2D texture = mat.GetTexture(nameID) as Texture2D;
        
        if (!mattest.specificTextureHSVOverrides.TryGetValue(nameID, out var matTextureHSV))
        {
            matTextureHSV = new MatTexture() { hsv = skinJson.hsv };
            if (adjustValues)
            {
                matTextureHSV.hsv.hue /= 10000f;
                matTextureHSV.hsv.value /= 10000f;
            }
            mattest.specificTextureHSVOverrides.Add(nameID, matTextureHSV);
        }
        
        mat.SetTexture(nameID, await hsvModifyTexture(texture, skinJson, matTextureHSV.hsv, dontAdd, useValue));
    }
    
    private static void TryRecolorColor(Material mat, int nameID, RecoloredSkinJson skinJson, MatReplacement mattest, bool useValue = true)
    {
        if (!mat.HasColor(nameID)) return;
        
        if (!mattest.specificColorHSVOverrides.TryGetValue(nameID, out var matTextureHSV))
        {
            matTextureHSV = skinJson.hsv;
            mattest.specificColorHSVOverrides.Add(nameID, skinJson.hsv);
        }
        
        mat.SetColor(nameID, RecolorColor(matTextureHSV, mat.GetColor(nameID), useValue));
    }

    public static string bwTexturesSaved = Path.Combine(Path.GetDirectoryName(Paths.BepInExConfigPath)!, "skintextures", "bwTextures.json");
    public static List<string> bwTextures = [];
    public static async Task<Texture2D> hsvModifyTexture(Texture2D texture, RecoloredSkinJson skinJson, ReplacementHSV replacementHSV, bool dontExport = false, bool useValue = true)
    {
        string textureFileName = $"{texture.name}_RecolorH{skinJson.hsv.hue}S{skinJson.hsv.saturation}V{skinJson.hsv.value}_{skinJson.baseSkinBody}.png";
        string texturePath = Path.Combine(RecoloredSkinManager.textureDirs, textureFileName);
        Texture2D returnTexture;
        
        if (bwTextures.Count == 0 && File.Exists(bwTexturesSaved))
        {
            bwTextures = JsonConvert.DeserializeObject<List<string>>(await File.ReadAllTextAsync(bwTexturesSaved));
        }

        if (bwTextures.Contains(texture.name))
        {
            textureFileName = $"{texture.name}_Recolor_BW.png";
            texturePath = Path.Combine(RecoloredSkinManager.textureDirs, textureFileName);
            return texture;
        }
        
        if (File.Exists(texturePath))
        {
            if (!RecoloredSkinManager.loadedSkinTextures.TryGetValue(texturePath, out returnTexture))
            {
                Log.Warning($"{textureFileName} wasnt in cache");    
                byte[] bytes = await File.ReadAllBytesAsync(texturePath);
                returnTexture = new Texture2D(2, 2);
                returnTexture.LoadImage(bytes);
                RecoloredSkinManager.loadedSkinTextures.TryAdd(texturePath, returnTexture);
            }
        }
        else
        {
            //create recolored texture if it doesnt exist .,,.
            returnTexture = makeReadable(texture);
            Color[] texPixels = returnTexture.GetPixels(0, 0, returnTexture.width, returnTexture.height);

            bool isBW = true;
            for (int i = 0; i < texPixels.Length; i++)
            {
                if (isBW)
                {
                    if (Math.Abs(texPixels[i].r - texPixels[i].g) > 0.1 || Math.Abs(texPixels[i].r - texPixels[i].b) > 0.1 || Math.Abs(texPixels[i].b - texPixels[i].g) > 0.1)
                    {
                        isBW = false;
                    }
                }
                
                Color pixelColor = texPixels[i];
                Color newColor = RecolorColor(new ReplacementHSV()
                {
                    hue = replacementHSV.hue,
                    saturation = replacementHSV.saturation,
                    value = replacementHSV.value,
                    multiplySat = replacementHSV.multiplySat,
                }, pixelColor, useValue);
                texPixels[i] = newColor;
            }
    
            if(isBW)
                returnTexture.SetPixels(returnTexture.GetPixels(0, 0, returnTexture.width, returnTexture.height));
            else
                returnTexture.SetPixels(texPixels);
            
            returnTexture.Apply();

            if (!dontExport)
            {
                if (isBW)
                {
                    textureFileName = $"{texture.name}_Recolor_BW.png";
                    texturePath = Path.Combine(RecoloredSkinManager.textureDirs, textureFileName);
                    bwTextures.Add(texture.name);
                    Log.Debug($"{textureFileName} bw texture was created");
                    await File.WriteAllTextAsync(bwTexturesSaved, JsonConvert.SerializeObject(bwTextures, (Newtonsoft.Json.Formatting)Formatting.Indented));
                }
                
                Log.Debug($"created return texture !!! {texture.name} {dontExport}"); 
                await File.WriteAllBytesAsync(texturePath, returnTexture.EncodeToPNG());
            }
        }
        
        returnTexture.name = textureFileName;
        returnTexture.anisoLevel = texture.anisoLevel;
        returnTexture.filterMode = texture.filterMode;
        returnTexture.wrapMode = texture.wrapMode;
        returnTexture.wrapModeU = texture.wrapModeU;
        returnTexture.wrapModeV = texture.wrapModeV;
        returnTexture.wrapModeW = texture.wrapModeW;
        
        return returnTexture;
    }
    
    //unity is a fuck ,.. readable textur ebypass .,,.
    public static Texture2D makeReadable(Texture texture)
    {
        var tmp = RenderTexture.GetTemporary(texture.width, texture.height, 32);
        tmp.name = "Whatever";
        tmp.enableRandomWrite = true;
        tmp.Create();
            
        // Create a temporary RenderTexture of the same size as the texture
        // RenderTexture tmp = RenderTexture.GetTemporary(
        //     texture.width,
        //     texture.height,
        //     0,
        //     RenderTextureFormat.Default,
        //     RenderTextureReadWrite.Linear);

        // Blit the pixels on texture to the RenderTexture
        UnityEngine.Graphics.Blit(texture, tmp);
        // Backup the currently set RenderTexture
        RenderTexture previous = RenderTexture.active;
        // Set the current RenderTexture to the temporary one we created
        RenderTexture.active = tmp;
        // Create a new readable Texture2D to copy the pixels to it
        Texture2D myTexture2D = new Texture2D(texture.width, texture.height);
        // Copy the pixels from the RenderTexture to the new Texture
        myTexture2D.ReadPixels(new Rect(0, 0, tmp.width, tmp.height), 0, 0);
        myTexture2D.Apply();
        // Reset the active RenderTexture
        RenderTexture.active = previous;
        // Release the temporary RenderTexture
        RenderTexture.ReleaseTemporary(tmp);

        return myTexture2D;
    }

    public static StringBuilder GetTransformPath(GameObject body, GameObject child)
    {
        StringBuilder transformPath = new StringBuilder();
        transformPath.Append(child.transform.name);
        Transform pathFinder = child.transform.parent; // hehe ./.p athfinder ,.., 
                    
        while (pathFinder != body.transform)
        {
            if (!pathFinder) break;
            
            transformPath.Insert(0, "/");
            transformPath.Insert(0, pathFinder.name);
            pathFinder = pathFinder.parent;
        }
                    
        return transformPath;
    }

    public static ModelSkinController GetModelLocator(GameObject characterbody)
    {
        //stolen from keb skin builder script ,.,.
        if (!characterbody)
        {
            Log.Warning($"failed to get model locator from null ,.,.");
            return null;
        }

        var modelLocator = characterbody.GetComponent<ModelLocator>();
        if (!modelLocator)
        {
            Log.Warning($"failed to get model skin controller since couldnts find model locator on {characterbody.name},.,,. ");
            return null;
        }

        var mdl = modelLocator.modelTransform.gameObject;
        var skinController = mdl ? mdl.GetComponent<ModelSkinController>() : null;
        if (!skinController)
        {
            Log.Warning($"failed to get model skin controlelr since couldnts find model skin controller components on {characterbody.name} ,.,..");
            return null;
        }

        return skinController;
    }

    private static Dictionary<string, GameObject> escToObj = [];
    public static async Task<GameObject> TryGetPrefabFromESC(string configType, string fieldName)
    {
        StringBuilder builder = new StringBuilder();
        builder.Append(configType);
        builder.Append(fieldName);

        if (escToObj.TryGetValue(builder.ToString(), out GameObject obj))
        {
            Log.Debug("found prefab in cache !!");
            return obj;
        }
        
        if (!RecoloredSkinManager.escDict.TryGetValue(configType, out var targetEsc))
        {
            foreach (var esc in RoR2.ContentManagement.ContentManager.entityStateConfigurations)
            {
                if (esc.targetType.assemblyQualifiedName != configType) continue;
                targetEsc = esc;
                break;
            }
        }
        if (!targetEsc)
        {
            Log.Warning($"couldnt find esc for {configType}");
            return null;
        }

        GameObject prefab = null;
        foreach (var field in targetEsc.serializedFieldsCollection.serializedFields)
        {
            if(field.fieldName != fieldName) continue;
            prefab = field.fieldValue.objectValue as GameObject;
            if (!prefab)
                prefab = await Addressables.LoadAssetAsync<GameObject>(field.fieldValue.stringValue).Task;
                
            break;
        }
        if (!prefab)
        {
            Log.Warning($"couldnt find GameObject for {fieldName}");
            return null;
        }
        
        escToObj.TryAdd(builder.ToString(), prefab);

        return prefab;
    }
    
    private static readonly int MainTex = Shader.PropertyToID("_MainTex");
    private static readonly int RemapTex = Shader.PropertyToID("_RemapTex");
    private static readonly int EmTex = Shader.PropertyToID("_EmTex");
    private static readonly int FresnelRamp = Shader.PropertyToID("_FresnelRamp");
    private static readonly int EmColor = Shader.PropertyToID("_EmColor");
    private static readonly int Color = Shader.PropertyToID("_Color");
    private static readonly int TintColor = Shader.PropertyToID("_TintColor");
    private static readonly int WireframeColor = Shader.PropertyToID("WireframeColor");
    private static readonly int VertColor = Shader.PropertyToID("_VertColor");

    private static readonly int MatCapTexture = Shader.PropertyToID("_MatCapTexture");
    private static readonly int PrimaryMistTexture = Shader.PropertyToID("_PrimaryMistTexture");
    private static readonly int SecondaryMistTexture = Shader.PropertyToID("_SecondaryMistTexture");
    private static readonly int SliceAlphaTex = Shader.PropertyToID("_SliceAlphaTex");
    private static readonly int CausticsTextureA = Shader.PropertyToID("_CausticsTextureA");
    private static readonly int CausticsTextureB = Shader.PropertyToID("_CausticsTextureB");
    private static readonly int PrintRamp = Shader.PropertyToID("_PrintRamp");
    private static readonly int FlowRamp = Shader.PropertyToID("_FlowHeightRamp");
    
    private static readonly int MainColor = Shader.PropertyToID("_MainColor");
    private static readonly int GlowColor = Shader.PropertyToID("_GlowColor");
    private static readonly int MatCapColor = Shader.PropertyToID("_MatCapColor");
    private static readonly int PrimaryColor = Shader.PropertyToID("_PrimaryColor");
    private static readonly int SecondaryColor = Shader.PropertyToID("_SecondaryColor");
    private static readonly int CausticsColor = Shader.PropertyToID("_CausticsColor");
    private static readonly int FresnelColor = Shader.PropertyToID("_FresnelColor");
    private static readonly int InnerGlowColor = Shader.PropertyToID("_InnerGlowColor");
    private static readonly int FlashColor = Shader.PropertyToID("_FlashColor");

    public static Dictionary<int, string> shaderIDToHuman = [];
    private static bool createdDict = false;
    public static string GetIdHumanName(int id)
    {
        if (!createdDict)
        {
            shaderIDToHuman.TryAdd(MainTex, "MainTex");
            shaderIDToHuman.TryAdd(RemapTex, "RemapTex");
            shaderIDToHuman.TryAdd(EmTex, "EmTex");
            shaderIDToHuman.TryAdd(FresnelRamp, "FresnelRamp");
            shaderIDToHuman.TryAdd(EmColor, "EmColor");
            shaderIDToHuman.TryAdd(Color, "Color");
            shaderIDToHuman.TryAdd(TintColor, "TintColor");
            shaderIDToHuman.TryAdd(WireframeColor, "WireframeColor");
            shaderIDToHuman.TryAdd(VertColor, "VertColor");
            shaderIDToHuman.TryAdd(MatCapTexture, "MatCapTexture");
            shaderIDToHuman.TryAdd(PrimaryMistTexture, "PrimaryMistTexture");
            shaderIDToHuman.TryAdd(SecondaryMistTexture, "SecondaryMistTexture");
            shaderIDToHuman.TryAdd(CausticsTextureA, "CausticsTextureA");
            shaderIDToHuman.TryAdd(CausticsTextureB, "CausticsTextureB");
            shaderIDToHuman.TryAdd(PrintRamp, "PrintRamp");
            shaderIDToHuman.TryAdd(FlowRamp, "FlowRamp");
            shaderIDToHuman.TryAdd(MainColor, "MainColor");
            shaderIDToHuman.TryAdd(GlowColor, "GlowColor");
            shaderIDToHuman.TryAdd(MatCapColor, "MatCapColor");
            shaderIDToHuman.TryAdd(PrimaryColor, "PrimaryColor");
            shaderIDToHuman.TryAdd(SecondaryColor, "SecondaryColor");
            shaderIDToHuman.TryAdd(CausticsColor, "CausticsColor");
            shaderIDToHuman.TryAdd(FresnelColor, "FresnelColor");
            shaderIDToHuman.TryAdd(InnerGlowColor, "InnerGlowColor");
            shaderIDToHuman.TryAdd(FlashColor, "FlashColor");
            createdDict = true;
        }

        return shaderIDToHuman.GetValueOrDefault(id, "invalid");
    }
}