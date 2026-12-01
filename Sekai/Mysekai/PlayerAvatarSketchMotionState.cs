// Sekai.Mysekai.PlayerAvatarSketchMotionState
namespace Sekai.Mysekai;

class PlayerAvatarSketchMotionState
{
    public PlayerAvatarSketchMotionState(PlayerAvatarPresenter presenter, PlayerStateActionData data)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.PlayerStateActionData.SetInterceptFlag);

    B2:
        UnresolvedCall();
    }

    public override void Dispose()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x21 != 0) goto B11;
        goto B10;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x21 == 0) goto B10;

    B11:
        if (x21 == 0) goto B10;
        if (x0 == 0) goto B10;
        Avatar.AvatarBase.set_AnimationSpeed(/* … */);
        if (x0 == 0) goto B10;
        Avatar.AvatarBase.ChangeMotion(/* … */);
        if (x0 == 0) goto B10;
        TailCall(Sekai.Mysekai.PlayerAvatarPresenter.ClearAvatarItem);

    B10:
        UnresolvedCall();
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        SoundManager.PlaySEOneShot(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x20 == 0) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        Avatar.AvatarBase.SetVisible(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    public override void UpdateState()
    {
        // fcmp s8, s0
        if (ArmCondition.PL) goto B2;
        _ = UnityEngine.Time.deltaTime;

    B2:
        return;
    }

    public override PlayerActionState get_CurrentActionState()
    {
        return Result();
    }

}
