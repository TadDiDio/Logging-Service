# Logging Service

The **Logging Service** provides a simple unified log interceptor. All calls to Debug.LogX() are rerouted through a central location and can be formatted, culled, etc.

---

## Installation (Unity UPM)

In package manager use install by git url and paste the following:
```bash
https://github.com/TadDiDio/Logging-Service.git?path=Packages/com.radtad2.loggingservice#1.0.0
```

---

## Quick Start
In your bootstrapper, initialize the logging system by calling `LoggingFactory.InitializeLogger(bool keepUnityLogging)`. This will return the logger for further configuration. You can use the `AddHandler()` and `RemoveHandler()` methods to add or remove loggers based on your configuration. You can also enable or disable the system (which restores Unity's default logging) by calling `Enable()` and `Disable()`. 

To create a new logger, inherit from Unity's `ILogHandler` interface. You may then call `AddHandler()` and pass in your custom logger.

With this setup, you may now simply call `Debug.Log()` or `print()` in `MonoBehaviours` to log through the logging system.