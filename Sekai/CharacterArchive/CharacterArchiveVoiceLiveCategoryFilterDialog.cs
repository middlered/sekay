// Sekai.CharacterArchive.CharacterArchiveVoiceLiveCategoryFilterDialog
namespace Sekai.CharacterArchive;

class CharacterArchiveVoiceLiveCategoryFilterDialog
{
    public CharacterArchiveVoiceLiveCategoryFilterDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    private void ChangeCheckSelectedAll(bool check)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B34;
        UIPartsCheckBox.set_Check(/* … */);
        if (x21 == 0) goto B34;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B6:
        if (x0 == 0) goto B34;
        UIPartsCheckBox.set_Check(/* … */);
        // cmp w22, w8
        if (ArmCondition.LT) goto B6;

    B8:
        if (x0 == 0) goto B34;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B10:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        if ((w9 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B14:
        if ((w9 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B19:
        if ((w9 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B31;
        if ((w9 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B26;
        goto B27;

    B25:
        if ((w9 & (1UL << 0)) != 0) goto B27;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B32;
        // cmp w26, w27
        UIPartsCharacterIconAndCheckBox.set_Check(/* … */);
        goto B10;

    B29:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B30:
        CharacterArchive.CharacterArchiveVoiceLiveCategoryFilterDialog.GetCharacterCheckBoxDictIds(/* … */);
        UnresolvedCall();
        return;

    B31:
        UnresolvedCall();
        goto B33;

    B32:
        UnresolvedCall();

    B33:

    B34:
        UnresolvedCall();
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;

    B40:
        // cmp w1, #1
        if (ArmCondition.NE) goto B43;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B30;
        UnresolvedCall();

    B43:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void ChangeCheckSelectedCharacter(CardList.FilterUnit filterUnit)
    {
        // Generated implementations: 3, 916 bytes total.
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
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        CharacterUtility.FilterTypeToUnitType(/* … */);
        if (x21 == 0) goto B20;
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B20;
        UIPartsCheckBox.set_Check(/* … */);
        if (w8 == 0) goto B8;
        if (x22 != 0) goto B12;
        goto B9;

    B8:
        UnresolvedCall();
        if (x22 != 0) goto B12;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B12:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B16;
        if (x22 == 0) goto B17;

    B14:
        System.Linq.Enumerable.All<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B20;

    B15:
        UIPartsCheckBox.set_Check(/* … */);
        CharacterArchive.CharacterArchiveVoiceLiveCategoryFilterDialog.GetCharacterCheckBoxDictIds(/* … */);
        UnresolvedCall();
        return;

    B16:
        UnresolvedCall();
        if (x22 != 0) goto B14;

    B17:
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.All<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 != 0) goto B15;

    B20:
        UnresolvedCall();
    }

    private void ChangeCheckSelectedUnit(bool check, UnitType unit)
    {
        // Generated implementations: 2, 448 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B39;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B39;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        if ((w9 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B9:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B36;
        if (x0 == 0) goto B37;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B35;
        // cmp w8, w20
        if (ArmCondition.NE) goto B5;
        // cmp w8, w9
        if (ArmCondition.NE) goto B17;
        UIPartsCharacterIconAndCheckBox.set_Check(/* … */);
        UIPartsCharacterIconAndCheckBox.SetGrayFilter(/* … */);
        goto B5;

    B17:
        UIPartsCharacterIconAndCheckBox.set_Check(/* … */);
        UIPartsCharacterIconAndCheckBox.SetGrayFilter(/* … */);
        goto B5;

    B18:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B19:
        if (w8 == 0) goto B22;
        if (x22 != 0) goto B26;
        goto B23;

    B22:
        UnresolvedCall();
        if (x22 != 0) goto B26;

    B23:
        if (w9 != 0) goto B25;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B26:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B29;
        if (x22 != 0) goto B33;
        goto B30;

    B29:
        UnresolvedCall();
        if (x22 != 0) goto B33;

    B30:
        if (w9 != 0) goto B32;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B33:
        System.Linq.Enumerable.All<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B39;
        UIPartsCheckBox.set_Check(/* … */);
        CharacterArchive.CharacterArchiveVoiceLiveCategoryFilterDialog.GetCharacterCheckBoxDictIds(/* … */);
        UnresolvedCall();
        return;

    B35:
        UnresolvedCall();
        goto B38;

    B36:
        UnresolvedCall();
        goto B38;

    B37:
        UnresolvedCall();

    B38:

    B39:
        UnresolvedCall();
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;

    B49:
        // cmp w1, #1
        if (ArmCondition.NE) goto B52;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B19;
        UnresolvedCall();

    B52:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private int[] GetCharacterCheckBoxDictIds()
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B29;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x19 == 0) goto B22;

    B6:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
        if ((w9 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B10:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B26;
        if (w9 != 0) goto B6;
        UnresolvedCall();
        goto B6;

    B15:
        if ((w9 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B18:
        if ((w9 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B26;
        if (w8 == 0) goto B27;

    B22:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B15;

    B23:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B24:
        if (x19 == 0) goto B29;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        return Result();

    B26:
        UnresolvedCall();
        goto B28;

    B27:
        UnresolvedCall();

    B28:

    B29:
        UnresolvedCall();
        goto B35;
        goto B35;
        goto B35;
        goto B35;
        goto B35;
        goto B35;

    B35:
        // cmp w1, #1
        if (ArmCondition.NE) goto B38;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B24;
        UnresolvedCall();

    B38:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void InitializeComponent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B7;
        UI.CustomIndexToggleGroup.set_SelectedIndex(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B7;
        UI.CustomIndexToggleGroup.set_SelectedIndex(/* … */);
        TailCall(Sekai.CharacterArchive.CharacterArchiveVoiceLiveCategoryFilterDialog.SetupCharacterList);

    B7:
        UnresolvedCall();
    }

    protected override void OnClickOK()
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        Common2ButtonDialog.OnClickOK(/* … */);
        return;
    }

    private void OnSelectReadStatusToggle(int index)
    {
        return;
    }

    private void OnSelectVoiceTypeToggle(int index)
    {
        return;
    }

    public void Setup(LiveCategorySortFilterData.ReadStatus readStatus, LiveCategorySortFilterData.VoiceType voiceType, int[] unCheckedCharacterIds, int ownerCharacterId, Action<LiveCategorySortFilterData.ReadStatus, LiveCategorySortFilterData.VoiceType, int[]> onDecideFilter)
    {
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.CharacterArchive.CharacterArchiveVoiceLiveCategoryFilterDialog.InitializeComponent);
    }

    private void SetupCharacterList()
    {
        // Generated implementations: 7, 768 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B68;
        UIPartsCheckBox.set_OnPointerClickAction(/* … */);
        if (x8 == 0) goto B68;

    B5:
        // cmp x26, x8
        if (ArmCondition.GE) goto B21;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B68;
        UnresolvedCall();
        CharacterUtility.FilterTypeToUnitType(/* … */);
        if (x8 == 0) goto B68;
        // cmp x26, x9
        if (ArmCondition.HS) goto B69;
        if (x0 == 0) goto B68;
        UIPartsCheckBox.set_OnPointerClickAction(/* … */);
        CharacterUtility.GetUnitCharacters(/* … */);
        if (x8 == 0) goto B68;
        // cmp x26, x9
        if (ArmCondition.HS) goto B69;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (x23 == 0) goto B68;
        UIPartsCheckBox.set_Check(/* … */);
        if (x8 == 0) goto B68;
        // cmp x26, x9
        if (ArmCondition.HS) goto B69;
        if (x0 == 0) goto B68;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x8 == 0) goto B68;
        // cmp x10, x9
        if (ArmCondition.HS) goto B69;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B68;
        UIPartsCheckBox.set_OnPointerClickAction(/* … */);
        if (x8 != 0) goto B5;
        goto B68;

    B21:
        if (x8 == 0) goto B68;
        goto B24;

    B23:
        if (x8 == 0) goto B68;

    B24:
        // cmp w26, w9
        if (ArmCondition.GE) goto B50;
        if (x0 == 0) goto B68;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B68;
        // cmp w8, #1
        if (ArmCondition.LT) goto B23;
        goto B30;

    B29:
        UIPartsCharacterIconAndCheckBox.set_OnPointerClickAction(/* … */);
        // cmp x20, x8
        if (ArmCondition.GE) goto B23;

    B30:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B68;
        UnresolvedCall();
        // cmp x20, x8
        if (ArmCondition.HS) goto B69;
        UnresolvedCall();
        if (x0 == 0) goto B68;
        UIPartsCharacterIconAndCheckBox.set_OnPointerClickAction(/* … */);
        if (x2 == 0) goto B68;
        if (x0 == 0) goto B68;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B68;
        UIPartsCharacterIconAndCheckBox.ApplySerializeFieldSetting(/* … */);
        if (x0 == 0) goto B68;
        // cmp w8, w9
        if (ArmCondition.NE) goto B42;
        UIPartsCharacterIconAndCheckBox.set_Check(/* … */);
        if (x0 == 0) goto B68;
        UIPartsCharacterIconAndCheckBox.SetEnableCheckBox(/* … */);
        if (x0 == 0) goto B68;
        UIPartsCharacterIconAndCheckBox.set_OnPointerClickAction(/* … */);
        // cmp x20, x8
        if (ArmCondition.LT) goto B30;
        goto B23;

    B42:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B68;
        UnresolvedCall();
        if (x25 == 0) goto B68;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B68;
        UIPartsCharacterIconAndCheckBox.set_Check(/* … */);
        if (x8 == 0) goto B68;
        if (x0 == 0) goto B68;
        UIPartsCharacterIconAndCheckBox.SetEnableCheckBox(/* … */);
        if (x8 == 0) goto B68;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 != 0) goto B29;
        goto B68;

    B50:
        if (x0 == 0) goto B68;
        UIPartsCheckBox.set_OnPointerClickAction(/* … */);
        if (w8 == 0) goto B54;
        if (x22 != 0) goto B58;
        goto B55;

    B54:
        UnresolvedCall();
        if (x22 != 0) goto B58;

    B55:
        if (w9 != 0) goto B57;
        UnresolvedCall();

    B57:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B58:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B61;
        if (x22 != 0) goto B65;
        goto B62;

    B61:
        UnresolvedCall();
        if (x22 != 0) goto B65;

    B62:
        if (w9 != 0) goto B64;
        UnresolvedCall();

    B64:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B65:
        System.Linq.Enumerable.All<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B68;
        UIPartsCheckBox.set_Check(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B68;
        UIPartsCheckBox.set_OnPointerClickAction(/* … */);
        return;

    B68:
        UnresolvedCall();

    B69:
        UnresolvedCall();
    }

}
