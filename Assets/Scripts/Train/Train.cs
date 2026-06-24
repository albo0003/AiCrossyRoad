using UnityEngine;

public class Train : MonoBehaviour
{
    [SerializeField] float speed;

    float startZPos;

    public TrainSpawner trainSpawner;

    private void Awake()
    {
        startZPos = transform.position.z;
    }

    void Update()
    {
        if (startZPos - transform.position.z < -50|| startZPos - transform.position.z > 50)
        {
            trainSpawner.trains.Remove(gameObject);
            Destroy(gameObject);
        }

        transform.position += transform.right * speed * Time.deltaTime;
    }
}
