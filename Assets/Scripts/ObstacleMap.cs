using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

[CreateAssetMenu(menuName = "Grid/ObstacleMap")]
public class ObstacleMap : ScriptableObject
{
    public int width = 10;
    public int height = 10;
    public bool[,] tilesBlocked;
    public bool[,] obstacleGenerated;

    public GameObject[,] generatedObs;

    
    public bool isBlocked(int x, int y)
    {
        return tilesBlocked[x, y];
    }
    public bool isObstacleGenerated(int x, int y)
    {
        return obstacleGenerated[x, y]; 
    }
    public void toggleTile(int x, int y)
    {
        tilesBlocked[x, y] = !isBlocked(x, y);
    }
}
