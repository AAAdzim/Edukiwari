using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using UnityEngine.Localization.Settings;
using TMPro;


public class OptionSetting : MonoBehaviour
{
    public static OptionSetting Instance { get; private set; }

    [SerializeField] private TMP_Dropdown dropdownLanguage;
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private Slider sliderMusic;
    [SerializeField] private Slider sliderSound;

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
    void Start()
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
    }

    public void LanguageSettings()
    {
        int langSetting = dropdownLanguage.value;
        PlayerPrefs.SetInt("langSetting", langSetting);
        PlayerPrefs.Save();

        UpdateLanguage();
    }

    public void MusicSettings()
    {
        float musicVolume = sliderMusic.value;
        audioMixer.SetFloat("music", Mathf.Log10(musicVolume)*20);
        PlayerPrefs.SetFloat("musicVolume", musicVolume);

    }

    public void SoundSettings()
    {
        float soundVolume = sliderSound.value;
        audioMixer.SetFloat("sound", Mathf.Log10(soundVolume)*20);
        PlayerPrefs.SetFloat("soundVolume", soundVolume);
    }

    public void LoadVolume()
    {
        sliderMusic.value = PlayerPrefs.GetFloat("musicVolume");
        sliderSound.value = PlayerPrefs.GetFloat("soundVolume");

        MusicSettings();
        SoundSettings();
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
