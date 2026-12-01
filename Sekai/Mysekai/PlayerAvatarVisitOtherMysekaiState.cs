// Sekai.Mysekai.PlayerAvatarVisitOtherMysekaiState
namespace Sekai.Mysekai;

class PlayerAvatarVisitOtherMysekaiState
{
    public PlayerAvatarVisitOtherMysekaiState(PlayerAvatarPresenter presenter, PlayerStateActionData data)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.PlayerStateActionData.SetInterceptFlag);

    B3:
        UnresolvedCall();
    }

    public override void Initialize()
    {
        if (x19 == 0) goto B2;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B2:
        UnresolvedCall();
    }

    public override void UpdateState()
    {
        // fcmp s8, s0
        if (ArmCondition.MI) goto B6;
        // fcmp s8, s0
        if (ArmCondition.PL) goto B7;

    B5:
        return;

    B6:
        _ = UnityEngine.Time.deltaTime;
        // fcmp s8, s0
        if (ArmCondition.MI) goto B5;

    B7:
        return;
    }

    public override PlayerActionState get_CurrentActionState()
    {
        return Result();
    }

}
