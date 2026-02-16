using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class EquipmentData
{
    public List<CharacterData> equipmentData = new();
}

public class EquipmentSave : MonoBehaviour, ISaving
{
    public Action OnStartSaveEquipmentRequest;

    private string path;
    public List<CharacterData> Data { private get; set; }

    private void Awake()
    {
        path = Application.persistentDataPath + "/equipment.json";
    }
    

    public void Save()
    {
        EquipmentData data = new();
        data.equipmentData = Data;

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(path, json);
    }

    public void Load()
    {
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            EquipmentData data = JsonUtility.FromJson<EquipmentData>(json);

            //////////
        }
    }

    public void Clear()
    {
        if (File.Exists(path))
        {
            File.Delete(path);
        }
    }

    public void Save<T>(T data, string path)
    {
        throw new NotImplementedException();
    }

    public T Load<T>(string path)
    {
        throw new NotImplementedException();
    }

    public void Clear(string path)
    {
        throw new NotImplementedException();
    }
}
