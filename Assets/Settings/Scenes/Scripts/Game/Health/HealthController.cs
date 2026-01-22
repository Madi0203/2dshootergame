using UnityEngine;
using UnityEngine.Events;

public class HealthController : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private float _maximumHealth = 100f;
    [SerializeField] private float _currentHealth = 100f;

    public float RemainingHealthPercentage
    {
        get
        {
            if (_maximumHealth <= 0f)
                return 0f;

            return _currentHealth / _maximumHealth;
        }
    }

    public bool IsInvincible { get; set; }

    [Header("Events")]
    public UnityEvent OnDied;
    public UnityEvent OnDamaged;
    public UnityEvent OnHealthChanged;

    private void Awake()
    {
        // Гарантируем корректные стартовые значения
        _maximumHealth = Mathf.Max(1f, _maximumHealth);
        _currentHealth = Mathf.Clamp(_currentHealth, 0f, _maximumHealth);
    }

    private void Start()
    {
        // Обновляем UI при старте
        OnHealthChanged?.Invoke();
    }

    public void TakeDamage(float damageAmount)
    {
        if (_currentHealth <= 0f)
            return;

        if (IsInvincible)
            return;

        _currentHealth -= damageAmount;

        // 🔴 СНАЧАЛА ограничиваем
        _currentHealth = Mathf.Clamp(_currentHealth, 0f, _maximumHealth);

        // 🔴 ПОТОМ уведомляем UI
        OnHealthChanged?.Invoke();

        if (_currentHealth <= 0f)
        {
            OnDied?.Invoke();
        }
        else
        {
            OnDamaged?.Invoke();
        }
    }

    public void AddHealth(float amountToAdd)
    {
        if (_currentHealth >= _maximumHealth)
            return;

        _currentHealth += amountToAdd;

        _currentHealth = Mathf.Clamp(_currentHealth, 0f, _maximumHealth);

        OnHealthChanged?.Invoke();
    }

    // Полезный метод для дебага / рестарта
    public void ResetHealth()
    {
        _currentHealth = _maximumHealth;
        OnHealthChanged?.Invoke();
    }
}
