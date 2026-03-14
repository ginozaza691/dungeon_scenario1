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
        if(scene.name == sannem)
        {
            ui.SetActive(true);
        }
            
    }
}
