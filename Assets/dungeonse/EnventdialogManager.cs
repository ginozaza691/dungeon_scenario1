using System.Collections;
using System.Collections.Generic;
using cherrydev;
using UnityEngine;
using UnityEngine.UI;

public class EnventdialogManager : MonoBehaviour
{
public static EnventdialogManager Instance;
[Header("dialoPrefab")]
[SerializeField] DialogBehaviour dialogBehaviour;
[Header("dialogNode")]
[SerializeField] DialogNodeGraph[] dialogNodeBasedSystem = new DialogNodeGraph[2];
[SerializeField] GameObject BG;
[SerializeField] Sprite[] background = new Sprite[2];

private void Awake() {
    Instance = this;
}
private void Start() {
    dialogBehaviour.BindExternalFunction("ChangeBG",ChangeBG);
    dialogBehaviour.BindExternalFunction("End",End);
}
public void playdialog(int dialogIndex)
    {
        dialogBehaviour.StartDialog(dialogNodeBasedSystem[dialogIndex]);
    }
public void ChangeBG()
    {
        BG.GetComponent<SpriteRenderer>().sprite = background[dialogBehaviour.GetVariableValue<int>("backgroundIndex")];
    }
public void End()
    {
        BG.GetComponent<SpriteRenderer>().sprite = null;

    }
}
