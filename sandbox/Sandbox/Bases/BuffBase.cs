using System;
using BepInEx.Configuration;
using R2API;
using RoR2;
using UnityEngine;

namespace Sandbox.Bases
{
    public abstract class BuffBase<T> : BuffBase where T : BuffBase<T>
    {
        //This, which you will see on all the -base classes, will allow both you and other modders to enter through any class with this to access internal fields/properties/etc as if they were a member inheriting this -Base too from this class.
        public static T instance { get; private set; }

        public BuffBase()
        {
            if (instance != null) throw new InvalidOperationException("Singleton class \"" + typeof(T).Name + "\" inheriting BuffBase was instantiated twice");
            instance = this as T;
        }
    }
    public abstract class BuffBase
    {
        public abstract BuffDef BuffDef{ get; }
        
        public string BuffName;
        
        public abstract void Init(ConfigFile config);

        public virtual void CreateConfig(ConfigFile config) { }

        protected virtual void CreateLang()
        {
            //LanguageAPI.Add("BUFF_" + BuffLangTokenName + "_NAME", BuffName);
            //LanguageAPI.Add("Buff_" + BuffLangTokenName + "_DESCRIPTION", BuffDesc);
        }


        protected void CreateBuff()
        {
            try
            {
                ContentAddition.AddBuffDef(BuffDef);
                BuffName = Language.GetString(BuffDef.name);
                if (BuffName == "")
                {
                    BuffName = BuffDef.name;
                }
                Log.Debug(BuffName);
                Hooks();
            } catch (Exception e)
            {
                Debug.LogError($"Failed to create buff with error: {e}");
                return;
            }
        }
        
        public int GetCount(CharacterBody body)
        {
            return !body ? 0 : body.GetBuffCount(BuffDef);
        }

        public int GetCount(CharacterMaster master)
        {
            if (!master) { return 0; }
            if (!master.GetComponent<CharacterBody>()) { return 0; }

            return master.GetComponent<CharacterBody>().GetBuffCount(BuffDef);
        }
        
        public bool HasBuff(CharacterBody body)
        {
            if (!body) { return false; }

            return body.GetComponent<CharacterBody>().GetBuffCount(BuffDef) > 0;
        }

        public bool HasBuff(CharacterMaster master)
        {
            if (!master) { return false; }
            if (!master.GetComponent<CharacterBody>()) { return false; }

            return master.GetComponent<CharacterBody>().GetBuffCount(BuffDef) > 0;
        }

        public virtual void Hooks() { }
        
    }
}
