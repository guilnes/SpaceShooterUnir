using System.Collections;
using UnityEngine;

public class EnemyInstatiator : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private Transform left;
    [SerializeField] private Transform right;
    [SerializeField] private float CoolDown = 3f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(SetSpawnEnemy(CoolDown));
    }

    IEnumerator SetSpawnEnemy(float time)
    {
        while (true)
        {
            yield return new WaitForSeconds(time);

            float randomX = Random.Range(left.position.x, right.position.x);
            float randomY = Random.Range(left.position.y, right.position.y);

            Vector3 spawnPosition = new Vector3(randomX, randomY, 0f);
            
            Instantiate(enemyPrefab, spawnPosition, enemyPrefab.transform.rotation);
        }   
    }
}
