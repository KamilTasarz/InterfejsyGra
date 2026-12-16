using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class PlayerController : MonoBehaviour
{
    public LayerMask enemyLayer;
    public float angle = 30.0f;
    public float hitAngle = 20.0f;
    public float turnSpeed = 90.0f;
    public float reloadTime = 1.0f;
    public float cooldownTime = 0.5f;

    public float cooldownTimer = 10.0f;
    public float reloadTimer = 10.0f;

    private InputAction leverAction;
    private InputAction stickAction;
    private InputAction triggerAction;
    private InputAction reloadAction;

    private int ammo = 5;
    private bool isReloading = false;
    private bool isCooldown = false;
    private void Awake()
    {
        var playerInput = GetComponent<PlayerInput>();
        leverAction = playerInput.actions["SpeedLever"];
        stickAction = playerInput.actions["Movement"];
        triggerAction = playerInput.actions["Shoot"];
        reloadAction = playerInput.actions["Reload"];
    }

    private void Update()
    {
        if (reloadTimer < reloadTime)
        {
            isReloading = true;
            reloadTime += Time.deltaTime;
        }
        else
        {
            isReloading = false;

            
        }

        if (cooldownTimer < cooldownTime)
        {
            isCooldown = true;
            cooldownTimer += Time.deltaTime;
        }
        else
        {
            isCooldown = false;


        }

        //float speedFactor = leverAction.ReadValue<float>() + 1.0f;
        Vector2 rawMovement = stickAction.ReadValue<Vector2>();

        if (Mathf.Abs(rawMovement.x) > 0.1f)
        {
            Vector3 rot = transform.rotation.eulerAngles;
            rot.y += rawMovement.x * turnSpeed * Time.deltaTime;
            transform.rotation = Quaternion.Euler(rot);
        }

        EnemyScript enemy = FindAnyObjectByType<EnemyScript>();
        if (enemy == null) return;

        Vector3 toEnemy = (enemy.transform.position - transform.position).normalized;

        float signedAngle = Vector3.SignedAngle(transform.forward, toEnemy, Vector3.up);

        float absAngle = Mathf.Abs(signedAngle);

        if (absAngle < angle)
        {
            if (triggerAction.ReadValue<float>() > 0.1f && absAngle < hitAngle)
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

    void Reload()
    {
        ammo = 5;
    }
}