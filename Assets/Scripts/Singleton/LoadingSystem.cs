using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class LoadingSystem : MonoBehaviour
{
    public static LoadingSystem Instance { get; private set; }

    [Header("Loading UI")]
    public GameObject loadingScreen;
    public CanvasGroup loadingCanvasGroup;

    private void Awake() {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public IEnumerator Start()
    {
        if (GameManager.Instance.gameMode != GameManager.GameMode.Tutorial)
        {
            loadingScreen.SetActive(true);
            loadingCanvasGroup.alpha = 1f;

            yield return FadeCanvas(1f, 0f, 0.5f);
            loadingScreen.SetActive(false);
        }
    }

    public void LoadScene(int sceneId)
    {
        StartCoroutine(LoadSceneRoutine(sceneId));
    }
    
    private IEnumerator LoadSceneRoutine(int sceneId)
    {
        loadingScreen.SetActive(true);
        loadingCanvasGroup.alpha = 0f;
        
        yield return FadeCanvas(0f, 1f, 0.5f);

        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneId);
        operation.allowSceneActivation = false;

        while (operation.progress < 0.9f)
            yield return null;

        operation.allowSceneActivation = true;
        yield return new WaitUntil(() => operation.isDone);
        
    }

    private IEnumerator FadeCanvas(float from, float to, float duration)
    {
        float time = 0f;
        while (time < duration)
        {
            loadingCanvasGroup.alpha = Mathf.Lerp(from, to, time / duration);
            time += Time.deltaTime;
            yield return null;
        }
        loadingCanvasGroup.alpha = to;
    }

}
