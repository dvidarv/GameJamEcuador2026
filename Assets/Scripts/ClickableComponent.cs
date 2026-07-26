using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class ClickableComponent : MonoBehaviour, IClickable
{
    [SerializeField] private bool isAlly = true;
    [SerializeField] private Projectile projectilePrefab;
    [SerializeField] private Energy energyPrefab;
    [SerializeField] private Vector3 firePoint;

    public void OnLeftClick()
    {
        if (!isAlly)
        {
            if(!GameManager.Instance.HasAP()) return;
            GameManager.Instance.ConsumeAP();
            //GetComponent<IDamageable>()?.TakeDamage(1);
            Projectile projectile = Instantiate(projectilePrefab, firePoint, Quaternion.identity);
            projectile.Initialize(this.transform, 1);
        }
        if (isAlly)
        {
            GetComponent<IDamageable>()?.TakeDamage(1);
            Energy energy = Instantiate(energyPrefab, this.transform.position + Vector3.up * 1, Quaternion.identity);
            energy.Initialize(firePoint, 1);
        }
    }
    public void OnRightClick()
    {/*
        if(!GameManager.Instance.HasAP()) return;
        if (isAlly)
        {
            GetComponent<IDamageable>()?.Heal(1);
            GameManager.Instance.ConsumeAP();
        }
        else
        {

        }*/
    }
}
