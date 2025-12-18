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
            _unityHandler.LogFormat(logType, context, format, args);
        }

        public void LogException(Exception exception, Object context)
        {
            _unityHandler.LogException(exception, context);
        }
    }
}