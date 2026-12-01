// Sekai.TweenAlpha
namespace Sekai;

class TweenAlpha
{
    public TweenAlpha()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    protected override void OnReference()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B22;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x8 != 0) goto B10;
        goto B22;

    B9:
        CallIndirect(x8);
        if (x8 == 0) goto B22;

    B10:
        if (x20 == 0) goto B22;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        CallIndirect(x8);
        if (x19 == 0) goto B22;

    B25:
        if (x9 == 0) goto B26;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B18;

    B26:
        UnresolvedCall();
        goto B27;

    B21:
        CallIndirect(x8);
        if (x19 != 0) goto B25;

    B22:
        UnresolvedCall();

    B23:

    B27:
        TailJumpIndirect(x2);
    }

    public override void PlayCore(TweenBase.PlayDirection playDirection)
    {
        // Generated implementations: 2, 324 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w20, #0
        if (x20 != 0) goto B5;
        CallIndirect(x9);
        if (x20 == 0) goto B12;

    B5:
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        goto B11;

    B10:

    B11:
        CallIndirect(x8);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        DG.Tweening.DOTween.To(/* … */);
        UnresolvedCall();
        TailCall(Sekai.TweenBase.SetTweenOptionCommon);

    B12:
        UnresolvedCall();
    }

    public override void SetupTarget()
    {
        if ((w8 & (1UL << 0)) == 0) goto B20;
        // cmp w8, #2
        if (ArmCondition.LS) goto B21;

    B19:
        _ = UnityEngine.Component.gameObject;
        if (x19 == 0) goto B16;

    B10:
        if (x9 == 0) goto B14;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B12;

    B14:
        UnresolvedCall();
        TailJumpIndirect(x3);

    B20:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.HI) goto B19;

    B21:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (x19 != 0) goto B10;

    B16:
        UnresolvedCall();

    B15:
        TailJumpIndirect(x3);
    }

    protected override void ToTween(float normalizeTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        if (w8 == 0) goto B5;
        if (x0 == 0) goto B18;
        goto B6;

    B5:
        if (x0 == 0) goto B18;

    B6:
        UnityEngine.AnimationCurve.Evaluate(/* … */);
        if (x20 == 0) goto B18;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 == 0) goto B18;

    B21:
        if (x9 == 0) goto B22;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B14;

    B22:
        UnresolvedCall();
        goto B23;

    B17:
        CallIndirect(x8);
        if (x20 != 0) goto B21;

    B18:
        UnresolvedCall();

    B19:

    B23:
        // fcmp s8, s4
        // fcmp s8, #0.0
        TailJumpIndirect(x2);
    }

    public float get_From()
    {
        return Result();
    }

    public float get_To()
    {
        return Result();
    }

    public void set_From(float value)
    {
        return;
    }

    public void set_To(float value)
    {
        return;
    }

}
