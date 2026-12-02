using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;
using TMPro;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

public class AccountManager : MonoBehaviour
{
    public static AccountManager Instance { get; private set; }

    [Header("Inputfield Section")]
    [SerializeField]private TMP_InputField usernameInputLogin;
    [SerializeField]private TMP_InputField passwordInputLogin;
    [SerializeField]private TMP_InputField usernameInputCreate;
    [SerializeField]private TMP_InputField passwordInputCreate;

    [Header("Text Field Section")]
    [SerializeField]private LocalizedString[] warningStrings;
    private TMP_Text displayText;
    private TMP_Text feedbackText;
    private TMP_Text simulationHighScoreText;
    private TMP_Text testHighScoreText;

    [Header("Area Section")]
    [SerializeField]private GameObject loginAllSection;
    [SerializeField]private GameObject warningText;
    [SerializeField]private GameObject welcomeText;
    [SerializeField]private GameObject loginMenu;
    [SerializeField]private GameObject createMenu;
    [SerializeField]private GameObject logoutMenu;
    [SerializeField]private GameObject mainMenuArea;

    [Header("Audio Section")]
    [SerializeField]private AudioSource correct;
    [SerializeField]private AudioSource wrong;

    [Header("Lock System Section")]
    [SerializeField]private GameObject simulationResultText;
    [SerializeField]private GameObject testResultText;
    [SerializeField]private Button simModeButton;
    [SerializeField]private Button testModeButton;
    [SerializeField]private GameObject simModeLockedOverlay;
    [SerializeField]private GameObject testModeLockedOverlay;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

    }

    public void Start() {
        feedbackText = warningText.GetComponent<TMP_Text>();
        displayText = welcomeText.GetComponent<TMP_Text>();
        simulationHighScoreText = simulationResultText.GetComponent<TMP_Text>();
        testHighScoreText = testResultText.GetComponent<TMP_Text>();

        if (!string.IsNullOrEmpty(PlayerLogged.loggedUsername))
        {
            
            warningStrings[0].StringChanged += (value) => 
            { 
                displayText.text = value+" "+PlayerLogged.loggedUsername; 
            };
            mainMenuArea.SetActive(true);  
            loginAllSection.SetActive(false);
            ShowSavedResults();
            Unlockables();
            

        }else
        {
            mainMenuArea.SetActive(false);  
            loginAllSection.SetActive(true);
        }
    }

    public void Clear()
    {
        usernameInputCreate.text = "";
        passwordInputCreate.text = "";
        usernameInputLogin.text = "";
        passwordInputLogin.text = "";
    }
    public void CreateAccount()
    {
        string username = usernameInputCreate.text;
        string password = passwordInputCreate.text;

        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            wrong.Play();
            warningText.SetActive(true);
            
            warningStrings[1].StringChanged += (value) => 
            { 
                feedbackText.text = value; 
            };
            return;
        }

        if (PlayerPrefs.HasKey(username))
        {
            wrong.Play();
            warningText.SetActive(true);
            
            warningStrings[2].StringChanged += (value) => 
            { 
                feedbackText.text = value; 
            };

            return;
        }

        PlayerPrefs.SetString(username, password);
        PlayerPrefs.SetInt(username + "Progress", 0);
        warningText.SetActive(false);
        createMenu.SetActive(false);
        loginMenu.SetActive(true);
    }

    public void Login()
    {
        string username = usernameInputLogin.text;
        string password = passwordInputLogin.text;

        if (PlayerPrefs.HasKey(username))
        {
            string storedPassword = PlayerPrefs.GetString(username);

            if (storedPassword == password)
            {
                correct.Play();
                PlayerLogged.loggedUsername = username;
                
                warningStrings[0].StringChanged += (value) => 
                { 
                    displayText.text = value+" "+PlayerLogged.loggedUsername; 
                };

                usernameInputLogin.text = "";
                passwordInputLogin.text = "";
                
                warningText.SetActive(false);
                loginAllSection.SetActive(false);
                logoutMenu.SetActive(true);
                mainMenuArea.SetActive(true);  

                ShowSavedResults();

                Unlockables();

            }
            else
            {
                warningText.SetActive(true);
                
                warningStrings[3].StringChanged += (value) => 
                { 
                    feedbackText.text = value; 
                };

                wrong.Play();
            }
        }
        else
        {
            warningText.SetActive(true);
            
            warningStrings[4].StringChanged += (value) => 
            { 
                feedbackText.text = value; 
            };

            wrong.Play();
        }
    }

    public void LogOut()
    {
        PlayerLogged.loggedUsername = null;
        warningText.SetActive(false);
        loginAllSection.SetActive(true);
        logoutMenu.SetActive(false);

        mainMenuArea.SetActive(false);  
    }

    public void ShowSavedResults()
    {
        string username = PlayerLogged.loggedUsername;
        if (string.IsNullOrEmpty(username)) return;
        
        int simulationHighScore = PlayerPrefs.GetInt(username+"SimScore", 0);
        simulationHighScoreText.text = simulationHighScore.ToString();

        int testHighScore = PlayerPrefs.GetInt(username+"TestScore", 0);
        testHighScoreText.text = testHighScore.ToString();
    }

    // ======================
    // 🔑 PROGRESS SYSTEM
    // 0 = awal, sim open, test locked
    // 1 = sim selesai, sim still open, test unlocked
    // 2 = test started, sim locked, test still open
    // 3 = test selesai, semua locked
    // ======================

    private void GetLockStateFromProgress(int progress, out bool simLocked, out bool testLocked)
    {
        switch (progress)
        {
            case 0: simLocked = false; testLocked = true; break;
            case 1: simLocked = false; testLocked = false; break;
            case 2: simLocked = true;  testLocked = false; break;
            case 3: simLocked = true;  testLocked = true; break;
            default: simLocked = false; testLocked = true; break;
        }
    }

    public void Unlockables()
    {
        string username = PlayerLogged.loggedUsername;
        if (string.IsNullOrEmpty(username)) return;

        int progress = PlayerPrefs.GetInt(username + "Progress", 0);
        bool simLocked, testLocked;
        GetLockStateFromProgress(progress, out simLocked, out testLocked);
        SetModeUIState(simLocked, testLocked);
    }

    private void SetModeUIState(bool simLocked, bool testLocked)
    {
        if (simModeButton) simModeButton.interactable = !simLocked;
        if (testModeButton) testModeButton.interactable = !testLocked;

        if (simModeLockedOverlay) simModeLockedOverlay.SetActive(simLocked);
        if (testModeLockedOverlay) testModeLockedOverlay.SetActive(testLocked);
    }

    private void UpdateModeButtons()
    {
        string username = PlayerLogged.loggedUsername;
        int progress = PlayerPrefs.GetInt(username + "Progress", 0);

        if (progress == 0)
        {
            // Awal: Simulation unlocked, Test locked
            simModeButton.interactable = true;
            testModeButton.interactable = false;
        }
        else if (progress == 1)
        {
            // Setelah Simulation selesai: kedua mode terbuka
            simModeButton.interactable = true;
            testModeButton.interactable = true;
        }
        else if (progress == 3)
        {
            // Setelah Test selesai: semua terkunci
            simModeButton.interactable = false;
            testModeButton.interactable = false;
        }
    }

    public void ResetScore()
    {
        string username = PlayerLogged.loggedUsername;

        if (!string.IsNullOrEmpty(username))
        {
            PlayerPrefs.DeleteKey(username + "SimScore");
            PlayerPrefs.DeleteKey(username + "TestScore");
            PlayerPrefs.SetInt(username + "Progress", 0);
            PlayerPrefs.Save();

            int simulationHighScore = PlayerPrefs.GetInt(username+"SimScore",0);
            simulationHighScoreText.text = simulationHighScore.ToString();

            int testHighScore = PlayerPrefs.GetInt(username+"TestScore",0);
            testHighScoreText.text = testHighScore.ToString();

            Unlockables();

            Debug.Log("Score berhasil direset untuk " + username);
        }
        else
        {
            Debug.LogWarning("Tidak ada user yang login.");
        }

    }

}
