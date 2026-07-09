using System;
using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using TMPro;
using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.GraphicsBuffer;

public class AiInputScript : Agent
{
    [SerializeField] TileSpawner tileSpawner;
    [SerializeField] PlayerScript playerScript;

    [SerializeField] float totalReward;

    [SerializeField] GameObject player;

    [SerializeField] Camera cam;

    List<Vector3> directions = new List<Vector3> { new Vector3(0, 0, 0), new Vector3(1, 0, 0), new Vector3(-1, 0, 0), new Vector3(0, 0, 1), new Vector3(0, 0, -1) };

    [SerializeField] TextMeshProUGUI aiScoreText;

    private float actionCooldown = 0f;
    public override void Initialize()
    {
        base.Initialize();
    }

    public override void CollectObservations(VectorSensor sensor)
    {

        //playpos - lastpos
        sensor.AddObservation(playerScript.previousPos.x - player.transform.position.x);
        sensor.AddObservation(playerScript.previousPos.y - player.transform.position.z);
        sensor.AddObservation(player.transform.position.z);

        //playerX pos compared to maxX
        sensor.AddObservation(playerScript.maxX - player.transform.position.x);

        //camera
        sensor.AddObservation(cam.transform.position.x - player.transform.position.x);

        //i realize i am stupid and should have made an inherited class (Tile) from the start, but whos gonna read this code anyway?
        //grass obstacles

        //instead i give directions it can go

        foreach(int i in playerScript.aiDirections)
        {
            sensor.AddObservation(i);
        }

        /*List<Vector2> obstacleCordinates = new List<Vector2>();
        if (tileSpawner.grassTiles != null)
        {
            List<GameObject> unsortedObstacles = new List<GameObject>();

            foreach (GameObject grassTile in tileSpawner.grassTiles)
            {
                GrassSpawner grassSpawner = grassTile.GetComponentInChildren<GrassSpawner>();

                foreach(GameObject g in grassSpawner.obstacles) 
                { 
                    unsortedObstacles.Add(g);
                }

            }
            List<GameObject> obstacles = SortListByClosest(unsortedObstacles);

            foreach (GameObject g in obstacles)
            {
                if (obstacleCordinates.Count >= 4)
                    break;

                obstacleCordinates.Add(new Vector2(g.transform.position.x - player.transform.position.x, g.transform.position.z - player.transform.position.z));
            }
        }
        AddListToObservation(obstacleCordinates, sensor, 4);*/

        //cars on roads
        List<Vector4> carCordinates = new List<Vector4>();
        if (tileSpawner.roads != null)
        {
            List<GameObject> unsortedCars = new List<GameObject>();

            foreach (GameObject roadTile in tileSpawner.roads)
            {
                CarSpawner carSpawner = roadTile.GetComponentInChildren<CarSpawner>();

                

                foreach(GameObject g in carSpawner.cars)
                {
                    unsortedCars.Add(g);
                }
            }
            List<GameObject> cars = SortListByClosest(unsortedCars);

            foreach (GameObject g in cars)
            {
                if (carCordinates.Count >= 6)
                    break;

                Edge[] carEdges = SortEdgesByLeftRight(g.GetComponentsInChildren<Edge>());

                // x, edge 1.z, edge 2.z, speed
                carCordinates.Add(new Vector4(g.transform.position.x - player.transform.position.x, carEdges[0].transform.position.z - player.transform.position.z, carEdges[1].transform.position.z - player.transform.position.z, g.GetComponent<Car>().speed));
            }
        }
        AddListToObservation(carCordinates, sensor, 6);

        //Trains
        List<Vector2> trainCordinates = new List<Vector2>();
        if (tileSpawner.trains != null)
        {
            List<GameObject> trains = SortListByClosestOnlyX(tileSpawner.trains);

            foreach (GameObject trainTile in trains)
            {
                if (trainCordinates.Count >= 2)
                    break;

                TrainSpawner trainSpawner = trainTile.GetComponentInChildren<TrainSpawner>();

                trainCordinates.Add(new Vector2(trainSpawner.transform.position.x - player.transform.position.x, trainSpawner.alarmIsGoingOff ? 1 : -1));


            }
            
        }
        AddListToObservation(trainCordinates, sensor, 2);
        //Logs
        List<Vector4> logCordinates = new List<Vector4>();
        if (tileSpawner.logs != null) {

            List<GameObject> unsortedLogs = new List<GameObject>();

            foreach (GameObject logTile in tileSpawner.logs)
            {
                LogSpawner logSpawner = logTile.GetComponentInChildren<LogSpawner>();

                foreach(GameObject g in logSpawner.logs)
                {
                    unsortedLogs.Add(g);
                }

            }
            List<GameObject> logs = SortListByClosest(unsortedLogs);

            foreach (GameObject g in logs)
            {
                if (logCordinates.Count >= 6)
                    break;

                Edge[] logEdges = SortEdgesByLeftRight(g.GetComponentsInChildren<Edge>());

                // x, edge 1.z, edge 2.z, speed
                logCordinates.Add(new Vector4(g.transform.position.x - player.transform.position.x, logEdges[0].transform.position.z - player.transform.position.z, logEdges[1].transform.position.z - player.transform.position.z, g.GetComponent<Log>().speed));
            }
        }
        AddListToObservation(logCordinates, sensor, 6);


        //Lillipads
        List<Vector2> lillipadCordinates = new List<Vector2>();
        if (tileSpawner.lillipads != null)
        {

            List<GameObject> unsortedLillipads = new List<GameObject>();

            foreach (GameObject lillipadTile in tileSpawner.lillipads)
            {
                LilliPadSpawner lillipadSpawner = lillipadTile.GetComponentInChildren<LilliPadSpawner>();

                foreach(GameObject g in lillipadSpawner.lilliPads)
                {
                    unsortedLillipads.Add(g);
                }
                
            }
            List<GameObject> lillipads = SortListByClosest(unsortedLillipads);

            foreach (GameObject g in lillipads)
            {
                if (lillipadCordinates.Count >= 6)
                    break;

                lillipadCordinates.Add(new Vector2(g.transform.position.x - player.transform.position.x, g.transform.position.z - player.transform.position.z));
            }
        }
        AddListToObservation(lillipadCordinates, sensor, 6);

        //All water tiles
        List<GameObject> waterTiles = new List<GameObject>();
        waterTiles.AddRange(tileSpawner.lillipads);
        waterTiles.AddRange(tileSpawner.logs);
        waterTiles = SortListByClosestOnlyX(waterTiles);

        List<float> waterCordinates = new List<float>();

        foreach (GameObject g in waterTiles)
        {
            if (waterCordinates.Count >= 3)
                break;

            waterCordinates.Add(g.transform.position.x - player.transform.position.x);
        }
        AddListToObservation(waterCordinates, sensor, 3);

    }
    void AddListToObservation(List<float> list, VectorSensor sensor, int amount)
    {
        while (list.Count < amount)
        {
            list.Add(-10);
        }
        foreach (float v in list)
        {
            sensor.AddObservation(v);
        }
    }
    void AddListToObservation(List<Vector2> list, VectorSensor sensor, int amount)
    {
        while (list.Count < amount)
        {
            list.Add(new Vector2(-10, -10));
        }
        foreach (Vector2 v in list)
        {
            sensor.AddObservation(v);
        }
    }
    void AddListToObservation(List<Vector4> list, VectorSensor sensor, int amount)
    {
        while (list.Count < amount)
        {
            list.Add(new Vector4(-10, -10, -10, -10));
        }
        foreach (Vector4 v in list)
        {
            sensor.AddObservation(v.x);
            sensor.AddObservation(v.y);
            sensor.AddObservation(v.z);
            sensor.AddObservation(v.w);
        }
    }
    List<GameObject> SortListByClosest(List<GameObject> list)
    {
        list.Sort((a, b) =>
        {
            /*float distA = Vector3.Distance(player.transform.position, a.transform.position);
            float distB = Vector3.Distance(player.transform.position, b.transform.position);*/
            float distA = (player.transform.position - a.transform.position).sqrMagnitude;
            float distB = (player.transform.position - b.transform.position).sqrMagnitude;

            return distA.CompareTo(distB);
        });
        return list;
    }
    List<GameObject> SortListByClosestOnlyX(List<GameObject> list)
    {
        list.Sort((a, b) =>
        {
            /*float distA = Vector3.Distance(player.transform.position, a.transform.position);
            float distB = Vector3.Distance(player.transform.position, b.transform.position);*/
            float distA = Mathf.Abs(player.transform.position.x - a.transform.position.x);
            float distB = Mathf.Abs(player.transform.position.x - b.transform.position.x);

            return distA.CompareTo(distB);
        });
        return list;
    }

