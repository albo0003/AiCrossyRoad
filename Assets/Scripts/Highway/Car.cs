using UnityEngine;

public class Car : MonoBehaviour
{
    public float speed;

    float startZPos;

    public CarSpawner carSpawner;

    private void Awake()
    {
        startZPos = transform.position.z;
    }

    void Update()
    {
        if(startZPos - transform.position.z < -34 || startZPos - transform.position.z > 34)
        {
            carSpawner.cars.Remove(gameObject);
            Destroy(gameObject);
        }

        transform.position += transform.forward * speed * Time.deltaTime;
    }
}
