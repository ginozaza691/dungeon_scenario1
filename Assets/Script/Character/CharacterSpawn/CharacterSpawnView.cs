using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterSpawnView : MonoBehaviour
{
    public Action<CharacterSO, GameObject> OnNewCharacterSpawn;

    public void SpawnCharacter(CharacterSO character, Vector2 positionToSpawn)
    {
        GameObject newCharacter = Instantiate(character.chaModel, positionToSpawn, Quaternion.identity);
        OnNewCharacterSpawn?.Invoke(character, newCharacter);
    }
}
