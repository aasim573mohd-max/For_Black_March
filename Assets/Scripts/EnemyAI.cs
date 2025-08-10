using UnityEngine;

public class EnemyAI : AI
{
    public int[,] targetXY;
    public bool canMoveToPlayer;
    private void Update()
    {
        if(!haveTarget)
        {
            targetXY = new int[,] { { targetX+1 , targetY}, { targetX - 1, targetY }, { targetX, targetY+1 }, { targetX, targetY-1} };
            for(int i = 0; i < 4; i++)
            {   
                if (targetXY[i, 0] >= 0 && targetXY[i, 1] >= 0 && targetXY[i, 0] < 10 && targetXY[i, 1] < 10)
                {
                    if (!generator.tiles[targetXY[i, 0], targetXY[i, 1]].GetComponent<ElementDetail>().isBlocked)
                    {
                        targetX = targetXY[i, 0];
                        targetY = targetXY[i, 1];
                        selectedTile = generator.tiles[targetXY[i, 0], targetXY[i, 1]];
                        break;
                    }
                }
            }
            if (canMoveToPlayer)
            {
                haveTarget = true;
            }
        }
        if(finalPath.Count == 0)
        {
            generator.playerScript.gotFirstTarget = false;
        }
        base.CheckUpdate();
    }
    
}
