using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using ChristinaCreatesGames.UI;

public class eventCheckerlevel1 : MonoBehaviour
{
public TMP_Text levelName;
public TMP_Text levelState;
public OpenCloseWindow openCloseWindow;
private void Start() {
    
}
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.B))
        {
            Debug.Log("dadad");
            openCloseWindow.ToggleOpenClose();
        }
    }
}
