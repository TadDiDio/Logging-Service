using System;
using LoggingService;
using UnityEngine;
using UnityEngine.InputSystem;

public class Test : MonoBehaviour
{
    private void Awake()
    {
        var logger = LoggingFactory.InitializeLogger(true);

        logger.LogLevel = LogType.Log;
    }

    private void Update()
    {
        if (Keyboard.current.digit1Key.wasPressedThisFrame) Debug.Log("I pressed 1");
        if (Keyboard.current.digit2Key.wasPressedThisFrame) Debug.LogWarning("I pressed 2");
        if (Keyboard.current.digit3Key.wasPressedThisFrame) Debug.LogError("I pressed 3");
        if (Keyboard.current.digit4Key.wasPressedThisFrame) Debug.LogException(new ArgumentException());
    }
}