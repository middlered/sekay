// Sekai.CardSelectGachaCandidateListFilterDialog
namespace Sekai;

class CardSelectGachaCandidateListFilterDialog
{
    public CardSelectGachaCandidateListFilterDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    private CardSelectGachaFilterData CreateSnapshot()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<CardSelectGachaFilterData>(/* … */);
        if (x8 == 0) goto B20;
        if (x20 == 0) goto B20;
        if (x0 == 0) goto B6;
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B12;

    B6:
        if (x8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B8:
        if (w8 == 0) goto B18;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:

    B12:
        UnresolvedCall();
        if (x8 == 0) goto B20;
        UnresolvedCall();
        if (x0 == 0) goto B20;
        CharacterFilterContent.GetCheckedIds(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B20;
        return Result();

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B20:
        UnresolvedCall();
    }

    public void DisableCharacterCheckboxes(int[] exclusionCharacterIds)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.CharacterFilterContent.DisableCharacterCheckboxes);

    B2:
        UnresolvedCall();
    }

    private int GetFilterUnitToggleIndex(CardList.FilterUnit filterUnit)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Array.IndexOf<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    private void InitializeFilterCardTypeCheckBoxes(Dictionary<CardSupplyType, bool> filterSupplyTypes, HashSet<CardSupplyType> enabledCardSupplyTypes)
    {
        // Generated implementations: 1, 84 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B19;
        goto B6;

    B4:
        UIPartsCheckBox.set_CheckDefaultValue(/* … */);

    B5:
        if (x8 == 0) goto B19;

    B6:
        // cmp w26, w8
        if (ArmCondition.GE) goto B18;
        UnresolvedCall();
        CallConstructor<CardSelectGachaCandidateListFilterDialog.<>c__DisplayClass15_0>(/* … */);
        if (x22 == 0) goto B19;
        UnresolvedCall();
        if (x8 == 0) goto B19;
        // cmp w26, w9
        if (ArmCondition.HS) goto B20;
        if (x23 == 0) goto B19;
        UnresolvedCall();
        if (x8 == 0) goto B19;
        // cmp w26, w9
        if (ArmCondition.GE) goto B4;
        if (x19 == 0) goto B17;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B17;
        UIPartsCheckBox.SetEnableToggle(/* … */);
        if (x20 == 0) goto B19;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        UIPartsCheckBox.set_CheckDefaultValue(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        goto B5;

    B17:
        UIPartsCheckBox.SetEnableToggle(/* … */);
        goto B5;

    B18:
        return;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
    }

    private void InitializeFilterCostumeCheckBoxes(CardList.FilterCostumeType[] filterCostumes)
    {
        // Generated implementations: 2, 20 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<CardSelectGachaCandidateListFilterDialog.<>c__DisplayClass14_0>(/* … */);
        if (x20 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x21 == 0) goto B14;

    B6:
        // cmp w9, w10
        if (ArmCondition.GE) goto B15;
        if (ArmCondition.HS) goto B16;
        if (x22 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        UIPartsCheckBox.set_CheckDefaultValue(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B6;

    B10:
        UnresolvedCall();

    B11:
        if (ArmCondition.HS) goto B16;
        if (x21 == 0) goto B10;
        UnresolvedCall();
        UIPartsCheckBox.set_CheckDefaultValue(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B10;

    B14:
        // cmp w9, w10
        if (ArmCondition.LT) goto B11;

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    private void InitializeFilteringToggleGroup(HashSet<CardSupplyType> enabledCardSupplyTypes)
    {
        if (x8 == 0) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Array.IndexOf<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B11;
        UI.CustomIndexToggleGroup.set_SelectedIndex(/* … */);
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        UI.CustomIndexToggleGroup.set_SelectedIndex(/* … */);
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        UI.CustomIndexToggleGroup.set_SelectedIndex(/* … */);
        if (x8 == 0) goto B11;
        CardSelectGachaCandidateListFilterDialog.InitializeFilterCostumeCheckBoxes(/* … */);
        if (x8 == 0) goto B11;
        CardSelectGachaCandidateListFilterDialog.InitializeFilterCardTypeCheckBoxes(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    protected override void OnClickOK()
    {
        if (x20 == 0) goto B2;
        CardSelectGachaCandidateListFilterDialog.CreateSnapshot(/* … */);
        CallIndirect(x8);

    B2:
        TailCall(Sekai.Common2ButtonDialog.OnClickOK);
    }

    private void OnFilterAlreadyHaveSelectedIndexChanged(int index)
    {
        if (x8 == 0) goto B2;
        return;

    B2:
        UnresolvedCall();
    }

    private void OnFilterAttributeSelectedIndexChanged(int index)
    {
        if (x8 == 0) goto B2;
        return;

    B2:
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
        CardSelectGachaCandidateListFilterDialog.TryGetSelectedFilterUnit(/* … */);
        if (w0 == 0) goto B4;
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.CharacterFilterContent.UpdateCharacterDisplayByFilterUnit);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    public void Setup(CardSelectGachaFilterData setting, HashSet<CardSupplyType> enabledCardSupplyTypes, Action<CardSelectGachaFilterData> onApplyFilterSetting)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CardSelectGachaCandidateListFilterDialog.InitializeFilteringToggleGroup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B11;
        UnresolvedCall();
        if (x20 == 0) goto B11;
        if (x0 == 0) goto B11;
        CharacterFilterContent.Setup(/* … */);
        if (x0 == 0) goto B11;
        CharacterFilterContent.SetCheckValueByToggleEnabled(/* … */);
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        TailCall(Sekai.CharacterFilterContent.UpdateCharacterDisplayByFilterUnit);

    B11:
        UnresolvedCall();
    }

    private bool TryGetCardSupplyTypeByIndex(int index, out CardSupplyType cardSupplyType)
    {
        if ((w1 & (1UL << 31)) != 0) goto B4;
        if (x8 == 0) goto B5;
        // cmp w9, w1
        if (ArmCondition.LE) goto B4;
        return Result();

    B4:
        return Result();

    B5:
        UnresolvedCall();
    }

    private bool TryGetSelectedFilterUnit(int index, out CardList.FilterUnit filterUnit)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w20 & (1UL << 31)) != 0) goto B6;
        if (x8 == 0) goto B17;
        // cmp w9, w20
        if (ArmCondition.LE) goto B6;
        return Result();

    B6:
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B8:
        if (w8 == 0) goto B16;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B16:
        UnresolvedCall();
        goto B9;

    B17:
        UnresolvedCall();
    }

}
