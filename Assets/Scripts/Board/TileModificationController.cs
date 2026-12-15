using UnityEngine;

/*
 * PROVIDED FILE
 *
 * Human input controller for Player 1's road modifications.
 */
public class TileModificationController : MonoBehaviour
{
    [SerializeField]
    private HexRouteGameManager gameManager;

    private HexCell firstCell;
    private HexCell secondCell;
    private BoardModification previewModification;
    private bool hasPreview;

    public void SelectCell(HexCell cell)
    {
        if (!CanUseHumanInput() || cell == null)
        {
            return;
        }

        if (!cell.CanBeModified() || gameManager.IsCellOccupied(cell))
        {
            Debug.Log($"Tile {cell.AxialCoordinate} cannot be modified.");
            return;
        }

        if (hasPreview)
        {
            Debug.Log("A modification preview is already active. Press Enter to confirm or Escape to cancel.");
            return;
        }

        if (firstCell == null)
        {
            firstCell = cell;
            Debug.Log($"Selected tile {cell.AxialCoordinate}. Select another tile to swap, or select the same tile again to rotate.");
            return;
        }

        secondCell = cell;
        BeginPreview();
    }

    public void RotateFirstClockwise()
    {
        if (CanUseHumanInput() && hasPreview && firstCell.RoadTile != null)
        {
            firstCell.RoadTile.RotateClockwise();
        }
    }

    public void RotateFirstCounterClockwise()
    {
        if (CanUseHumanInput() && hasPreview && firstCell.RoadTile != null)
        {
            firstCell.RoadTile.RotateCounterClockwise();
        }
    }

    public void RotateSecondClockwise()
    {
        if (CanUseHumanInput() && hasPreview && secondCell != firstCell && secondCell.RoadTile != null)
        {
            secondCell.RoadTile.RotateClockwise();
        }
    }

    public void RotateSecondCounterClockwise()
    {
        if (CanUseHumanInput() && hasPreview && secondCell != firstCell && secondCell.RoadTile != null)
        {
            secondCell.RoadTile.RotateCounterClockwise();
        }
    }

    public void ConfirmPreview()
    {
        if (!CanUseHumanInput() || !hasPreview)
        {
            return;
        }

        if (gameManager.TryAcceptModification())
        {
            ClearSelection();
            return;
        }

        Debug.Log("Modification rejected. Both players must retain a valid route to their goal.");
        RestorePreview();
        ClearSelection();
    }

    public void CancelPreview()
    {
        if (!CanUseHumanInput())
        {
            return;
        }

        if (hasPreview)
        {
            RestorePreview();
        }

        ClearSelection();
    }

    public void PassTurn()
    {
        if (!CanUseHumanInput())
        {
            return;
        }

        CancelPreview();
        gameManager.PassModificationTurn();
    }

    private bool CanUseHumanInput()
    {
        return !gameManager.GameEnded && !gameManager.IsAutomaticMovementActive && gameManager.ActivePlayerIndex == 0;
    }

    private void BeginPreview()
    {
        previewModification = new BoardModification(firstCell, secondCell);
        hasPreview = true;

        if (firstCell == secondCell)
        {
            return;
        }

        RoadTile firstTile = firstCell.RoadTile;
        RoadTile secondTile = secondCell.RoadTile;
        firstCell.SetRoadTile(secondTile);
        secondCell.SetRoadTile(firstTile);
    }

    private void RestorePreview()
    {
        previewModification.FirstCell.SetRoadTile(previewModification.FirstTile);
        previewModification.SecondCell.SetRoadTile(previewModification.SecondTile);

        if (previewModification.FirstTile != null)
        {
            previewModification.FirstTile.SetRotation(previewModification.FirstRotation);
        }

        if (previewModification.SecondTile != null)
        {
            previewModification.SecondTile.SetRotation(previewModification.SecondRotation);
        }
    }

    private void ClearSelection()
    {
        firstCell = null;
        secondCell = null;
        hasPreview = false;
    }
}
