using UnityEngine;

public class RecalculatePath : NavAIStateBase
{
    private float retryTimer;

    public override NavigationState StateType
    {
        get
        {
            return NavigationState.RecalculatePath;
        }
    }

    public RecalculatePath(
        NavigationStateMachine stateMachine,
        RacerAgent racerAgent)
        : base(stateMachine, racerAgent)
    {

    }

    public override void Enter()
    {
        retryTimer = 0f;
    }

    public override void UpdateState()
    {
        retryTimer -= Time.deltaTime;

        if(retryTimer > 0f)
        {
            return;
        }

        bool pathFound = racerAgent.RequestPath();

        if(pathFound)
        {
            stateMachine.ChangeState(NavigationState.FollowPath);
        }
        else
        {
            retryTimer = Mathf.Max(0.1f, stateMachine.RetryDelay);
        }
    }
}
