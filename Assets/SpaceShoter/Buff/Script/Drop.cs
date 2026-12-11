using System.Collections;
using UnityEngine;

public class Drop : MonoBehaviour
{
    [SerializeField] private float speed = 3f;
    [SerializeField] private float lifeTime = 3f;
    [SerializeField] private ETypeBuff type;

    PlayerShootInput player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.up * (-speed * Time.deltaTime);   
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.layer == LayerMask.NameToLayer("Player"))
        {
           player =  collision.GetComponent<PlayerShootInput>();
           Attribute playerAtt = collision.GetComponent<Attribute>();
           switch(type)
            {
                case ETypeBuff.oneNewlife:
                    playerAtt.Healt(1);
                    break;
                case ETypeBuff.upSpeed:
                    player.ChangeSpeedAttack(.25f);
                    StartCoroutine(Delay());
                    break;
                case ETypeBuff.shield:
                    playerAtt.Shield();
                    break;
                
            }
            Destroy(gameObject);
        }
    }

    IEnumerator Delay()
    {
        yield return new WaitForSeconds(10);
        Debug.Log("dddddd");
        player.ChangeSpeedAttack(.5f);
    }
}
