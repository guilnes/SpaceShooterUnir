using UnityEngine;
using UnityEngine.UIElements;

public class ParalaxText : MonoBehaviour
{

    [SerializeField] private float velocity = 2f;
    
    
    private float longitudeSprite;
    private Vector3 firstPosition;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        firstPosition = transform.position;
        SpriteRenderer render = GetComponent<SpriteRenderer>();

        longitudeSprite = render.sprite.bounds.size.y;
    }

    // Update is called once per frame
    void Update()
    {
        float movement =    Mathf.Repeat(Time.time * velocity, longitudeSprite);

        Vector3 direction = Vector3.down;

        transform.position = firstPosition + direction * movement;
    }
}
