using UnityEngine;
using Zenject;

public class SceneLoaderInstaller : MonoInstaller
{
    public override void InstallBindings()
    {
        Container.Bind<ISceneLoader>()
           .To<SceneLoader>()
           .AsSingle()
           .NonLazy();

        Debug.Log("[SceneLoaderInstaller] ISceneLoader installed");
    }
}