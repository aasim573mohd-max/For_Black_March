using UnityEditor;
using UnityEngine;

public class ObstacleTool : EditorWindow
{
    public bool[] blocked = new bool[100];
    public ObstacleMap obstacleMap;
    public ObstacleManager obstacleManager;

    [MenuItem("My Custom / Blocking Tool")]
    public static void addWindowTab()
    {
        EditorWindow.GetWindow(typeof(ObstacleTool));
    }

    private void OnGUI()
    {
        GUILayout.Label("Necessary references", EditorStyles.largeLabel);
        obstacleMap = EditorGUILayout.ObjectField("Grid Data Scriptable Object", obstacleMap, typeof(ObstacleMap), false) as ObstacleMap;
        obstacleManager = EditorGUILayout.ObjectField("Grid Updater", obstacleManager, typeof(ObstacleManager), true) as ObstacleManager;
        
        GUILayout.Space(10);
        GUILayout.Label("Blocked Grid", EditorStyles.boldLabel);
        if (obstacleMap != null && obstacleManager != null)
        {
            EditorGUI.BeginChangeCheck();

            for (int y = 0; y < 10; y++)
            {
                EditorGUILayout.BeginHorizontal();
                for (int x = 0; x < 10; x++)
                {
                    int index = y * 10 + x;
                    blocked[index] = GUILayout.Toggle(obstacleMap.tilesBlocked[x,9-y], GUIContent.none, GUILayout.Width(20));
                }
                EditorGUILayout.EndHorizontal();
            }
             if (EditorGUI.EndChangeCheck())
            {
                Debug.Log("One or more toggles changed!");
                // Example: Apply the changes back to obstacleMap
                for (int y = 0; y < 10; y++)
                {
                    for (int x = 0; x < 10; x++)
                    {
                        obstacleMap.tilesBlocked[x, 9-y] = blocked[y * 10 + x];
                    }
                }
                obstacleManager.spawnObstacle();
            }
        }
    }
}