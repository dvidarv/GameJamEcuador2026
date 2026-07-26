using UnityEngine;

public class Energy : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private int value = 1;

    private Vector3 target;

    public void Initialize(Vector3 target, int value)
    {
        this.target = target;
        this.value = value;
    }

    void Update()
    {
        if (target == null)
        {
            Destroy(gameObject);
            return;
        }

        transform.position = Vector3.MoveTowards(
            transform.position,
            target + Vector3.up,
            speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, target + Vector3.up) < 0.05f)
        {
            GameManager.Instance.GetAP(value);
            Destroy(gameObject);
        }
    }
}
