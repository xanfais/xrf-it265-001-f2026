using UnityEngine;

public class GridTile : MonoBehaviour
{
    public int x;
    public int z;
    public bool isPlayerATargetZone; // True for middle 3 tiles on Row z = 4
    public bool isPlayerBTargetZone; // True for middle 3 tiles on Row z = 0
    public UnitPiece occupyingPiece;

    private void OnMouseDown()
    {
        GameManager.Instance.OnTileClicked(this);
    }
}