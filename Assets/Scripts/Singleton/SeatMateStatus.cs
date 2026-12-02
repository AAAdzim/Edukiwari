using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;


public class SeatMateStatus : MonoBehaviour
{
    public static SeatMateStatus Instance { get; private set; }

    public enum SeatMateMood
    {
        Neutral,
        Happy,
        Angry
    }

    public enum SeatMateDo
    {
        Idle,
        Eating
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    [Header("Basic Settings")]
    public int moodMeter = 0;
    public GameObject interactionButton;
    public GameObject interactPanel;
    public GameObject[] seatmateFoods;
    public Transform seatMateSpawnpoint;
    private GameObject currentSeatMateFood;

    [Header("Enum Settings")]
    public SeatMateMood seatMateMood = SeatMateMood.Neutral;
    public SeatMateDo seatMateDo = SeatMateDo.Idle;

    [Header("UI Settings")]
    public Image moodIcon;
    public TextMeshProUGUI currentActivityText;
    public LocalizedString[] seatmateDoStrings;
    public Sprite[] moodImagesList;
    public Button[] chatButtons;

    [Header("Script Works")]
    public SeatMateInteraction seatMateInteraction;
    private Coroutine seatMateRoutine;
    private Coroutine randomizeRoutine;
    private bool isRunning = false;
    private bool isChatRandomizing = false;
    
    public void Start()
    {
        interactionButton.SetActive(true);
        StopRandomizing();
        SetMood(SeatMateMood.Neutral);
        SetSeatMateActivity(SeatMateDo.Idle);
        StartSeatMateRoutine();
        UpdateChat();
        StartRandomizing();
    }

    public void GoodMood( int interactionPoints)
    {
        moodMeter += interactionPoints;
        if (moodMeter >= 100)
        {
            SetMood(SeatMateMood.Happy);
        }
    }

    public void BadMood(int interactionPoints)
    {
        moodMeter -= interactionPoints;
        if (moodMeter <= -60)
        {
            SetMood(SeatMateMood.Angry);
        }
    }

    public void SetMood(SeatMateMood mood)
    {
        seatMateMood =  mood;
        switch (seatMateMood)
        {
            case SeatMateMood.Neutral:
                moodIcon.sprite = moodImagesList[0];
                break;

            case SeatMateMood.Happy:
                moodIcon.sprite = moodImagesList[1];
                ScoreManager.Instance.TriggerDo(3);
                interactionButton.SetActive(false);
                break;

            case SeatMateMood.Angry:
                moodIcon.sprite = moodImagesList[2];
                ScoreManager.Instance.TriggerDont(1);
                interactionButton.SetActive(false);
                break;
        }

    }
    public void SetSeatMateActivity(SeatMateDo activity)
    {
        if (seatMateDo == activity) return;

        seatMateDo = activity;
        switch (seatMateDo)
        {
            case SeatMateDo.Idle:
                seatmateDoStrings[0].StringChanged += (value) => 
                {
                    currentActivityText.text = value;
                };
                break;

            case SeatMateDo.Eating:
                seatmateDoStrings[1].StringChanged += (value) => 
                {
                    currentActivityText.text = value;
                };
                break;
        }
    }

    public void StartSeatMateRoutine()
    {
        if (seatMateRoutine == null)
        {
            isRunning = true;
            seatMateRoutine = StartCoroutine(SeatMateLoop());
        }
    }

    public void SeatMateStop()
    {
        isRunning = false;

        if (seatMateRoutine != null)
        {
            StopCoroutine(seatMateRoutine);
            seatMateRoutine = null;
        }

        SetSeatMateActivity(SeatMateDo.Idle);
        Debug.Log("SeatMate dihentikan.");
    }
    private IEnumerator SeatMateLoop()
    {
        while (isRunning)
        {
            float waitTime = Random.Range(10f, 20f);

            SeatMateDo randomActivity = Random.value > 0.5f ? SeatMateDo.Idle : SeatMateDo.Eating;
            SetSeatMateActivity(randomActivity);

            Debug.Log("Memulai Waktu tunggu: "+waitTime);
            Debug.Log("SeatMateDo: "+seatMateDo);
            yield return new WaitForSeconds(waitTime);
            Debug.Log("Waktu tunggu: Selesai");
            
        }
    }

    private void UpdateChat()
    {
        if (seatMateInteraction.chats.Length < chatButtons.Length)
        {
            Debug.LogError("ChatClass kurang dari jumlah button!");
            return;
        }

        int[] currentChatIndices = GetUniqueRandomIndices(chatButtons.Length, seatMateInteraction.chats.Length);

        for (int i = 0; i < chatButtons.Length; i++)
        {
            int index = currentChatIndices[i];
            TextMeshProUGUI btnText = chatButtons[i].GetComponentInChildren<TextMeshProUGUI>();
            if (btnText != null)
            {
                seatMateInteraction.chats[index].chatString.StringChanged += (localizedValue) =>
                {
                    btnText.text = localizedValue;
                };
            }

            chatButtons[i].onClick.RemoveAllListeners();
            chatButtons[i].onClick.AddListener(() => seatMateInteraction.TriggerChat(index));
        }
    }

    private int[] GetUniqueRandomIndices(int count, int max)
    {
        int[] indices = new int[count];
        System.Collections.Generic.List<int> available = new System.Collections.Generic.List<int>();
        for (int i = 0; i < max; i++) available.Add(i);

        for (int i = 0; i < count; i++)
        {
            int randIndex = Random.Range(0, available.Count);
            indices[i] = available[randIndex];
            available.RemoveAt(randIndex);
        }

        return indices;
    }

    private IEnumerator RandomizeChatRoutine()
    {
        isChatRandomizing = true;
        while (isChatRandomizing)
        {
            yield return new WaitForSeconds(15f);
            UpdateChat();
        }
    }

    public void StartRandomizing()
    {
        if (randomizeRoutine == null)
            randomizeRoutine = StartCoroutine(RandomizeChatRoutine());
    }

    public void StopRandomizing()
    {
        isChatRandomizing = false;
        if (randomizeRoutine != null)
        {
            StopCoroutine(randomizeRoutine);
            randomizeRoutine = null;
        }
    }

    public void ChangeSeatMateFood(int foodIndex)
    {
        if (seatmateFoods?.Length > 0 && foodIndex >= 0 && foodIndex < seatmateFoods.Length)
        {
            if (currentSeatMateFood) 
                Destroy(currentSeatMateFood);

            GameObject food = seatmateFoods[foodIndex];

            if (food != null) 
                currentSeatMateFood = Instantiate(seatmateFoods[foodIndex], seatMateSpawnpoint);
        }
        
    }
}
