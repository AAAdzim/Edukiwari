using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class PokeTutorial : TutorialInteractableBase
{
    

    protected override void Start()
    {
        var poke = GetComponent<XRSimpleInteractable>();

        base.Start();

        poke.selectEntered.AddListener(args => PokeActivate());
    }

    public void PokeActivate()
    {
        OnActivate();
    }
}
