using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class ActivateTutorial : TutorialInteractableBase
{
    public Transform swordHinge;

    protected override void Start()
    {
        var grab = GetComponent<XRBaseInteractable>();

        base.Start();

        grab.activated.AddListener(args => SwordHingeActivate());
        grab.deactivated.AddListener(args => SwordHingeDeactivate());
        grab.selectExited.AddListener(args => SwordHingeDeactivate());
    }

    public void SwordHingeActivate()
    {
        SetScaleY(swordHinge, 1);
        OnActivate();
    }

    public void SwordHingeDeactivate() 
    {
        SetScaleY(swordHinge, 0);
        OnDeactivate();
    }

    private void SetScaleY(Transform target, float yValue)
    {
        Vector3 scale = target.localScale;
        scale.y = yValue;
        target.localScale = scale;
    }

}
