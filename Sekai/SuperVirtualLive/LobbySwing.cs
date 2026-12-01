// Sekai.SuperVirtualLive.LobbySwing
namespace Sekai.SuperVirtualLive;

class LobbySwing
{
    public LobbySwing()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void AppendDORotateChains(Sequence seq, float endValue, float duration, Ease ease)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B15;
        if (w9 == 0) goto B16;
        if (x22 == 0) goto B15;
        _ = UnityEngine.Transform.localEulerAngles;
        DG.Tweening.ShortcutExtensions.DOLocalRotate(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        if (x8 == 0) goto B15;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B16;
        if (x22 == 0) goto B15;
        _ = UnityEngine.Transform.localEulerAngles;
        DG.Tweening.ShortcutExtensions.DOLocalRotate(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        if (x8 == 0) goto B15;
        // cmp w9, #3
        if (ArmCondition.LO) goto B16;
        if (x22 == 0) goto B15;
        _ = UnityEngine.Transform.localEulerAngles;
        DG.Tweening.ShortcutExtensions.DOLocalRotate(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        if (x8 == 0) goto B15;
        // tst w9, #0xfffffffc
        if (ArmCondition.EQ) goto B16;
        if (x21 == 0) goto B15;
        _ = UnityEngine.Transform.localEulerAngles;
        DG.Tweening.ShortcutExtensions.DOLocalRotate(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.Join);

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
    }

    public bool CanSit(Transform player)
    {
        if ((w8 & (1UL << 0)) != 0) goto B17;
        if (x1 == 0) goto B22;
        _ = UnityEngine.Transform.position;
        // fcmp s6, s7
        if (ArmCondition.GT) goto B17;
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();

    B27:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        // fcmp s0, s1
        if (ArmCondition.MI) goto B28;
        // fcmp s0, s1
        // fcmp s0, s2
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        // fcmp s0, s1
        if (ArmCondition.GT) goto B17;

    B28:
        _ = UnityEngine.Transform.forward;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        // fcmp s0, s1
        if (ArmCondition.PL) goto B19;
        goto B18;

    B17:

    B18:
        return Result();

    B19:
        // fcmp s0, s1
        // fcmp s0, s2
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        // fcmp s0, s1
        goto B18;

    B22:
        UnresolvedCall();
    }

    public void PlaySwing(bool isStart = true)
    {
        // Generated implementations: 3, 572 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        if (w21 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        if (x8 == 0) goto B8;
        CallIndirect(x9);
        UnresolvedCall();

    B8:
        DG.Tweening.TweenExtensions.Kill(/* … */);
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();
        // cmp w21, #0
        SuperVirtualLive.LobbySwing.AppendDORotateChains(/* … */);
        SuperVirtualLive.LobbySwing.AppendDORotateChains(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.InsertCallback(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        TailCall(DG.Tweening.TweenExtensions.Play<object>);

    B12:
        UnresolvedCall();
    }

    public void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B31;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B31;
        _ = UnityEngine.Transform.right;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B31;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.AI.NavMeshObstacle.center;
        _ = UnityEngine.AI.NavMeshObstacle.size;
        if (x20 == 0) goto B31;
        if (x21 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B33;

    B8:
        if (w8 == 0) goto B32;
        UnresolvedCall();
        if (x20 == 0) goto B31;
        if (w8 == 0) goto B32;
        if (x0 == 0) goto B31;
        UnityEngine.Transform.GetChild(/* … */);
        if (x0 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B33;

    B14:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B32;
        UnresolvedCall();
        if (x20 == 0) goto B31;
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B32;
        if (x0 == 0) goto B31;
        UnityEngine.Transform.GetChild(/* … */);
        if (x0 == 0) goto B20;
        UnresolvedCall();
        if (x0 == 0) goto B33;

    B20:
        // cmp x8, #3
        if (ArmCondition.LO) goto B32;
        UnresolvedCall();
        if (x20 == 0) goto B31;
        // cmp x8, #3
        if (ArmCondition.LO) goto B32;
        if (x0 == 0) goto B31;
        UnityEngine.Transform.GetChild(/* … */);
        if (x0 == 0) goto B26;
        UnresolvedCall();
        if (x0 == 0) goto B33;

    B26:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B32;
        UnresolvedCall();
        if (x8 == 0) goto B31;
        // tst w9, #0xfffffffc
        if (ArmCondition.EQ) goto B32;
        if (x0 == 0) goto B31;
        UnityEngine.Transform.GetChild(/* … */);
        UnresolvedCall();
        return;

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void StopSwing(Action onDetach)
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        if (x1 == 0) goto B10;
        CallIndirect(x9);

    B10:
        TailCall(Unresolved);

    B11:
        return;
    }

    public Transform get_AttchRoot()
    {
        return Result();
    }

    public Vector3 get_Forward()
    {
        return Result();
    }

    public bool get_IsPlaying()
    {
        return Result();
    }

    public bool get_IsStopRequest()
    {
        return Result();
    }

    public Vector3 get_Position()
    {
        return Result();
    }

    public Vector3 get_SitPosition()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B3;
        _ = UnityEngine.Transform.forward;
        return Result();

    B3:
        UnresolvedCall();
    }

    private void set_AttchRoot(Transform value)
    {
        TailCall(Unresolved);
    }

    private void set_Forward(Vector3 value)
    {
        return;
    }

    private void set_IsPlaying(bool value)
    {
        return;
    }

    private void set_IsStopRequest(bool value)
    {
        return;
    }

    private void set_Position(Vector3 value)
    {
        return;
    }

}
