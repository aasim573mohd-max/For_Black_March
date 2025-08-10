using UnityEngine;
using UnityEngine.UI;

public class ButtonScript : MonoBehaviour
{
    public ObstacleManager obstacleManager;
    public ObstacleMap myObstacleMap;

    public int xIndex;
    public int yIndex;

    private void Start()
    {
        GetComponent<Button>().onClick.AddListener(ToggleObstacleForTile);
    }
    public void ToggleObstacleForTile()
    {
        myObstacleMap.toggleTile(xIndex, yIndex);
        obstacleManager.spawnObstacle();
    }
}
