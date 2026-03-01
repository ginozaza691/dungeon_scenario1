using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[Serializable]
public class GameProgressData
{
    public string level;
}

public class GameProgressSave : ISaving
{
    private string pathToSave;

    public GameProgressSave(string pathToSave)
    {
        this.pathToSave = Application.persistentDataPath + pathToSave;
    }

    public void Save<T>(T data)
    {
        string dataToSave = data as string;

        if(dataToSave != null)
        {
            GameProgressData dataContainer = new GameProgressData();
            dataContainer.level = dataToSave;

            string json = JsonUtility.ToJson(dataContainer, true);
            File.WriteAllText(pathToSave, json);
        }
    }

    public T Load<T>()
    {
        GameProgressData dataToLoad = new();

        if (File.Exists(pathToSave))
        {
            string json = File.ReadAllText(pathToSave);
            dataToLoad = JsonUtility.FromJson<GameProgressData>(json);
        }

        return (T)(object)dataToLoad;
    }

    public void Clear()
    {
        if (File.Exists(pathToSave))
        {
            File.Delete(pathToSave);
        }
    }
}
