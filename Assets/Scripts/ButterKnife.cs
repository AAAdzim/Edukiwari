using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class ButterKnife : MonoBehaviour
{
    public MouthStageTrigger mouthStageTrigger;
    public GameObject butterOnKnife;
    public InteractionLayerMask correctKnifeLayer;
    public KnifeLayer knifeLayer;
    private bool hasKnifeButtered = false;
    
    void OnTriggerEnter(Collider other)
    {
        if (!hasKnifeButtered && other.CompareTag("ButterPat"))
        {
            hasKnifeButtered = true;
            butterOnKnife.SetActive(true);

            if (knifeLayer != null && knifeLayer.thisKnifeLayer != correctKnifeLayer)
            {
                Debug.Log("Layer Knife SALAH!");
                ScoreManager.Instance.TriggerDont(6);
            }
        }
    }

    void Update()
    {
        if (mouthStageTrigger.triggeredBread >= mouthStageTrigger.breadToTrigger)
        {
            butterOnKnife.SetActive(false);
            this.gameObject.SetActive(false);
        }
    }
}
