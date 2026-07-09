using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class TileSpawner : MonoBehaviour
{
    [SerializeField] GameObject player;

    [SerializeField] GameObject[] tilePrefabs;

    // grass, train, road, water(in generel)
    [SerializeField] int[] maxNumberOfInARow;

    // grass, train, road,  water
    [SerializeField] float[] chanceOfPick;

    [SerializeField] int amountOfTiles;

    [SerializeField] List<int> queue = new List<int>();

    public List<GameObject> tiles = new List<GameObject>();

    [SerializeField] int tileWithPlayer = 4;


    //tiles split up
    public List<GameObject> grassTiles = new List<GameObject>();
    public List<GameObject> roads = new List<GameObject>();
    public List<GameObject> trains = new List<GameObject>();
    public List<GameObject> logs = new List<GameObject>();
    public List<GameObject> lillipads = new List<GameObject>();

    //break it up into first only grass, then also road, then also train and wate
    public int currentStage = 0; 

    private void Awake()
    {
        AwakeSpawnTiles();
    }

    public void ResetTiles()
    {
        queue = new List<int> { 0,0,0,0,0 };
        foreach (GameObject tile in tiles)
        {
            Destroy(tile);
        }
        tiles.Clear();
        AwakeSpawnTiles();
    }

    void AwakeSpawnTiles()
    {
        for (int i = 0; i < amountOfTiles; i++)
        {
            SpawnTile();
        }
    }

    public void RemoveFirstTile()
    {
        if(tiles.Count > amountOfTiles + 5)
        {
            Destroy(tiles[0]);
            tiles.RemoveAt(0);
        }
        
    }

    public void SpawnTile()
    {
        addToQueue();


        int tilePrefabToSpawn = queue[0];

        //if water, choose if logs or lillipads
        if (tilePrefabToSpawn == 3 && !tiles[tiles.Count - 1].GetComponentInChildren<LilliPadSpawner>())
        {
            int randomWaterTile = UnityEngine.Random.Range(0, 2);

            if (randomWaterTile == 1)
            {
                //set to lillipads
                tilePrefabToSpawn++;   
            }  
        }


        //Spawn the tile
        GameObject g = Instantiate(tilePrefabs[tilePrefabToSpawn], transform);
        if (tiles.Count > 0)
        {
            g.transform.localPosition += new Vector3(tiles[tiles.Count - 1].transform.localPosition.x - 1, 0, 0);
        }
        tiles.Add(g);
        queue.RemoveAt(0);


        //if grass, dont spawn obstacles on player
        if(tiles[tiles.Count - 1].GetComponentInChildren<GrassSpawner>())
        {
            if(tiles.Count != tileWithPlayer)
            {
                tiles[tiles.Count - 1].GetComponentInChildren<GrassSpawner>().MakeObstacles();
            }
        }

        //if grass or train, change color
        if (tiles[tiles.Count - 1].GetComponentInChildren<ChangeGrassColor>())
        {
            if ((tiles.Count >= 2 && tiles[tiles.Count - 2].GetComponent<ChangeGrassColor>()))
            {
                if (!tiles[tiles.Count - 2].GetComponent<ChangeGrassColor>().changedMaterial){
                    tiles[tiles.Count - 1].GetComponentInChildren<ChangeGrassColor>().ChangeMaterial();
                }
            }
            else if(UnityEngine.Random.Range(0, 2) == 1)
            {
                tiles[tiles.Count - 1].GetComponentInChildren<ChangeGrassColor>().ChangeMaterial();
            }
        }
        // if road, remove stripes on first one
        if(tilePrefabToSpawn == 2 && !tiles[tiles.Count - 2].GetComponentInChildren<CarSpawner>())
        {
            g.GetComponentInChildren<CarSpawner>().RemoveStripes();
        }

        //if logs, rotate accordingly
        if (tilePrefabToSpawn == 3)
        {
            int leftOrRight = 0;
            if (!tiles[tiles.Count - 2].GetComponentInChildren<LogSpawner>())
            {
                leftOrRight = UnityEngine.Random.Range(0, 2);
            }
            else
            {
                if(!tiles[tiles.Count - 2].GetComponentInChildren<LogSpawner>().rotated)
                {
                    leftOrRight = 1;
                }
            }

            if (leftOrRight == 1)
                g.GetComponentInChildren<LogSpawner>().RotateLane();
            
        }


        //split and add to lists for ai observersation
        grassTiles = new List<GameObject>();
        roads = new List<GameObject>();
        trains = new List<GameObject>();
        logs = new List<GameObject>();
        lillipads = new List<GameObject>();
        foreach (GameObject tile in tiles)
        {
            if (tile.GetComponentInChildren<GrassSpawner>())
                grassTiles.Add(tile);
            else if (tile.GetComponentInChildren<CarSpawner>())
                roads.Add(tile);
            else if (tile.GetComponentInChildren<TrainSpawner>())
                trains.Add(tile);
            else if (tile.GetComponentInChildren<LogSpawner>())
                logs.Add(tile);
            else if (tile.GetComponentInChildren<LilliPadSpawner>())
                lillipads.Add(tile);
        }
    }
    
    void addToQueue()
    {
        if (queue.Count == 0)
        {
            float randomNumber = UnityEngine.Random.Range(0f, 100f);
            int nextTileType = 0;

            float currentChance = 0;
            for (int i = 0; i < chanceOfPick.Length; i++)
            {
                currentChance += chanceOfPick[i];
                if(randomNumber <= currentChance)
                {
                    if (currentStage == 0)
                        nextTileType = 0;
                    else if (currentStage == 1 && i == 3)
                        nextTileType = 2;
                    else
                        nextTileType = i;
                    break;
                }
            }

            int numberOfTiles = UnityEngine.Random.Range(1, maxNumberOfInARow[nextTileType]);

            for (int i = 0; i < numberOfTiles; i++)
            {
                queue.Add(nextTileType);
            }

            int numberOfGrassTiles = UnityEngine.Random.Range(1, 4);

            for (int i = 0; i < numberOfGrassTiles; i++)
            {
                //add either grass or train
                int randomTile = UnityEngine.Random.Range(0, 9);
                if (randomTile == 0)
                    queue.Add(1);
                else
                    queue.Add(0);
            }
        }
    }

    public void newStage()
    {
        currentStage++;
    }
}
