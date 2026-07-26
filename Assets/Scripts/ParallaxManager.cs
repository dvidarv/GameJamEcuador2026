using UnityEngine;

public class ParallaxManager : MonoBehaviour
{
    [SerializeField] private GameObject floor;
    [SerializeField] private GameObject enemies;
    [SerializeField] private GameObject mountains;
    [SerializeField] private GameObject sky;

    private bool isParallaxEnabled = false;

    private void Update()
    {
        if (!isParallaxEnabled) return;
        floor.transform.position += new Vector3(-2f * Time.deltaTime, 0, 0);
        enemies.transform.position += new Vector3(-2.5f * Time.deltaTime, 0, 0);
        mountains.transform.position += new Vector3(-0.5f * Time.deltaTime, 0, 0);
        sky.transform.position += new Vector3(-0.2f * Time.deltaTime, 0, 0);
    }
    public void EnableParallax(bool enable)
    {
        isParallaxEnabled = enable;
    }
}
