// Sekai.Mysekai.PlayerAvatarStateBase
namespace Sekai.Mysekai;

class PlayerAvatarStateBase
{
    public PlayerAvatarStateBase(PlayerAvatarPresenter presenter, PlayerStateActionData data)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.PlayerStateActionData.SetInterceptFlag);

    B2:
        UnresolvedCall();
    }

    protected void ClearNextState()
    {
        return;
    }

    public virtual void Dispose()
    {
        return;
    }

    protected void UpdateElapsedTime()
    {
        // fcmp s8, s0
        if (ArmCondition.PL) goto B2;
        _ = UnityEngine.Time.deltaTime;

    B2:
        return;
    }

    public PlayerActionState get_nextStatus()
    {
        return Result();
    }

    protected void set_nextStatus(PlayerActionState value)
    {
        return;
    }

}
