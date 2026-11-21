using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Unity.VisualScripting;
using UnityEngine;

public class InventoryData
{
    public ItemData2[] items;
}

public class InventorySave : MonoBehaviour, ISaving //Singleton
{
    private string pathToSave;

    public InventorySave(string pathToSave)
    {
        this.pathToSave = Application.persistentDataPath + pathToSave;
    }

    public void Save<T>(T data)
    {
        ItemData2[] dataToSave = data as ItemData2[];

        if(dataToSave != null)
        {
            InventoryData dataContainer = new InventoryData();
            dataContainer.items = dataToSave;
            string json = JsonUtility.ToJson(dataToSave, true);
            File.WriteAllText(pathToSave, json);
        }
    }

    public T Load<T>()
    {
        InventoryData data = new();

        if (File.Exists(pathToSave))
        {
            string json = File.ReadAllText(pathToSave);
            data = JsonUtility.FromJson<InventoryData>(json);
        }

        return (T)(object)data;
    }

    public void Clear()
    {
        if (File.Exists(pathToSave))
        {
            File.Delete(pathToSave);
        }
    }
}

