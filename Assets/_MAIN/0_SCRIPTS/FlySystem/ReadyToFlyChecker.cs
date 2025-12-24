using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class ReadyToFlyChecker : MonoBehaviour
{
    // ПРОВЕРЯЕТ КОНСТРУКТОРСКУЮ МОДЕЛЬ ПЕРЕД ПЕРОБРАЗОВАНИЕМ В ПОЛЕТНУЮ МОДЕЛЬ, ЕСТЬ ЛИ ВСЕ НЕОБХОДИМЫЕ ЧАСТИ ДЛЯ ПОЛЕТА


    //[SerializeField] private bool enginesNecessity = true;
    //[SerializeField] private bool bodyNecessity = false;
    //[SerializeField] private bool batteryNecessity = false;
    //[SerializeField] private bool mainPlateNecessity = false;

    private string[] layerNames = { "Legs", "Shells", "Engines", "Propellers" };

    private bool isSuitable = true;
    private List <ParentingSocketInteractor> unEquipedSocketsList;


    GameObject checkingModel;

    private void Start()
    {
        unEquipedSocketsList = new ();
        
    }


    /// <summary>
    /// Проверяет соответствует ли модель требованиям к полету. Возвращат true, если подходит.
    /// 
    /// </summary>
    /// <param name="model"></param>
    /// <param name="unEquipedList">Список незаполненных Сокетов</param>
    /// <returns></returns>
    public bool CheckModel(GameObject model, out List<string> unEquipedList)
    {
        unEquipedSocketsList.Clear ();
        unEquipedList = new();
        isSuitable = true;
        var allSockets = model.transform.GetComponentsInChildren<ParentingSocketInteractor>();
        foreach (var socket in allSockets)
        {
            if(socket.isNecessaryBusy && socket.interactablesSelected.Count<=0)
            {
                isSuitable = false;
                //unEquipedSocketsList.Add(socket);
                string requiredPartName = socket.GetRequiredPartName();


                unEquipedList.Add(requiredPartName); // todo Выводить название обьекта для слота !!!
            }           

        }

        Debug.Log($"unEquipedSocketsList {unEquipedList.Count}");
        //if (unEquipedSocketsList.Count > 0)
        //{
        //    foreach (var socket in unEquipedSocketsList)
        //    {
        //        InteractionLayerMask mask = InteractionLayerMask.GetMask("Engines");
        //        Debug.Log($"socket.interactionLayers {InteractionLayerMask.LayerToName(socket.interactionLayers.value)})");
        //        if(socket.interactionLayers == mask && enginesNecessity)
        //        {
        //            isSuitable = false;

        //        }

        //        mask = InteractionLayerMask.GetMask("Shells");
        //        if (socket.interactionLayers == mask && bodyNecessity)
        //        {
        //            isSuitable = false;

        //        }
        //        unEquipedList.Add(socket.transform.name);

        //    }

            
        //}




        //unEquipedList = unEquipedSocketsList;

        return isSuitable;
    }

}
