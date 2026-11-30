// Reference stub for UnityEngine.CoreModule.dll (used for offline compilation without game installed)
namespace UnityEngine
{
    public class Object
    {
        public string name { get; set; }
    }

    public class Component : Object
    {
        public GameObject gameObject { get; private set; }
        public T GetComponent<T>() where T : class { return default(T); }
    }

    public class Behaviour : Component
    {
        public bool enabled { get; set; }
    }

    public class MonoBehaviour : Behaviour
    {
    }

    public sealed class GameObject : Object
    {
        public T GetComponent<T>() where T : class { return default(T); }
        public T AddComponent<T>() where T : class { return default(T); }
    }

    public static class Debug
    {
        public static void Log(object message) { }
        public static void LogWarning(object message) { }
        public static void LogError(object message) { }
    }
}
