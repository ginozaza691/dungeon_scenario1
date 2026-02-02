using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(menuName = "ActiveCharacterSO/ActiveCharacterSO")]
public class ActiveCharacterSO : ScriptableObject
{
    [HideInInspector] public int chaIndex;
    [HideInInspector] public List<CharacterData> characterData = new();

    private void OnEnable()
    {
        if (characterData.Count == 0) return;
        chaIndex = 0;
        characterData.Clear();
    }
}
