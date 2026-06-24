using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public class CarSpawner : MonoBehaviour
{
    [SerializeField] GameObject CarPrefab;

    float timer;
    [SerializeField] float minTimeBetweenSpawns;
    [SerializeField] float maxTimeBetweenSpawns;

    [SerializeField] GameObject[] carModels;
    [SerializeField] float[] speeds;

    int chosenCarModel;

    [SerializeField] GameObject stripes;


    //list for ai
    public List<GameObject> cars;

    private void Start()
    {
        int leftOrRight = Random.Range(0, 2);
        if(leftOrRight == 0)
        {
            transform.position += new Vector3(0, 0, 32);
            transform.Rotate(0, 180, 0);
        }

        timer = Random.Range(0f, 1f);

        chosenCarModel = Random.Range(0, carModels.Length);


        SpawnCars();
        
    }
    private void Update()
    {
        if(timer <= Time.time)
        {
            //spawn car
            SpawnCar();

            timer = Time.time + Random.Range(minTimeBetweenSpawns, maxTimeBetweenSpawns);
        }
    }

    void SpawnCars()
    {
        float zPos = 0;
        for (int i = 0; i < 3; i++)
        {
            GameObject car = SpawnCar();

            zPos += Random.Range(5f, 10f);

            car.transform.position += transform.forward * zPos;
        }
    }
    GameObject SpawnCar()
    {
        GameObject car = Instantiate(CarPrefab, transform);
        Instantiate(carModels[chosenCarModel], car.transform);
        car.GetComponent<Car>().speed = speeds[chosenCarModel];
        car.GetComponent<Car>().carSpawner = gameObject.GetComponent<CarSpawner>();

        cars.Add(car);

        return car;
    }

    public void RemoveStripes()
    {
        stripes.SetActive(false);
    }
}
