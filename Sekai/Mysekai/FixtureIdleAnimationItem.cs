// Sekai.Mysekai.FixtureIdleAnimationItem
namespace Sekai.Mysekai;

class FixtureIdleAnimationItem
{
    public FixtureIdleAnimationItem()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void InitializeItemRoot()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B6;
        UnityEngine.Transform.Find(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return;

    B5:
        TailCall(Sekai.Mysekai.FixtureIdleAnimationItem.SetScaleToZeroForChildren);

    B6:
        UnresolvedCall();
    }

    private void SetScaleToZeroForChildren(Transform parent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B41;
        UnityEngine.Transform.GetEnumerator(/* … */);

    B4:
        if (x21 == 0) goto B37;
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
        if ((w0 & (1UL << 0)) == 0) goto B26;
        if (x21 == 0) goto B38;
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        goto B19;

    B18:

    B19:
        CallIndirect(x8);
        if (x0 == 0) goto B22;
        // cmp w10, w9
        if (ArmCondition.LO) goto B36;
        // cmp x8, x1
        if (ArmCondition.NE) goto B36;

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        if (x21 == 0) goto B39;
        UnityEngine.Transform.set_localScale(/* … */);
        Mysekai.FixtureIdleAnimationItem.SetScaleToZeroForChildren(/* … */);
        goto B4;

    B26:
        UnresolvedCall();
        if (x0 == 0) goto B34;

    B27:
        if (x9 == 0) goto B31;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        goto B33;

    B32:

    B33:
        CallIndirect(x8);

    B34:
        if (x19 != 0) goto B42;
        return;

    B36:
        UnresolvedCall();
        goto B40;

    B37:
        UnresolvedCall();
        goto B40;

    B38:
        UnresolvedCall();
        goto B40;

    B39:
        UnresolvedCall();

    B40:

    B41:
        UnresolvedCall();

    B42:
        UnresolvedCall();
        goto B50;
        goto B50;
        goto B50;
        goto B50;
        goto B50;
        goto B50;
        goto B50;
        goto B50;

    B50:
        // cmp w1, #1
        if (ArmCondition.NE) goto B54;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 != 0) goto B27;
        goto B34;

    B54:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetUpImportOption(Animator animator)
    {
        TailCall(Unresolved);
    }

    public Animator get_Animator()
    {
        return Result();
    }

}
