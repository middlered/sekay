// Sekai.FancyScrollView.ColorSelector.ColorSelector
namespace Sekai.FancyScrollView.ColorSelector;

class ColorSelector
{
    static ColorSelector()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public ColorSelector()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.FancyScrollView.CustomFancyScrollView<__Il2CppFullySharedGenericType, object>..ctor);
    }

    protected override void Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        FancyScrollView.CustomFancyScrollView<__Il2CppFullySharedGenericType, object>.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B4;
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    private void OnUpdateSelection(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        // cmp w9, w19
        if (ArmCondition.EQ) goto B6;
        if (x8 == 0) goto B6;
        CallIndirect(x9);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    protected override void UpdatePosition(float position)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        FancyScrollView.FancyScrollView<__Il2CppFullySharedGenericType, object>.UpdatePosition(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        if (w8 == 0) goto B14;
        if (w8 == 0) goto B15;

    B5:
        // fcmp s0, s1
        if (x20 == 0) goto B26;
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        CallIndirect(x8);
        if ((w21 & (1UL << 31)) != 0) goto B17;

    B11:
        if (x8 == 0) goto B13;

    B12:
        CallIndirect(x9);

    B13:
        return;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B15:
        UnresolvedCall();
        goto B5;

    B16:
        CallIndirect(x8);
        if ((w21 & (1UL << 31)) == 0) goto B11;

    B17:
        if (x20 == 0) goto B26;
        if (x9 == 0) goto B22;

    B20:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B20;

    B22:
        UnresolvedCall();
        goto B24;

    B23:

    B24:
        CallIndirect(x8);
        if (x8 != 0) goto B12;
        goto B13;

    B26:
        UnresolvedCall();
    }

    protected override GameObject get_CellPrefab()
    {
        return Result();
    }

}
