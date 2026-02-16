using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface ISaving
{
    public void Save<T>(T data);
    public T Load<T>();
    public void Clear();
}
