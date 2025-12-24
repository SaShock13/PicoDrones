using System.Threading.Tasks;
using UnityEngine;

public class AssemblyState : IAppState
{
    public AppState StateId { get;} = AppState.Assembly;

    public Task EnterAsync(StateTransitionContext context)
    {

        Debug.Log($"EnterAsync AssemblyState{this}");
        return Task.CompletedTask;
    }

    public Task ExitAsync()
    {

        Debug.Log($"ExitAsync AssemblyState");
        return Task.CompletedTask;
        
    }

    public void StateInitialize()
    {
        Debug.Log($"Initializing AssemblyState{this}");
    }
}

