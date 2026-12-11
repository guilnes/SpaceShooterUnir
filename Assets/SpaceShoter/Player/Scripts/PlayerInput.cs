using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShootInput : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] private GameObject prefabShot;

    [Header("InputsAction")]
    [SerializeField] private InputActionReference MoveAction;
    [SerializeField] private InputActionReference ShotAction;
    [SerializeField] private InputActionReference BombAction;

    [SerializeField] private InputActionReference PauseAction;

    [Header("AttPlayer")]
    [SerializeField] private float speed = 4f;
    [SerializeField] private Transform SpawnPositionShoot;

    public float speedAttack{get; private set;}

    Rigidbody2D rb2D;

    private Vector2 rawMovement;
    bool canShoot = true;
    bool isSpeed;

    public static bool isPausedGame {get; private set;}
    public static bool canPause;

    public static event Action<bool> OnPausedChanged;


    void Awake()
    {
        rb2D = GetComponent<Rigidbody2D>();   
        speedAttack = .5f;

        isPausedGame = false;
        Time.timeScale = 1f;
        canPause = true;
    }

    void OnEnable()
    {
        MoveAction.action.Enable();
        ShotAction.action.Enable();
        BombAction.action.Enable();
        PauseAction.action.Enable();

        MoveAction.action.started += OnMove;
        MoveAction.action.performed += OnMove;
        MoveAction.action.canceled += OnMove;

        ShotAction.action.started += OnShot;

        BombAction.action.started += OnBomb;

        //Menu UI

        PauseAction.action.started += OnPause;
    }

    

    void FixedUpdate()
    {
        rb2D.linearVelocity = rawMovement * speed;
        
    }
    void OnDisable()
    {
        MoveAction.action.started -= OnMove;
        MoveAction.action.performed -= OnMove;
        MoveAction.action.canceled -= OnMove;

        ShotAction.action.started -= OnShot;

        BombAction.action.started -= OnBomb;

        PauseAction.action.started -= OnPause;

        MoveAction.action.Disable();
        ShotAction.action.Disable();
        BombAction.action.Disable();
        PauseAction.action.Disable();
        
    }

    private void OnMove(InputAction.CallbackContext ctx)
    {
       rawMovement = ctx.ReadValue<Vector2>(); 
    }
    private void OnShot(InputAction.CallbackContext ctx)
    {
        if(!canShoot) return;
        Instantiate(prefabShot, SpawnPositionShoot.position, Quaternion.identity);
        canShoot = false;
        StartCoroutine(DelayShot(ChangeSpeedAttack(speedAttack)));
        
        
    }
    private void OnPause(InputAction.CallbackContext ctx)
    {
        if(!canPause) return;
        SetPause(!isPausedGame);
        
    }
    public static void SetPause(bool pauseState)
    {
        if(isPausedGame == pauseState) return;
        
        isPausedGame = pauseState;
        Time.timeScale = isPausedGame ? 0f : 1f;
        OnPausedChanged?.Invoke(isPausedGame);
    }
    public float ChangeSpeedAttack(float change)
    {
        return speedAttack = change;

    }
    private void OnBomb(InputAction.CallbackContext ctx)
    {
        
    }

    IEnumerator DelayShot(float speed)
    {
        yield return new WaitForSeconds(speed);
        canShoot = true;
    }
    
}
