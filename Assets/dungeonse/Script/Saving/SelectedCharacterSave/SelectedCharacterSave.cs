using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[Serializable]
public class SelectedCharacterData
{
    public CharacterData[] selectedCharacters;
}

public class SelectedCharacterSave : ISaving
{
    private string pathToSave;

    public SelectedCharacterSave(string pathToSave)
    {
        this.pathToSave = Application.persistentDataPath + pathToSave;
    }

    public void Save<T>(T data)
    {
        CharacterData[] dataToSave = data as CharacterData[];

        if(dataToSave != null)
        {
            SelectedCharacterData dataContainer = new SelectedCharacterData();
            dataContainer.selectedCharacters = dataToSave;

            string json = JsonUtility.ToJson(dataContainer, true);
            File.WriteAllText(pathToSave, json);
        }
    }

    public T Load<T>()
    {
        SelectedCharacterData dataToLoad = new SelectedCharacterData();

        if (File.Exists(pathToSave))
        {
            string json = File.ReadAllText(pathToSave);
            dataToLoad = JsonUtility.FromJson<SelectedCharacterData>(json);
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
