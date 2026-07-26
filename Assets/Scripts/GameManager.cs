using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public UnityEvent OnGameOver;

    [SerializeField] private GroupUI groupUI;
    [SerializeField] private int allies;

    [SerializeField] private int StartingAP = 3;
    private int currentAP;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    private void Start()
    {
        currentAP = StartingAP;
        groupUI.UpdateAP(currentAP);
    }
    public void ConsumeAP()
    {
        if (currentAP > 0)
        {
            currentAP--;
            groupUI.UpdateAP(currentAP);
        }
    }
    public void GetAP(int value)
    {
        currentAP += value;
        groupUI.UpdateAP(currentAP);
    }
    public bool HasAP()
    {
        return currentAP > 0;
    }
    public void AllyDied()
    {
        allies--;
        CheckRemainingAllies();
    }
    private void CheckRemainingAllies()
    {
        if (allies <= 0)
        {
            OnGameOver?.Invoke();
        }
    }
}
