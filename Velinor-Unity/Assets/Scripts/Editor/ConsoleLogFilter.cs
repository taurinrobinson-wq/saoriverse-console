using UnityEngine;
using UnityEditor;
using System.Reflection;

namespace Velinor.Editor
{
    /// <summary>
    /// Swaps the Unity log handler to filter out annoying internal package warnings
    /// like the AssetManager SerializeReference messages.
    /// </summary>
    [InitializeOnLoad]
    public class ConsoleLogFilter : ILogHandler
    {
        private static readonly ConsoleLogFilter Instance = new ConsoleLogFilter();
        private readonly ILogHandler originalHandler;

        static ConsoleLogFilter()
        {
            // The static constructor runs on load and after every recompile
            Debug.unityLogger.logHandler = Instance;
        }

        private ConsoleLogFilter()
        {
            originalHandler = Debug.unityLogger.logHandler;
        }

        public void LogFormat(LogType logType, Object context, string format, params object[] args)
        {
            if (ShouldSuppress(format, args)) return;
            originalHandler.LogFormat(logType, context, format, args);
        }

        public void LogException(System.Exception exception, Object context)
        {
            originalHandler.LogException(exception, context);
        }

        private bool ShouldSuppress(string format, object[] args)
        {
            // We only suppress warnings
            string message = string.Format(format, args);

            // Suppress the AssetManager SerializeReference warnings
            if (message.Contains("being serialized by [SerializeReference]") && 
                message.Contains("Unity.AssetManager"))
            {
                return true;
            }

            return false;
        }
    }
}
