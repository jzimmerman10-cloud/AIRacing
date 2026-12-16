using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class CheckPointController : MonoBehaviour
{
    /*
    Each racer tracks their next checkpoint tile 
    for A* and this controls picking a new tile 
    in every next checkpoint which allows for laps
    and slight driving pathfinding variety
    */

    [SerializeField] private List<RaceCheckPoint> checkpoints = new List<RaceCheckPoint>();

    private int nextCheckpointIndex = 1;

    //private and public get so vars can be read but not edited
    private int completedLaps;

    private HexCell currentGoal;

    public int CompletedLaps
    {
        get
        {
            return completedLaps;
        }
    }

    public HexCell CurrentGoal
    {
        get
        {
            return currentGoal;
        }
    }

    public bool TryCalculatePath(
        HexCell currentCell,
        AStarPathfinder pathfinder,
        out List<HexNode> path)
    {
        path = new List<HexNode>();

        if(currentCell == null || currentCell.Node == null ||
            pathfinder == null || checkpoints.Count != 4)
        {
            return false;        
        }

        RaceCheckPoint checkpoint = checkpoints[nextCheckpointIndex];

        if(checkpoint == null)
        {
            return false;
        }

        if(currentGoal != null &&
            checkpoint.CheckpointCells.Contains(currentGoal) &&
            currentGoal.Node != null)
        {
            path = pathfinder.FindPath(currentCell.Node, currentGoal.Node);

            if(path.Count > 0)
            {
                return true;
            }
        }

        //try random checkpoint tile
        int cellCount = checkpoint.CheckpointCells.Count;

        if(cellCount == 0)
        {
            return false;
        }

        int startingIndex = Random.Range(0, cellCount);

        for(int i = 0; i < cellCount; i++)
        {
            int index = (startingIndex + i) % cellCount;

            HexCell candidate = checkpoint.CheckpointCells[index];

            if(candidate == null || candidate.Node == null)
            {
                continue;
            }

            List<HexNode> candidatePath = pathfinder.FindPath(
                currentCell.Node,
                candidate.Node);

            if(candidatePath.Count > 0)
            {
                currentGoal = candidate;
                path = candidatePath;

                return true;
            }
        }

        currentGoal = null;
        return false;
    }

    /*
    once a racer reaches a checkpoint 
    the checkpoint is now the next checkpoint
    */

    public bool TryAdvanceCheckPoint(HexCell currentCell)
    {
        if(currentCell == null || checkpoints.Count != 4)
        {
            return false;
        }

        RaceCheckPoint checkpoint = checkpoints[nextCheckpointIndex];

        if(checkpoint == null ||
            !checkpoint.CheckpointCells.Contains(currentCell))
        {
            return false;
        }

        //reaching checkpoint 0 starts and finishes a lap
        if(nextCheckpointIndex == 0)
        {
            completedLaps++;
            Debug.Log($"{name} completed lap {completedLaps}!");
        }

        nextCheckpointIndex++;
        if(nextCheckpointIndex >= checkpoints.Count)
        {
            nextCheckpointIndex = 0;
        }

        currentGoal = null;
        return true;
    }
}
