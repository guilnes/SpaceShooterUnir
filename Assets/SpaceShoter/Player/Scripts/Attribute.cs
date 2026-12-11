using System;
using UnityEngine;

public class Attribute : MonoBehaviour
{

    [Header("Life")]
    [SerializeField] private int maxLifePoint = 3;
    [SerializeField] private GameObject shield;
    public int currentlifePoint {get; private set;}
    public static event Action<int> OnLifeChanged;

    public static event Action OnDeath;

    bool canDeath;
    
    [Header("Score")]
    public static int score {get; private set;}
    public static event Action<int> OnScoreAdd;

    void Awake()
    {
        score = 0;
        if(shield.activeSelf)
            shield.SetActive(false);
    }
    void Start()
    {
        currentlifePoint = maxLifePoint;
        OnLifeChanged?.Invoke(currentlifePoint);
        canDeath = true;
    }

    void OnEnable() => OnScoreAdd += DestroyEnemy; 
    void OnDisable() => OnScoreAdd -= DestroyEnemy; 

    public async void TakeDamage(int damage)
    {
        if (canDeath)
        {
            currentlifePoint = Mathf.Clamp(currentlifePoint - damage, 0, maxLifePoint);
            OnLifeChanged?.Invoke(currentlifePoint);
            canDeath = false;
            shield.SetActive(true);
            if(currentlifePoint <= 0)
            {
                OnDeath?.Invoke();
                score = 0;
            }
                
            await Awaitable.WaitForSecondsAsync(1f);
            canDeath = true;
            shield.SetActive(false);
        }
        
    }
    public void Healt(int amount)
    {
        currentlifePoint = Mathf.Clamp(currentlifePoint + amount, 0, maxLifePoint);
        OnLifeChanged?.Invoke(currentlifePoint);
    }

    public async void Shield()
    {
        canDeath = false;
        shield.SetActive(true);
        await Awaitable.WaitForSecondsAsync(6);
        canDeath = true;
        shield.SetActive(false);
    }
    
    public static void AddScore(int points)
    {
        OnScoreAdd?.Invoke(points);
    }

    private void DestroyEnemy(int Newscore)
    {
        score += Newscore;
    }
}
