public abstract class NavAIStateBase
{
    protected NavigationStateMachine stateMachine;
    protected RacerAgent racerAgent;

    public NavAIStateBase(
        NavigationStateMachine stateMachine,
        RacerAgent racerAgent)
    {
        this.stateMachine = stateMachine;
        this.racerAgent = racerAgent;
    }

    public abstract NavigationState StateType { get; }

    public virtual void Enter()
    {

    }

    public abstract void UpdateState();

    public virtual void Exit()
    {

    }
}
