using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class GrabTutorial : TutorialInteractableBase
{
    public InteractionLayerMask grabLayer;
    protected override void OnTriggerEnter(Collider other) 
    {
        var interactable = other.GetComponent<XRBaseInteractable>(); 

        base.OnTriggerEnter(other);

        if ((interactable.interactionLayers & grabLayer) != 0)
        {
            OnActivate();
        }
    }
    protected override void OnTriggerExit(Collider other)
    {
        var interactable = other.GetComponent<XRBaseInteractable>(); 

        base.OnTriggerExit(other);

        if ((interactable.interactionLayers & grabLayer) != 0)
        {
            OnDeactivate();
        }
    }
}
