using UnityEngine;

public class LevelManager : MonoBehaviour
{
    [SerializeField] private GameObject level1;
    [SerializeField] private GameObject level2;
    [SerializeField] private GameObject level3;

    void Awake()
    {
        if(level1.activeSelf) level1.SetActive(false);
        if(level2.activeSelf) level2.SetActive(false);
        if(level3.activeSelf) level3.SetActive(false);

    }
    void Update()
    {
        if(level1.activeSelf && level2.activeSelf && level3.activeSelf) return;

        if(Attribute.score == 10) level1.SetActive(true);

        if(Attribute.score == 20) level2.SetActive(true);

        if(Attribute.score == 35) level3.SetActive(true);
    }
}
