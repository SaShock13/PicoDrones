using UnityEngine;
using Zenject;

public class SceneInstaller : MonoInstaller
{

    [SerializeField] private MaterialList availableMaterials ;
    [SerializeField] private UndoHandler undoHandler ;
    [SerializeField] private ChangeToFlyMode changeToFlyMode ;
    [SerializeField] private DynamicGraphicOptimizer renderScaler ;
    [SerializeField] private Selector selector ;



    public override void InstallBindings()
    {
        Container.Bind<UndoHandler>().FromInstance(undoHandler).AsSingle().NonLazy();
        Container.Bind<ChangeToFlyMode>().FromInstance(changeToFlyMode).AsSingle().NonLazy();
        //Container.Bind<Cancelator>().FromInstance(cancelLastAction);
        Container.BindInstance(availableMaterials)
                 .AsSingle()
                 .NonLazy();
        Container.Bind<DynamicGraphicOptimizer>().FromInstance(renderScaler).AsSingle().NonLazy();
        Container.Bind<Selector>().FromInstance(selector).AsSingle().NonLazy();


    }
}