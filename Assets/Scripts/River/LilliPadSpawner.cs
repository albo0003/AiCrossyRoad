using System.Collections.Generic;
using UnityEngine;

public class LilliPadSpawner : MonoBehaviour
{
    [SerializeField] GameObject lilliPadPrefab;

    public List<GameObject> lilliPads;

    private void Awake()
    {
        int leftOrRight = Random.Range(0, 2);
        if (leftOrRight == 0)
        {
            transform.position += new Vector3(0, 0, 32);
            transform.Rotate(0, 180, 0);
        }

        spawnLilliPads();
    }

    void spawnLilliPads()
    {
        int amount = Random.Range(6, 10);

        float zPos = 8;

        for (int i = 0; i < amount; i++)
        {
            zPos += Random.Range(1, 4);
            GameObject lilliPad = Instantiate(lilliPadPrefab, transform);

            lilliPad.transform.position += transform.forward * zPos;

            lilliPads.Add(lilliPad);
        }
    }
}
