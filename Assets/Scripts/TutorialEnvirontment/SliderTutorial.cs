using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SliderTutorial : TutorialInteractableBase
{
    public Slider tutorslider;

    protected override void Start()
    {
        base.Start();
        tutorslider.onValueChanged.AddListener(OnSlideStatus);
    }

    public void OnSlideStatus(float value)
    {
        if (value >= 0.8)
        {
            OnActivate();
        }else if(value < 0.8)
        {
            OnDeactivate();
        }
    }
}
