using UnityEngine;

public class LilliPad : MonoBehaviour
{
    float speed;
    int direction = 0;
    private void Awake()
    {
        transform.Rotate(0, Random.Range(0f, 360f), 0);
        speed = Random.Range(3f, 10f);
        direction = Random.Range(0, 2) == 1 ? -1 : 1;
    }

    void Update()
    {
        transform.Rotate(0, speed * Time.deltaTime * direction, 0);
    }
}