    Edge[] SortEdgesByLeftRight(Edge[] edges)
    {
        if (edges[1].transform.position.z < edges[0].transform.position.z)
        {
            Edge[] edgesSwapped = {edges[1], edges[0]};
            return edgesSwapped;
        }
        return edges;
    }
    /*public override void OnActionReceived(ActionBuffers actions)
    {
        playerScript.moveInput = directions[actions.DiscreteActions[0]];
        
        if(actions.DiscreteActions[0] == 0)
        {
            AiAddReward(-0.004f);
        }
        
    }
    */

   /* public override void OnActionReceived(ActionBuffers actions)
    {
        int action = actions.DiscreteActions[0];
        playerScript.moveInput = directions[action];

        AiAddReward(-0.004f);

        if (action == 0 && !playerScript.isMoving)
        {
            // Force the player script to wait a brief moment before RequestDecision can trigger again
            StartCoroutine(WaitAFramesForDecision());
        }
    }*/

    IEnumerator WaitAFramesForDecision()
    {
        playerScript.isMoving = true; // Trick FixedUpdate into waiting
        yield return new WaitForSeconds(0.2f); // Rest for a fifth of a second
        playerScript.isMoving = false;
    }

    //
    public override void OnEpisodeBegin()
    {
        totalReward = 0;
        Debug.Log(transform.parent.name + " started new episode");
    }

    public void AiAddReward(float reward)
    {
        AddReward(reward);
        totalReward += reward;
        aiScoreText.text = "Ai Score:" +  totalReward.ToString();
    }
    public void resetGame()
    {
        EndEpisode();
    }



    public override void OnActionReceived(ActionBuffers actions)
    {
        int action = actions.DiscreteActions[0];

        playerScript.moveInput = directions[action];

        AiAddReward(-0.004f);

        if (action == 0)
        {
            actionCooldown = 0.2f;
        }
    }

    private void FixedUpdate()
    {
        if (actionCooldown > 0f)
        {
            actionCooldown -= Time.fixedDeltaTime;
        }

        if (!playerScript.isDead && !playerScript.isMoving && actionCooldown <= 0f)
        {
            RequestDecision();
        }
    }

    /*private void FixedUpdate()
    {
        if(!playerScript.isDead && !playerScript.isMoving)
        {
            RequestDecision();
        }

        //AiAddReward(-0.004f);
    }*/
    private void Update()
    {
        
    }
}
