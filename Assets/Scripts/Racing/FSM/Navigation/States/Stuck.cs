using UnityEngine;

public class Stuck : NavAIStateBase
{
    public override NavigationState StateType
    {
        get
        {
            return NavigationState.Stuck;
        }
    }

    public Stuck(
        NavigationStateMachine stateMachine,
        RacerAgent racerAgent)
        : base(stateMachine, racerAgent)
    {

    }

    public override void UpdateState()
    {
        bool recovered = racerAgent.ReturnToCurrentCell();

        if(recovered)
        {
            stateMachine.ChangeState(NavigationState.RecalculatePath);
        }
    }
}
