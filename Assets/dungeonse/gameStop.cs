using System.Net;
using System.Collections;
using System.Collections.Generic;
using cherrydev;
using UnityEngine;

public class gameStop : MonoBehaviour
{
[SerializeField]DialogBehaviour dialogBehaviour;
    void Start()
    {
        dialogBehaviour.BindExternalFunction("StartTimeScale",StartTimeScale);
        dialogBehaviour.BindExternalFunction("Close",Close);
    }
    void Update()
    {
        dialogBehaviour.BindExternalFunction("StartTimeScale",StartTimeScale);
        dialogBehaviour.BindExternalFunction("Close",Close);
    }
    public void StopTimeScale()
{
Time.timeScale = 0;
}
public void StartTimeScale()
{
Time.timeScale = 1;
}
public void Close()
    {
    dialogBehaviour.Disable();
    }
}

