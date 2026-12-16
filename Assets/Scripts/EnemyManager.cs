using UnityEngine;
using UnityEngine.SceneManagement;
public class EnemyManager : MonoBehaviour
{
    public static EnemyManager instance { get; private set; }
    public GameObject enemyObj;
    public float radius = 10.0f;
    public Transform player;
    public int points = 0;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            //Destroy(gameObject);
            return;
        }

        instance = this;
    }

    private void OnEnable()
    {
        SpawnEnemy();
    }

    public void IncreasePoints()
    {
        points++;
    }

    public void SpawnEnemy()
    {
        float angle = Random.Range(0, 360.0f);
        Vector2 offset = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad) * radius, Mathf.Sin(angle * Mathf.Deg2Rad) * radius);

        Vector3 pos = player.transform.position;
        pos += new Vector3(offset.x, 0, offset.y);

        Quaternion rot = Quaternion.LookRotation(player.position - pos);

        Instantiate(enemyObj, pos, rot);
    }

    public void RestartGame()
    {

    }

}
