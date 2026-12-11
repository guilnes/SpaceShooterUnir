using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System;

public class LoadScreen : MonoBehaviour
{
    [SerializeField] private GameObject Screen;
    [SerializeField] private Slider progressBar;
    [SerializeField] private TMP_Text txt;
    [SerializeField] private float timeMinLoad = 3f;
    public void SetLoadScene(string SceneName)
    {
        StartCoroutine(LoadSceneAsync(SceneName));
    }
    IEnumerator LoadSceneAsync(string name)
    {
        Screen.SetActive(true);
        progressBar.value = 0f;
        txt.text = "0%";

        AsyncOperation operation = SceneManager.LoadSceneAsync(name);
        operation.allowSceneActivation = false;

        float timeElapsed = 0f;
        float progresVisual = 0f;

        
        while (!operation.isDone)
        {
            timeElapsed += Time.unscaledDeltaTime;
            
            float progressValue = Mathf.Clamp01(operation.progress / .9f);
            float progressTime = Mathf.Clamp01(timeElapsed / timeMinLoad);

            float obj = Mathf.Min(progressValue, progressTime);

            progresVisual = Mathf.MoveTowards(progresVisual, obj, Time.unscaledDeltaTime * 1.5f);

            progressBar.value = progresVisual;
            txt.text = Mathf.RoundToInt(progresVisual * 100f) + "%";

            if(progresVisual >= 1f && progressValue >= 1f)
                operation.allowSceneActivation = true;
            yield return null;
            
        }
    }
}
