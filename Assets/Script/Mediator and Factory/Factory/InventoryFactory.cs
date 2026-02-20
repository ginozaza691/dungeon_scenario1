using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventoryFactory : MonoBehaviour
{
    private InventoryModel model;
    [SerializeField] private InventoryView[] view;
    public InventoryPresenter Presenter { get; private set; }

    private void OnDestroy()
    {
        Presenter?.Dispose();
    }

    public void SetupModel()
    {
        model = new InventoryModel(view.Length);
    }

    public void SetupView()
    {
        for(int i = 0; i < view.Length; i++)
        {
            view[i].SetupView(i);
        }
    }

    public void SetupPresenter()
    {
        Presenter = new InventoryPresenter(model, view);
        Presenter.SetupEvent();
        Presenter.OnLoadInventory();
    }

}
