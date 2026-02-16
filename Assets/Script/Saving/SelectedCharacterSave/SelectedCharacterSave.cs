using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class SelectedCharacterData
{
    public CharacterData[] selectedCharacters;
}

public class SelectedCharacterSave : ISaving
{
    public void Save<T>(T data, string path)
    {
        throw new System.NotImplementedException();
    }

    public T Load<T>(string path)
    {
        throw new System.NotImplementedException();
    }

    public void Clear(string path)
    {
        throw new System.NotImplementedException();
    }

    

   
}
