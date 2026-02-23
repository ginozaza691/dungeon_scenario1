using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.TextCore.Text;

public class CharacterSpawnModel
{
    private bool isThisHQ;
    private CharacterSO[] allCharacterToSpawn;
    private CharacterSO defaultCharacter;
    private CharacterDatabase characterDatabase;
    private Transform spawnPoint;
    private Transform dummySpawnPoint;

    public Action<CharacterSO, Vector2> OnCharacterSpawn;
    public Action OnAllFinishSpawn;

    public CharacterSpawnModel(CharacterSO[] allCharacterToSpawn, CharacterSO defaultCharacter, Transform spawnPoint, bool isThisHQ)
    {
        this.allCharacterToSpawn = allCharacterToSpawn;
        this.defaultCharacter = defaultCharacter;
        this.spawnPoint = spawnPoint;
        this.isThisHQ = isThisHQ;
    }

    public CharacterSpawnModel(CharacterDatabase characterDatabase, CharacterSO defaultCharacter, Transform spawnPoint, Transform dummySpawnPoint, bool isThisHQ)
    {
        this.characterDatabase = characterDatabase;
        this.defaultCharacter = defaultCharacter;
        this.spawnPoint = spawnPoint;
        this.dummySpawnPoint = dummySpawnPoint;
        this.isThisHQ = isThisHQ;
    }

    public void StartSpawnCharacter()
    {
        //if Start Spawn in Level Scene
        if(isThisHQ == false)
        {
            //if no save character, only spawn default character
            if(allCharacterToSpawn.Length == 0)
            {
                Vector2 spawnPosition = spawnPoint.position;
                OnCharacterSpawn?.Invoke(defaultCharacter, spawnPosition);

            }

            //if have saved character, spawn them all
            else
            {
                Vector2 spawnPosition = spawnPoint.position;
                for (int i = 0; i < allCharacterToSpawn.Length; i++)
                {
                    spawnPosition.x += 1f;
                    OnCharacterSpawn?.Invoke(allCharacterToSpawn[i], spawnPosition);
                }
            }

            OnAllFinishSpawn?.Invoke();
        }

        // if Start Spawn om HQ Scene
        else
        {
            //Spawn Default Character
            Vector2 spawnPosition = spawnPoint.position;
            OnCharacterSpawn?.Invoke(defaultCharacter, spawnPosition);

            //Spawn Dummy Character
            Vector2 dummySpawnPosition = dummySpawnPoint.position;
            for(int i = 0; i < characterDatabase.characters.Count; i++)
            {
                dummySpawnPosition.x += 1f;
                OnCharacterSpawn?.Invoke(characterDatabase.characters[i], dummySpawnPosition);
            }

            
            OnAllFinishSpawn?.Invoke();
        }
    }
}
