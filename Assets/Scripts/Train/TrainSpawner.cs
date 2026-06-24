using UnityEngine;
using System.Collections.Generic;

public class TrainSpawner : MonoBehaviour
{
    [SerializeField] GameObject trainPrefab;

    [SerializeField] GameObject trainAlarm;

    float timer;
    [SerializeField] float minTimeBetweenSpawns;
    [SerializeField] float maxTimeBetweenSpawns;

    [SerializeField] float timeFromAlarmToTrain;
    public bool alarmIsGoingOff;

    public List<GameObject> trains;

    private void Awake()
    {
        trainAlarm.transform.parent = null;

        int leftOrRight = Random.Range(0, 2);
        if (leftOrRight == 0)
        {
            transform.position += new Vector3(0, 0, 32);
            transform.Rotate(0, 180, 0);
        }

        trainAlarm.transform.parent = transform;


        timer = Random.Range(0f, 3f);
    }

    private void Update()
    {

        if (timer <= Time.time)
        {
            if (!alarmIsGoingOff)
            {
                trainAlarm.GetComponentInChildren<Animator>().SetTrigger("Alarm");
                trainAlarm.GetComponent<AudioSource>().Play();


                timer = Time.time + timeFromAlarmToTrain;
                alarmIsGoingOff = true;
            }
            else
            {
                GameObject train = Instantiate(trainPrefab, transform);

                timer = Time.time + Random.Range(minTimeBetweenSpawns, maxTimeBetweenSpawns);
                alarmIsGoingOff = false;

                train.GetComponentInChildren<Train>().trainSpawner = gameObject.GetComponent<TrainSpawner>();
                trains.Add(train);
            }
        }
    }
}
