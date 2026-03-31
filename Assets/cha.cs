using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class cha : MonoBehaviour,IPointerClickHandler
{
[SerializeField]public CharacterSO characterSO;
[SerializeField]TMP_Text Name;
[SerializeField]Image Icon;
[SerializeField]Image image;
private void Start() {
    Name.text = characterSO.chaName;
    Icon.sprite = characterSO.chaIcon;
}

    public void OnPointerClick(PointerEventData eventData)
    {
        image.enabled = true;
    }
}
