using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventoryFactory : MonoBehaviour, IFactory
{
    private InventoryModel model;
    [SerializeField] private InventoryView[] view;
    public InventoryPresenter Presenter { get; private set; }

    //Test Field
    public ItemSO testItem;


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

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            Presenter?.AddItemIntoInventory(testItem, 1);
        }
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
