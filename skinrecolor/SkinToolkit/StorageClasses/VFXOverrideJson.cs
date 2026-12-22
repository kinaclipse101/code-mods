using System;
using System.Collections.Generic;
using BepInEx.Configuration;

namespace SkinToolkit;

public class VFXOverrideJson : JsonBase
{
    public bool Equals(VFXOverrideJson other)
    {
        if (guid == other.guid && guid != null && other.guid != null)
            return true;
        
        return (guid == other.guid || other.guid == null) && 
               configurationType == other.configurationType &&
               fieldName == other.fieldName && 
               Equals(subPrefabs, other.subPrefabs) &&
               Equals(typesAndPaths, other.typesAndPaths);
    }
}