using UnityEngine;

public class NavigationStateMachine : MonoBehaviour
{
    //Purpose of FSM: Control AI navigation decisions and work with A*

    [SerializeField] private RacerAgent racerAgent;

    [SerializeField] private float retryDelay = 1f;
    [SerializeField] private float obstacleDelay = 0.5f;
    [SerializeField] private float stuckTime = 1.5f;

    private NavAIStateBase currentState;

    private FollowPath followPathState;
    private AvoidObstacle avoidObstacleState;
    private RecalculatePath recalculatePathState;
    private Stuck stuckState;

    public float RetryDelay
    {
        get
        {
            return retryDelay;
        }
    }

    public float ObstacleDelay
    {
        get
        {
            return obstacleDelay;
        }
    }

    public float StuckTime
    {
        get
        {
            return stuckTime;
        }
    }

    public NavigationState CurrentState
    {
        get
        {
            return currentState.StateType;
        }
    }

    private void Start()
    {
        if(racerAgent == null)
        {
            enabled = false;
            return;
        }

        followPathState = new FollowPath(this, racerAgent);
        avoidObstacleState = new AvoidObstacle(this, racerAgent);
        recalculatePathState = new RecalculatePath(this, racerAgent);
        stuckState = new Stuck(this, racerAgent);

        ChangeState(NavigationState.RecalculatePath);
    }

    private void Update()
    {
        if(currentState != null)
        {
            currentState.UpdateState();
        }
    }

    public void ChangeState(NavigationState newState)
    {
        NavAIStateBase nextState = null;

        if(newState == NavigationState.FollowPath)
        {
            nextState = followPathState;
        }
        else if(newState == NavigationState.AvoidObstacle)
        {
            nextState = avoidObstacleState;
        }
        else if(newState == NavigationState.RecalculatePath)
        {
            nextState = recalculatePathState;
        }
        else if(newState == NavigationState.Stuck)
        {
            nextState = stuckState;
        }

        if(nextState == null || nextState == currentState)
        {
            return;
        }

        if(currentState != null)
        {
            Debug.Log($"{name} exited {currentState.StateType}");

            currentState.Exit();
        }

        currentState = nextState;

        Debug.Log($"{name} entered {currentState.StateType}");

        currentState.Enter();
    }
}
