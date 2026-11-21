using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EquipmentFactory : MonoBehaviour, IFactory
{
    private EquipmentModel model;
    [SerializeField] private EquipmentView[] view;
    public EquipmentPresenter Presenter { get; private set; }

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
        model = new EquipmentModel(view.Length);
    }

    private void SetupView()
    {
        for(int i = 0; i < view.Length; i++)
        {
            view[i].SetupView(i);
        }
    }

    private void SetupPresenter()
    {
        Presenter = new EquipmentPresenter(model, view);
        Presenter.SetupEvent();
    }
}
