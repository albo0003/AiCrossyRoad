using System.Collections.Generic;
using UnityEngine;

public class LogSpawner : MonoBehaviour
{
    [SerializeField] GameObject LogPrefab;

    float timer;
    [SerializeField] float minTimeBetweenSpawns;
    [SerializeField] float maxTimeBetweenSpawns;

    [SerializeField] GameObject[] logModels;
    float speed;

    public bool rotated = false;

    public List<GameObject> logs;

    private void Start()
    {
        //check if logs lane befor is reversed or not, and do opposit(if there is a logs lane before, else just random)

        /* int leftOrRight = Random.Range(0, 2);
         if (leftOrRight == 0)
         {
             transform.position += new Vector3(0, 0, 32);
             transform.Rotate(0, 180, 0);
         }*/

        speed = Random.Range(3f, 4f);

        timer = Random.Range(0f, 1f);

        SpawnLogs();

    }
    private void Update()
    {
        if (timer <= Time.time)
        {
            SpawnLog();

            timer = Time.time + Random.Range(minTimeBetweenSpawns, maxTimeBetweenSpawns);
        }
    }

    void SpawnLogs()
    {
        float zPos = 0;
        for (int i = 0; i < 3; i++)
        {
            GameObject log = SpawnLog();

            zPos += Random.Range(5f, 10f);

            log.transform.position += transform.forward * zPos;
        }
    }
    GameObject SpawnLog()
    {
        GameObject log = Instantiate(LogPrefab, gameObject.transform);
        Instantiate(logModels[Random.Range(0, logModels.Length)], log.transform);
        log.GetComponent<Log>().speed = speed;

        logs.Add(log);
        log.GetComponent<Log>().logSpawner = gameObject.GetComponent<LogSpawner>();

        return log;
    }

    public void RotateLane()
    {
        transform.position += new Vector3(0, 0, 32);
        transform.Rotate(0, 180, 0);

        rotated = true;
    }
}
