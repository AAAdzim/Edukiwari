using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;

public class ManualBookSystem : MonoBehaviour
{
    public enum PageType {Control, Gameplay, Manner};

    [Header("Page Type")]
    public PageType currentPageType;

    [Header("Page List")]
    public GameObject[] controlPages;
    public GameObject[] gameplayPages;
    public GameObject[] mannerPages;

    [Header("Page Works")]
    public int currentPage =  0;
    public AudioSource pageFlipSound;

    [Header("Button Works")]
    public GameObject nextButton;
    public GameObject previousButton;
    public Button controlButton;
    public Button gameplayButton;
    public Button mannerButton;
    public Image controlPanel;
    public Image gameplayPanel;
    public Image mannerPanel;

    public void Start()
    {
        ResetPages();
    }

    public void NextPage()
    {
        currentPage++;

        switch (currentPageType)
        {
            case PageType.Control:
                HideAllPages(controlPages, gameplayPages,mannerPages);
                controlPages[currentPage].SetActive(true);
                ButtonDisplay(controlPages);
                break;

            case PageType.Gameplay:
                HideAllPages(controlPages, gameplayPages,mannerPages);
                gameplayPages[currentPage].SetActive(true);
                ButtonDisplay(gameplayPages);
                break;

            case PageType.Manner:
                HideAllPages(controlPages, gameplayPages,mannerPages);
                mannerPages[currentPage].SetActive(true);
                ButtonDisplay(mannerPages);
                break;
        }

        pageFlipSound.Play();
    }

    public void PreviousPage()
    {
        currentPage--;

        switch (currentPageType)
        {
            case PageType.Control:
                HideAllPages(controlPages, gameplayPages,mannerPages);
                controlPages[currentPage].SetActive(true);
                ButtonDisplay(controlPages);
                break;

            case PageType.Gameplay:
                HideAllPages(controlPages, gameplayPages,mannerPages);
                gameplayPages[currentPage].SetActive(true);
                ButtonDisplay(gameplayPages);
                break;

            case PageType.Manner:
                HideAllPages(controlPages, gameplayPages,mannerPages);
                mannerPages[currentPage].SetActive(true);
                ButtonDisplay(mannerPages);
                break;
        }

        pageFlipSound.Play();
    }

    public void ButtonDisplay(GameObject[] listPages)
    {
        if (currentPage == 0)
        {
            nextButton.SetActive(true);
            previousButton.SetActive(false);
        }else if (currentPage > 0 && currentPage < listPages.Length - 1)
        {
            nextButton.SetActive(true);
            previousButton.SetActive(true);
        }else if (currentPage == listPages.Length - 1)
        {
            nextButton.SetActive(false);
            previousButton.SetActive(true);
        }else if (currentPage == 0 && currentPage == listPages.Length - 1)
        {
            nextButton.SetActive(false);
            previousButton.SetActive(false);
        }
    }

    public void HideAllPages(params GameObject[][] allPageTypes)
    {
        foreach (var pages in allPageTypes)
            foreach (var item in pages)
                item.SetActive(false);
    }

    private void UpdateTypeButtons()
    {
        controlButton.interactable = (currentPageType != PageType.Control);
        gameplayButton.interactable = (currentPageType != PageType.Gameplay);
        mannerButton.interactable  = (currentPageType != PageType.Manner);

        controlPanel.color = (currentPageType == PageType.Control) ? Color.black : Color.white;
        gameplayPanel.color = (currentPageType == PageType.Gameplay) ? Color.black : Color.white;
        mannerPanel.color  = (currentPageType == PageType.Manner) ? Color.black : Color.white;
    }

    public void ChangePageType(int pageType)
    {
        currentPageType = (PageType)pageType;
        currentPage =  0;

        HideAllPages(controlPages, gameplayPages, mannerPages);

        switch (currentPageType)
        {
            case PageType.Control:
                
                if (controlPages.Length > 0) 
                    controlPages[0].SetActive(true);
                
                ButtonDisplay(controlPages);
                break;

            case PageType.Gameplay:
                if (gameplayPages.Length > 0) 
                    gameplayPages[0].SetActive(true);
                
                ButtonDisplay(gameplayPages);
                break;

            case PageType.Manner:
                if (mannerPages.Length > 0) 
                    mannerPages[0].SetActive(true);
                
                ButtonDisplay(mannerPages);
                break;
        }

        UpdateTypeButtons();
    }

    public void ResetPages()
    {
        ChangePageType(0);
    }

}
