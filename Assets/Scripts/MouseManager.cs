using UnityEngine;

public class MouseManager : MonoBehaviour
{
    private IHoverable currentHover;
    private IClickable currentClickable;

    void Update()
    {
        // Clear references if the object was destroyed
        if (currentHover is MonoBehaviour hoverBehaviour && hoverBehaviour == null)
            currentHover = null;

        if (currentClickable is MonoBehaviour clickableBehaviour && clickableBehaviour == null)
            currentClickable = null;

        IHoverable newHover = null;
        IClickable newClickable = null;

        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit2D hit = Physics2D.GetRayIntersection(ray);

        if (hit.collider != null)
        {
            newHover = hit.collider.GetComponentInParent<IHoverable>();
            newClickable = hit.collider.GetComponentInParent<IClickable>();
        }

        if (currentHover != newHover)
        {
            currentHover?.OnHoverExit();

            currentHover = newHover;
            currentClickable = newClickable;

            currentHover?.OnHoverEnter();
        }

        if (currentClickable != null)
        {
            if (Input.GetMouseButtonDown(0))
                currentClickable.OnLeftClick();

            if (Input.GetMouseButtonDown(1))
                currentClickable.OnRightClick();
        }
    }
}