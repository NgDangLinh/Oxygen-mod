// Reference stub for Assembly-CSharp-firstpass.dll (used for offline compilation without game installed)
using HarmonyLib;
using UnityEngine;

namespace KMod
{
    public class Mod
    {
    }

    public class UserMod2
    {
        public Mod mod { get; set; }
        public Harmony harmony { get; set; }
        public virtual void OnLoad(Harmony harmony) { }
    }
}

public class LocString
{
    public string text;
    public LocString(string text) { this.text = text; }
    public static implicit operator string(LocString locString)
    {
        return locString != null ? locString.text : null;
    }
    public static implicit operator LocString(string text)
    {
        return new LocString(text);
    }
    public override string ToString()
    {
        return text;
    }
}

public class KMonoBehaviour : MonoBehaviour
{
    protected virtual void OnSpawn() { }
    protected virtual void OnPrefabInit() { }
}
