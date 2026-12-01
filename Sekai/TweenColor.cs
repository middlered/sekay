// Sekai.TweenColor
namespace Sekai;

class TweenColor
{
    public TweenColor()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    protected override void OnReference()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B15;
        if (x20 == 0) goto B15;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        CallIndirect(x8);
        if (x19 == 0) goto B15;

    B18:
        if (x9 == 0) goto B19;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B11;

    B19:
        UnresolvedCall();
        goto B20;

    B14:
        CallIndirect(x8);
        if (x19 != 0) goto B18;

    B15:
        UnresolvedCall();

    B16:

    B20:
        TailJumpIndirect(x2);
    }

    public override void PlayCore(TweenBase.PlayDirection playDirection)
    {
        // Generated implementations: 2, 400 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        // cmp w21, #0
        if (x20 == 0) goto B10;
        // cmp w21, #0
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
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

    B10:
        UnresolvedCall();
    }

    public override void SetupTarget()
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B15:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B5;
        if (w8 != 0) goto B17;
        goto B6;

    B5:

    B6:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();

    B17:
        _ = UnityEngine.Component.gameObject;
        if (x19 == 0) goto B14;
        if (x9 == 0) goto B12;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B10;

    B12:
        UnresolvedCall();
        TailJumpIndirect(x3);

    B13:
        TailJumpIndirect(x3);

    B14:
        UnresolvedCall();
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

    B12:
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        goto B20;

    B17:
        CallIndirect(x8);
        if (x20 != 0) goto B12;

    B18:
        UnresolvedCall();

    B19:

    B20:
        // fcmp s8, s1
        // fcmp s8, #0.0
        TailJumpIndirect(x2);
    }

    public Color get_From()
    {
        return Result();
    }

    public Color get_To()
    {
        return Result();
    }

    public void set_From(Color value)
    {
        return;
    }

    public void set_To(Color value)
    {
        return;
    }

}
