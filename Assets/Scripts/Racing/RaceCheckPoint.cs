using UnityEngine;
using System.Collections.Generic;

public class RaceCheckPoint : MonoBehaviour
{
    /*
    Along the track there are different checkpoints going the width
    of the tack at that given point, AI racers will select a valid tile 
    within the checkpoint to make their new goal for the A* pathfinding
    */

    [SerializeField] private List<HexCell> checkpointCells = new List<HexCell>();

    public IReadOnlyList<HexCell> CheckpointCells
    {
        get
        {
            return checkpointCells;
        }
    }
}
