using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class AttachItem : MonoBehaviour
{
    public enum ItemType
    {
        Fork,
        Spoon
    }

    [Header("Attachment Settings")]
    public ItemType itemType;
    public Transform attachSalad, attachSteak, attachDessert; //Salad, Main, Dessert
    public int maxAttachments = 1;

    [Header("Layers Setting")]
    public InteractionLayerMask attachItemLayer;
    [Header("Correct Layers")]
    public InteractionLayerMask saladCorrectLayer;
    public InteractionLayerMask steakCorrectLayer;
    public InteractionLayerMask dessertCorrectLayer;

    [HideInInspector]public GameObject currentAttachment;
    public bool CanAttach() => currentAttachment == null || !currentAttachment;

    public void Attach(GameObject target)
    {
        if (!CanAttach()) return;

        currentAttachment = target;

       switch (currentAttachment.tag)
       {
        case "Salad":
            if (attachSalad != null && itemType != ItemType.Spoon) 
            {
                target.transform.SetParent(attachSalad);
                AttachedToParent(target);
                
                if (attachItemLayer != saladCorrectLayer)
                {
                    ScoreManager.Instance.TriggerDont(7);
                    Debug.Log("SALAD pakai cutlery salah!");
                }
            }
            break;
        case "Steak":
            if (attachSteak != null && itemType != ItemType.Spoon) 
            {
                target.transform.SetParent(attachSteak);
                AttachedToParent(target);
                
                if (attachItemLayer != steakCorrectLayer)
                {
                    ScoreManager.Instance.TriggerDont(9);
                    Debug.Log("Steak pakai cutlery salah!");
                }
            }
            break;
        case "Dessert":
            if (attachDessert != null) 
            {
                target.transform.SetParent(attachDessert);
                AttachedToParent(target);
                
                if (attachItemLayer != dessertCorrectLayer)
                {
                    ScoreManager.Instance.TriggerDont(10);
                    Debug.Log("Dessert pakai cutlery salah!");
                }
            }
            break;
       }
    }

    public void AttachedToParent(GameObject target)
    {
        target.transform.localRotation = Quaternion.identity;
        target.transform.localPosition = Vector3.zero;

        Rigidbody rb = target.GetComponent<Rigidbody>();
        if (rb != null)
            rb.isKinematic = true;
        
        if (GameManager.Instance.gameMode == GameManager.GameMode.Simulation)
        {
            SimulationGuideSystem.Instance.StopBlink(6);
        }
    }

}
