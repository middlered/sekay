// Sekai.ColorfulWishListFilterDialog
namespace Sekai;

class ColorfulWishListFilterDialog
{
    public ColorfulWishListFilterDialog()
    {
        TailCall(Sekai.DialogBase..ctor);
    }

    private void InitializeFilteringToggleGroup()
    {
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        UI.CustomIndexToggleGroup.set_SelectedIndex(/* … */);
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        UI.CustomIndexToggleGroup.set_SelectedIndex(/* … */);
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        UI.CustomIndexToggleGroup.set_SelectedIndex(/* … */);
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        UI.CustomIndexToggleGroup.set_SelectedIndex(/* … */);
        if (x8 == 0) goto B10;
        TailCall(Sekai.ColorfulWishListFilterDialog.SetupFilterCostume);

    B10:
        UnresolvedCall();
    }

    private void OnFilterAlreadyHaveSelectedIndexChanged(int index)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    private void OnFilterAttributeSelectedIndexChanged(int index)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    private void OnFilterCardTypeSelectedIndexChanged(int index)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    private void OnFilterCostumeCheckValueChanged()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B18;
        if (x20 == 0) goto B10;
        goto B6;

    B5:
        if (x8 == 0) goto B18;

    B6:
        // cmp w21, w9
        if (ArmCondition.GE) goto B15;
        if (x9 == 0) goto B18;
        // cmp w9, #1
        if (ArmCondition.NE) goto B5;
        UnresolvedCall();
        goto B5;

    B10:
        // cmp w9, #1
        if (ArmCondition.LT) goto B15;

    B12:
        if (x11 == 0) goto B18;
        if ((w11 & (1UL << 0)) != 0) goto B18;
        // cmp w10, w9
        if (ArmCondition.LT) goto B12;

    B15:
        if (x20 == 0) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x19 == 0) goto B18;
        UnresolvedCall();
        return;

    B18:
        UnresolvedCall();
    }

    private void OnFilterUnitSelectedIndexChanged(int index)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    public void Setup(CharaTicketItemFilterDialog.SettingData filterSetting)
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        UnresolvedCall();
        ColorfulWishListFilterDialog.InitializeFilteringToggleGroup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B7;
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
    }

    private void SetupFilterCostume(CardList.FilterCostumeType[] filterCostumes)
    {
        // Generated implementations: 2, 20 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B14;
        if (x8 == 0) goto B14;
        goto B7;

    B5:

    B6:
        UnresolvedCall();
        if (x8 == 0) goto B14;

    B7:
        // cmp w9, w10
        if (ArmCondition.GE) goto B13;
        if (ArmCondition.HS) goto B15;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B14;
        UIPartsCheckBox.set_Check(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B5;
        UnresolvedCall();
        if (x0 != 0) goto B6;
        UnresolvedCall();

    B13:
        return;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    public CharaTicketItemFilterDialog.SettingData get_Setting()
    {
        return Result();
    }

    private void set_Setting(CharaTicketItemFilterDialog.SettingData value)
    {
        TailCall(Unresolved);
    }

}
