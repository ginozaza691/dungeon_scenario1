using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SelectCharacterModel
{
    private CharacterDatabase allCharacter;
    private UnlockCharacterDatabase unlockedCharacter;
    private readonly List<string> selectedCharacter = new List<string>();
    private ActiveCharacterSO activeCharacterSO;
    private string levelProgression;

    public Action<string> OnLockCharacter;

    public SelectCharacterModel(CharacterDatabase allCharacter, UnlockCharacterDatabase unlockCharacterDatabase, ActiveCharacterSO activeCharacterSO, string levelProgression)
    {
        this.allCharacter = allCharacter;
        this.unlockedCharacter = unlockCharacterDatabase;
        this.activeCharacterSO = activeCharacterSO;
        this.levelProgression = levelProgression;
    }

    public void SelectCharacter(string characterId)
    {
        if(selectedCharacter.Find(str => str == characterId) == null)
        {
            selectedCharacter.Add(characterId);
        }
    }

    public void UnselectCharacter(string characterId)
    {
        selectedCharacter.Remove(characterId);
    }

    public void LockCharacter()
    {
        //UnlockCharacterSO unlockData = unlockedCharacter.GetDataFromId(levelProgression);
        //for(int i = 0; i < allCharacter.characters.Count; i++)
        //{
        //    if (unlockData.GetDataFromId(allCharacter.characters[i].chaId) == null)
        //    {
        //        OnLockCharacter?.Invoke(allCharacter.characters[i].chaId);
        //    }
        //}
    }
}
