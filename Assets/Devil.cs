using UnityEngine;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(BoxCollider2D))]
public class Devil : MonoBehaviour
{
    [SerializeField] private DevilInfo devilData;

    private int currentHealth;
    private Animator animator;
    private int deadTriggerHash;
    private bool isDead;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => devilData != null ? devilData.MaxHealth : 0;
    public bool IsDead => isDead;
    public DevilInfo Data => devilData;

    private void Awake()
    {
        animator = GetComponent<Animator>();

        if (devilData != null)
        {
            currentHealth = devilData.MaxHealth;
            deadTriggerHash = Animator.StringToHash("Dead");
        }
    }

    public void TakeDamage(int damageAmount, Vector3 hitPosition)
    {
        if (isDead)
        {
            return;
        }

        currentHealth -= damageAmount;
        currentHealth = Mathf.Max(0, currentHealth);

        Debug.Log($"{name} took {damageAmount} damage. Current HP: {currentHealth}/{MaxHealth}", this);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        isDead = true;
        Debug.Log($"{name} died!", this);

        if (devilData != null)
        {
            UserData.Instance?.AddGold(devilData.GoldReward);
        }

        if (animator != null && deadTriggerHash != 0)
        {
            animator.SetTrigger(deadTriggerHash);
        }
    }

    public void ResetHealth()
    {
        if (devilData != null)
        {
            currentHealth = devilData.MaxHealth;
            isDead = false;
        }
    }
}