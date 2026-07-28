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
using UnityEngine.UI;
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

    
    [SerializeField] LayerMask detectionLayerMask;

    //debug observations 
    [SerializeField] GameObject showAiObservationsGameobject;
    [SerializeField] Image imagePrefab;
    List<Image> gridImages = new List<Image>();
    [SerializeField] float offset;
    [SerializeField] bool showDebug;

    private void Awake()
    {
        if (showDebug)
        {
            Vector3 pos = new Vector3(0, 0, 0);
            for (int i = 0; i < 5; i++)
            {
                for (int k = 0; k < 5; k++)
                {
                    gridImages.Add(Instantiate(imagePrefab, showAiObservationsGameobject.transform));
                    gridImages[gridImages.Count - 1].transform.position += pos;

                    pos += new Vector3(offset, 0, 0);
                }
                pos = new Vector3(0, pos.y - offset, 0);
            }
        }
    }
    public override void Initialize()
    {
        base.Initialize();
    }

    public override void CollectObservations(VectorSensor sensor)
    {

        //playpos - lastpos
        sensor.AddObservation(playerScript.previousPos.x - player.transform.position.x);
        sensor.AddObservation(playerScript.previousPos.y - player.transform.position.z);
        sensor.AddObservation(player.transform.position.z - playerScript.startPosition.z);

        //playerX pos compared to maxX
        sensor.AddObservation(playerScript.maxX - player.transform.position.x);

        //camera
        sensor.AddObservation(cam.transform.position.x - player.transform.position.x);

        //i realize i am stupid and should have made an inherited class (Tile) from the start, but whos gonna read this code anyway?
        //grass obstacles

        // --- 5x5 Local Radar Grid (25 observations) ---
        // Snap the center point of our grid to the player's closest whole grid square
        float centerX = Mathf.Round(player.transform.position.x);
        float centerZ = Mathf.Round(player.transform.position.z);

        // Scan from 2 tiles behind to 2 tiles ahead (-2 to +2)
        for (int x = -2; x <= 2; x++)
        {
            for (int z = -2; z <= 2; z++)
            {
                Vector3 checkPosition = new Vector3(centerX + x, player.transform.position.y, centerZ + z);

                // Read what state this exact grid square is in
                float cellValue = GetGridCellValue(checkPosition);
                if (showDebug)
                {
                    setColor(gridImages[(x + 2) * 5 + z + 2], cellValue);
                }
                sensor.AddObservation(cellValue);
            }
        }

    }
    void setColor(Image image, float value)
    {
        if(value == 0)
            image.color = Color.green;
        if(value == 1)
            image.color = Color.red;
        if (value == -1)
            image.color = Color.black;
        if (value == 2)
            image.color = Color.yellow;
        if(value == 3)
            image.color = Color.blue;
        if(value == 4)
            image.color = Color.magenta;
        if (value == 5)
            image.color = Color.gray;
        if (value == -5)
            image.color = Color.cyan;
    }
    private float GetGridCellValue(Vector3 targetPos)
    {
        // Cast a small physics bubble right at the center of the grid square
        //Collider[] colliders = Physics.OverlapSphere(targetPos, 0.4f, detectionLayerMask);
        //Collider[] colliders = Physics.OverlapSphere(targetPos, 0.4f, detectionLayerMask, QueryTriggerInteraction.Collide);
        Vector3 boxHalfExtents = new Vector3(0.4f, 2.0f, 0.4f);

        // We center the box slightly higher/lower around targetPos to capture everything
        Collider[] colliders = Physics.OverlapBox(targetPos, boxHalfExtents, Quaternion.identity, detectionLayerMask, QueryTriggerInteraction.Collide);

        bool standsOnWater = false;
        bool hitLog = false;
        GameObject logHit = null;

        bool hitCar = false;
        GameObject carHit = null;
        bool hitTrainTrack = false;

        bool hitWall = false; 

        foreach (var col in colliders)
        {
            // Immediate deadly threats
            if (col.CompareTag("Car"))
            {
                hitCar = true;
                carHit = col.gameObject;
                //return 1f; // Hazard state
            }
            if (col.CompareTag("TrainTrack") )
            {
                if (col.GetComponentInChildren<TrainSpawner>().alarmIsGoingOff)
                {
                    hitTrainTrack = true;
                }
            }
            // Walls or trees blocking path
            if (col.CompareTag("Wall"))
            {
                hitWall = true;
                //return 2f; // Wall/Obstacle state
            }
            // Check if it's a river structure
            if (col.CompareTag("Water"))
            {
                standsOnWater = true;
            }
            if( col.CompareTag("LilliPad"))
            {
                return 0f;
            }
            if (col.CompareTag("Log"))
            {
                hitLog = true;
                logHit = col.gameObject;
            }
        }
        if (hitCar)
        {
            if (carHit.transform.parent.eulerAngles.y == 0)
                return 1f;
            else
                return -1f;
        }
        if(hitTrainTrack)
        {
            return 4f;
        }
        if (hitWall)
        {
            return 2f;
        }
        // Evaluate river mechanics
        if (hitLog)
        {
            if (logHit.transform.parent.eulerAngles.y == 0)
                return 5f;
            else
                return -5f;
        }
        if (standsOnWater)
        {
            return 3f; // Unsafe water state (Will drown if moves here)
        }
        

        return 0f; // Safe open space (Grass, empty road, or lilypad)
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

        AiAddReward(-0.001f);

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

}
