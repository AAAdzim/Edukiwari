using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialInteractableBase : MonoBehaviour
{
    public TutorialSystem tutorialSystem;
    public int interactionIndex;

    protected virtual void Start()
    {

    }

    protected virtual void Update()
    {

    }

    protected virtual void OnTriggerEnter(Collider other) 
    {

    }

    protected virtual void OnTriggerExit(Collider other)
    {
        
    }

    public virtual void OnActivate()
    {
        tutorialSystem.IndicatorActivated(interactionIndex);
    }

    public virtual void OnDeactivate()
    {
        tutorialSystem.IndicatorDeactivated(interactionIndex);
    }
}
