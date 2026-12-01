// Sekai.RecollectionSelectCardFilterDialog
namespace Sekai;

class RecollectionSelectCardFilterDialog
{
    public RecollectionSelectCardFilterDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    private SkillFilterType[] GetCheckedFilterSkillTypes()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B17;
        if (x19 == 0) goto B10;
        goto B6;

    B5:
        if (x8 == 0) goto B17;

    B6:
        // cmp w21, w9
        if (ArmCondition.GE) goto B15;
        if (x9 == 0) goto B17;
        // cmp w9, #1
        if (ArmCondition.NE) goto B5;
        UnresolvedCall();
        goto B5;

    B10:
        // cmp w9, #1
        if (ArmCondition.LT) goto B15;

    B12:
        if (x11 == 0) goto B17;
        if ((w11 & (1UL << 0)) != 0) goto B17;
        // cmp w10, w9
        if (ArmCondition.LT) goto B12;

    B15:
        if (x19 == 0) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        return Result();

    B17:
        UnresolvedCall();
    }

    private RecollectionSelectCardFilterDialog.FilterCardSupplyType[] GetCheckedFilterSupplyTypes()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B17;
        if (x19 == 0) goto B10;
        goto B6;

    B5:
        if (x8 == 0) goto B17;

    B6:
        // cmp w21, w9
        if (ArmCondition.GE) goto B15;
        if (x9 == 0) goto B17;
        // cmp w9, #1
        if (ArmCondition.NE) goto B5;
        UnresolvedCall();
        goto B5;

    B10:
        // cmp w9, #1
        if (ArmCondition.LT) goto B15;

    B12:
        if (x11 == 0) goto B17;
        if ((w11 & (1UL << 0)) != 0) goto B17;
        // cmp w10, w9
        if (ArmCondition.LT) goto B12;

    B15:
        if (x19 == 0) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        return Result();

    B17:
        UnresolvedCall();
    }

    private CardList.FilterCostumeType[] GetFilterCostumeTypes()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B17;
        if (x19 == 0) goto B10;
        goto B6;

    B5:
        if (x8 == 0) goto B17;

    B6:
        // cmp w21, w9
        if (ArmCondition.GE) goto B15;
        if (x9 == 0) goto B17;
        // cmp w9, #1
        if (ArmCondition.NE) goto B5;
        UnresolvedCall();
        goto B5;

    B10:
        // cmp w9, #1
        if (ArmCondition.LT) goto B15;

    B12:
        if (x11 == 0) goto B17;
        if ((w11 & (1UL << 0)) != 0) goto B17;
        // cmp w10, w9
        if (ArmCondition.LT) goto B12;

    B15:
        if (x19 == 0) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        return Result();

    B17:
        UnresolvedCall();
    }

    private int[] GetUnCheckedCharacterId()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.CharacterFilterContent.GetUnCheckedIds);

    B5:
        UnresolvedCall();
    }

    private void InitializeFilteringGroup()
    {
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        UI.CustomIndexToggleGroup.set_SelectedIndex(/* … */);
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        UI.CustomIndexToggleGroup.set_SelectedIndex(/* … */);
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        UI.CustomIndexToggleGroup.set_SelectedIndex(/* … */);
        if (x8 == 0) goto B11;
        RecollectionSelectCardFilterDialog.SetFilterSupplyType(/* … */);
        if (x8 == 0) goto B11;
        RecollectionSelectCardFilterDialog.SetupFilterCostume(/* … */);
        if (x8 == 0) goto B11;
        RecollectionSelectCardFilterDialog.SetupFilterSkillTypes(/* … */);
        if (x8 == 0) goto B11;
        TailCall(Sekai.RecollectionSelectCardFilterDialog.SetupCharacterFilter);

    B11:
        UnresolvedCall();
    }

    protected override void OnClickOK()
    {
        RecollectionSelectCardFilterDialog.GetCheckedFilterSupplyTypes(/* … */);
        if (x20 == 0) goto B6;
        UnresolvedCall();
        RecollectionSelectCardFilterDialog.GetFilterCostumeTypes(/* … */);
        if (x20 == 0) goto B6;
        UnresolvedCall();
        RecollectionSelectCardFilterDialog.GetCheckedFilterSkillTypes(/* … */);
        if (x20 == 0) goto B6;
        UnresolvedCall();
        if (x0 == 0) goto B6;
        CharacterFilterContent.GetUnCheckedIds(/* … */);
        if (x20 == 0) goto B6;
        UnresolvedCall();
        TailCall(Sekai.Common2ButtonDialog.OnClickOK);

    B6:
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

    private void OnFilterUnitSelectedIndexChanged(int index)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.CharacterFilterContent.UpdateByFilterUnit);

    B3:
        UnresolvedCall();
    }

    private void SetFilterSupplyType(RecollectionSelectCardFilterDialog.FilterCardSupplyType[] filterSupplyTypes)
    {
        // Generated implementations: 1, 16 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B9;
        if (x8 == 0) goto B9;

    B5:
        // cmp w9, w10
        if (ArmCondition.GE) goto B10;
        if (ArmCondition.HS) goto B11;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B9;
        UIPartsCheckBox.set_Check(/* … */);
        if (x8 != 0) goto B5;

    B9:
        UnresolvedCall();

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public void Setup(RecollectionSelectCardFilterDialog.SettingData settingData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B15:
        UnresolvedCall();
        RecollectionSelectCardFilterDialog.InitializeFilteringGroup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        if (x20 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B8:
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B8;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void SetupCharacterFilter(int[] unCheckedCharacterIds, CardList.FilterUnit filterUnit)
    {
        CharacterUtility.UncheckedCharacterIdsToCheckedCharacterIds(/* … */);
        if (x0 == 0) goto B7;
        CharacterFilterContent.Setup(/* … */);
        if (x0 == 0) goto B7;
        CharacterFilterContent.UpdateByFilterUnit(/* … */);
        if (x8 == 0) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x19 == 0) goto B7;
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B7:
        UnresolvedCall();
    }

    private void SetupFilterCostume(CardList.FilterCostumeType[] filterCostumes)
    {
        // Generated implementations: 1, 16 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B9;
        if (x8 == 0) goto B9;

    B5:
        // cmp w9, w10
        if (ArmCondition.GE) goto B10;
        if (ArmCondition.HS) goto B11;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B9;
        UIPartsCheckBox.set_Check(/* … */);
        if (x8 != 0) goto B5;

    B9:
        UnresolvedCall();

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private void SetupFilterSkillTypes(SkillFilterType[] filterSkillTypes)
    {
        // Generated implementations: 1, 20 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B9;
        if (x8 == 0) goto B9;

    B5:
        // cmp w9, w10
        if (ArmCondition.GE) goto B10;
        if (ArmCondition.HS) goto B11;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B9;
        UIPartsCheckBox.set_Check(/* … */);
        if (x8 != 0) goto B5;

    B9:
        UnresolvedCall();

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public RecollectionSelectCardFilterDialog.SettingData get_Setting()
    {
        return Result();
    }

    private void set_Setting(RecollectionSelectCardFilterDialog.SettingData value)
    {
        TailCall(Unresolved);
    }

}
