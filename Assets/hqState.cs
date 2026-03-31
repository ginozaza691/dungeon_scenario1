using System;
using System.Collections;
using System.Collections.Generic;
using cherrydev;
using UnityEngine;
using UnityEngine.SceneManagement;

public class hqState : MonoBehaviour
{
    bool opend;
    public State currentState;
    [SerializeField] Sprite dialogBG;
    [SerializeField] GameObject Shop;
    [SerializeField] InteractableObject Door;
    [SerializeField]GameObject UI;
    [SerializeField]GameObject dialog;
    [SerializeField]DialogBehaviour dialogBehaviour;
    [SerializeField]DialogNodeGraph[] dialogNodeGraph;
    [SerializeField] bool[] diaStarted; 

    void Start()
    {
        Time.timeScale = 1;
        UI.SetActive(false);
        if (TeamManager.Instance != null && TeamManager.Instance.selectedCharacterIDs.Count > 0)
        {
playerspwner.Instance.SpawnCharacter(playerspwner.Instance.allplayerspawner[0]);

            }
        dialogBehaviour.BindExternalFunction("TeleportLevel",TeleportLevel);
        dialogBehaviour.BindExternalFunction("unlockBishop",unlockBishop);
        dialogBehaviour.BindExternalFunction("EndHowTo",EndHowTo);
        dialogBehaviour.BindExternalFunction("unlockKnight",unlockKnight);
        
    Shop.SetActive(GameSaveManager.instance.isBishopUnlocked);

    }
    void Update()
    {
        switch (currentState)
        {   case State.None:
            NoneHadle();
            break;
            case State.firstStart:
            firstStartHandle();
            break;
            case State.Gotorea:
            gotoreaHandle();
            break;
            case State.howtounlockShop:
            gotohowtounlockShopHandle();
            break;
            
        }
    }

    private void gotohowtounlockShopHandle()
    {
        if(!diaStarted[2]){
            diaStarted[2] = true;
            dialogBehaviour.StartDialog(dialogNodeGraph[1]);}
        if(Input.GetKeyDown(KeyCode.E) && !diaStarted[0] && Door.isPlayerInRange)
        {diaStarted[0] = true;
            dialogBehaviour.StartDialog(dialogNodeGraph[2]);
        }
        if (diaStarted[1])
        {diaStarted[1] = false;
        Debug.Log("ffff");
            dialogBehaviour.StartDialog(dialogNodeGraph[3]);
        }

    }

    private void NoneHadle()
    {
        if (!opend)
        {opend = true;
            UI.SetActive(true);
        }
    }

    private void gotoreaHandle()
    {
        UI.SetActive(true);
        if (GameSaveManager.instance.goToTurea)
        {
            currentState = State.howtounlockShop;
        }
    }

    private void firstStartHandle()
    {
        if (GameSaveManager.instance.firstStart && GameSaveManager.instance.goToTurea && GameSaveManager.instance.hotEvent)
        {
            currentState = State.None;
        }
        else if (!GameSaveManager.instance.firstStart)
        {
            dialog.GetComponent<SpriteRenderer>().sprite = dialogBG;
            GameSaveManager.instance.firstStart = true;
            dialogBehaviour.StartDialog(dialogNodeGraph[0]);
            GameSaveManager.instance.SaveGame();
        }
        else
        {
            currentState = State.Gotorea;
        }
    }
    public void TeleportLevel()
    {   GameSaveManager.instance.goToTurea = true;
        currentState = State.howtounlockShop;
        GameSaveManager.instance.SaveGame();
        SceneManager.LoadScene("level1");
        
    }
    public void EndHowTo()
    {
        GameSaveManager.instance.hotEvent = true;
        currentState = State.None;
    }
    public void SetdiaStartedTrue(int Index)
    {
        diaStarted[Index] = true;
    }
    public void SetdiaStartedFalse(int Index)
    {
        diaStarted[Index] = false;
    }
    public void unlockBishop()
    {
        Shop.SetActive(true);
        GameSaveManager.instance.isBishopUnlocked = true;
        GameSaveManager.instance.isShopUnlocked = true;
        GameSaveManager.instance.SaveGame();
    }
    public void unlockKnight()
    {
        GameSaveManager.instance.isKnightUnlocked = true;
    }

}
public enum State
{
    firstStart,
    Gotorea,
    howtounlockShop,
    None

}
