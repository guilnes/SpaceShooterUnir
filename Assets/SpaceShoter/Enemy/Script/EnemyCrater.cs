using UnityEngine;

public class EnemyCrater : MonoBehaviour
{
    [SerializeField] private float speed = 3f;
    [SerializeField] private float lifeTime = 3f;

    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.up * (-speed * Time.deltaTime);
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        Attribute att = collision.gameObject.GetComponent<Attribute>();
        if (att == null) return;
        att.TakeDamage(1);

    }
}
