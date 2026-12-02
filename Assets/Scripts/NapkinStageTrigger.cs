using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NapkinStageTrigger : MonoBehaviour
{
    public int indexStage;
    public GameObject arrow;
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Mouth") && PlayerStatus.Instance.currentPhaseEnum == PlayerStatus.EatingPhase.WaitingNapkin)
        {
            Debug.Log("Dos #2: Gunakan Napkin untuk Lanjut");
            ScoreManager.Instance.TriggerDo(1); 
            StageManager.Instance.stageTotalClearanceScore += StageManager.Instance.stages[indexStage].clearanceScore;
            Debug.Log("stageTotalClearanceScore: "+StageManager.Instance.stageTotalClearanceScore);
            if (GameManager.Instance.gameMode == GameManager.GameMode.Simulation)
            {
                SimulationGuideSystem.Instance.StopBlink(1);
                arrow.SetActive(false);
            }

            NextStage(indexStage);
            PlayerStatus.Instance.nextCourse = false;
            PlayerStatus.Instance.SetPhase(PlayerStatus.EatingPhase.Idle);
        }
    }

    public void NextStage(int stageIndex)
    {
        switch (stageIndex)
        {
            case 1:
                if (!ScoreManager.Instance.HasTriggeredDont(7))
                    ScoreManager.Instance.TriggerDo(12);

                StageManager.Instance.SoupStage();
                break;
            case 2:
                if (!ScoreManager.Instance.HasTriggeredDont(8))
                    ScoreManager.Instance.TriggerDo(13);
                    
                StageManager.Instance.MainDishStage();
                break;
            case 3:
                if (!ScoreManager.Instance.HasTriggeredDont(9))
                    ScoreManager.Instance.TriggerDo(14);

                StageManager.Instance.DessertStage();
                break;
            case 4:
                if (!ScoreManager.Instance.HasTriggeredDont(10))
                    ScoreManager.Instance.TriggerDo(15);

                ScoreManager.Instance.ShowFinalScore();
                break;
        }
    }
}
