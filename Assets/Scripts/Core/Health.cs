using System;
using UnityEngine;

public class Health : MonoBehaviour, IDamageable
{
    [SerializeField] private int maxHealth = 5;

    public int Max => maxHealth;
    public int Current { get; private set; }

    public event Action<int, int> OnChanged;
    public event Action OnDied;

    private void Awake() => Current = maxHealth;

    public void Heal(int amount)
    {
        if (amount <= 0) return;
        Current = Mathf.Min(Current + amount, maxHealth);
        OnChanged?.Invoke(Current, maxHealth);
    }

    public void TakeDamage(int amount)
    {
        if (amount <= 0) return;
        Current = Mathf.Max(Current - amount, 0);
        OnChanged?.Invoke(Current, maxHealth);
        if (Current == 0) OnDied?.Invoke();
    }

    public void ResetHealth()
    {
        Current = maxHealth;
        OnChanged?.Invoke(Current, maxHealth);
    }

    /// Khôi phục máu khi bấm Tiếp tục từ Menu.
    public void SetHealth(int value)
    {
        Current = Mathf.Clamp(value, 0, maxHealth);
        OnChanged?.Invoke(Current, maxHealth);
    }
}