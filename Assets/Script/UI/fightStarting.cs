using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIopen : MonoBehaviour
{
public GameObject ui;
public string sannem;
    void Start()
    {
        Scene scene = SceneManager.GetActiveScene();
        if(scene.name == "level1-1")
        {
            ui.SetActive(true);
        }
            
    }
}
