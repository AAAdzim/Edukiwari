using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialSystem : MonoBehaviour
{
    public GameObject nextButton;
    public Renderer[] indicators;
    public Material trueMaterial;
    public Material falseMaterial;

    private bool[] indicatorStatus;

    void Start()
    {
        indicatorStatus = new bool[indicators.Length];
        ResetIndicator();
    }

    public void IndicatorActivated(int indicatorIndex)
    {
        if (indicatorIndex < 0 || indicatorIndex >= indicators.Length) return;
        
        indicatorStatus[indicatorIndex] = true;
        indicators[indicatorIndex].material = trueMaterial;
        CheckAllIndicators();
    }

    public void IndicatorDeactivated(int indicatorIndex)
    {
        if (indicatorIndex < 0 || indicatorIndex >= indicators.Length) return;
        
        indicatorStatus[indicatorIndex] = false;
        indicators[indicatorIndex].material = falseMaterial;
        CheckAllIndicators();
    }

    public void ChangeStageTo(int stageIndex)
    {
        if (stageIndex >= TutorialStageManager.Instance.stages.Length || stageIndex < 0) return;
        TutorialStageManager.Instance.SetActiveStage(stageIndex);
    }

    public void TutorialEnded()
    {
        GameManager.Instance.ToMainMenu();
    }

    public void ResetIndicator()
    {
        for (int i = 0; i < indicators.Length; i++)
        {
            indicators[i].material = falseMaterial;
            indicatorStatus[i] = false;
        }
    }

    private void CheckAllIndicators()
    {
        foreach (bool isActive in indicatorStatus)
        {
            if (!isActive)
            {
                if (nextButton != null) 
                    nextButton.SetActive(false);

                return;
            }
        }
        if (nextButton != null) 
            nextButton.SetActive(true);
    }
}
