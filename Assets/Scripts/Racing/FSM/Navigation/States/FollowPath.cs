using UnityEngine;

public class FollowPath : NavAIStateBase
{
    private float stuckTimer;
    private Vector3 previousPosition;

    public override NavigationState StateType
    {
        get
        {
            return NavigationState.FollowPath;
        }
    }

    public FollowPath(
        NavigationStateMachine stateMachine,
        RacerAgent racerAgent)
        : base(stateMachine, racerAgent)
    {

    }

    public override void Enter()
    {
        stuckTimer = 0f;
        previousPosition = racerAgent.transform.position;
    }

    public override void UpdateState()
    {
        if(racerAgent.IsPathBlocked())
        {
            stateMachine.ChangeState(NavigationState.AvoidObstacle);
            return;
        }

        if(racerAgent.CurrentPath.Count == 0)
        {
            stateMachine.ChangeState(NavigationState.RecalculatePath);
            return;
        }

        racerAgent.FollowPath();
        
        float distanceMoved = Vector3.Distance(
            previousPosition,
            racerAgent.transform.position);

        if(distanceMoved <= 0.001f)
        {
            stuckTimer += Time.deltaTime;
        }
        else
        {
            stuckTimer = 0f;
        }

        previousPosition = racerAgent.transform.position;

        if(stuckTimer >= stateMachine.StuckTime)
        {
            stateMachine.ChangeState(NavigationState.Stuck);
        }
    }
}
