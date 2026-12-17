using UnityEngine;

public class AvoidObstacle : NavAIStateBase
{
    private float obstacleTimer;

    public override NavigationState StateType
    {
        get
        {
            return NavigationState.AvoidObstacle;
        }
    }

    public AvoidObstacle(
        NavigationStateMachine stateMachine,
        RacerAgent racerAgent)
        : base(stateMachine, racerAgent)
    {

    }

    public override void Enter()
    {
        obstacleTimer = 0f;
    }

    public override void UpdateState()
    {
        obstacleTimer += Time.deltaTime;

        if(obstacleTimer >= stateMachine.ObstacleDelay)
        {
            stateMachine.ChangeState(NavigationState.RecalculatePath);
        }
    }
}
