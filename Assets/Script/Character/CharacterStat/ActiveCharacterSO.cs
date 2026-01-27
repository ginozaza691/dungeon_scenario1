using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(menuName = "ActiveCharacterSO/ActiveCharacterSO")]
public class ActiveCharacterSO : ScriptableObject
{
    [HideInInspector] public int chaIndex;
    [HideInInspector] public List<CharacterData> characterData;

    private void OnEnable()
    {
        chaIndex = 0;
        for (int i = 0; i < characterData.Count; i++)
        {
            characterData.Remove(characterData[i]);
        }
    }
}
