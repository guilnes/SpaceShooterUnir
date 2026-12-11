using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class SubMenu : MonoBehaviour
{
    [SerializeField] private GameObject menu;
    [SerializeField] private GameObject newButton;
    [SerializeField] private LoadScreen loadScreen;

    void Awake()
    {
        loadScreen = GetComponent<LoadScreen>();
        Transform child = menu.transform.Find("Ground/Title");
        if(child != null)
        {
            TMP_Text menuName = child.GetComponent<TMP_Text>();
            menuName.text = "Sub Menu";
        }

    }
    void OnEnable() 
    {
        PlayerShootInput.OnPausedChanged += UploadStateMenu;
        Attribute.OnDeath += UnDeath;
    }
    void OnDisable()
    {
        PlayerShootInput.OnPausedChanged -= UploadStateMenu;
        Attribute.OnDeath -= UnDeath;   
    } 
   
    private void UploadStateMenu(bool state)
    {
        menu.SetActive(state);
               
    }

    public void Continued()
    {
        PlayerShootInput.SetPause(false);
    }
    public void Reload()
    {
        PlayerShootInput.canPause = false;
        PlayerShootInput.SetPause(false);
        loadScreen.SetLoadScene(SceneManager.GetActiveScene().name);
    }

    public async void UnDeath()
    {
        PlayerShootInput.canPause = false;
        PlayerShootInput.SetPause(true);
        UploadStateMenu(true);
        EventSystem.current.SetSelectedGameObject(newButton);    
        Transform noButton = menu.transform.Find("Ground/Continuar");
        if(noButton != null)
        {
            noButton.gameObject.SetActive(false);
        }
        await Awaitable.WaitForSecondsAsync(.2f);
    
    }

}
