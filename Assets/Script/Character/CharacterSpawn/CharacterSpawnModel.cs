using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterSpawnModel
{
    private CharacterSO[] character;

    public Action<CharacterSO, Vector2> OnCharacterSpawn;
    public Action OnAllFinishSpawn;

    public CharacterSpawnModel(CharacterSO[] character)
    {
        for(int i = 0; i < character.Length; i++)
        {
            this.character[i] = character[i];
        }
    }

    public void StartSpawnCharacter(Transform centerSpawnPoint)
    {
        Vector2 positionToSpawn = centerSpawnPoint.position;
        for (int i = 0; i < character.Length; i++)
        {
            positionToSpawn.x += 1f;
            OnCharacterSpawn?.Invoke(character[i], positionToSpawn);
        }

        OnAllFinishSpawn?.Invoke();
    }
}
