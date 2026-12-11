using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class LifeGrid : MonoBehaviour
{
    [SerializeField] private GameObject ImagePrefab;
    [SerializeField] private TMP_Text textScore;
    int newScore;

    private List<GameObject> instantiateIcons = new List<GameObject>();

    void Awake()
    {
        textScore.text = "Score: 0";
    }

    void OnEnable()
    {
     Attribute.OnLifeChanged += UpdateLifeGridUI; 
     Attribute.OnScoreAdd += UpdateScore;  
    }
    void OnDisable()
    {
        Attribute.OnLifeChanged -= UpdateLifeGridUI;
        Attribute.OnScoreAdd -= UpdateScore;
    } 

    private void UpdateLifeGridUI(int life)
    {
        while (instantiateIcons.Count < life)
        {
            GameObject newIcon = Instantiate(ImagePrefab, transform);
            instantiateIcons.Add(newIcon);
        }

        while (instantiateIcons.Count > life)
        {
            int endIndice = instantiateIcons.Count - 1;
            GameObject deleteIcon = instantiateIcons[endIndice];

            instantiateIcons.RemoveAt(endIndice);
            Destroy(deleteIcon);
        }
    }

    private void UpdateScore(int score)
    {
         newScore += score; 
        textScore.text = "Score: " + newScore;
    }
}
