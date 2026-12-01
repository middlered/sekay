// Sekai.Core.Streaming.MobWatchState
namespace Sekai.Core.Streaming;

class MobWatchState
{
    public MobWatchState()
    {
        TailCall(System.Object..ctor);
    }

    public void Execute(MobAvatar mobAvatar)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B21;
        Core.Streaming.MobWatchState.RotateMobAvatar(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B6;
        _ = UnityEngine.Time.deltaTime;
        // fcmp s1, s0
        if (ArmCondition.LS) goto B8;

    B6:
        return;

    B21:
        TailCall(Sekai.Core.Streaming.MobAvatar.ChangeState);

    B8:
        UnityEngine.Random.Range(/* … */);
        // fcmp s0, s2
        if (ArmCondition.LS) goto B11;
        // fcmp s0, s1
        if (ArmCondition.HI) goto B13;
        goto B14;

    B11:
        // fcmp s0, s1
        if (ArmCondition.HI) goto B13;
        UnityEngine.Random.Range(/* … */);
        if (w0 == 0) goto B14;

    B13:
        goto B22;

    B14:

    B22:
        TailCall(Sekai.Core.Streaming.MobAvatar.Play);

    B16:
        UnresolvedCall();
    }

    private MobWatchState.ActionType GetActionType(MobAvatar mobAvatar)
    {
        if (x1 == 0) goto B6;
        // fcmp s0, s2
        if (ArmCondition.LS) goto B3;
        // fcmp s0, s1
        return Result();

    B3:
        // fcmp s0, s1
        if (ArmCondition.LS) goto B5;
        return Result();

    B5:
        UnityEngine.Random.Range(/* … */);
        // cmp w0, #0
        return Result();

    B6:
        UnresolvedCall();
    }

    public void Init(MobAvatar mobAvatar)
    {
        // Generated implementations: 2, 368 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B13;
        UnresolvedCall();
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnityEngine.Random.Range(/* … */);
        DG.Tweening.TweenSettingsExtensions.AppendInterval(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.AppendCallback(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        _ = UnityEngine.Transform.position;
        UnityEngine.Quaternion.LookRotation(/* … */);
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        UnityEngine.Random.Range(/* … */);
        if (x8 == 0) goto B13;
        UnityEngine.Random.Range(/* … */);
        DG.Tweening.ShortcutExtensions.DORotate(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        DG.Tweening.TweenExtensions.Play<object>(/* … */);
        UnityEngine.Random.Range(/* … */);
        return;

    B13:
        UnresolvedCall();
    }

    private void RotateMobAvatar(MobAvatar mobAvatar, float angleThreshold = 20)
    {
        if (x1 == 0) goto B8;
        if (x0 == 0) goto B8;
        _ = UnityEngine.Transform.position;
        UnityEngine.Quaternion.LookRotation(/* … */);
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        if (x0 == 0) goto B8;
        _ = UnityEngine.Transform.eulerAngles;
        // fcmp s0, s8
        if (ArmCondition.LE) goto B12;
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnityEngine.Random.Range(/* … */);
        UnityEngine.Random.Range(/* … */);
        TailCall(DG.Tweening.ShortcutExtensions.DORotate);

    B12:
        return;

    B8:
        UnresolvedCall();
    }

    public void Uninit(MobAvatar mobAvatar)
    {
        return;
    }

}
