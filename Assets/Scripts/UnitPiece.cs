using UnityEngine;

public class UnitPiece : MonoBehaviour
{
    public int playerOwner; // 1 for Player A, 2 for Player B
    public GridTile currentTile;
    public bool isLockedInTarget = false;

    private void Start()
    {
        if (currentTile == null)
        {
            if (Physics.Raycast(transform.position, Vector3.down, out RaycastHit hit, 2f))
            {
                GridTile tileBelow = hit.collider.GetComponent<GridTile>();
                if (tileBelow != null)
                {
                    MoveToTile(tileBelow);
                }
            }
        }
        else
        {
            currentTile.occupyingPiece = this;
            CheckAndLockTargetStatus();
        }
    }

    private void OnMouseDown()
    {
        GameManager.Instance.OnPieceClicked(this);
    }

    public void MoveToTile(GridTile targetTile)
    {
        if (currentTile != null)
            currentTile.occupyingPiece = null;

        currentTile = targetTile;
        targetTile.occupyingPiece = this;

        // Place flush on top of 1x1x1 cube
        transform.position = targetTile.transform.position + Vector3.up * 0.65f;

        CheckAndLockTargetStatus();
    }

    public void CheckAndLockTargetStatus()
    {
        if (currentTile == null) return;

        bool reachedGoal = (playerOwner == 1 && currentTile.isPlayerATargetZone) ||
                           (playerOwner == 2 && currentTile.isPlayerBTargetZone);

        if (reachedGoal)
        {
            isLockedInTarget = true;
            // Optional visual feedback: slightly darken or lower the chip to show it is locked
            transform.position = currentTile.transform.position + Vector3.up * 0.58f;
        }
    }
}