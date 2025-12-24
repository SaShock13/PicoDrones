using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

public class InputActionAssetInstaller : MonoInstaller
{
    [SerializeField] private InputActionAsset _inputActions;

    public override void InstallBindings()
    {
        if (_inputActions == null)
        {
            Debug.LogError("InputActions asset is not assigned!");
            return;
        }


        // Простая регистрация по типу (без Id)
        Container.Bind<InputActionAsset>()
            .FromInstance(_inputActions)
            .AsSingle()
            .NonLazy();

       

        Debug.Log($"[InputInstaller] Registered InputActionAsset: {_inputActions.name}");
    }
}