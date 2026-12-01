// Sekai.Mysekai.PlayerAvatarLockOnState
namespace Sekai.Mysekai;

class PlayerAvatarLockOnState
{
    public PlayerAvatarLockOnState(PlayerAvatarPresenter presenter, PlayerStateActionData data)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.PlayerStateActionData.SetInterceptFlag);

    B2:
        UnresolvedCall();
    }

    private bool CanChangeState()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B15;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return Result();

    B5:
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B15;
        _ = UnityEngine.Transform.position;
        if (x19 == 0) goto B15;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B15;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        // fcmp s0, s1
        return Result();

    B15:
        UnresolvedCall();
    }

    public override void Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        Mysekai.PlayerStateActionData.SetInterceptFlag(/* … */);
        Mysekai.PlayerAvatarLockOnState.LookAt(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x19 == 0) goto B8;
        if (x20 == 0) goto B8;
        if (x0 == 0) goto B8;
        Avatar.AvatarBase.set_AnimationSpeed(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.Avatar.AvatarBase.ChangeMotion);

    B8:
        UnresolvedCall();
    }

    private void LookAt()
    {
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B10;
        _ = UnityEngine.Transform.position;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B10;
        _ = UnityEngine.Transform.position;
        UnityEngine.Quaternion.LookRotation(/* … */);
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.Transform.set_rotation);

    B10:
        UnresolvedCall();
    }

    public override void UpdateState()
    {
        Mysekai.PlayerAvatarLockOnState.LookAt(/* … */);
        Mysekai.PlayerAvatarLockOnState.CanChangeState(/* … */);
        if (w0 == 0) goto B3;
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.PlayerStateActionData.SetInterceptFlag);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public override PlayerActionState get_CurrentActionState()
    {
        return Result();
    }

}
