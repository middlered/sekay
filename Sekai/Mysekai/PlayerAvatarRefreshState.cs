// Sekai.Mysekai.PlayerAvatarRefreshState
namespace Sekai.Mysekai;

class PlayerAvatarRefreshState
{
    public PlayerAvatarRefreshState(PlayerAvatarPresenter presenter, PlayerStateActionData data)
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B7;
        Mysekai.PlayerStateActionData.SetInterceptFlag(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    public override void UpdateState()
    {
        // fcmp s8, s0
        if (ArmCondition.PL) goto B2;
        _ = UnityEngine.Time.deltaTime;

    B2:
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        if (w8 == 0) goto B6;
        return;

    B6:
        if (x0 == 0) goto B8;
        Mysekai.PlayerStateActionData.SetInterceptFlag(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    public override PlayerActionState get_CurrentActionState()
    {
        return Result();
    }

}
