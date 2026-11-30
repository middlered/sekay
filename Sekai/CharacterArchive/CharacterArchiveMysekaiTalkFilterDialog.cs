// Sekai.CharacterArchive.CharacterArchiveMysekaiTalkFilterDialog
namespace Sekai.CharacterArchive;

class CharacterArchiveMysekaiTalkFilterDialog
{
    public CharacterArchiveMysekaiTalkFilterDialog()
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
        if (x0 == 0) goto B35;
        UIPartsCheckBox.set_Check(/* … */);
        if (x21 == 0) goto B35;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B6:
        if (x0 == 0) goto B35;
        UIPartsCheckBox.set_Check(/* … */);
        // cmp w22, w8
        if (ArmCondition.LT) goto B6;

    B8:
        if (x0 == 0) goto B35;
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
        if (x8 == 0) goto B32;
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
        if (x0 == 0) goto B33;
        // cmp w26, w27
        UIPartsCharacterIconAndCheckBox.set_Check(/* … */);
        goto B10;

    B29:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B30:
        CharacterArchive.CharacterArchiveMysekaiTalkFilterDialog.GetCharacterCheckBoxDictIds(/* … */);
        if (x20 == 0) goto B35;
        UnresolvedCall();
        return;

    B32:
        UnresolvedCall();
        goto B34;

    B33:
        UnresolvedCall();

    B34:

    B35:
        UnresolvedCall();
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;

    B41:
        // cmp w1, #1
        if (ArmCondition.NE) goto B44;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B30;
        UnresolvedCall();

    B44:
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
        CallConstructor<CharacterArchive.CharacterArchiveMysekaiTalkFilterDialog.<>c__DisplayClass13_0>(/* … */);
        CharacterUtility.FilterTypeToUnitType(/* … */);
        if (x21 == 0) goto B22;
        if (x0 == 0) goto B22;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B22;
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
        if (x20 != 0) goto B20;
        goto B22;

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
        if (x20 == 0) goto B22;

    B20:
        UIPartsCheckBox.set_Check(/* … */);
        CharacterArchive.CharacterArchiveMysekaiTalkFilterDialog.GetCharacterCheckBoxDictIds(/* … */);
        if (x20 == 0) goto B22;
        UnresolvedCall();
        return;

    B22:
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
        if (x0 == 0) goto B40;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B40;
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
        if (x22 == 0) goto B37;
        if (x0 == 0) goto B38;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B36;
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
        if (x20 == 0) goto B40;
        UIPartsCheckBox.set_Check(/* … */);
        CharacterArchive.CharacterArchiveMysekaiTalkFilterDialog.GetCharacterCheckBoxDictIds(/* … */);
        if (x20 == 0) goto B40;
        UnresolvedCall();
        return;

    B36:
        UnresolvedCall();
        goto B39;

    B37:
        UnresolvedCall();
        goto B39;

    B38:
        UnresolvedCall();

    B39:

    B40:
        UnresolvedCall();
        goto B50;
        goto B50;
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
        if (ArmCondition.NE) goto B53;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B19;
        UnresolvedCall();

    B53:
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B6;
        UnresolvedCall();
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        UI.CustomIndexToggleGroup.set_SelectedIndex(/* … */);
        TailCall(Sekai.CharacterArchive.CharacterArchiveMysekaiTalkFilterDialog.SetupCharacterList);

