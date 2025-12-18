using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace LoggingService
{
    public class InterceptLogger : ILogHandler
    {
        public LogType LogLevel { get; set; } = LogType.Log;
        
        private ILogHandler _unityHandler;
        
        private List<ILogHandler> _sinks = new();
        
        public InterceptLogger(ILogHandler unityHandler)
        {
            _unityHandler = unityHandler;
        }

        /// <summary>
        /// Enables this override logger.
        /// </summary>
        public void Enable()
        {
            Debug.unityLogger.logHandler = this;
        }

        /// <summary>
        /// Reverts logging to Unity defaults.
        /// </summary>
        public void Disable()
        {
            Debug.unityLogger.logHandler = _unityHandler;
        }

        /// <summary>
        /// Adds a custom log sink.
        /// </summary>
        /// <param name="sink">The sink to log to.</param>
        public void AddHandler(ILogHandler sink)
        {
            _sinks.Add(sink);
        }
        
        /// <summary>
        /// Removes a custom log sink.
        /// </summary>
        /// <param name="sink">The sink to stop logging to.</param>
        public void RemoveHandler(ILogHandler sink)
        {
            _sinks.Remove(sink);
        }
        
        public void LogFormat(LogType logType, Object context, string format, params object[] args)
        {
            if (logType > LogLevel || (LogLevel is LogType.Exception && logType is not LogType.Exception)) return;
            
            foreach (var sink in _sinks) sink?.LogFormat(logType, context, format, args);
        }

        public void LogException(Exception exception, Object context)
        {
            foreach (var sink in _sinks) sink?.LogException(exception, context);
        }
    }
}