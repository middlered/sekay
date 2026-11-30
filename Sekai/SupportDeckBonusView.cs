// Sekai.SupportDeckBonusView
namespace Sekai;

class SupportDeckBonusView
{
    public SupportDeckBonusView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(SupportDeckBonusView.ViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B32;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        EventUtility.GetIconTextureLoader(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        EventUtility.GetIconTextureLoader(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        if (w9 == 0) goto B19;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        WordingManager.Get(/* … */);
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (w8 == 0) goto B27;
        if (w8 == 0) goto B28;

    B10:
        if (w8 == 0) goto B29;

    B11:
        System.Decimal.Truncate(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        System.Decimal.op_Explicit(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x22 == 0) goto B32;
        CallIndirect(x9);
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (w8 == 0) goto B30;
        if (w8 == 0) goto B31;

    B16:
        System.Decimal.Truncate(/* … */);
        System.Decimal.op_Explicit(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x22 == 0) goto B32;
        CallIndirect(x9);
        if (x0 != 0) goto B24;
        goto B32;

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        WordingManager.Get(/* … */);
        if (x0 == 0) goto B32;
        CallIndirect(x9);
        if (x0 == 0) goto B32;
        CallIndirect(x9);
        if (x0 == 0) goto B32;

    B24:
        CallIndirect(x9);
        if (x0 == 0) goto B32;
        CallIndirect(x9);
        // cmp x9, x8
        if (ArmCondition.NE) goto B33;
        return;

    B27:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B28:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B29:
        UnresolvedCall();
        goto B11;

    B30:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B31:
        UnresolvedCall();
        goto B16;

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();
    }

}
