using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButterSpread : MonoBehaviour
{
    public GameObject butterOnBread;
    [SerializeField] private Transform butterOnKnife;
    [SerializeField] private ButterKnife butterKnife;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("KnifeButter"))
        {
            butterOnKnife = other.transform.Find("ButterHinge");
            butterKnife = other.GetComponent<ButterKnife>();

            if(butterOnKnife != null) butterOnKnife.gameObject.SetActive(false);
            if(butterOnBread != null) butterOnBread.gameObject.SetActive(true);

            if(butterKnife != null && butterKnife.knifeLayer.thisKnifeLayer == butterKnife.correctKnifeLayer)
                ScoreManager.Instance.TriggerDo(2);
        }
    }
}
