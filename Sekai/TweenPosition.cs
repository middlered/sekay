// Sekai.TweenPosition
namespace Sekai;

class TweenPosition
{
    public TweenPosition()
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

    B9:
        if (x9 == 0) goto B13;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B11;

    B13:
        UnresolvedCall();
        goto B17;

    B14:
        CallIndirect(x8);
        if (x19 != 0) goto B9;

    B15:
        UnresolvedCall();

    B16:

    B17:
        TailJumpIndirect(x2);
    }

    public override void PlayCore(TweenBase.PlayDirection playDirection)
    {
        // Generated implementations: 2, 392 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w20, #0
        // cmp w20, #0
        if (x20 != 0) goto B4;
        CallIndirect(x9);
        if (x20 == 0) goto B13;

    B4:
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        goto B10;

    B9:

    B10:
        CallIndirect(x8);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        DG.Tweening.DOTween.To(/* … */);
        UnresolvedCall();
        TailCall(Sekai.TweenBase.SetTweenOptionCommon);

    B13:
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

    public Vector3 get_From()
    {
        return Result();
    }

    public Vector3 get_To()
    {
        return Result();
    }

    public void set_From(Vector3 value)
    {
        return;
    }

    public void set_To(Vector3 value)
    {
        return;
    }

}
