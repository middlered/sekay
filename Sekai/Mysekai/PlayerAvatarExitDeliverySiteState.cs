// Sekai.Mysekai.PlayerAvatarExitDeliverySiteState
namespace Sekai.Mysekai;

class PlayerAvatarExitDeliverySiteState
{
    public PlayerAvatarExitDeliverySiteState(PlayerAvatarPresenter presenter, PlayerStateActionData data)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.PlayerStateActionData.SetInterceptFlag);

    B2:
        UnresolvedCall();
    }

    public override void Initialize()
    {
        if (x0 == 0) goto B5;
        Mysekai.PlayerStateActionData.SetInterceptFlag(/* … */);
        if (x19 == 0) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    public override void UpdateState()
    {
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, s1
        if (ArmCondition.MI) goto B3;
        if (x0 == 0) goto B5;
        if ((w8 & (1UL << 0)) == 0) goto B4;

    B3:
        return;

    B4:
        TailCall(Sekai.Mysekai.PlayerStateActionData.SetInterceptFlag);

    B5:
        UnresolvedCall();
    }

    public override PlayerActionState get_CurrentActionState()
    {
        return Result();
    }

}
