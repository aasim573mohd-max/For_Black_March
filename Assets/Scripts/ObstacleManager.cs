using System.Collections.Generic;
using UnityEngine;

public class ObstacleManager : MonoBehaviour
{
    public ObstacleMap obstacleMap;
    public GameObject obstacle;
    public GridGenerator gridGenerator;

    [HideInInspector]
    public int width;
    [HideInInspector]
    public int height;
    [HideInInspector]
    public float space;



    public void spawnObstacle()
    {
        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j < width; j++)
            {
                if (!obstacleMap.isObstacleGenerated(j, i))
                {
                    if (obstacleMap.isBlocked(j, i))
                    {
                        obstacleMap.obstacleGenerated[j, i] = true;
                        GameObject instantiatedObj = Instantiate(obstacle, new Vector3(j, 0, i) * space, Quaternion.identity);
                        obstacleMap.generatedObs[j, i] = instantiatedObj;
                    }
                }
                else if (obstacleMap.isObstacleGenerated(j, i))
                {
                    if (!obstacleMap.isBlocked(j, i))
                    {
                        Destroy(obstacleMap.generatedObs[j, i]);
                        obstacleMap.generatedObs[j, i] = null;
                        obstacleMap.obstacleGenerated[j, i] = false;
                    }
                }
                gridGenerator.tiles[j, i].GetComponent<ElementDetail>().isBlocked = obstacleMap.isBlocked(j, i);
            }
        }
    }
}
