using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public LayerMask enemyLayer;
    public float angle = 20.0f;
    public float turnSpeed = 90.0f; 

    private InputAction leverAction;
    private InputAction stickAction;
    private InputAction triggerAction;

    private void Awake()
    {
        var playerInput = GetComponent<PlayerInput>();
        leverAction = playerInput.actions["SpeedLever"];
        stickAction = playerInput.actions["Movement"];
        triggerAction = playerInput.actions["Shoot"];
    }

    private void Update()
    {
        float speedFactor = leverAction.ReadValue<float>();
        Vector2 rawMovement = stickAction.ReadValue<Vector2>();

        if (Mathf.Abs(rawMovement.x) > 0.1f)
        {
            Vector3 rot = transform.rotation.eulerAngles;
            rot.y += speedFactor * rawMovement.x * turnSpeed * Time.deltaTime;
            transform.rotation = Quaternion.Euler(rot);
        }

        EnemyScript enemy = FindAnyObjectByType<EnemyScript>();
        if (enemy == null) return;

        Vector3 toEnemy = (enemy.transform.position - transform.position).normalized;

        float signedAngle = Vector3.SignedAngle(transform.forward, toEnemy, Vector3.up);

        float absAngle = Mathf.Abs(signedAngle);

        if (absAngle < angle)
        {
            if (triggerAction.ReadValue<float>() > 0.1f)
            {
                Destroy(enemy.gameObject);
                return;
            }

            float val = Mathf.Clamp01((angle - absAngle) / angle);

            print("Abs: " + absAngle);
            print("Val: " +val);

            if (signedAngle > 0.0f)
            {

                HapticsManager.Instance?.Vibrate(val, 0, 0.1f);
            } else
            {
                HapticsManager.Instance?.Vibrate(0, val, 0.1f);
            }
        }
    }
}