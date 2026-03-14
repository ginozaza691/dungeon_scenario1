using System.Runtime.CompilerServices;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using ChristinaCreatesGames.UI;

public class eventCheckerlevel1 : MonoBehaviour
{
public TMP_Text levelName;
public TMP_Text levelState;
public float howLong;
public bool ondTimeUse;
public OpenCloseWindow openCloseWindow;
private void Start() {
    StartCoroutine(startUI());
}
IEnumerator startUI()
    {
        openCloseWindow.ToggleOpenClose();
        yield return new WaitForSeconds(howLong);
        openCloseWindow.ToggleOpenClose();
    }
}
