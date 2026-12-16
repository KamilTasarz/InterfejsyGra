using UnityEngine;

public class EnemyScript : MonoBehaviour
{
    public float speed = 5.0f;
    void Update()
    {
        transform.position += transform.forward * speed * Time.deltaTime;
    }

    private void OnDestroy()
    {
        EnemyManager.instance?.SpawnEnemy();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            EnemyManager.instance.RestartGame();
            Destroy(gameObject);
        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        Destroy(gameObject);
    }
}
