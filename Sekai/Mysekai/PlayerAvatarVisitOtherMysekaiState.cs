// Sekai.Mysekai.PlayerAvatarVisitOtherMysekaiState
namespace Sekai.Mysekai;

class PlayerAvatarVisitOtherMysekaiState
{
    public PlayerAvatarVisitOtherMysekaiState(PlayerAvatarPresenter presenter, PlayerStateActionData data)
    {
        TailCall(Sekai.Mysekai.PlayerAvatarStateBase..ctor);
    }

    public override void Initialize()
    {
        Mysekai.PlayerAvatarStateBase.ClearNextState(/* … */);
        if (x0 == 0) goto B2;
        Mysekai.PlayerAvatarPresenter.ShowWarpEffect(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B2:
        UnresolvedCall();
    }

    public override void UpdateState()
    {
        Mysekai.PlayerAvatarStateBase.UpdateElapsedTime(/* … */);
        // fcmp s0, s1
        if (ArmCondition.MI) goto B10;

    B10:
        return;
    }

    public override PlayerActionState get_CurrentActionState()
    {
        return Result();
    }

}
