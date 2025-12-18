using UnityEngine;

namespace LoggingService
{
    /// <summary>
    /// Creates the logging system.
    /// </summary>
    public static class LoggingFactory
    {
        /// <summary>
        /// Initializes and returns a logger for further configuration.
        /// </summary>
        /// <param name="keepUnityLogging">Whether to keep logging to the console or not. If not, you can format your own logs.</param>
        public static InterceptLogger InitializeLogger(bool keepUnityLogging)
        {
            var unityLogger = Debug.unityLogger.logHandler;
            var logger = new InterceptLogger(unityLogger);

            if (keepUnityLogging)
            {
                logger.AddLogSink(new UnityLogger(unityLogger));    
            }
            
            logger.Enable();
            return logger;
        }
    }
}