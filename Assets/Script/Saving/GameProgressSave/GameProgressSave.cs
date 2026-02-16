using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class GameProgressData
{
    public string level;
}

public class GameProgressSave : ISaving
{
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
