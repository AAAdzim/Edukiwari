using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MouthStageTrigger : MonoBehaviour
{
    public NapkinStageTrigger napkin;
    public List<PositionChecker> positionCheckers = new List<PositionChecker>(); 
    [HideInInspector] public int breadToTrigger = 4, saladToTrigger = 8, steakToTrigger = 9, dessertToTrigger = 8, soupleft = 3;
    [HideInInspector] public int triggeredBread = 0, triggeredSalad = 0, triggeredSteak = 0, triggeredDessert = 0;
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Bread") && PlayerStatus.Instance.currentPhaseEnum != PlayerStatus.EatingPhase.Choking) //Main Item Bread & Butter
        {
            Debug.Log("Bread Triggered");
            Destroy(other.gameObject);
            triggeredBread++;
            PlayerStatus.Instance.Chewing();
            if(triggeredBread == breadToTrigger/2)
            {
                StageManager.Instance.AppetizerStage();
            }
            if (triggeredBread >= breadToTrigger)
            {
                StartPositionChecking(0);
                //
                if (!ScoreManager.Instance.HasTriggeredDont(6))
                    ScoreManager.Instance.TriggerDo(11);
                
                StageManager.Instance.stageTotalClearanceScore += StageManager.Instance.stages[0].clearanceScore;
            }
        }

        if (other.CompareTag("Salad") && PlayerStatus.Instance.currentPhaseEnum != PlayerStatus.EatingPhase.Choking) //Main Item Appetizer
        {
            Destroy(other.gameObject);
            triggeredSalad++;
            Debug.Log("Salad Triggered");
            PlayerStatus.Instance.Chewing();
            if (triggeredSalad >= saladToTrigger)
            {
                PlayerStatus.Instance.nextCourse = true;
                if (GameManager.Instance.gameMode == GameManager.GameMode.Simulation)
                {
                    SimulationGuideSystem.Instance.StartBlink(1);
                    SimulationGuideSystem.Instance.StopBlink(3);
                    napkin.arrow.SetActive(true);
                }
                StartPositionChecking(1);
                napkin.indexStage = 1;
            }
        }
        if (other.CompareTag("Soup") && PlayerStatus.Instance.currentPhaseEnum != PlayerStatus.EatingPhase.Choking) //Main Item Soup
        {
            soupleft--;
            Debug.Log("Soup Triggered");
            if (soupleft <= 0 )
            {
                PlayerStatus.Instance.nextCourse = true;
                if (GameManager.Instance.gameMode == GameManager.GameMode.Simulation)
                {
                    SimulationGuideSystem.Instance.StartBlink(1);
                    SimulationGuideSystem.Instance.StopBlink(4);
                    napkin.arrow.SetActive(true);
                }
                StartPositionChecking(2);
                napkin.indexStage = 2;
            }
            
        }
        if (other.CompareTag("Steak") && PlayerStatus.Instance.currentPhaseEnum != PlayerStatus.EatingPhase.Choking) //Main Item Main Dish
        {
            Destroy(other.gameObject);
            triggeredSteak++;
            Debug.Log("Steak Triggered");
            PlayerStatus.Instance.Chewing();
            if (triggeredSteak >= steakToTrigger)
            {
                PlayerStatus.Instance.nextCourse = true;
                if (GameManager.Instance.gameMode == GameManager.GameMode.Simulation)
                {
                    SimulationGuideSystem.Instance.StartBlink(1);
                    SimulationGuideSystem.Instance.StopBlink(5);
                    napkin.arrow.SetActive(true);
                }
                StartPositionChecking(3);
                napkin.indexStage = 3;
            }
            
        }
        if (other.CompareTag("Dessert") && PlayerStatus.Instance.currentPhaseEnum != PlayerStatus.EatingPhase.Choking) //Main Item Dessert
        {
            Destroy(other.gameObject);
            triggeredDessert++;
            Debug.Log("Dessert Triggered");
            PlayerStatus.Instance.Chewing();
            if (triggeredDessert >= dessertToTrigger)
            {
                PlayerStatus.Instance.nextCourse = true;
                if (GameManager.Instance.gameMode == GameManager.GameMode.Simulation)
                {
                    SimulationGuideSystem.Instance.StartBlink(1);
                    SimulationGuideSystem.Instance.StopBlink(6);
                    napkin.arrow.SetActive(true); 
                }
                StartPositionChecking(4);
                napkin.indexStage = 4;
            }
        }
    }

    public void StartPositionChecking(int id)
    {
        foreach (var i in positionCheckers)
        {
            if (i.plateId == id)
                i.EnablePositionChecker();
        }
    }
}
