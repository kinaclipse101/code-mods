using System.Collections.Generic;
using BepInEx.Configuration;
using UnityEngine;

namespace SkinRecolor;

public class MatReplacement
{
    public string matPath;
    public string configName;
    public ReplacementHSV baseHSV;
    public List<MatTexture> specificHSVs;
}

public class MatTexture
{
    public string texName;
    public ReplacementHSV hue;
}