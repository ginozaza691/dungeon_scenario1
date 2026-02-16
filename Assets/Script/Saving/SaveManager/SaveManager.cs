using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance { get; private set; }
    [SerializeField] private string pathInventorySave;
    [SerializeField] private string pathGameProgressionSave;
    [SerializeField] private string pathSelectedCharacterSave;

    private void Awake()
    {
        
    }

    public void SaveManagement<T> (T data, string saveType)
    {

    }

    public T LoadManagement<T>(string loadType)
    {
        return default;
    }

    public void ClearManagement(string clearType)
    {

    }
}
