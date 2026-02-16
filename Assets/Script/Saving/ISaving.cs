using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface ISaving
{
    public void Save<T>(T data, string path);
    public T Load<T>(string path);
    public void Clear(string path);
}
