using UnityEngine;
using UnityEngine.InputSystem;

public class HapticsManager : MonoBehaviour
{
    public static HapticsManager Instance { get; private set; }

    [Header("Ustawienia Bluetooth / Silników")]
    [Tooltip("Minimalna moc (0-1), przy której silniczki fizycznie ruszają")]
    [Range(0f, 0.5f)]
    public float minMotorPower = 0.25f;

    [Tooltip("Odstęp między pakietami wysyłanymi do pada (zapobiega zapychaniu BT)")]
    public float sendInterval = 0.06f;

    private Gamepad targetGamepad;

    private float desiredLow;
    private float desiredHigh;
    private float stopTime;

    private float appliedLow;
    private float appliedHigh;
    private float lastSendTime;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        FindValidGamepad();
    }

    private void OnEnable()
    {
        InputSystem.onDeviceChange += OnDeviceChange;
    }

    private void OnDisable()
    {
        InputSystem.onDeviceChange -= OnDeviceChange;
        StopVibration();
    }

    private void OnDeviceChange(InputDevice device, InputDeviceChange change)
    {
        if (device is Gamepad)
        {
            FindValidGamepad();
        }
    }

    private void FindValidGamepad()
    {
        targetGamepad = null;

        foreach (var pad in Gamepad.all)
        {
            string name = pad.displayName.ToLower();
            string manufacturer = (pad.description.manufacturer ?? "").ToLower();

            if (name.Contains("thrustmaster") || manufacturer.Contains("thrustmaster"))
                continue;

            targetGamepad = pad;
            // Wypisze w konsoli, czy pad działa jako XInput, czy jako zwykły HID
            Debug.Log($"[Haptics] Wybrano: {pad.displayName} | Typ: {pad.GetType().Name} | Layout: {pad.layout}");
            break;
        }
    }

    public void Vibrate(float lowFreq, float highFreq, float duration)
    {
        if (targetGamepad == null) return;

        // Skalujemy niezerowe wartości powyżej progu tarcia silniczka
        desiredLow = lowFreq > 0.01f ? Mathf.Lerp(minMotorPower, 1f, Mathf.Clamp01(lowFreq)) : 0f;
        desiredHigh = highFreq > 0.01f ? Mathf.Lerp(minMotorPower, 1f, Mathf.Clamp01(highFreq)) : 0f;
        stopTime = Time.unscaledTime + duration;
    }

    private void Update()
    {
        if (targetGamepad == null) return;

        // Wyłączamy wibracje po upływie czasu
        if (Time.unscaledTime >= stopTime)
        {
            desiredLow = 0f;
            desiredHigh = 0f;
        }

        bool needsStop = (desiredLow == 0f && appliedLow > 0f) || (desiredHigh == 0f && appliedHigh > 0f);
        bool significantChange = Mathf.Abs(desiredLow - appliedLow) > 0.03f || Mathf.Abs(desiredHigh - appliedHigh) > 0.03f;

        if (needsStop || (significantChange && Time.unscaledTime - lastSendTime >= sendInterval))
        {
            targetGamepad.SetMotorSpeeds(desiredLow, desiredHigh);
            appliedLow = desiredLow;
            appliedHigh = desiredHigh;
            lastSendTime = Time.unscaledTime;
        }
    }

    public void StopVibration()
    {
        desiredLow = 0f;
        desiredHigh = 0f;
        appliedLow = 0f;
        appliedHigh = 0f;

        if (targetGamepad != null)
        {
            targetGamepad.SetMotorSpeeds(0f, 0f);
        }
    }
}