using System.Diagnostics;
using UnityEngine;

public class BaseBehaviour : MonoBehaviour
{
    protected void LogInfo(string message)
    {
        Logger.LogInfo(this, message);
    }
    protected void LogWarning(string message)
    {
        Logger.LogWarning(this, message);
    }
    protected void LogError(string message)
    {
        Logger.LogError(this, message);
    }
}

public static class Logger
{
    [Conditional("ENABLE_LOGS")]
    public static void LogInfo(MonoBehaviour s, string message)
    {
        UnityEngine.Debug.Log($"{s.name} [{s.gameObject.name}]: {message}");
    }
    [Conditional("ENABLE_LOGS")]
    public static void LogWarning(MonoBehaviour s, object message)
    {
        UnityEngine.Debug.LogWarning($"{s.name} [{s.gameObject.name}]: {message}");
    }

    [Conditional("ENABLE_LOGS")]
    public static void LogError(MonoBehaviour s, object message)
    {
        UnityEngine.Debug.LogError($"{s.name} [{s.gameObject.name}]: {message}");
    }
}