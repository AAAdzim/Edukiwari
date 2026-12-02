using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ToggleButton : TutorialInteractableBase
{
    public Toggle toggle;

    protected override void Start() {
        base.Start();
        toggle.onValueChanged.AddListener(OnToggleStatus);
    }

    public void OnToggleStatus(bool status) 
    {
        if (status)
        {
            OnActivate();
        }else
        {
            OnDeactivate();
        }
    }
}
