using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class GetTileInfo : MonoBehaviour
{
    [Space(30)]
    [Header("For RayCast")]
    private RaycastHit hit;
    public LayerMask tileLayer;
    private float rayDistamce = 100f;

    [Space(15)]
    [Header("References")]
    public ElementDetail tileDetailScript;
    public TextMeshProUGUI infotext;
    public PlayerScript playerMovementScript;
    public EnemyAI enemyAI;

    [Space(30)]
    [Header("Value")]
    public int tileX;
    public int tileY;

    private void Update()
    {
        if (playerMovementScript.finalPath.Count == 0)
        {
            RayCastMechanic();
            if (playerMovementScript.gotFirstTarget)
            {
                enemyAI.canMoveToPlayer = true;
                enemyAI.targetX = playerMovementScript.targetX;
                enemyAI.targetY = playerMovementScript.targetY;
            }
            else
            {
                enemyAI.canMoveToPlayer = false;
            }
        }
        else
        {
            enemyAI.canMoveToPlayer = false;
        }

        if (tileDetailScript != null)
        {
            tileX = tileDetailScript.valueX;
            tileY = tileDetailScript.valueY;
            infotext.text = $"X: {tileX}, Y: {tileY}";
        }
    }

    private void RayCastMechanic()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out hit, rayDistamce, tileLayer))
        {
            tileDetailScript = hit.transform.gameObject.GetComponent<ElementDetail>();
            if(Input.GetMouseButtonDown(0) && !tileDetailScript.isBlocked)
            {
                playerMovementScript.selectedTile = tileDetailScript.gameObject;
                playerMovementScript.targetX = tileDetailScript.valueX;
                playerMovementScript.targetY = tileDetailScript.valueY;
                playerMovementScript.haveTarget = true;
            }
        }
        else
        {
            tileDetailScript = null;
        }
    }
}
