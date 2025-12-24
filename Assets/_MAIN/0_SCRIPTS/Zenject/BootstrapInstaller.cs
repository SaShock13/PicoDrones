using UnityEngine;
using Zenject;

public class BootstrapInstaller : MonoInstaller
{
    public override void InstallBindings()
    {
        Container.BindInterfacesAndSelfTo<Bootstrap>()
         .AsSingle().NonLazy();
        Container.BindInitializableExecutionOrder<Bootstrap>(-1000);
        Debug.Log("[BootstrapInstaller] Bootstrap installed");
    }
}