using UnityEngine;
using UnityEngine.Events;
using UnityEngine.VFX;

public class Health : MonoBehaviour, IDamageable
{
    [SerializeField] private VisualEffect damageEffect;
    [SerializeField] private Energy energyPrefab;
    [SerializeField] private Vector3 firePoint;
    private CharacterUI characterUI;
    [SerializeField] private bool isAlly = true;

    [SerializeField] private int maxHealth;
    private int currentHealth;

    public UnityEvent OnDamageTaken;
    public UnityEvent OnDestroyed;
    public UnityEvent OnHealed;
    private void Awake()
    {
        characterUI = GetComponent<CharacterUI>();
    }
    private void Start()
    {
        currentHealth = maxHealth;
        characterUI.UpdateLife(currentHealth);
    }
    public void TakeDamage(int amount)
    {
        if (currentHealth < amount)
        {
            amount = currentHealth;
        }
        if(currentHealth <= 0)
        {
            return;
        }
        currentHealth -= amount;
        damageEffect.Play();
        characterUI.UpdateLife(currentHealth);
        OnDamageTaken?.Invoke();
        if (currentHealth <= 0)
        {
            Destroy();
        }
    }

    public void Heal(int amount)
    {
        currentHealth += amount;
        characterUI.UpdateLife(currentHealth);
        OnHealed?.Invoke();
    }

    public void Destroy()
    {
        OnDestroyed?.Invoke();
        if (!isAlly)
        {
            Energy energy = Instantiate(energyPrefab, this.transform.position + Vector3.up * 1, Quaternion.identity);
            energy.Initialize(firePoint, 2);
        }
        Destroy(gameObject, 0.5f);
    }
}