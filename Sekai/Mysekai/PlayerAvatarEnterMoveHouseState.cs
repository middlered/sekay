// Sekai.Mysekai.PlayerAvatarEnterMoveHouseState
namespace Sekai.Mysekai;

class PlayerAvatarEnterMoveHouseState
{
    public PlayerAvatarEnterMoveHouseState(PlayerAvatarPresenter presenter, PlayerStateActionData data)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.PlayerStateActionData.SetInterceptFlag);

    B2:
        UnresolvedCall();
    }

    private UniTask DisableAvatar()
    {
        // Async MoveNext: 1180 bytes, 81 blocks, 34 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Sekai.Avatar.AvatarBase.SetVisible x1
        // Async call: Sekai.Mysekai.GameStateManager.get_CurrentType x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Generated implementations: 2, 1192 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private string GetAnimationName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public override void Initialize()
    {
        if (x0 == 0) goto B9;
        Mysekai.PlayerStateActionData.SetInterceptFlag(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x20 == 0) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    public override void UpdateState()
    {
        // fcmp s8, s0
        if (ArmCondition.PL) goto B2;
        _ = UnityEngine.Time.deltaTime;

    B2:
        // fcmp s8, s0
        if (ArmCondition.PL) goto B4;
        return;

    B4:
        if (x0 == 0) goto B8;
        Mysekai.PlayerStateActionData.SetInterceptFlag(/* … */);
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        TailCall(Sekai.Avatar.AvatarBase.SetVisible);

    B8:
        UnresolvedCall();
    }

    public override PlayerActionState get_CurrentActionState()
    {
        return Result();
    }

}
