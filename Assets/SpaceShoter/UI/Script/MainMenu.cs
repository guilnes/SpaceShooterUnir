using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class MainMenu : MonoBehaviour
{
    private LoadScreen loadScreen;

    void Start()
    {
        loadScreen = GetComponent<LoadScreen>();
    }
    public async void LoadScene(string sceneName)
    {
    if(FindFirstObjectByType<PlayerShootInput>() != null)
        {
            PlayerShootInput.SetPause(false);
        }
        await Awaitable.WaitForSecondsAsync(.2f);
            
        loadScreen.SetLoadScene(sceneName);
    }

    public void ExitGame()
    {
        if(FindFirstObjectByType<PlayerShootInput>() != null)
            PlayerShootInput.SetPause(false);
#if UNITY_EDITOR

        EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
