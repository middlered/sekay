// Sekai.HomeMemberIllustFilterDialog
namespace Sekai;

class HomeMemberIllustFilterDialog
{
    public HomeMemberIllustFilterDialog()
    {
        TailCall(Sekai.CardListFilterDialog..ctor);
    }

    protected override void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CardListFilterDialog.Awake(/* … */);
        HomeMemberIllustFilterDialog.IsValidCheckBoxSetup(/* … */);
        if (w0 == 0) goto B8;
        if (x22 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B6:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B9;
        UnresolvedCall();
        // cmp w23, w8
        if (ArmCondition.LT) goto B6;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private bool IsValidCheckBoxSetup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B15;
        if (w8 == 0) goto B6;
        _ = CardList.FilterIllustVariantCount;
        // cmp w0, w8
        if (ArmCondition.EQ) goto B7;
        goto B15;

    B6:
        UnresolvedCall();
        _ = CardList.FilterIllustVariantCount;
        // cmp w0, w8
        if (ArmCondition.NE) goto B15;

    B7:
        if (x21 == 0) goto B24;
        // cmp w8, #1
        if (ArmCondition.LT) goto B14;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;
        // cmp x22, x8
        if (ArmCondition.LT) goto B10;

    B14:
        return Result();

    B15:
        UnresolvedCall();
        if (x8 == 0) goto B17;

    B17:
        UnresolvedCall();
        if (x20 == 0) goto B24;
        if (x0 == 0) goto B20;
        UnresolvedCall();
        if (x0 == 0) goto B26;

    B20:
        if (w8 == 0) goto B25;
        UnresolvedCall();
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnIllustVariantCheckChanged(bool isChecked)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B19;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B19;
        if (x20 == 0) goto B11;
        goto B7;

    B6:
        if (x8 == 0) goto B19;

    B7:
        // cmp w21, w9
        if (ArmCondition.GE) goto B16;
        if (x9 == 0) goto B19;
        // cmp w9, #1
        if (ArmCondition.NE) goto B6;
        UnresolvedCall();
        goto B6;

    B11:
        // cmp w9, #1
        if (ArmCondition.LT) goto B16;

    B13:
        if (x11 == 0) goto B19;
        if ((w11 & (1UL << 0)) != 0) goto B19;
        // cmp w10, w9
        if (ArmCondition.LT) goto B13;

    B16:
        if (x20 == 0) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x19 == 0) goto B19;
        UnresolvedCall();
        return;

    B19:
        UnresolvedCall();
    }

    protected override void RefreshExtraFilterView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        HomeMemberIllustFilterDialog.IsValidCheckBoxSetup(/* … */);
        if (w0 == 0) goto B12;
        if (x8 == 0) goto B11;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        CardList.NormalizeFilterIllustVariants(/* … */);
        if (x8 == 0) goto B11;

    B8:
        // cmp w22, w9
        if (ArmCondition.GE) goto B12;
        System.Array.IndexOf<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B11;
        UIPartsCheckBox.set_CheckDefaultValue(/* … */);
        if (x8 != 0) goto B8;

    B11:
        UnresolvedCall();

    B12:
        return;
    }

    protected override void ResetExtraFilter()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        CardList.NormalizeFilterIllustVariants(/* … */);
        if (x19 == 0) goto B6;

    B3:
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        CardList.NormalizeFilterIllustVariants(/* … */);
        if (x19 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public void SetupIllustVariants(CardList.FilterIllustVariant[] variants)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        CardList.NormalizeFilterIllustVariants(/* … */);
        if (x21 == 0) goto B6;

    B3:
        UnresolvedCall();
        TailJumpIndirect(x2);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        CardList.NormalizeFilterIllustVariants(/* … */);
        if (x21 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

}
