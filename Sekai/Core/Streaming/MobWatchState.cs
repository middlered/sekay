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
        if ((w8 & (1UL << 0)) == 0) goto B24;
        Core.Streaming.MobWatchState.RotateMobAvatar(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B6;
        _ = UnityEngine.Time.deltaTime;
        // fcmp s1, s0
        if (ArmCondition.LS) goto B8;

    B6:
        return;

    B24:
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
        // Generated implementations: 3, 424 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B22;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B22:
        UnresolvedCall();
        if (x0 == 0) goto B24;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B24:
        UnresolvedCall();
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();
        UnityEngine.Random.Range(/* … */);
        DG.Tweening.TweenSettingsExtensions.AppendInterval(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.AppendCallback(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnKill<object>(/* … */);
        DG.Tweening.TweenExtensions.Play<object>(/* … */);
        UnresolvedCall();
        UnityEngine.Random.Range(/* … */);
        return;

    B13:
        UnresolvedCall();
    }

    private static bool IsTweenInProgress(Tween tween)
    {
        if (x0 == 0) goto B3;
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        DG.Tweening.TweenExtensions.IsComplete(/* … */);

    B3:
        return Result();

    B4:
        return Result();
    }

    private void KillTweens()
    {
        if (x0 == 0) goto B2;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B4;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B4:
        TailCall(Unresolved);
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
        // fcmp s0, s1
        // fcmp s0, #0.0
        // fcmp s0, s2
        // fcmp s0, s8
        if (ArmCondition.LE) goto B17;
        TailCall(Sekai.Core.Streaming.MobWatchState.StartRotateToTarget);

    B17:
        return;

    B8:
        UnresolvedCall();
    }

    private void StartRotateToTarget(MobAvatar mobAvatar)
    {
        // Generated implementations: 1, 56 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        DG.Tweening.TweenExtensions.IsComplete(/* … */);
        if (w0 == 0) goto B11;

    B6:
        if (x21 == 0) goto B12;
        if (x0 == 0) goto B12;
        _ = UnityEngine.Transform.position;
        UnityEngine.Quaternion.LookRotation(/* … */);
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnityEngine.Random.Range(/* … */);
        UnityEngine.Random.Range(/* … */);
        DG.Tweening.ShortcutExtensions.DORotate(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnKill<object>(/* … */);
        TailCall(Unresolved);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public void Uninit(MobAvatar mobAvatar)
    {
        if (x0 == 0) goto B3;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B3:
        UnresolvedCall();
        if (x0 == 0) goto B5;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B5:
        TailCall(Unresolved);
    }

}
