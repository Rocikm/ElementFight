using UnityEngine;
using System;

public class Fighter : MonoBehaviour, IDamageable
{
    [SerializeField] private FighterData data;
    [SerializeField] private bool isPlayer;

    private float currentHealth;
    private float currentStamina;

    public FighterData Data => data;

    public float CurrentHealth => currentHealth;
    public float CurrentStamina => currentStamina;
    public float MaxHealth => data.maxHealth;
    public float MaxStamina => data.maxStamina;

    public bool IsDefeated => currentHealth <= 0;
    public bool IsPlayer => isPlayer;
    public bool CombatEnabled => combatEnabled;

    public event Action<Fighter> OnDefeated;
    public event Action<Fighter, float> OnDamageTaken;
    public event Action<Fighter> OnStarted;

    private bool combatEnabled;

    private void Awake()
    {
        currentHealth = data.maxHealth;
        currentStamina = data.maxStamina;
    }

    void Update()
    {
        // if (!combatEnabled)
        //     return;

        float mult = 1f;
        if (!combatEnabled)
            mult = 4f;

        currentStamina = Mathf.Min(data.maxStamina,
            currentStamina + data.staminaRecovery * Time.deltaTime * mult);
    }

    public bool TryUseStamina(float amount)
    {
        // Outside active combat, attacks are allowed without stamina cost (intended for the player).
        // if (!combatEnabled)
        //     return true;

        if (currentStamina < amount)
            return false;

        currentStamina -= amount;
        currentStamina = Mathf.Clamp(currentStamina, 0, MaxStamina);

        return true;
    }

    public void TakeDamage(ElementData elementData)
    {
        if (!combatEnabled || IsDefeated)
            return;

        float value = elementData.baseDamage;

        float multiplier = 1;
        switch (PlayerPrefs.GetInt("Difficulty", 1))
        {
            case 0:
                multiplier = 0.75f;
                break;
            case 1:
                multiplier = 1f;
                break;
            case 2:
                multiplier = 2f;
                break;
        }
        
        if (isPlayer)
            value = value * multiplier;
        else
            value = value / multiplier;

        currentHealth -= Mathf.Abs(value);
        currentHealth = Mathf.Max(0, currentHealth);

        if (IsDefeated)
        {
            OnDefeated?.Invoke(this);
        }
        else
        {
            OnDamageTaken?.Invoke(this, elementData.baseDamage);
        }
    }

    public void SetCombatEnabled(bool enabled)
    {
        combatEnabled = enabled;
        OnStarted?.Invoke(this);

        // if (enabled)
        // {
        //     currentHealth = data.maxHealth;
        //     currentStamina = data.maxStamina;
        // }
        // else
        // {
        //     currentHealth = 0;
        //     currentStamina = 0;
        // }
    }

    public void ResetStats()
    {
        currentHealth = data.maxHealth;
        currentStamina = data.maxStamina;
    }
}

