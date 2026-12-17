using UnityEngine;
using System.Collections.Generic;

public class RacerAgent : MonoBehaviour
{
    //AI racer base class

    [SerializeField] private HexBoard raceTrack;
    [SerializeField] private HexCell startingCell;
    [SerializeField] private CheckPointController checkpointController;
    [SerializeField] private float movementSpeed = 3f;

    private HexCell currentCell;
    private AStarPathfinder pathfinder;
    private List<HexNode> currentPath = new List<HexNode>();
    private int currentPathIndex;

    public HexCell CurrentCell
    {
        get
        {
            return currentCell;
        }
    }

    public IReadOnlyList<HexNode> CurrentPath
    {
        get
        {
            return currentPath;
        }
    }

    public float MovementSpeed
    {
        get
        {
            return movementSpeed;
        }
    }

    public int CurrentPathIndex
    {
        get
        {
            return currentPathIndex;
        }
    }

    private void Start()
    {
        if(raceTrack == null || startingCell == null ||
            checkpointController == null)
        {
            enabled = false;
            return;
        }

        currentCell = startingCell;

        HexNavigationGrid navigationGrid = new HexNavigationGrid(raceTrack);
        pathfinder = new AStarPathfinder(navigationGrid);

        transform.position = currentCell.transform.position + Vector3.up * 0.5f;
    }

    private void Update()
    {
        FollowPath();
    }

    //request A* path to the next checkpoint
    public bool RequestPath()
    {
        if(pathfinder == null || currentCell == null)
        {
            return false;
        }

        List<HexNode> newPath;

        bool parthFound = checkpointController.TryCalculatePath(
            currentCell,
            pathfinder,
            out newPath);

        if(!parthFound)
        {
            currentPath.Clear();
            currentPathIndex = 0;
            return false;
        }

        currentPath = newPath;

        //index 0 is the cell the racer is on at the moment
        currentPathIndex = 1;

        return true;
    }

    public void FollowPath()
    {
        if(currentPath == null || currentPath.Count == 0)
        {
            return;
        }

        if(currentPathIndex >= currentPath.Count)
        {
            FinishPath();
            return;
        }

        HexNode nextNode = currentPath[currentPathIndex];

        if(nextNode == null || nextNode.Cell == null)
        {
            currentPath.Clear();
            currentPathIndex = 0;
            return;
        }

        Vector3 targetPosition =
            nextNode.Cell.transform.position + Vector3.up * 0.5f;

        float movementStep = Mathf.Max(0f, movementSpeed) * Time.deltaTime;

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            movementStep);

        if(Vector3.Distance(transform.position, targetPosition) <= 0.01f)
        {
            currentCell = nextNode.Cell;
            currentPathIndex++;

            if(checkpointController.TryAdvanceCheckPoint(currentCell))
            {
                currentPath.Clear();
                currentPathIndex = 0;
                return;
            }

            if(currentPathIndex >= currentPath.Count)
            {
                FinishPath();
            }
        }
    }

    private void FinishPath()
    {
        currentPath.Clear();
        currentPathIndex = 0;

        checkpointController.TryAdvanceCheckPoint(currentCell);
    }

    public bool IsPathBlocked()
    {
        if(currentPath == null || currentPath.Count == 0)
        {
            return false;
        }

        for(int i = currentPathIndex; i < currentPath.Count; i++)
        {
            HexNode node = currentPath[i];

            if(node == null || !node.IsWalkable)
            {
                return true;
            }
        }

        return false;
    }

    public bool ReturnToCurrentCell()
    {
        if(currentCell == null)
        {
            return false;
        }

        Vector3 targetPosition =
            currentCell.transform.position + Vector3.up * 0.5f;

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            2f * Time.deltaTime);

        if(Vector3.Distance(transform.position, targetPosition) <= 0.01f)
        {
            return true;
        }

        return false;
    }
}
