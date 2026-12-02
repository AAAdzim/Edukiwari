using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class isHoldingHandler : MonoBehaviour
{
    public string cutleriesName;
    private XRGrabInteractable grab;

    private void Awake()
    {
        grab = GetComponent<XRGrabInteractable>();
    }

    private void OnEnable()
    {
        grab.selectEntered.AddListener(OnGrabbed);
        grab.selectExited.AddListener(OnReleased);
    }

    private void OnDisable()
    {
        grab.selectEntered.RemoveListener(OnGrabbed);
        grab.selectExited.RemoveListener(OnReleased);
    }

    private void OnGrabbed(SelectEnterEventArgs args)
    {
        if (args.interactorObject is XRDirectInteractor || args.interactorObject is XRRayInteractor)
        {
            PlayerStatus.Instance.SetHolding(true);
            Debug.Log($"[GRAB] Pegang dengan tangan: {args.interactorObject.transform.name}");
        }
    }

    private void OnReleased(SelectExitEventArgs args)
    {
        if (args.interactorObject is XRDirectInteractor || args.interactorObject is XRRayInteractor)
        {
            PlayerStatus.Instance.SetHolding(false);
            Debug.Log($"[RELEASE] Lepas tangan: {args.interactorObject.transform.name}");
        }
    }
}
