// Reference stub for Assembly-CSharp-firstpass.dll (used for offline compilation without game installed)
using UnityEngine;

public static class Strings
{
    public static void Add(params string[] value) { }
    public static string Get(string key) { return key; }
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
