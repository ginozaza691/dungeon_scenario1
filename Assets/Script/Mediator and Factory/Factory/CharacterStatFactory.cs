using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterStatFactory : MonoBehaviour, IFactory
{
    private CharacterStatModel model;
    [SerializeField] private CharacterStatView view;
    public CharacterStatPresenter Presenter { get; private set; }

    [SerializeField] private float baseHp;
    [HideInInspector] public CharacterData[] saveCharacterData { private get; set; }
    [SerializeField] private ActiveCharacterSO activeCharacterSO;

    public Func<CharacterData[]> OnRetrieveSaveCharacterFromJsonRequest;

    public void InstantiateFactory()
    {
        SetupModel();
        SetupView();
        SetupPresenter();
    }

    private void OnDestroy()
    {
        Presenter?.Dispose();
    }

    private void SetupModel()
    {
        //Load Save Data
        saveCharacterData = OnRetrieveSaveCharacterFromJsonRequest?.Invoke();

        model = new CharacterStatModel(baseHp, activeCharacterSO, saveCharacterData);
    }

    private void SetupView()
    {
        view.SetSliderHpValue(baseHp);
    }

    private void SetupPresenter()
    {
        Presenter = new CharacterStatPresenter(model, view);
        Presenter.SetupEvent();
    }
}
