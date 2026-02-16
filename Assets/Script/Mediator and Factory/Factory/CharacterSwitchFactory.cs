using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterSwitchFactory : MonoBehaviour
{
    private CharacterSwitchModel model;
    [SerializeField] CharacterSwitchView view;
    public CharacterSwitchPresenter Presenter { get; private set; }

    [SerializeField] private ActiveCharacterSO activeCharacterSO;

    private void Start()
    {
        SetupModel();
        SetupPresenter();
    }

    private void OnDestroy()
    {
        Presenter?.Dispose();
    }

    private void SetupModel()
    {
        model = new CharacterSwitchModel(activeCharacterSO);
    }

    private void SetupPresenter()
    {
        Presenter = new CharacterSwitchPresenter(model, view);
        Presenter.SetupEvent();
    }
}
