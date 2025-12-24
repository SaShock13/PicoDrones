using System;
using UnityEngine;

public class RequestPreloadSceneEvent : IAppEvent
{
    public string EventId { get; set; } = "RequestSceneChangeEvent";

    public DateTime Timestamp { get ; set; } = DateTime.Now;

    public string TargetSceneName { get; set; }
}
