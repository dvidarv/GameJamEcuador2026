using TMPro;
using UnityEngine;

public class CharacterUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI lifetext;
    public void UpdateLife(int life)
    {
        lifetext.text = life.ToString();
    }
}
