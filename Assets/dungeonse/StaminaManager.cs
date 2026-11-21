using UnityEngine;
using UnityEngine.Events;

// ============================================================
// StaminaManager
// - ติดตั้ง Script นี้ลงบน GameObject ที่ชื่อ StaminaManager
// - ชื่อไฟล์ต้องตรงกับชื่อคลาส (StaminaManager.cs)
// ============================================================
public class StaminaManager : MonoBehaviour
{
    public static StaminaManager Instance;

    [Header("Stamina Settings")]
    [SerializeField] private float maxStamina = 100f;        // ค่าพลังงานสูงสุด
    [SerializeField] private float startStamina = 100f;      // ค่าพลังงานเมื่อเริ่ม
    [SerializeField] private float staminaRegenRate = 10f;   // อัตราฟื้นพลังงาน (ต่อวินาที)
    [SerializeField] private float staminaRegenDelay = 2f;   // หน่วงเวลาก่อนเริ่มฟื้น

    [Header("Stamina Status (อ่านอย่างเดียว)")]
    [SerializeField] private float currentStamina;           // ค่าพลังงานปัจจุบัน
    [SerializeField] private float regenDelayTimer;          // ตัวจับเวลาหน่วง

    [Header("Stamina Events")]
    public UnityEvent<float, float> onStaminaChanged;        // (ค่าใหม่, ค่าสูงสุด) เอาไปอัปเดต UI
    public UnityEvent onStaminaEmpty;                        // เรียกเมื่อพลังงานหมด
    public UnityEvent onStaminaFull;                         // เรียกเมื่อพลังงานเต็ม

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        currentStamina = startStamina;
    }

    private void Update()
    {
        // ฟื้นพลังงานเองอัตโนมัติเมื่อพ้นช่วงหน่วงเวลา
        if (regenDelayTimer > 0f)
        {
            regenDelayTimer -= Time.deltaTime;
        }
        else if (currentStamina < maxStamina)
        {
            RegenerateStamina(staminaRegenRate * Time.deltaTime);
        }
    }

    // ใช้พลังงาน (คืนค่า true ถ้าใช้ได้ / false ถ้าพลังงานไม่พอ)
    public bool TryUseStamina(float amount)
    {
        if (currentStamina < amount)
        {
            return false;
        }

        ReduceStamina(amount);
        return true;
    }

    // ลดพลังงานลงตามจำนวนที่กำหนด
    public void ReduceStamina(float amount)
    {
        currentStamina = Mathf.Max(0f, currentStamina - amount);
        regenDelayTimer = staminaRegenDelay;
        NotifyStaminaChanged();

        if (currentStamina <= 0f)
        {
            onStaminaEmpty?.Invoke();
        }
    }

    // เติมพลังงานตามจำนวนที่กำหนด
    public void AddStamina(float amount)
    {
        currentStamina = Mathf.Min(maxStamina, currentStamina + amount);
        NotifyStaminaChanged();

        if (currentStamina >= maxStamina)
        {
            onStaminaFull?.Invoke();
        }
    }

    // เติมพลังงานแบบทีละนิด (ใช้กับการฟื้นอัตโนมัติ)
    private void RegenerateStamina(float amount)
    {
        AddStamina(amount);
    }

    // เติมพลังงานให้เต็มทันที
    public void RestoreFullStamina()
    {
        AddStamina(maxStamina - currentStamina);
    }

    // ตั้งค่าพลังงานสูงสุดใหม่
    public void SetMaxStamina(float newMaxStamina)
    {
        maxStamina = Mathf.Max(1f, newMaxStamina);
        currentStamina = Mathf.Min(currentStamina, maxStamina);
        NotifyStaminaChanged();
    }

    // ตรวจสอบว่ามีพลังงานพอหรือยัง
    public bool HasEnoughStamina(float amount)
    {
        return currentStamina >= amount;
    }

    // ดูค่าพลังงานปัจจุบัน
    public float GetCurrentStamina()
    {
        return currentStamina;
    }

    // ดูค่าพลังงานสูงสุด
    public float GetMaxStamina()
    {
        return maxStamina;
    }

    // อัตราส่วนพลังงานปัจจุบัน (0 - 1) ใช้กับ UI fill amount
    public float GetStaminaRatio()
    {
        return currentStamina / maxStamina;
    }

    private void NotifyStaminaChanged()
    {
        onStaminaChanged?.Invoke(currentStamina, maxStamina);
    }
}
