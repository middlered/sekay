// Sekai.Mysekai.NPCAvatarStateMachine
namespace Sekai.Mysekai;

class NPCAvatarStateMachine
{
    public NPCAvatarStateMachine()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public void ChangeStatus(NPCActionStateType status, CancellationToken objectiveCancelToken)
    {
        return;
    }

    public void ChangeStatusTypeOnly(NPCActionStateType status)
    {
        return;
    }

    public void Dispose()
    {
        return;
    }

    public void OnUpdate()
    {
        return;
    }

    public void Setup(NPCAvatarPresenter presenter, NPCAvatarModel model, CancellationToken ct)
    {
        return;
    }

    public NPCActionStateType get_BeforeState()
    {
        return Result();
    }

    public INPCAvatarState get_CurrentState()
    {
        return Result();
    }

    public NPCActionStateType get_CurrentStateType()
    {
        return Result();
    }

    public IReadOnlyDictionary<NPCActionStateType, NPCAvatarStateBase> get_StateBehaviours()
    {
        return Result();
    }

}
