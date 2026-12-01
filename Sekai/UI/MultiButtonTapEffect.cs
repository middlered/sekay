// Sekai.UI.MultiButtonTapEffect
namespace Sekai.UI;

class MultiButtonTapEffect
{
    public MultiButtonTapEffect()
    {
        TailCall(Sekai.UI.ButtonViewInteractionBase..ctor);
    }

    public override void KillFadeTween()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        if (x20 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;
        goto B8;

    B6:
        CallIndirect(x9);

    B7:
        // cmp x21, x8
        if (ArmCondition.GE) goto B11;

    B8:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        if (x19 != 0) goto B6;

    B10:
        UnresolvedCall();

    B11:
        return;
    }

    public override void OnButtonViewDisabled()
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UI.ButtonViewInteractionBase.OnButtonViewDisabled(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        if (x19 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;
        goto B7;

    B6:
        // cmp x20, w8, sxtw
        if (ArmCondition.GE) goto B9;

    B7:
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        goto B6;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public override void OnButtonViewEnabled()
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UI.ButtonViewInteractionBase.OnButtonViewEnabled(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        if (x19 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B6:
        if (x0 == 0) goto B9;
        CallIndirect(x9);
        // cmp w20, w8
        if (ArmCondition.LT) goto B6;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public override void OnPressed()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        if (x19 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B6:
        if (x0 == 0) goto B9;
        CallIndirect(x9);
        // cmp w20, w8
        if (ArmCondition.LT) goto B6;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public override void OnReleased()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        if (x19 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B6:
        if (x0 == 0) goto B9;
        CallIndirect(x9);
        // cmp w20, w8
        if (ArmCondition.LT) goto B6;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public override void ResetInteraction()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        if (x20 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;
        goto B8;

    B6:
        CallIndirect(x9);

    B7:
        // cmp x21, x8
        if (ArmCondition.GE) goto B11;

    B8:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        if (x19 != 0) goto B6;

    B10:
        UnresolvedCall();

    B11:
        return;
    }

}
