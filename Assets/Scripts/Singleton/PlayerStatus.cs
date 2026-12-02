using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

[System.Serializable]

public class PlayerStatus : MonoBehaviour
{
    public static PlayerStatus Instance { get; private set; }

    public enum EatingPhase
    {
        Idle,
        Chewing,
        Choking,
        WaitingNapkin
    }

    public EatingPhase currentPhaseEnum = EatingPhase.Idle;
    public LocalizedString[] currentPhaseStrings;
    public AudioSource eatingSound;
    public AudioSource chokingSound;
    public bool isHolding = false;
    [HideInInspector]public bool nextCourse = false;
    private Coroutine chewingCoroutine;
    public int holdingCount = 0;
    private LocalizedString.ChangeHandler phaseHandler;


    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void SetPhase(EatingPhase phase)
    {
        if (phaseHandler != null)
        {
            foreach (var str in currentPhaseStrings)
                str.StringChanged -= phaseHandler;
            phaseHandler = null;
        }

        currentPhaseEnum = phase;
        switch (currentPhaseEnum)
        {
            case EatingPhase.Idle:
                StageManager.Instance.questDesc.text = StageManager.Instance.stageQuest;
                break;
            case EatingPhase.WaitingNapkin:
                phaseHandler = (value) =>
                {
                    StageManager.Instance.questDesc.text = value;
                };
                currentPhaseStrings[2].StringChanged += phaseHandler;
                break;

            case EatingPhase.Choking:
                phaseHandler = (value) =>
                {
                    StageManager.Instance.questDesc.text = value;
                };
                currentPhaseStrings[1].StringChanged += phaseHandler;
                chokingSound.Play();
                SeatMateStatus.Instance.interactionButton.SetActive(false);
                if (GameManager.Instance.gameMode == GameManager.GameMode.Simulation)
                {
                    SimulationGuideSystem.Instance.StartBlink(0);
                }
                break;

            case EatingPhase.Chewing:
                phaseHandler = (value) =>
                {
                    StageManager.Instance.questDesc.text = value;
                };
                currentPhaseStrings[0].StringChanged += phaseHandler;
                eatingSound.Play();
                break;
        }
        Debug.Log(currentPhaseEnum); 
    }

    public void Chewing()
    {
        if(currentPhaseEnum == EatingPhase.Idle)
        {
            SetPhase(EatingPhase.Chewing);
            Debug.Log("Coroutine jalan");
            if (chewingCoroutine != null)
            {
                StopCoroutine(chewingCoroutine);
                chewingCoroutine = null;
                Debug.Log("Coroutine terpaksa berhenti");
            }

            chewingCoroutine = StartCoroutine(ChewRoutine());
        }
        else if (currentPhaseEnum == EatingPhase.Chewing)
        {
            ScoreManager.Instance.TriggerDont(0);
            eatingSound.Stop();
            if (chewingCoroutine != null)
            {
                StopCoroutine(chewingCoroutine);
                chewingCoroutine = null;
                Debug.Log("Coroutine terpaksa berhenti");
            }
            SetPhase(EatingPhase.Choking);
        }

    }

    private IEnumerator ChewRoutine()
    {
        yield return new WaitForSeconds(7f);
        eatingSound.Stop();
        if (nextCourse && currentPhaseEnum != EatingPhase.Choking) 
        {
            SetPhase(EatingPhase.WaitingNapkin);
        }
        else if (!nextCourse && currentPhaseEnum != EatingPhase.Choking)
        {
            SetPhase(EatingPhase.Idle);
        }
        chewingCoroutine = null;
        
        Debug.Log("Coroutine berhenti");
    }

    public void SetHolding(bool hold)
    {
        if (hold)
            holdingCount++;
        else if(!hold)
            holdingCount--;

        holdingCount = Mathf.Max(holdingCount, 0);
        isHolding = holdingCount > 0;
    }

}
