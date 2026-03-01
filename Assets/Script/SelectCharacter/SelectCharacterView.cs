using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SelectCharacterView : MonoBehaviour
{
    public string CharacterId { get; private set; }
    [SerializeField] private Button selectButton;
    [SerializeField] private Button confirmSelectionButton;
    private bool toggleConfirm;
    [SerializeField] private Camera previewCamera;

    public Action<string> OnSelectCharacter;
    public Action<string> OnUnselectCharacter;
    public Action<string, Camera> OnShowCharacterDetail;

    public void SetupView(string characterId)
    {
        this.CharacterId = characterId;
        selectButton.onClick.AddListener(ShowCharacterDetail);
        confirmSelectionButton.onClick.AddListener(ConfirmationSelection);
    }

    public void LockButton()
    {
        selectButton.enabled = false;
        confirmSelectionButton.enabled = false;
    }

    public void ConfirmationSelection()
    {
        if(toggleConfirm == false)
        {
            toggleConfirm = true;
            OnSelectCharacter?.Invoke(CharacterId);
        }

        else
        {
            toggleConfirm = false;
            OnUnselectCharacter?.Invoke(CharacterId);
        }
    }


    public void ShowCharacterDetail()
    {
        OnShowCharacterDetail?.Invoke(CharacterId, previewCamera);
    }

}
