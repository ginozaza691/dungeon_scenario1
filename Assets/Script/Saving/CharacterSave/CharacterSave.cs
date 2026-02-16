using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//Pending Edit
public class ChaData
{
    public List<CharacterData> characterData = new();
}

public class CharacterSave : ISaving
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
