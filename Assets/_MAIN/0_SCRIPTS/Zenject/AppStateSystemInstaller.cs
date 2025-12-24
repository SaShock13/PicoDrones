using UnityEditor;
using UnityEngine;
using Zenject;

public class AppStateSystemInstaller : MonoInstaller
{
    public override void InstallBindings()
    {
        Container.Bind<IApplicationStateService>()
            .To<ApplicationStateService>()
            .AsSingle()
            .NonLazy(); 

        // Регистрация конкретных состояний
        Container.Bind<MainMenuState>().AsSingle();
        Container.Bind<AssemblyState>().AsSingle();
        Container.Bind<FlightState>().AsSingle();
        Container.Bind<ApplicationPauseState>().AsSingle();
        Container.Bind<ErrorState>().AsSingle();

        Debug.Log("[StateServiceInstaller] State service installed");
        Container.BindInitializableExecutionOrder<IApplicationStateService>(-90); 
    }
}