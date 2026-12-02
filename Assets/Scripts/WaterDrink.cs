using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class WaterDrink : MonoBehaviour
{    
    public GameObject water;
    public AudioSource drinkSound;
    public bool isEmpty = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Mouth") && !isEmpty)
        {
            switch (PlayerStatus.Instance.currentPhaseEnum)
            {
                case PlayerStatus.EatingPhase.Idle:
                case PlayerStatus.EatingPhase.WaitingNapkin:
                    ScoreManager.Instance.TriggerDo(0);
                    Drinking();
                    if (PlayerStatus.Instance.nextCourse)
                    {
                        PlayerStatus.Instance.SetPhase(PlayerStatus.EatingPhase.WaitingNapkin);
                    }else
                    {
                        PlayerStatus.Instance.SetPhase(PlayerStatus.EatingPhase.Idle);
                    }
                    break;

                case PlayerStatus.EatingPhase.Choking:
                    Drinking();
                    PlayerStatus.Instance.chokingSound.Stop();
                    SeatMateStatus.Instance.interactionButton.SetActive(true);
                    if (PlayerStatus.Instance.nextCourse)
                    {
                        PlayerStatus.Instance.SetPhase(PlayerStatus.EatingPhase.WaitingNapkin);
                    }else
                    {
                        PlayerStatus.Instance.SetPhase(PlayerStatus.EatingPhase.Idle);
                    }

                    if (GameManager.Instance.gameMode == GameManager.GameMode.Simulation)
                    {
                        SimulationGuideSystem.Instance.StopBlink(0);
                    }

                    Debug.Log("Choking Handled");
                    break;

                case PlayerStatus.EatingPhase.Chewing:
                    ScoreManager.Instance.TriggerDont(0);
                    PlayerStatus.Instance.eatingSound.Stop();
                    Drinking();
                    PlayerStatus.Instance.SetPhase(PlayerStatus.EatingPhase.Choking);
                    break;
            }
        } 
    }
    public void Drinking()
    {
        water.SetActive(false);
        isEmpty = true;
        drinkSound.Play();

    }

}
