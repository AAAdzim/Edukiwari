using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class CutableSystem : MonoBehaviour
{
    public Collider nextCollider;
    public GameObject nextCutable;
    public FoodItemPiece thisPiece; 
    public FoodItemPiece beforePiece; 
    public AttachItem fork;
    public InteractionLayerMask correctKnifeLayer;
    private KnifeLayer knifeLayer;

    void Start()
    {
        
    }
    public void OnEnable() {
        if (nextCutable == null)
        {
            thisPiece.lastFoodItem = true;
        }
    }

    void OnDestroy()
    {
        if (nextCollider != null) nextCollider.enabled = true;
    }
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Attachable"))
        {
            fork = other.GetComponent<AttachItem>();

        }else if (other.CompareTag("Slice"))
        {
            Debug.Log("Slice Detected!!!");
            knifeLayer = other.GetComponent<KnifeLayer>();

            if (beforePiece == null && thisPiece.isCutReady && fork != null && fork.CanAttach())
            {
                thisPiece.AttachToReceiver(fork);
                thisPiece.isCutReady = false;
                nextCutable?.SetActive(true);
            }

            int correctMask = correctKnifeLayer.value; 

            if ( knifeLayer != null && knifeLayer.thisKnifeLayer != correctKnifeLayer)
            {
                if (correctMask == (InteractionLayerMask)InteractionLayerMask.GetMask("AppetizerKnife"))
                {
                    ScoreManager.Instance.TriggerDont(7);
                }else if (correctMask == InteractionLayerMask.GetMask("DinnerKnife"))
                {
                    ScoreManager.Instance.TriggerDont(9);
                }
            }
        }else
        {
            return;
        }
    }
}
