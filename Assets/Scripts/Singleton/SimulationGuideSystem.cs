using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SimulationGuideSystem : MonoBehaviour
{
    public static SimulationGuideSystem Instance { get; private set; }

    [Header("Global Blink Settings")]
    public Material emissionMat;
    public float onDuration = 0.5f;
    public float offDuration = 0.5f;

    public List<BlinkableObject> blinkables = new List<BlinkableObject>();

    [Header("UI Items")]
    public GameObject[] uiItems;

    private void Awake() 
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
    
    public void Start()
    {   
        if (GameManager.Instance.gameMode == GameManager.GameMode.Test)
        {
            uiItems = null;
            Debug.Log("uiItems Null");
        }
    }

    public void StartBlink(int id)
    {
        if (GameManager.Instance.gameMode == GameManager.GameMode.Test) return;
        foreach (var b in blinkables)
        {
            if (b.blinkId == id)
                b.LightenUp();
        }
    }

    public void StopBlink(int id)
    {
        foreach (var b in blinkables)
        {
            if (b.blinkId == id)
                b.LightenDown();
        }
    }

    public void StopAll()
    {
        foreach (var b in blinkables)
            b.LightenDown();
    }

    public void UIActive(int uiIndex)
    {
        if (uiItems == null || uiIndex >= uiItems.Length || GameManager.Instance.gameMode != GameManager.GameMode.Simulation) return;

        for (int i = 0; i < uiItems.Length; i++)
        {
            if (uiItems[i] != null)
                uiItems[i].SetActive(i == uiIndex); 
        }
    }
}
