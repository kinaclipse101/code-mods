using System.Collections.Generic;
using BepInEx.Configuration;
using UnityEngine;

namespace SkinToolkit;

public class MatReplacement
{
    public string matPath;
    public string configName;
    public ReplacementHSV baseHSV;
    public Dictionary<int, MatTexture> specificTextureHSVOverrides = [];
    public Dictionary<int, ReplacementHSV> specificColorHSVOverrides = [];
}

public class MatTexture
{
    public ReplacementHSV hsv;
    //this will have filters/etc, .,. 
}