using UnityEngine;

public class EnemyShot : MonoBehaviour
{
    [SerializeField] private float speed = 3f;
    [SerializeField] private float lifeTime = 3f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.up * (-speed * Time.deltaTime);
    }

    
    void OnTriggerEnter2D(Collider2D collision)
    {
        Attribute att = collision.gameObject.GetComponent<Attribute>();
        if(att == null) return;
        att.TakeDamage(1);
        Destroy(gameObject);
    }


}
