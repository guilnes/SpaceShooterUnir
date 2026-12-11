//using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public enum ETypeBuff
{
    oneNewlife,
    upSpeed,
    shield,
}

public class Enemy : MonoBehaviour
{
    [SerializeField] private float speed = 3f;
    [SerializeField] private float lifeTime = 3f;
    [SerializeField] private GameObject shotPrefab;
    [SerializeField] private List<GameObject> dropPrefab;
    [SerializeField] private Transform spawmer;

    private bool isDead = false;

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
        if (isDead) return;

        if (collision.gameObject.CompareTag("Shot"))
        {
            Attribute.AddScore(1);
            Droping();
            Destroy(gameObject);

        }



    }
    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("BarrierPlayer"))
        {
            speed = 1f;
            if (gameObject.activeSelf)
                StartCoroutine(LoopShot());
        }

    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (isDead) return;

        Attribute att = collision.gameObject.GetComponent<Attribute>();
        if (att == null) return;
        att.TakeDamage(1);
        Destroy(gameObject);

    }

    private void Droping()
    {
        if (Attribute.score > 0 && Attribute.score % 5 == 0)
        {
            int idBuff = Random.Range(0, 4);

            if (idBuff > 2) return;
            switch (idBuff)
            {
                case 0:
                    InstanciateBuff(dropPrefab[idBuff]);
                    break;
                case 1:
                    InstanciateBuff(dropPrefab[idBuff]);
                    break;
                case 2:
                    InstanciateBuff(dropPrefab[idBuff]);
                    break;
            }
        }
        else
        {
            return;
        }

    }
    private void InstanciateBuff(GameObject dropPrefab)
    {
        Instantiate(dropPrefab, transform.position, Quaternion.identity);
    }

    IEnumerator LoopShot()
    {
        while (true)
        {
            Instantiate(shotPrefab, spawmer.position, Quaternion.identity);
            yield return new WaitForSeconds(1f);
        }
    }


}
