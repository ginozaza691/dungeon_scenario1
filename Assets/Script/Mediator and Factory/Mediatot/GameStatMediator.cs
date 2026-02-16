using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameStatMediator : MonoBehaviour
{
    [SerializeField] private InventoryFactory inventoryFactory;
    [SerializeField] private CharacterSpawnFactory characterSpawnFactory;

    private void Start()
    {
        
    }

    private void OnDestroy()
    {
        
    }

    private void HandelGameStartRequest(bool isThisHQ)
    {

    }

    private void HandleGameVictoryRequest()
    {

    }

    private void HandleGameExitFromHQRequest()
    {

    }
}
