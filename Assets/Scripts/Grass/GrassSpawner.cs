using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public class GrassSpawner : MonoBehaviour
{
    [SerializeField] GameObject[] obstaclePrefab;

    [SerializeField] int maxLeft;
    [SerializeField] int maxRight;

    public List<GameObject> obstacles;

    


    //this code is extra ugly, so please dont read
    public void MakeObstacles()
    {
        int numberOfObstacles = Random.Range(0, 4);

        List<float> previousPositions = new List<float>();

        for (int i = 0; i < numberOfObstacles; i++)
        {
            float RandomPos = transform.position.z + Random.Range(maxLeft, maxRight + 1) + 16;

            bool alreadyObjThere = false;

            for (int k = 0; k < previousPositions.Count; k++)
            {
                if(previousPositions[k] == RandomPos)
                {
                    alreadyObjThere = true;
                    break;
                }
            }

            if(!alreadyObjThere)
            {
                int randomObstacle = Random.Range(0, obstaclePrefab.Length);
                GameObject g = Instantiate(obstaclePrefab[randomObstacle], transform.position, obstaclePrefab[randomObstacle].transform.rotation);
                g.transform.position = new Vector3(g.transform.position.x, g.transform.position.y, RandomPos);

                g.transform.parent = transform;

                previousPositions.Add(RandomPos);

                obstacles.Add(g);
            }
        }
    }

   


}
