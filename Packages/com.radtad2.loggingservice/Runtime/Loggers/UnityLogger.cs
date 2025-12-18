using System;
using UnityEngine;
using Object = UnityEngine.Object;

namespace LoggingService
{
    public class UnityLogger : ILogHandler
    {
        private ILogHandler _unityHandler;

        public UnityLogger(ILogHandler unityHandler)
        {
            _unityHandler = unityHandler;            
        }
        
        public void LogFormat(LogType logType, Object context, string format, params object[] args)
        {
            string header = logType switch
            {
                LogType.Error     => "ERROR",
                LogType.Assert    => "ASSERT",
                LogType.Warning   => "WARN",
                LogType.Log       => "INFO",
                LogType.Exception => "EXCEPT",
                _                 => throw new ArgumentOutOfRangeException(nameof(logType), logType, null)
            };
                
            _unityHandler.LogFormat(logType, context, $"[{header}] {format}", args);
        }

        public void LogException(Exception exception, Object context)
        {
            _unityHandler.LogException(exception, context);
        }
    }
}