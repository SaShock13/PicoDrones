using System;
using UnityEngine;

public class RequestActivatePreloadedSceneEvent : IAppEvent
{
    public string EventId { get; set; } = "RequestSceneChangeEvent";

    public DateTime Timestamp { get; set; } = DateTime.Now;
}
