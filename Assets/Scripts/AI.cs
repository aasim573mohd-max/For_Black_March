using System;
using System.Collections.Generic;
using UnityEngine;

public class AI : MonoBehaviour
{

    public GameObject startingTile;
    public GameObject selectedTile;
    public GridGenerator generator;
    public bool haveTarget;
    public bool foundPath;
    public bool gotFirstTarget;

    public int targetX;
    public int targetY;
    public float speed;

    public List<targetStruct> listOfTargetLists;
    public List<targetStruct> listOfTargetLists2;
    public List<GameObject> visitedTiles;

    public List<GameObject> finalPath = new List<GameObject>();
    private void Start()
    {
        if (selectedTile != null)
        {
            targetX = selectedTile.GetComponent<ElementDetail>().valueX;
            targetY = selectedTile.GetComponent<ElementDetail>().valueY;
        }
        Invoke("GetStartingValues", 0.5f);
    }
    void GetStartingValues()
    {
        targetStruct a = new targetStruct();
        a.targetList = new List<GameObject>() { startingTile };
        listOfTargetLists = new List<targetStruct>();
        listOfTargetLists2 = new List<targetStruct>();
        listOfTargetLists.Add(a);
    }
    protected void CheckUpdate()
    {
        if (haveTarget && !foundPath)
        {
            listOfTargetLists2 = new List<targetStruct>(listOfTargetLists);
            foreach (targetStruct pathListStruct in listOfTargetLists)
            {
                ElementDetail tileInfo = pathListStruct.targetList[pathListStruct.targetList.Count - 1]
                 .gameObject.GetComponent<ElementDetail>();

                #region Get available Surrounding Elements

                int[,] surroundingIndexes = new int[,]
                     { {tileInfo.valueX+1, tileInfo.valueY+0},{tileInfo.valueX+0, tileInfo.valueY+1},
                     {tileInfo.valueX-1, tileInfo.valueY+0}, {tileInfo.valueX+0, tileInfo.valueY-1}};

                for (int j = 0; j < 4; j++)
                {
                    int x = surroundingIndexes[j, 0];
                    int y = surroundingIndexes[j, 1];
                    if (x >= 0 && y >= 0 && x < 10 && y < 10)
                    {
                        if (generator.tiles[x, y] != null && !visitedTiles.Contains(generator.tiles[x, y]))
                        {
                            visitedTiles.Add(generator.tiles[x, y]);
                            if (!generator.tiles[x, y].GetComponent<ElementDetail>().isBlocked)
                            {
                                //here we have all elements above, below, left & right of the last tile of each possibl path

                                targetStruct tempTilesListData = new targetStruct
                                {
                                    targetList = new List<GameObject>(),
                                };
                                foreach (GameObject previousListTiles in pathListStruct.targetList)
                                {
                                    tempTilesListData.targetList.Add(previousListTiles);
                                }
                                tempTilesListData.targetList.Add(generator.tiles[x, y]);
                                listOfTargetLists2.Add(tempTilesListData);
                                if (generator.tiles[x, y] == selectedTile)
                                {
                                    startingTile = generator.tiles[x, y];
                                    Debug.Log("foundIt");
                                    finalPath = tempTilesListData.targetList;
                                    haveTarget = false;
                                    foundPath = true;
                                }
                            }
                        }
                    }
                    #endregion

                    listOfTargetLists2.Remove(pathListStruct);
                }
            }
            listOfTargetLists = listOfTargetLists2;
        }
        else if (foundPath)
        {
            GetStartingValues();
            visitedTiles = new List<GameObject>();
            if (finalPath.Count > 0)
            {
                transform.position = Vector3.MoveTowards(
                    transform.position, 
                    new Vector3(finalPath[0].transform.position.x, transform.position.y, finalPath[0].transform.position.z),
                    Time.deltaTime * speed);
                if (Vector3.Distance(transform.position,
                    new Vector3(finalPath[0].transform.position.x, transform.position.y, finalPath[0].transform.position.z)) <= 0.1f)
                {
                    finalPath.RemoveAt(0);
                }
            }
            else
            {
                gotFirstTarget = true;
                foundPath = false;
            }
        }
    }
}
[Serializable]
public struct targetStruct
{
    [SerializeField]
    public List<GameObject> targetList;
}
