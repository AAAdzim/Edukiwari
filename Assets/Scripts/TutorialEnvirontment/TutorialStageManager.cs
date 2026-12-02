using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using UnityEngine.Localization.Settings;
using TMPro;

public class TutorialStageManager : MonoBehaviour
{
    public static TutorialStageManager Instance { get; private set; }

    public Stages[] stages;
    public Transform stageSpawnpoint;
    public AudioMixer audioMixer;
    [SerializeField] private TMP_Dropdown dropdownLanguage;
    private float soundVolume = 0.5f;
    private float musicVolume = 0.5f;
    private GameObject currentMain, currentLeft, currentRight;
    private GameObject currentStage;
    private bool active;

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
        if (PlayerPrefs.HasKey("musicVolume") || PlayerPrefs.HasKey("soundVolume"))
        {
            LoadVolume();            
        }else
        {
            MusicSettings();
            SoundSettings();
        }

        dropdownLanguage.ClearOptions();

        int id_lang = 0;
        foreach (var item in LocalizationSettings.AvailableLocales.Locales)
        {
            TMP_Dropdown.OptionData data = new TMP_Dropdown.OptionData();
            data.text = item.LocaleName;
            dropdownLanguage.options.Add(data);

            if (item.Identifier == LocalizationSettings.SelectedLocale.Identifier)
            {
                dropdownLanguage.value = id_lang;
                dropdownLanguage.captionText.text = item.LocaleName.ToString(); 
            }
            id_lang++;
        }

        UpdateLanguage();

        SetActiveStage(0);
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

            if (stage.stageItem != null) currentStage = Instantiate(stage.stageItem, stageSpawnpoint);

            currentMain = currentStage.transform.Find(stage.mainItemName)?.gameObject;
            currentLeft = currentStage.transform.Find(stage.leftItemName)?.gameObject;
            currentRight = currentStage.transform.Find(stage.rightItemName)?.gameObject;

        }
    }

    private void MusicSettings()
    {
        audioMixer.SetFloat("music", Mathf.Log10(musicVolume)*20);
    }

    private void SoundSettings()
    {
        audioMixer.SetFloat("sound", Mathf.Log10(soundVolume)*20);
    }

    private void LoadVolume()
    {
        musicVolume = PlayerPrefs.GetFloat("musicVolume");
        soundVolume = PlayerPrefs.GetFloat("soundVolume");

        MusicSettings();
        SoundSettings();
    }

    public void LanguageSettings()
    {
        int langSetting = dropdownLanguage.value;
        PlayerPrefs.SetInt("langSetting", langSetting);
        PlayerPrefs.Save();

        UpdateLanguage();
    }

    public void UpdateLanguage()
    {
        if (active) return;
        dropdownLanguage.value = PlayerPrefs.GetInt("langSetting",0);
        dropdownLanguage.RefreshShownValue();
        StartCoroutine(ChangingLang(dropdownLanguage.value));
    }

    IEnumerator ChangingLang(int id)
    {
        active = true;
        yield return LocalizationSettings.InitializationOperation;
        LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.Locales[id];
        active = false;
    }

}
