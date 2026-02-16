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
    public void Save<T>(T data, string path)
    {
        ItemData2[] dataToSave = data as ItemData2[];

        if(dataToSave != null)
        {
            InventoryData dataContainer = new InventoryData();
            dataContainer.items = dataToSave;
            string json = JsonUtility.ToJson(dataToSave, true);
            File.WriteAllText(path, json);
        }
    }

    public T Load<T>(string path)
    {
        InventoryData data = new();

        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            data = JsonUtility.FromJson<InventoryData>(json);
        }

        return (T)(object)data;
    }

    public void Clear(string path)
    {
        if (File.Exists(path))
        {
            File.Delete(path);
        }
    }
}