    B6:
        UnresolvedCall();
    }

    private void OnFilterReadStatusSelectedIndexChanged(int index)
    {
        if (x8 == 0) goto B2;
        return;

    B2:
        UnresolvedCall();
    }

    public void Setup(CharacterArchiveMysekaiSortFilterData filterData, int ownerCharacterId, Action<CharacterArchiveMysekaiSortFilterData> onClickOK)
    {
        // Generated implementations: 1, 60 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<CharacterArchive.CharacterArchiveMysekaiTalkFilterDialog.<>c__DisplayClass8_0>(/* … */);
        if (x23 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.CharacterArchive.CharacterArchiveMysekaiTalkFilterDialog.InitializeComponent);

    B4:
        UnresolvedCall();
    }

    private void SetupCharacterList()
    {
        // Generated implementations: 7, 784 bytes total.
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
        if (x0 == 0) goto B69;
        UIPartsCheckBox.set_OnPointerClickAction(/* … */);
        if (x8 == 0) goto B69;

    B5:
        // cmp x26, x8
        if (ArmCondition.GE) goto B21;
        UnresolvedCall();
        CallConstructor<CharacterArchive.CharacterArchiveMysekaiTalkFilterDialog.<>c__DisplayClass10_0>(/* … */);
        if (x21 == 0) goto B69;
        UnresolvedCall();
        CharacterUtility.FilterTypeToUnitType(/* … */);
        if (x8 == 0) goto B69;
        // cmp x26, x9
        if (ArmCondition.HS) goto B70;
        if (x0 == 0) goto B69;
        UIPartsCheckBox.set_OnPointerClickAction(/* … */);
        CharacterUtility.GetUnitCharacters(/* … */);
        if (x8 == 0) goto B69;
        // cmp x26, x9
        if (ArmCondition.HS) goto B70;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (x23 == 0) goto B69;
        UIPartsCheckBox.set_Check(/* … */);
        if (x8 == 0) goto B69;
        // cmp x26, x9
        if (ArmCondition.HS) goto B70;
        if (x0 == 0) goto B69;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x8 == 0) goto B69;
        // cmp x10, x9
        if (ArmCondition.HS) goto B70;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B69;
        UIPartsCheckBox.set_OnPointerClickAction(/* … */);
        if (x8 != 0) goto B5;
        goto B69;

    B21:
        if (x8 == 0) goto B69;
        goto B24;

    B23:
        if (x8 == 0) goto B69;

    B24:
        // cmp w26, w9
        if (ArmCondition.GE) goto B51;
        if (x0 == 0) goto B69;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B69;
        // cmp w8, #1
        if (ArmCondition.LT) goto B23;
        goto B30;

    B29:
        UIPartsCharacterIconAndCheckBox.set_OnPointerClickAction(/* … */);
        // cmp x20, x8
        if (ArmCondition.GE) goto B23;

    B30:
        UnresolvedCall();
        CallConstructor<CharacterArchive.CharacterArchiveMysekaiTalkFilterDialog.<>c__DisplayClass10_1>(/* … */);
        if (x22 == 0) goto B69;
        UnresolvedCall();
        // cmp x20, x8
        if (ArmCondition.HS) goto B70;
        UnresolvedCall();
        if (x0 == 0) goto B69;
        UIPartsCharacterIconAndCheckBox.set_OnPointerClickAction(/* … */);
        if (x2 == 0) goto B69;
        if (x0 == 0) goto B69;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B69;
        UIPartsCharacterIconAndCheckBox.ApplySerializeFieldSetting(/* … */);
        if (x0 == 0) goto B69;
        // cmp w8, w9
        if (ArmCondition.NE) goto B41;
        UIPartsCharacterIconAndCheckBox.set_Check(/* … */);
        if (x0 == 0) goto B69;
        UIPartsCharacterIconAndCheckBox.SetEnableCheckBox(/* … */);
        if (x0 != 0) goto B29;
        goto B69;

    B41:
        UnresolvedCall();
        CallConstructor<CharacterArchive.CharacterArchiveMysekaiTalkFilterDialog.<>c__DisplayClass10_2>(/* … */);
        if (x23 == 0) goto B69;
        UnresolvedCall();
        if (x25 == 0) goto B69;
        if (x8 == 0) goto B69;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B69;
        UIPartsCharacterIconAndCheckBox.set_Check(/* … */);
        if (x8 == 0) goto B69;
        if (x0 == 0) goto B69;
        UIPartsCharacterIconAndCheckBox.SetEnableCheckBox(/* … */);
        if (x8 == 0) goto B69;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B69;
        UIPartsCharacterIconAndCheckBox.set_OnPointerClickAction(/* … */);
        // cmp x20, x8
        if (ArmCondition.LT) goto B30;
        goto B23;

    B51:
        if (x0 == 0) goto B69;
        UIPartsCheckBox.set_OnPointerClickAction(/* … */);
        if (w8 == 0) goto B55;
        if (x22 != 0) goto B59;
        goto B56;

    B55:
        UnresolvedCall();
        if (x22 != 0) goto B59;

    B56:
        if (w9 != 0) goto B58;
        UnresolvedCall();

    B58:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B59:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B62;
        if (x22 != 0) goto B66;
        goto B63;

    B62:
        UnresolvedCall();
        if (x22 != 0) goto B66;

    B63:
        if (w9 != 0) goto B65;
        UnresolvedCall();

    B65:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B66:
        System.Linq.Enumerable.All<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B69;
        UIPartsCheckBox.set_Check(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B69;
        UIPartsCheckBox.set_OnPointerClickAction(/* … */);
        return;

    B69:
        UnresolvedCall();

    B70:
        UnresolvedCall();
    }

}
