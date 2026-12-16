using UnityEngine;

public class EnemyScript : MonoBehaviour
{
    public float speed = 5.0f;
    void Update()
    {
        transform.position += transform.forward * speed;
    }

    private void OnDestroy()
    {
        EnemyManager.instance.SpawnEnemy();
    }
}
