// Sekai.CharacterArchive.CharacterArchiveAreaTalkFilterDialog
namespace Sekai.CharacterArchive;

class CharacterArchiveAreaTalkFilterDialog
{
    public CharacterArchiveAreaTalkFilterDialog()
    {
        TailCall(Sekai.CharacterArchive.CharacterArchiveSortFilterDialogBase..ctor);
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
        if ((w9 & (1UL << 0)) != 0) goto B45;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B45:
        if ((w9 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B46;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B46:
        if ((w9 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B32;
        if ((w9 & (1UL << 0)) != 0) goto B47;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B26;
        goto B27;

    B47:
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
        CharacterArchive.CharacterArchiveAreaTalkFilterDialog.GetCharacterCheckBoxDictIds(/* … */);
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
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;

    B48:
        // cmp w1, #1
        if (ArmCondition.NE) goto B51;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B30;
        UnresolvedCall();

    B51:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void ChangeCheckSelectedCharacter(CardList.FilterUnit filterUnit)
    {
        // Generated implementations: 3, 904 bytes total.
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
        if (x21 == 0) goto B22;
        if (x0 == 0) goto B22;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B22;
        UIPartsCheckBox.set_Check(/* … */);
        if (w8 == 0) goto B24;
        if (x1 != 0) goto B26;
        goto B9;

    B24:
        UnresolvedCall();
        if (x1 != 0) goto B26;

    B9:
        if (w9 != 0) goto B25;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B26:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B29;
        if (x1 == 0) goto B30;

    B28:
        System.Linq.Enumerable.All<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 != 0) goto B20;
        goto B22;

    B29:
        UnresolvedCall();
        if (x1 != 0) goto B28;

    B30:
        if (w9 != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.All<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B22;

    B20:
        UIPartsCheckBox.set_Check(/* … */);
        CharacterArchive.CharacterArchiveAreaTalkFilterDialog.GetCharacterCheckBoxDictIds(/* … */);
        if (x20 == 0) goto B22;
        UnresolvedCall();
        return;

    B22:
        UnresolvedCall();
    }

    private void ChangeCheckSelectedUnit(bool check, UnitType unit)
    {
        // Generated implementations: 2, 440 bytes total.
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
        if ((w9 & (1UL << 0)) != 0) goto B54;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B54:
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
        if (w8 == 0) goto B56;
        if (x1 != 0) goto B58;
        goto B23;

    B56:
        UnresolvedCall();
        if (x1 != 0) goto B58;

    B23:
        if (w9 != 0) goto B57;
        UnresolvedCall();

    B57:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B58:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B61;
        if (x1 == 0) goto B62;

    B60:
        System.Linq.Enumerable.All<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 != 0) goto B34;
        goto B40;

    B61:
        UnresolvedCall();
        if (x1 != 0) goto B60;

    B62:
        if (w9 != 0) goto B63;
        UnresolvedCall();

    B63:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.All<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B40;

    B34:
        UIPartsCheckBox.set_Check(/* … */);
        CharacterArchive.CharacterArchiveAreaTalkFilterDialog.GetCharacterCheckBoxDictIds(/* … */);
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
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;

    B64:
        // cmp w1, #1
        if (ArmCondition.NE) goto B67;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B19;
        UnresolvedCall();

    B67:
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
        if ((w9 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B39:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B26;
        if ((w9 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        goto B6;

    B15:
        if ((w9 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B41:
        if ((w9 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B26;
        if ((w8 & (1UL << 0)) == 0) goto B27;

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
        goto B43;
        goto B43;
        goto B43;
        goto B43;
        goto B43;
        goto B43;

    B43:
        // cmp w1, #1
        if (ArmCondition.NE) goto B46;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B24;
        UnresolvedCall();

    B46:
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
        TailCall(Sekai.CharacterArchive.CharacterArchiveAreaTalkFilterDialog.SetupCharacterList);

    B6:
        UnresolvedCall();
    }

    private void OnFilterReadStatusSelectedIndexChanged(int index)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    public void Setup(CharacterArchiveSortFilterData setting, int ownerCharacterId)
    {
        CharacterArchive.CharacterArchiveSortFilterDialogBase.Setup(/* … */);
        TailCall(Sekai.CharacterArchive.CharacterArchiveAreaTalkFilterDialog.InitializeComponent);
    }

    private void SetupCharacterList()
    {
        // Generated implementations: 7, 760 bytes total.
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
        if (x0 == 0) goto B71;
        UIPartsCheckBox.set_OnPointerClickAction(/* … */);
        if (x8 == 0) goto B71;

    B5:
        // cmp x26, x8
        if (ArmCondition.GE) goto B21;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B71;
        UnresolvedCall();
        CharacterUtility.FilterTypeToUnitType(/* … */);
        if (x8 == 0) goto B71;
        // cmp x26, x9
        if (ArmCondition.HS) goto B69;
        if (x0 == 0) goto B71;
        UIPartsCheckBox.set_OnPointerClickAction(/* … */);
        CharacterUtility.GetUnitCharacters(/* … */);
        if (x8 == 0) goto B71;
        // cmp x26, x9
        if (ArmCondition.HS) goto B69;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (x23 == 0) goto B71;
        UIPartsCheckBox.set_Check(/* … */);
        if (x8 == 0) goto B71;
        // cmp x26, x9
        if (ArmCondition.HS) goto B69;
        if (x0 == 0) goto B71;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x8 == 0) goto B71;
        // cmp x10, x9
        if (ArmCondition.HS) goto B69;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B71;
        UIPartsCheckBox.set_OnPointerClickAction(/* … */);
        if (x8 != 0) goto B5;

    B71:
        UnresolvedCall();

    B21:
        if (x8 == 0) goto B71;
        goto B24;

    B23:
        if (x8 == 0) goto B71;

    B24:
        // cmp w26, w9
        if (ArmCondition.GE) goto B51;
        if (x0 == 0) goto B71;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B71;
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
        if (x22 == 0) goto B71;
        UnresolvedCall();
        // cmp x20, x8
        if (ArmCondition.HS) goto B69;
        UnresolvedCall();
        if (x0 == 0) goto B71;
        UIPartsCharacterIconAndCheckBox.set_OnPointerClickAction(/* … */);
        if (x2 == 0) goto B71;
        if (x0 == 0) goto B71;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B71;
        UIPartsCharacterIconAndCheckBox.ApplySerializeFieldSetting(/* … */);
        if (x0 == 0) goto B71;
        // cmp w8, w9
        if (ArmCondition.NE) goto B41;
        UIPartsCharacterIconAndCheckBox.set_Check(/* … */);
        if (x0 == 0) goto B71;
        UIPartsCharacterIconAndCheckBox.SetEnableCheckBox(/* … */);
        if (x0 != 0) goto B29;
        goto B71;

    B41:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B71;
        UnresolvedCall();
        if (x25 == 0) goto B71;
        if (x8 == 0) goto B71;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B71;
        UIPartsCharacterIconAndCheckBox.set_Check(/* … */);
        if (x8 == 0) goto B71;
        if (x0 == 0) goto B71;
        UIPartsCharacterIconAndCheckBox.SetEnableCheckBox(/* … */);
        if (x8 == 0) goto B71;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B71;
        UIPartsCharacterIconAndCheckBox.set_OnPointerClickAction(/* … */);
        // cmp x20, x8
        if (ArmCondition.LT) goto B30;
        goto B23;

    B51:
        if (x0 == 0) goto B71;
        UIPartsCheckBox.set_OnPointerClickAction(/* … */);
        if (w8 == 0) goto B73;
        if (x1 != 0) goto B75;
        goto B56;

    B73:
        UnresolvedCall();
        if (x1 != 0) goto B75;

    B56:
        if (w9 != 0) goto B74;
        UnresolvedCall();

    B74:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B75:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B78;
        if (x1 == 0) goto B79;

    B77:
        System.Linq.Enumerable.All<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 != 0) goto B67;
        goto B71;

    B78:
        UnresolvedCall();
        if (x1 != 0) goto B77;

    B79:
        if (w9 != 0) goto B80;
        UnresolvedCall();

    B80:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.All<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B71;

    B67:
        UIPartsCheckBox.set_Check(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B71;
        UIPartsCheckBox.set_OnPointerClickAction(/* … */);
        return;

    B69:
        UnresolvedCall();
    }

}
