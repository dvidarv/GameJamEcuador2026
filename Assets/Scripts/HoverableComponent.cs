using UnityEngine;

public class HoverableComponent : MonoBehaviour, IHoverable
{
    public void OnHoverEnter()
    {
        transform.localScale = new Vector3(1.1f, 1.1f, 1.1f);
    }

    public void OnHoverExit()
    {
        transform.localScale = new Vector3(1f, 1f, 1f);
    }
}
