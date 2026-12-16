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

    private bool isRotating;
    private bool wasRotating;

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
            reloadTimer += Time.deltaTime;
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
            isRotating = true;
            //wasRotating = true;
        } else {
            isRotating = false;
        }

        if (isRotating != wasRotating) {
            AudioManager.Instance.PlayMusic("TURRET_ROTATE", AudioManager.Instance.musicSource);
            //wasRotating = false;
            print("jestem tu");
        }
        if (!isRotating) { 
            AudioManager.Instance.StopMusic(AudioManager.Instance.musicSource);
        }

        EnemyScript enemy = FindAnyObjectByType<EnemyScript>();
        if (enemy == null) return;

        Vector3 toEnemy = (enemy.transform.position - transform.position).normalized;

        float signedAngle = Vector3.SignedAngle(transform.forward, toEnemy, Vector3.up);

        float absAngle = Mathf.Abs(signedAngle);

        if (!isReloading && reloadAction.ReadValue<float>() > 0.1f)
        {
            Reload();
            reloadTimer = 0.0f;
        }

        if (absAngle < angle)
        {
            float val = Mathf.Clamp01((angle - absAngle) / angle);

            if (signedAngle > 0.0f)
            {

                HapticsManager.Instance?.Vibrate(val, 0, 0.1f);
            }
            else
            {
                HapticsManager.Instance?.Vibrate(0, val, 0.1f);
            }
        }


        if (triggerAction.ReadValue<float>() > 0.1f && !isCooldown && !isReloading && ammo > 0)
        {

            AudioManager.Instance.PlaySFX("SHOOT");
            AudioManager.Instance.PlaySFX("BETWEEN1");
            AudioManager.Instance.PlaySFX("BETWEEN2");
            AudioManager.Instance.PlaySFX("SHELLS-DROP");
            cooldownTimer = 0.0f;
            ammo--;


            if (absAngle < hitAngle)
            {
                Destroy(enemy.gameObject);
                return;
            }

        } else if (triggerAction.ReadValue<float>() > 0.1f && !isCooldown && !isReloading && ammo <= 0) {
            AudioManager.Instance.PlaySFX("EMPTY-SHELL");
			cooldownTimer = 0.0f;
		}
        wasRotating = isRotating;
    }

    void Reload()
    {
        AudioManager.Instance.PlaySFX("RELOAD");
        ammo = 5;
    }
}