using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GridGenerator : MonoBehaviour
{
    [Space(30)]
    [Header("Values")]
    public int width;
    public int height;
    public float space;
    public int totalTileInstantiated;

    [Space(15)]
    [Header("References")]
    public GameObject blockPrefab;
    public GameObject gridParent;
    public ObstacleMap obstacleMap;
    public ObstacleManager obstacleManager;
    public PlayerScript playerScript;
    public EnemyAI enemyAI;

    [Space(15)]
    [Header("Lists + Arrays")]
    public GameObject[,] tiles;

    private void Start()
    {
        tiles = new GameObject[width, height];
        SpawnGrid();
        obstacleManager.height = height;
        obstacleManager.width = width;
        obstacleManager.space = space;
        obstacleManager.obstacleMap = obstacleMap;


        //Setting Up Obstacle Map
        // it is used to ensure, if array exists
        if (obstacleMap.tilesBlocked == null) 
            obstacleMap.tilesBlocked = new bool[width, height];

        if (obstacleMap.obstacleGenerated == null) 
            obstacleMap.obstacleGenerated = new bool[width, height];

        if (obstacleMap.generatedObs == null)
            obstacleMap.generatedObs = new GameObject[width, height];

    }

    void SpawnGrid()
    {
        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j < width; j++)
            {
                GameObject instantiatedTile =  Instantiate(blockPrefab, new Vector3(j, 0, i) * space, Quaternion.identity);
                instantiatedTile.transform.parent = gridParent.transform;
                instantiatedTile.name = $"Tile : ({j} , {i})";
                ElementDetail tileScript = instantiatedTile.GetComponent<ElementDetail>();
                tileScript.valueX = j;
                tileScript.valueY = i;
                tiles[j,i] = instantiatedTile;

                totalTileInstantiated++;
            }
        }
        if(playerScript.startingTile == null)
        playerScript.startingTile = tiles[0, 0];
        if(enemyAI.selectedTile == null)
        {
            enemyAI.startingTile = tiles[0, 0];
        }
    }
}
