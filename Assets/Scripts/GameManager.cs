using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public enum GameState { SelectPiece, MoveOrContest, PrivacyCurtain, ViewingCoin, DefenderChoice, GameOver }
    public GameState currentState = GameState.SelectPiece;

    [Header("Game State")]
    public int currentPlayer = 1; // 1 or 2
    public UnitPiece selectedPiece;
    private UnitPiece contestedEnemy;
    private bool actualCoinIsHeads;
    private bool attackerClaimedHeads;

    [Header("UI References")]
    public GameObject privacyPanel;
    public TextMeshProUGUI promptText;
    public Button revealCoinButton;
    public GameObject claimButtonsGroup;   // "Claim Heads" / "Claim Tails"
    public GameObject defenderButtonsGroup; // "Yield" / "Challenge"

    private void Awake() => Instance = this;

    public void OnPieceClicked(UnitPiece piece)
    {
        if (privacyPanel != null && privacyPanel.activeSelf) return;

        if (piece.isLockedInTarget)
        {
            promptText.text = "That piece has reached the Target Zone and is locked!";
            return;
        }

        if (currentState == GameState.SelectPiece || currentState == GameState.MoveOrContest)
        {
            // Select own active piece
            if (piece.playerOwner == currentPlayer)
            {
                selectedPiece = piece;
                currentState = GameState.MoveOrContest;
                promptText.text = $"Player {currentPlayer}: Click an adjacent forward/sideways tile to move, or an adjacent enemy to Contest.";
            }
            // Initiate Contest only if the enemy is forward or sideways (no backward attacks)
            else if (selectedPiece != null && IsValidMoveOrAttack(selectedPiece.currentTile, piece.currentTile, currentPlayer))
            {
                contestedEnemy = piece;
                StartCoinContest();
            }
            else if (selectedPiece != null)
            {
                promptText.text = "Cannot move or attack backward! Choose a forward or sideways space.";
            }
        }
    }

    public void OnTileClicked(GridTile tile)
    {
        if (privacyPanel != null && privacyPanel.activeSelf) return;

        if (currentState == GameState.MoveOrContest && selectedPiece != null)
        {
            if (tile.occupyingPiece == null)
            {
                if (IsValidMoveOrAttack(selectedPiece.currentTile, tile, currentPlayer))
                {
                    selectedPiece.MoveToTile(tile);
                    CheckWinConditions();
                    if (currentState != GameState.GameOver) EndTurn();
                }
                else
                {
                    promptText.text = "Your piece cannot move or attack that way!";
                }
            }
        }
    }

    private bool IsValidMoveOrAttack(GridTile from, GridTile to, int playerOwner)
    {
        int dx = to.x - from.x;
        int dz = to.z - from.z;

        // Must be exactly 1 orthogonal step (no diagonals, no multi-tile jumps)
        if (Mathf.Abs(dx) + Mathf.Abs(dz) != 1)
            return false;

        // Player 1 moves +Z (block dz < 0); Player 2 moves -Z (block dz > 0)
        if (playerOwner == 1 && dz < 0)
            return false;

        if (playerOwner == 2 && dz > 0)
            return false;

        return true;
    }

    private bool IsOrthogonallyAdjacent(GridTile a, GridTile b)
    {
        int dx = Mathf.Abs(a.x - b.x);
        int dz = Mathf.Abs(a.z - b.z);
        return (dx + dz) == 1;
    }

    // --- COIN CONTEST FLOW ---

    private void StartCoinContest()
    {
        currentState = GameState.PrivacyCurtain;
        privacyPanel.SetActive(true);
        claimButtonsGroup.SetActive(false);
        defenderButtonsGroup.SetActive(false);
        revealCoinButton.gameObject.SetActive(true);

        int defender = (currentPlayer == 1) ? 2 : 1;
        promptText.text = $"CONTEST! Player {defender}, look away from the screen.\nPlayer {currentPlayer}, click to flip the coin.";
    }

    // Hook this to revealCoinButton OnClick()
    public void FlipAndShowCoin()
    {
        currentState = GameState.ViewingCoin;
        actualCoinIsHeads = Random.value > 0.5f; // 50/50 randomizer
        revealCoinButton.gameObject.SetActive(false);
        claimButtonsGroup.SetActive(true);

        string result = actualCoinIsHeads ? "HEADS" : "TAILS";
        promptText.text = $"Secret Result: {result}\nChoose what to declare to your opponent:";
    }

    // Hook these to Claim Heads (true) and Claim Tails (false) buttons
    public void AttackerMakeClaim(bool claimedHeads)
    {
        attackerClaimedHeads = claimedHeads;
        currentState = GameState.DefenderChoice;
        claimButtonsGroup.SetActive(false);
        defenderButtonsGroup.SetActive(true);

        int defender = (currentPlayer == 1) ? 2 : 1;
        string claimStr = claimedHeads ? "HEADS" : "TAILS";
        promptText.text = $"Player {defender}, look back!\nPlayer {currentPlayer} declares: {claimStr}.\nDo you Yield or Challenge?";
    }

    // Hook to Yield button
    public void DefenderYields()
    {
        GridTile enemyTile = contestedEnemy.currentTile;
        // Player 1's home row is z = 0 (retreats -1), Player 2's home row is z = 4 (retreats +1)
        int retreatDir = (contestedEnemy.playerOwner == 1) ? -1 : 1;
        GridTile retreatTile = GetTileAt(enemyTile.x, enemyTile.z + retreatDir);

        if (retreatTile != null && retreatTile.occupyingPiece == null)
        {
            contestedEnemy.MoveToTile(retreatTile);
            selectedPiece.MoveToTile(enemyTile);
            CloseContestAndEndTurn();
        }
        else
        {
            promptText.text = "No room to retreat! You are trapped and MUST Challenge!";
        }
    }

    // Hook to Challenge button
    public void DefenderChallenges()
    {
        bool attackerToldTruth = (actualCoinIsHeads == attackerClaimedHeads);

        if (attackerToldTruth)
        {
            // Defender loses piece; Attacker takes the square
            GridTile targetTile = contestedEnemy.currentTile;
            Destroy(contestedEnemy.gameObject);
            selectedPiece.MoveToTile(targetTile);
        }
        else
        {
            // Attacker bluffed and got caught; Attacker loses piece
            selectedPiece.currentTile.occupyingPiece = null;
            Destroy(selectedPiece.gameObject);
        }

        CloseContestAndEndTurn();
    }

    private void CloseContestAndEndTurn()
    {
        privacyPanel.SetActive(false);
        CheckWinConditions();
        if (currentState != GameState.GameOver) EndTurn();
    }

    private void EndTurn()
    {
        selectedPiece = null;
        contestedEnemy = null;
        currentPlayer = (currentPlayer == 1) ? 2 : 1;
        currentState = GameState.SelectPiece;
        promptText.text = $"Player {currentPlayer}'s Turn: Select a piece.";
    }

    private GridTile GetTileAt(int x, int z)
    {
        foreach (GridTile t in FindObjectsByType<GridTile>())
        {
            if (t.x == x && t.z == z) return t;
        }
        return null;
    }

    private void CheckWinConditions()
    {
        // Count remaining pieces and target zone occupancy
        UnitPiece[] allPieces = FindObjectsByType<UnitPiece>();
        int p1Count = 0, p2Count = 0;
        int p1InTarget = 0, p2InTarget = 0;

        foreach (var p in allPieces)
        {
            if (p.playerOwner == 1)
            {
                p1Count++;
                if (p.currentTile.isPlayerATargetZone) p1InTarget++;
            }
            else
            {
                p2Count++;
                if (p.currentTile.isPlayerBTargetZone) p2InTarget++;
            }
        }

        if (p1InTarget >= 2 || p2Count <= 1)
        {
            currentState = GameState.GameOver;
            promptText.text = "PLAYER A WINS!";
        }
        else if (p2InTarget >= 2 || p1Count <= 1)
        {
            currentState = GameState.GameOver;
            promptText.text = "PLAYER B WINS!";
        }
    }
}