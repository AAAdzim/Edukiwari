using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PositionChecker : MonoBehaviour
{
    [Header("Check ID")]
    public int plateId = 0;
    [HideInInspector] public bool checkingActive = false;
    private MouthStageTrigger mouthTrigger;

    void Start()
    { 
        GameObject mouth = GameObject.Find("MouthCollider");
        mouthTrigger = mouth.GetComponent<MouthStageTrigger>();

        if (mouthTrigger != null)
        {
            mouthTrigger.positionCheckers.Add(this);
            Debug.Log("PositionChecker Set");
        }
    }

    public void EnablePositionChecker()
    {
        if (GameManager.Instance.gameMode != GameManager.GameMode.Test) return;
        checkingActive = true;
    }

    public void DisablePositionChecker()
    {
        checkingActive = false;
    }
}
