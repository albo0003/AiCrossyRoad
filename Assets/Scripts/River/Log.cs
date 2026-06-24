using UnityEngine;

public class Log : MonoBehaviour
{
    public float speed;

    float startZPos;

    public LogSpawner logSpawner;

    private void Awake()
    {
        startZPos = transform.position.z;
    }

    void Update()
    {
        if (startZPos - transform.position.z < -34 || startZPos - transform.position.z > 34)
        {
            logSpawner.logs.Remove(gameObject);
            Destroy(gameObject);
        }

        transform.position += transform.forward * speed * Time.deltaTime;
    }
}
