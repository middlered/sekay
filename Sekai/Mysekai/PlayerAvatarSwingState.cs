// Sekai.Mysekai.PlayerAvatarSwingState
namespace Sekai.Mysekai;

class PlayerAvatarSwingState
{
    public PlayerAvatarSwingState(PlayerAvatarPresenter presenter, PlayerStateActionData data)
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
        if (x0 == 0) goto B17;
        Mysekai.PlayerStateActionData.SetInterceptFlag(/* … */);
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B17;
        _ = UnityEngine.Transform.position;
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B17;
        _ = UnityEngine.Transform.position;
        UnityEngine.Quaternion.LookRotation(/* … */);
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B17;
        UnityEngine.Transform.set_rotation(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x19 == 0) goto B17;
        if (x20 == 0) goto B17;
        if (x0 == 0) goto B17;
        Avatar.AvatarBase.set_AnimationSpeed(/* … */);
        if (x0 == 0) goto B17;
        TailCall(Sekai.Avatar.AvatarBase.ChangeMotion);

    B17:
        UnresolvedCall();
    }

    public override void UpdateState()
    {
        // fcmp s8, s0
        if (ArmCondition.PL) goto B2;
        _ = UnityEngine.Time.deltaTime;

    B2:
        // fcmp s8, s0
        if (ArmCondition.LE) goto B5;
        if (x0 == 0) goto B6;
        TailCall(Sekai.Mysekai.PlayerStateActionData.SetInterceptFlag);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public override PlayerActionState get_CurrentActionState()
    {
        return Result();
    }

}
