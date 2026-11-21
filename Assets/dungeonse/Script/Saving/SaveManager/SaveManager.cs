using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance { get; private set; }
    [SerializeField] private string pathInventorySave;
    [SerializeField] private string pathGameProgressionSave;
    [SerializeField] private string pathSelectedCharacterSave;

    private void Awake()
    {
        Instance = this;
    }

    public void SaveManagement<T> (T data, string saveType)
    {
        switch (saveType)
        {
            case "InventorySave": 
                InventorySave inventorySave = new InventorySave(pathInventorySave);
                ItemData2[] itemData = data as ItemData2[];
                if(itemData != null) inventorySave.Save<ItemData2[]>(itemData);
                break;

            case "GameProgressSave": 
                GameProgressSave gameProgressSave = new GameProgressSave(pathGameProgressionSave);
                string levelId = data as string;
                if(levelId != null) gameProgressSave.Save<string>(levelId);

                break;
            case "SelectedCharacterSave": 
                SelectedCharacterSave selectedCharacterSave = new SelectedCharacterSave(pathSelectedCharacterSave);
                CharacterData[] characterData = data as CharacterData[];
                if (characterData != null) selectedCharacterSave.Save<CharacterData[]>(characterData);
                break;

            default:
                Debug.Log($"Save Mismatch , save type : {saveType}");
                break;
        }
    }

    public T LoadManagement<T>(string loadType) where T : new()
    {
        T instance = new T();
        instance = (T)(object)null;

        switch(loadType)
        {
            case "InventoryLoad":
                InventorySave inventorySave = new InventorySave(pathInventorySave);
                return (T)(object)inventorySave.Load<InventoryData>();

            case "GameProgressLoad":
                GameProgressSave gameProgressSave = new GameProgressSave(pathGameProgressionSave);
                return (T)(object)gameProgressSave.Load<GameProgressSave>();

            case "SelectedCharacterLoad":
                SelectedCharacterSave selectedCharacterSave = new SelectedCharacterSave(pathSelectedCharacterSave);
                return (T)(object)selectedCharacterSave.Load<SelectedCharacterSave>();

            default:
                Debug.Log($"Load Mismatch, load type : {loadType}");
                return instance;
        }
    }

    public void ClearManagement(string clearType)
    {
        switch (clearType)
        {
            case "InventoryClear":
                InventorySave inventorySave = new InventorySave(pathInventorySave);
                inventorySave.Clear();
                break;

            case "GameProgressClear":
                GameProgressSave gameProgressSave = new GameProgressSave(pathGameProgressionSave);
                gameProgressSave.Clear();
                break;

            case "SelectedCharacterClear":
                SelectedCharacterSave selectedCharacterSave = new SelectedCharacterSave(pathSelectedCharacterSave);
                selectedCharacterSave.Clear();
                break;

            default:
                Debug.Log($"Clear Mismatch, clear type : {clearType}");
                break;
        }
    }
}
