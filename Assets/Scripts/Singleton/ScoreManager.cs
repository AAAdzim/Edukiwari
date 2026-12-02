using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;
using TMPro;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }
    
    [Header("Basic Settings")]
    public GameObject scoreDisplay;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI dosFinished;
    public TextMeshProUGUI dontsFinished;
    public AudioSource clearAudio;

    [Header("Notification UI")]
    public GameObject notificationPanel;
    public Image iconImage;
    public Sprite[] notifSprite;
    public TextMeshProUGUI notifText;
    public AudioSource dosNotif;
    public AudioSource dontsNotif;

    private Coroutine notifCoroutine;

    [Header("Do's Settings")]
    public DosClass[] dosClass;
    private List<int> triggeredDos = new List<int>();

    [Header("Don'ts Settings")]
    public DontsClass[] dontsClass;
    private List<int> triggeredDonts = new List<int>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        string username = PlayerLogged.loggedUsername;
        if (!string.IsNullOrEmpty(username) && GameManager.Instance.gameMode == GameManager.GameMode.Test)
        {
            int progress = PlayerPrefs.GetInt(username + "Progress", 0);
            if (progress < 2)
            {
                PlayerPrefs.SetInt(username + "Progress", 2);
                PlayerPrefs.Save();
                Debug.Log("Progress set to 2 (Test started, Simulation locked).");
            }
        }

        for (int i = 0; i < dosClass.Length; i++)
        {
            dosClass[i].indexToCall = i;
        }
        for (int i = 0; i < dontsClass.Length; i++)
        {
            dontsClass[i].indexToCall = i;
        }

        triggeredDos.Clear();
        triggeredDonts.Clear();
    }

    public void TriggerDo(int index)
    {
        if(GameManager.Instance.gameMode != GameManager.GameMode.Test || triggeredDos.Contains(index)) return;

        triggeredDos.Add(index);
        Debug.Log("Do's "+index+": "+dosClass[index].dosName);
        // ShowNotif(true, dosClass[index].dosName);
        dosClass[index].dosName.StringChanged += (value) =>
        {
            ShowNotif(true, value);
        };
        dosNotif.Play();
    }

    public void TriggerDont(int index)
    {
        if(GameManager.Instance.gameMode != GameManager.GameMode.Test || triggeredDonts.Contains(index)) return;

        triggeredDonts.Add(index);
        Debug.Log("Don'ts "+index+": "+dontsClass[index].dontsName);
        // ShowNotif(false, dontsClass[index].dontsName);
        dontsClass[index].dontsName.StringChanged += (value) =>
        {
            ShowNotif(false, value);
        };
        dontsNotif.Play();
    }

    public bool HasTriggeredDont(int index)
    {
        return triggeredDonts.Contains(index);
    }

    public void ShowNotif(bool isDo, string actionName)
    {
        if (notifCoroutine != null)
            StopCoroutine(notifCoroutine);

        notifCoroutine = StartCoroutine(ShowNotificationRoutine(isDo, actionName));
    }

    private IEnumerator ShowNotificationRoutine(bool isDo, string actionName)
    {
        iconImage.sprite = isDo ? notifSprite[0] : notifSprite[1];
        notifText.text = actionName;
        notificationPanel.SetActive(true);

        yield return new WaitForSeconds(3f);

        notificationPanel.SetActive(false);
        notifCoroutine = null;
    }

    public int FinalScore()
    {
        int finalScore = 0;
        finalScore += StageManager.Instance.stageTotalClearanceScore;
        

        foreach (int i in triggeredDos)
            finalScore += dosClass[i].point;

        foreach (int i in triggeredDonts)
            finalScore += dontsClass[i].point;

        Debug.Log("finalScore: "+finalScore);

        return finalScore;
    }

    public void ShowFinalScore()
    {
        scoreDisplay.SetActive(true);
        int finalScore = FinalScore();
        scoreText.text = finalScore.ToString();
        
        if(GameManager.Instance.gameMode == GameManager.GameMode.Test)
        {
            dosFinished.text = triggeredDos.Count+"/"+dosClass.Length;
            dontsFinished.text = triggeredDonts.Count+"/"+dontsClass.Length;
        }else if(GameManager.Instance.gameMode == GameManager.GameMode.Simulation)
        {
            dosFinished.text = "N/A";
            dontsFinished.text = "N/A";
        }

        SaveScore();

        clearAudio.Play();

        SeatMateStatus.Instance.StopRandomizing();
        SeatMateStatus.Instance.interactionButton.SetActive(false);
    }

    private void UpdateProgressAfterSave()
    {
        string username = PlayerLogged.loggedUsername;
        if (string.IsNullOrEmpty(username)) return;

        int progress = PlayerPrefs.GetInt(username + "Progress", 0);

        if (GameManager.Instance.gameMode == GameManager.GameMode.Simulation)
        {
            if (progress < 1) PlayerPrefs.SetInt(username + "Progress", 1); // Unlock Test
        }
        else if (GameManager.Instance.gameMode == GameManager.GameMode.Test)
        {
            PlayerPrefs.SetInt(username + "Progress", 3); // Lock semua
        }
    }

    public void SaveScore()
    {
        string username = PlayerLogged.loggedUsername;
        if (string.IsNullOrEmpty(username)) return;

        int existScore = 0;
        int finalScore = FinalScore();

        if (GameManager.Instance.gameMode == GameManager.GameMode.Simulation)
        {
            existScore = PlayerPrefs.GetInt(username + "SimScore", 0);
            if (existScore == null || finalScore > existScore)
                PlayerPrefs.SetInt(username + "SimScore", finalScore);
        }
        else if (GameManager.Instance.gameMode == GameManager.GameMode.Test)
        {
            existScore = PlayerPrefs.GetInt(username + "TestScore", 0);
            if (existScore == null || finalScore > existScore)
                PlayerPrefs.SetInt(username + "TestScore", finalScore);
        }

        UpdateProgressAfterSave();
        PlayerPrefs.Save();
    }
    
}
