using UnityEngine;
using UnityEngine.Events;

public class Castle : MonoBehaviour
{
    public UnityEvent OnTriggerEntered;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        OnTriggerEntered?.Invoke();
    }
}
