using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class MainMenu : MonoBehaviour
{
    [SerializeField] private GameObject salir;
    private LoadScreen loadScreen;

    void Awake()
    {
#if UNITY_WEBGL
        salir.SetActive(false);
#endif
    }
    void Start()
    {
        loadScreen = GetComponent<LoadScreen>();
    }
    public async void LoadScene(string sceneName)
    {
        Time.timeScale = 1f;
        PlayerShootInput.SetPause(false);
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
