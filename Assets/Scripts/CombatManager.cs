using UnityEngine;
using UnityEngine.Events;

public class CombatManager : MonoBehaviour
{
    [SerializeField] private int enemies;
    public UnityEvent OnCombatStarted;
    public UnityEvent OnCombatEnded;
    private bool wasTriggered = false;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (wasTriggered) return;
        wasTriggered = true;
        StartCombat();
    }
    public void StartCombat()
    {
        OnCombatStarted?.Invoke();
    }
    public void EndCombat()
    {
        OnCombatEnded?.Invoke();
    }
    public void EnemyDied()
    {
        enemies--;
        CheckRemainingEnemies();
    }
    private void CheckRemainingEnemies()
    {
        if(enemies <= 0)
        {
            EndCombat();
        }
    }
}
