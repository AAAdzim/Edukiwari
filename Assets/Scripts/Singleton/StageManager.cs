using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;
using TMPro;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

public class StageManager : MonoBehaviour
{
    public static StageManager Instance { get; private set; }

    [Header("Stage Settings")]
    public Stages[] stages;
    public GameObject[] cutleries;
    public Transform[] cutleriesSpawns;
    public GameObject[] breadObjects;
    public GameObject breadCourse;
    public Transform stageSpawnpoint;
    public GameObject butterKnife;
    public AudioSource nextStageAudio;
    [HideInInspector] public int stageTotalClearanceScore = 0;
    private GameObject currentMain, currentLeft, currentRight;
    private GameObject currentStage;

    [Header("Stage HUD")]
    public Image iconImage;
    public Sprite[] imageList;
    public TextMeshProUGUI stageText;
    public TextMeshProUGUI questDesc;
    [HideInInspector] public string stageQuest;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public IEnumerator Start()
    {
        yield return null;

        SetActiveStage(0);
        SimulationGuideSystem.Instance.UIActive(0);

        if (GameManager.Instance.gameMode == GameManager.GameMode.Simulation)
        {
            SimulationGuideSystem.Instance.StartBlink(2);
        }
    }

    public void SetActiveStage(int activeIndex)
    {
        if (stages?.Length > 0 && activeIndex >= 0 && activeIndex < stages.Length)
        {
            if (currentMain) Destroy(currentMain);
            if (currentLeft) Destroy(currentLeft);
            if (currentRight) Destroy(currentRight);
            if (currentStage) Destroy(currentStage);

            Stages stage = stages[activeIndex];

            BnbSet(activeIndex);

            if (stage.stageItem != null) currentStage = Instantiate(stage.stageItem, stageSpawnpoint);

            if (stage.mainItemName != null && currentStage != null) currentMain = currentStage.transform.Find(stage.mainItemName)?.gameObject; 
            if (stage.leftItemName != null) currentLeft = GameObject.Find(stage.leftItemName);
            if (stage.rightItemName != null) currentRight = GameObject.Find(stage.rightItemName);

            // Daftarkan listener sekali
            stages[activeIndex].questDescription.StringChanged += (localizedValue) =>
            {
                PhaseHUD(activeIndex, stages[activeIndex].stageName, localizedValue);
            };


            nextStageAudio.Play();

            Debug.Log($"Stage '{stage.stageName}' activated.");
        }
    }

    public void SpawnCutleries()
    {
        for (int i = 0; i < cutleries.Length; i++)
        {
            if (cutleries[i] != null) Instantiate(cutleries[i], cutleriesSpawns[i]);
            
        }
    }

    public void PhaseHUD(int activeIndex, string phaseName, string quest)
    {
        iconImage.sprite = imageList[activeIndex];
        stageText.text = phaseName;
        stageQuest = quest;

        if (PlayerStatus.Instance.currentPhaseEnum != PlayerStatus.EatingPhase.Chewing && PlayerStatus.Instance.currentPhaseEnum != PlayerStatus.EatingPhase.Choking)
            questDesc.text = stageQuest;
    }

    public void BnbSet(int activeIndex)
    {
        if(activeIndex != 4) return;

        butterKnife.transform.SetParent(breadCourse.transform);
        foreach (var item in breadObjects) 
        {
            if(item != null) item.transform.SetParent(breadCourse.transform);
        }
        
        if (GameManager.Instance.gameMode == GameManager.GameMode.Simulation)
        {
            SimulationGuideSystem.Instance.StopBlink(2);
        }

        Destroy(breadCourse);
    }
    public void AppetizerStage()
    {
        SetActiveStage(1);
        SimulationGuideSystem.Instance.UIActive(1);
        SeatMateStatus.Instance.ChangeSeatMateFood(0);
        if (GameManager.Instance.gameMode == GameManager.GameMode.Simulation)
        {
            SimulationGuideSystem.Instance.StartBlink(3);
        }
    }
    public void SoupStage()
    {
        SetActiveStage(2);
        SimulationGuideSystem.Instance.UIActive(2);
        SeatMateStatus.Instance.ChangeSeatMateFood(1);
        if (GameManager.Instance.gameMode == GameManager.GameMode.Simulation)
        {
            SimulationGuideSystem.Instance.StartBlink(4);
        }
    }
    public void MainDishStage()
    {
        SetActiveStage(3); 
        SimulationGuideSystem.Instance.UIActive(3);
        SeatMateStatus.Instance.ChangeSeatMateFood(2);
        if (GameManager.Instance.gameMode == GameManager.GameMode.Simulation)
        {
            SimulationGuideSystem.Instance.StartBlink(5);
        }
    }
    public void DessertStage()
    {
        SetActiveStage(4);
        SimulationGuideSystem.Instance.UIActive(4);
        SeatMateStatus.Instance.ChangeSeatMateFood(3);
        if (GameManager.Instance.gameMode == GameManager.GameMode.Simulation)
        {
            SimulationGuideSystem.Instance.StartBlink(6);
        }
    }


    
}
