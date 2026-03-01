using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SelectCharacterPresenter : IDisposable
{
    private SelectCharacterModel selectCharacterModel;
    private SelectCharacterView[] selectCharacterView;
    public Action<string> OnShowCharacterStatRequest;
    
    public SelectCharacterPresenter(SelectCharacterModel model, SelectCharacterView[] view)
    {
        selectCharacterModel = model;
        selectCharacterView = view;
    }

    public void SetupEvent()
    {
        selectCharacterModel.OnLockCharacter += OnLockCharacterHandler;
        for(int i = 0; i < selectCharacterView.Length; i++)
        {
            selectCharacterView[i].OnSelectCharacter += OnSelectCharacterHandler;
            selectCharacterView[i].OnUnselectCharacter += OnUnselectCharacterHandler;
            selectCharacterView[i].OnShowCharacterDetail += OnShowCharacterDetailHandler;
        }
    }

    public void Dispose()
    {
        selectCharacterModel.OnLockCharacter -= OnLockCharacterHandler;
        for (int i = 0; i < selectCharacterView.Length; i++)
        {
            selectCharacterView[i].OnSelectCharacter -= OnSelectCharacterHandler;
            selectCharacterView[i].OnUnselectCharacter -= OnUnselectCharacterHandler;
            selectCharacterView[i].OnShowCharacterDetail -= OnShowCharacterDetailHandler;
        }
    }

    public void LockCharacter()
    {
        selectCharacterModel.LockCharacter();
    }

    public void OnLockCharacterHandler(string characterId)
    {
        for(int i = 0; i < selectCharacterView.Length; i++)
        {
            if (selectCharacterView[i].CharacterId == characterId)
            {
                selectCharacterView[i].LockButton();
                break;
            }
        }
    }

    public void OnSelectCharacterHandler(string characterId)
    {
        selectCharacterModel.SelectCharacter(characterId);
    }

    public void OnUnselectCharacterHandler(string characterId)
    {
        selectCharacterModel.UnselectCharacter(characterId);
    }

    public void OnShowCharacterDetailHandler(string characterId, Camera previewCamera)
    {
        OnShowCharacterStatRequest?.Invoke(characterId);
        
    }
}
