using TMPro;
using UnityEngine;

public class GroupUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI apText;
    public void UpdateAP(int ap)
    {
        apText.text = ap.ToString();
    }
}
