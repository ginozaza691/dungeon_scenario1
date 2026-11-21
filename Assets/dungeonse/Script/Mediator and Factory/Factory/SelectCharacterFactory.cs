using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

public class SelectCharacterFactory : MonoBehaviour, IFactory
{
    private SelectCharacterModel model;
    [SerializeField] private SelectCharacterView[] view;
    public SelectCharacterPresenter Presenter { get; private set; }
    [SerializeField] private CharacterDatabase allCharacter;
    [SerializeField] private ActiveCharacterSO activeCharacterSO;
    [SerializeField] private UnlockCharacterDatabase unlockCharacterDatabase;

    public Func<string> OnGetLevelProgressionRequest;
    public void InstantiateFactory()
    {
        SetupModel();
        SetupView();
        SetupPresenter();
    }

    private void SetupModel()
    {
        string levelProgress = OnGetLevelProgressionRequest?.Invoke();

        model = new SelectCharacterModel(allCharacter, unlockCharacterDatabase, activeCharacterSO, levelProgress);
    }

    private void SetupView()
    {
        for(int i = 0; i < view.Length; i++)
        {
            view[i].SetupView(allCharacter.characters[i].chaId);
        }
    }

    private void SetupPresenter()
    {
        Presenter = new SelectCharacterPresenter(model, view);
        Presenter.SetupEvent();
        Presenter.LockCharacter();
    }
}
