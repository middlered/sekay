// Sekai.CardListFilterDialog
namespace Sekai;

class CardListFilterDialog
{
    public CardListFilterDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<UI.CardListFilterSortSettingData>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    protected override void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        DialogBase.Awake(/* … */);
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
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B7;
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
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
        if (x0 == 0) goto B26;
        UIPartsCheckBox.set_Check(/* … */);
        if (x21 == 0) goto B26;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B6:
        if (x0 == 0) goto B26;
        UIPartsCheckBox.set_Check(/* … */);
        // cmp w22, w8
        if (ArmCondition.LT) goto B6;

    B8:
        if (x0 == 0) goto B26;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B10:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
        if ((w9 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B34:
        if ((w9 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B35:
        if ((w9 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B25;
        UIPartsCharacterIconAndCheckBox.set_Check(/* … */);
        goto B10;

    B23:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B24:
        return;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        goto B36;
        goto B36;
        goto B36;
        goto B36;

    B36:
        // cmp w1, #1
        if (ArmCondition.NE) goto B39;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B24;
        UnresolvedCall();

    B39:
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
        if (x21 == 0) goto B20;
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B20;
        UIPartsCheckBox.set_Check(/* … */);
        if (w8 == 0) goto B22;
        if (x1 != 0) goto B24;
        goto B9;

    B22:
        UnresolvedCall();
        if (x1 != 0) goto B24;

    B9:
        if (w9 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B24:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B27;
        if (x1 == 0) goto B28;

    B26:
        System.Linq.Enumerable.All<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B20;

    B15:
        UIPartsCheckBox.set_Check(/* … */);
        return;

    B27:
        UnresolvedCall();
        if (x1 != 0) goto B26;

    B28:
        if (w9 != 0) goto B29;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.All<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 != 0) goto B15;

    B20:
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
        if (x0 == 0) goto B37;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B37;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        if ((w9 & (1UL << 0)) != 0) goto B48;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B48:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B34;
        if (x0 == 0) goto B35;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B33;
        // cmp w8, w20
        if (ArmCondition.NE) goto B5;
        UIPartsCharacterIconAndCheckBox.set_Check(/* … */);
        goto B5;

    B16:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B17:
        if (w8 == 0) goto B20;
        if (x21 != 0) goto B24;
        goto B21;

    B20:
        UnresolvedCall();
        if (x21 != 0) goto B24;

    B21:
        if (w9 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B24:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B50;
        if (x19 != 0) goto B31;
        goto B51;

    B50:
        UnresolvedCall();
        if (x19 != 0) goto B31;

    B51:
        if (w9 != 0) goto B52;
        UnresolvedCall();

    B52:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B31:
        System.Linq.Enumerable.All<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B37;
        UIPartsCheckBox.set_Check(/* … */);
        return;

    B33:
        UnresolvedCall();
        goto B36;

    B34:
        UnresolvedCall();
        goto B36;

    B35:
        UnresolvedCall();

    B36:

    B37:
        UnresolvedCall();
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;

    B53:
        // cmp w1, #1
        if (ArmCondition.NE) goto B56;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B17;
        UnresolvedCall();

    B56:
        UnresolvedCall();
        UnresolvedCall();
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

    public int[] GetUnCheckedCharacterIds()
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

    private CardRarityFilterType[] GetUnCheckedFilterRarityTypes()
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
        if ((w9 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        goto B5;

    B10:
        // cmp w9, #1
        if (ArmCondition.LT) goto B15;

    B12:
        if (x11 == 0) goto B17;
        if ((w11 & (1UL << 0)) == 0) goto B17;
        // cmp w10, w9
        if (ArmCondition.LT) goto B12;

    B15:
        if (x19 == 0) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        return Result();

    B17:
        UnresolvedCall();
    }

    private SkillFilterType[] GetUnCheckedFilterSkillTypes()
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
        if ((w9 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        goto B5;

    B10:
        // cmp w9, #1
        if (ArmCondition.LT) goto B15;

    B12:
        if (x11 == 0) goto B17;
        if ((w11 & (1UL << 0)) == 0) goto B17;
        // cmp w10, w9
        if (ArmCondition.LT) goto B12;

    B15:
        if (x19 == 0) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        return Result();

    B17:
        UnresolvedCall();
    }

    private void InitializeComponent()
    {
        CardListFilterDialog.SetupCharacterList(/* … */);
        CardListFilterDialog.SetupUnits(/* … */);
        CardListFilterDialog.SetRarityFilterType(/* … */);
        CardListFilterDialog.SetupSkillFilterType(/* … */);
        CardListFilterDialog.SetupFilterCostume(/* … */);
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        UI.CustomIndexToggleGroup.SetSelectedIndexWithoutNotify(/* … */);
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        UI.CustomIndexToggleGroup.SetSelectedIndexWithoutNotify(/* … */);
        if (x8 == 0) goto B17;
        Extensions.CardListExtensions.GetDisplayIndex(/* … */);
        if (x20 == 0) goto B17;
        UI.CustomIndexToggleGroup.SetSelectedIndexWithoutNotify(/* … */);
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        UI.CustomIndexToggleGroup.SetSelectedIndexWithoutNotify(/* … */);
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        UI.CustomIndexToggleGroup.SetSelectedIndexWithoutNotify(/* … */);
        if (x8 == 0) goto B17;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x20 == 0) goto B17;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        CardMemorialUtility.IsPublishedMemorializationFeature(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);

    B24:
        TailJumpIndirect(x2);

    B17:
        UnresolvedCall();
    }

    protected override void OnClickOK()
    {
        CardListFilterDialog.GetUnCheckedFilterRarityTypes(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        CardListFilterDialog.GetUnCheckedFilterSkillTypes(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        CardListFilterDialog.GetFilterCostumeTypes(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        CardListFilterDialog.GetUnCheckedCharacterIds(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        TailCall(Sekai.Common2ButtonDialog.OnClickOK);

    B5:
        UnresolvedCall();
    }

    private void OnFilterAnotherCutInSelectedIndexChanged(int index)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    private void OnFilterAttributeSelectedIndexChanged(int index)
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
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        _ = UnityEngine.Object.name;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        if (x8 == 0) goto B28;
        return;

    B7:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        if (x8 == 0) goto B28;
        return;

    B10:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if (x8 == 0) goto B28;
        return;

    B13:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        if (x8 == 0) goto B28;
        return;

    B16:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        if (x8 == 0) goto B28;
        return;

    B19:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B22;
        if (x8 == 0) goto B28;
        return;

    B22:
        UnresolvedCall();
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        _ = UnityEngine.Object.name;
        if (x20 == 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        TailCall(CP.LogUtility.LogError);

    B28:
        UnresolvedCall();
    }

    private void OnFilterEpisodeSelectedIndexChanged(int index)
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

    B2:
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        _ = UnityEngine.Object.name;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        if (x8 == 0) goto B28;
        return;

    B7:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        if (x8 == 0) goto B28;
        return;

    B10:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if (x8 == 0) goto B28;
        return;

    B13:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        if (x8 == 0) goto B28;
        return;

    B16:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        if (x8 == 0) goto B28;
        return;

    B19:
        UnresolvedCall();
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        _ = UnityEngine.Object.name;
        if (x20 == 0) goto B28;
        if (x0 == 0) goto B24;
        UnresolvedCall();
        if (x0 == 0) goto B30;

    B24:
        if (w8 == 0) goto B29;
        UnresolvedCall();
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        TailCall(CP.LogUtility.LogError);

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnFilterMemorialSelectedIndexChanged(int index)
    {
        if (x8 == 0) goto B2;
        return;

    B2:
        UnresolvedCall();
    }

    private SkillFilterType[] OnFilterSkillSelectedIndexChanged(int index)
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
        if ((w9 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        goto B5;

    B10:
        // cmp w9, #1
        if (ArmCondition.LT) goto B15;

    B12:
        if (x11 == 0) goto B17;
        if ((w11 & (1UL << 0)) == 0) goto B17;
        // cmp w10, w9
        if (ArmCondition.LT) goto B12;

    B15:
        if (x19 == 0) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        return Result();

    B17:
        UnresolvedCall();
    }

    private void OnFilterUnitSelectedIndexChanged(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        _ = UnityEngine.Object.name;
        if (w9 == 0) goto B23;
        System.Enum.TryParse<__Il2CppFullySharedGenericStructType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;

    B6:
        if (x8 == 0) goto B18;
        CardListFilterDialog.SetupUnits(/* … */);
        return;

    B23:
        UnresolvedCall();
        System.Enum.TryParse<__Il2CppFullySharedGenericStructType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B9:
        UnresolvedCall();
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        _ = UnityEngine.Object.name;
        if (x20 == 0) goto B18;
        if (x0 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B20;

    B14:
        if (w8 == 0) goto B19;
        UnresolvedCall();
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        CP.LogUtility.LogError(/* … */);
        return;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
    }

    protected virtual void RefreshExtraFilterView()
    {
        return;
    }

    protected virtual void ResetExtraFilter()
    {
        return;
    }

    private void SelectAll()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B37;
        if (x20 == 0) goto B37;
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B6:
        if (w8 == 0) goto B17;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B11:
        if (w8 == 0) goto B20;

    B12:
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B13:
        if (x20 != 0) goto B22;
        goto B37;

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B17:
        UnresolvedCall();
        goto B7;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B21:
        UnresolvedCall();
        if (x20 == 0) goto B37;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        EnumUtility.GetValues<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x20 == 0) goto B37;
        UnresolvedCall();
        if (x8 == 0) goto B31;
        if ((w8 & (1UL << 0)) == 0) goto B32;

    B27:
        if (w8 == 0) goto B33;

    B28:
        if ((w8 & (1UL << 0)) == 0) goto B34;

    B29:
        if (x20 != 0) goto B35;
        goto B37;

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B27;

    B32:
        UnresolvedCall();
        if (w8 != 0) goto B28;

    B33:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B29;

    B34:
        UnresolvedCall();
        if (x20 == 0) goto B37;

    B35:
        UnresolvedCall();
        if (x8 == 0) goto B37;
        CallIndirect(x9);
        TailCall(Sekai.CardListFilterDialog.UpdateList);

    B37:
        UnresolvedCall();
    }

    private void SelectEventBonus()
    {
        // Generated implementations: 3, 336 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        EventUtility.GetDisplayableMasterEvent(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B38;
        if (x0 == 0) goto B38;
        MasterDataManager.GetMasterEventDeckBonusList(/* … */);
        if (x20 == 0) goto B38;
        UnresolvedCall();
        CharacterUtility.GetAllCharacterIds(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B38;
        MasterDataManager.GetMasterEventDeckBonuses(/* … */);
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        if (x21 != 0) goto B48;
        if (w9 != 0) goto B47;
        UnresolvedCall();

    B47:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B48:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Distinct<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Take<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B38;
        // cmp x8, #1
        if (ArmCondition.NE) goto B51;
        // cmp w9, #0
        goto B52;

    B51:

    B52:
        if (x10 == 0) goto B38;
        if (x21 == 0) goto B38;
        if ((w9 & (1UL << 0)) == 0) goto B56;
        if (x8 != 0) goto B15;

    B55:
        UnresolvedCall();

    B15:
        if ((w8 & (1UL << 0)) == 0) goto B26;
        if (w8 == 0) goto B27;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        if (x8 == 0) goto B28;
        if ((w8 & (1UL << 0)) == 0) goto B29;

    B21:
        if (w8 == 0) goto B30;

    B22:
        if ((w8 & (1UL << 0)) == 0) goto B31;

    B23:
        if (x21 != 0) goto B32;
        goto B38;

    B56:
        if (x8 == 0) goto B60;
        if (x8 != 0) goto B15;
        goto B55;

    B26:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B27:
        UnresolvedCall();
        goto B17;

    B28:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B29:
        UnresolvedCall();
        if (w8 != 0) goto B22;

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B31:
        UnresolvedCall();
        if (x21 == 0) goto B38;

    B32:
        UnresolvedCall();
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        EnumUtility.GetValues<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x21 == 0) goto B38;
        UnresolvedCall();
        if (x0 == 0) goto B38;
        UnresolvedCall();
        if (x8 == 0) goto B38;
        TailCall(Sekai.CardListFilterDialog.UpdateList);

    B38:
        UnresolvedCall();

    B60:
        UnresolvedCall();
    }

    public void SetMemorializationPublishBaseTime(long baseTime)
    {
        return;
    }

    private void SetRarityFilterType()
    {
        // Generated implementations: 1, 16 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B10;
        if (x8 == 0) goto B10;

    B5:
        // cmp w9, w10
        if (ArmCondition.GE) goto B11;
        if (ArmCondition.HS) goto B12;
        if (x10 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B10;
        UIPartsCheckBox.set_Check(/* … */);
        if (x8 != 0) goto B5;

    B10:
        UnresolvedCall();

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public void Setup(CardList.FilterUnit filterUnit, CardList.FilterAttribute filterAttribute, CardList.FilterEpisode filterEpisode, CardList.FilterAnotherCutIn filterAnotherCutIn, CardRarityFilterType[] filterRarity, SkillFilterType[] filterSkill, CardList.FilterCostumeType[] costumes, bool isUseFilterCostume, CardList.SortKey sortKey, int[] unCheckedCharacterIds, CardList.FilterMemorial filterMemorial, CardListFilterDialog.ViewData viewData)
    {
        // Async MoveNext: 1144 bytes, 75 blocks, 23 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.CardListFilterDialog.InitializeComponent x1
        // Async call: Sekai.CharacterFilterContent.ApplySerializeFieldSettings x1
        // Async call: Sekai.EventUtility.get_ExistsDisplayableEvent x1
        // Async call: UnityEngine.Behaviour.set_enabled x1
        // Async call: UnityEngine.Events.UnityAction..ctor x2
        // Async call: UnityEngine.Events.UnityEvent.AddListener x2
        // Async call: UnityEngine.Events.UnityEventBase.RemoveAllListeners x2
        // Async call: UnityEngine.GameObject.SetActive x1
        // Generated implementations: 2, 1156 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void SetupCharacterList()
    {
        // Generated implementations: 7, 760 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B64;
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

    B64:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B72;
        UIPartsCheckBox.set_OnPointerClickAction(/* … */);
        if (x8 == 0) goto B72;

    B65:
        // cmp x26, x8
        if (ArmCondition.GE) goto B21;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B72;
        UnresolvedCall();
        CharacterUtility.FilterTypeToUnitType(/* … */);
        if (x8 == 0) goto B72;
        // cmp x26, x9
        if (ArmCondition.HS) goto B62;
        if (x0 == 0) goto B72;
        UIPartsCheckBox.set_OnPointerClickAction(/* … */);
        CharacterUtility.GetUnitCharacters(/* … */);
        if (x8 == 0) goto B72;
        // cmp x26, x9
        if (ArmCondition.HS) goto B62;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B72;
        UIPartsCheckBox.set_Check(/* … */);
        if (x8 == 0) goto B72;
        // cmp x26, x9
        if (ArmCondition.HS) goto B62;
        if (x0 == 0) goto B72;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x8 == 0) goto B72;
        // cmp x10, x9
        if (ArmCondition.HS) goto B62;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B72;
        UIPartsCheckBox.set_OnPointerClickAction(/* … */);
        if (x8 != 0) goto B65;

    B72:
        UnresolvedCall();

    B21:
        if (x8 == 0) goto B72;
        goto B73;

    B23:
        if (x8 == 0) goto B72;

    B73:
        // cmp w28, w9
        if (ArmCondition.GE) goto B44;
        if (x0 == 0) goto B72;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B72;
        // cmp w8, #1
        if (ArmCondition.LT) goto B23;

    B74:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B72;
        UnresolvedCall();
        // cmp x26, x8
        if (ArmCondition.HS) goto B62;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B72;
        UnresolvedCall();
        if (x8 == 0) goto B72;
        if (x0 == 0) goto B72;
        UIPartsCharacterIconAndCheckBox.set_OnPointerClickAction(/* … */);
        if (x8 == 0) goto B72;
        if (x2 == 0) goto B72;
        if (x0 == 0) goto B72;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x23 == 0) goto B72;
        if (x8 == 0) goto B72;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B72;
        UIPartsCharacterIconAndCheckBox.set_Check(/* … */);
        if (x8 == 0) goto B72;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B72;
        UIPartsCharacterIconAndCheckBox.set_OnPointerClickAction(/* … */);
        // cmp x26, x8
        if (ArmCondition.LT) goto B74;
        goto B23;

    B44:
        if (x0 == 0) goto B72;
        UIPartsCheckBox.set_OnPointerClickAction(/* … */);
        if (w8 == 0) goto B83;
        if (x1 != 0) goto B85;
        goto B49;

    B83:
        UnresolvedCall();
        if (x1 != 0) goto B85;

    B49:
        if (w9 != 0) goto B84;
        UnresolvedCall();

    B84:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B85:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B88;
        if (x1 == 0) goto B89;

    B87:
        System.Linq.Enumerable.All<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 != 0) goto B60;
        goto B72;

    B88:
        UnresolvedCall();
        if (x1 != 0) goto B87;

    B89:
        if (w9 != 0) goto B90;
        UnresolvedCall();

    B90:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.All<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B72;

    B60:
        UIPartsCheckBox.set_Check(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B72;
        UIPartsCheckBox.set_OnPointerClickAction(/* … */);
        return;

    B62:
        UnresolvedCall();
    }

    private void SetupFilterCostume()
    {
        // Generated implementations: 1, 16 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.NE) goto B13;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B12;
        if (x8 == 0) goto B12;

    B7:
        // cmp w9, w10
        if (ArmCondition.GE) goto B13;
        if (ArmCondition.HS) goto B14;
        if (x10 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B12;
        UIPartsCheckBox.set_Check(/* … */);
        if (x8 != 0) goto B7;

    B12:
        UnresolvedCall();

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    private void SetupSkillFilterType()
    {
        // Generated implementations: 1, 20 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B10;
        if (x8 == 0) goto B10;

    B5:
        // cmp w9, w10
        if (ArmCondition.GE) goto B11;
        if (ArmCondition.HS) goto B12;
        if (x10 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B10;
        UIPartsCheckBox.set_Check(/* … */);
        if (x8 != 0) goto B5;

    B10:
        UnresolvedCall();

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void SetupUnits()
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
        if (x8 == 0) goto B215;
        // cmp w8, #4
        // cmp w8, #1
        if (x0 == 0) goto B215;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B105;
        if ((w9 & (1UL << 0)) != 0) goto B188;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B188:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B189;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B189:
        if ((w9 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, w24
        if (ArmCondition.NE) goto B20;

    B17:
        if ((w9 & (1UL << 0)) != 0) goto B190;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B20:
        if ((w9 & (1UL << 0)) != 0) goto B191;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B34;
        goto B35;

    B190:
        if ((w9 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B131;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B132;
        _ = UnityEngine.Transform.parent;
        if (x0 == 0) goto B129;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B130;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B5;
        if ((w9 & (1UL << 0)) != 0) goto B192;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B41;
        goto B42;

    B191:
        if ((w9 & (1UL << 0)) != 0) goto B35;

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #6
        if (ArmCondition.EQ) goto B17;
        if (w24 == 0) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B198;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B86;
        goto B87;

    B192:
        if ((w9 & (1UL << 0)) != 0) goto B42;

    B41:
        UnresolvedCall();

    B42:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B135;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B133;
        _ = UnityEngine.Transform.parent;
        if (x0 == 0) goto B136;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B134;
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B193;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B50;
        goto B51;

    B193:
        if ((w9 & (1UL << 0)) != 0) goto B51;

    B50:
        UnresolvedCall();

    B51:
        UnresolvedCall();
        UnresolvedCall();
        CharacterUtility.FilterTypeToUnitType(/* … */);
        if (x0 == 0) goto B137;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B53:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B74;
        if ((w9 & (1UL << 0)) != 0) goto B194;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B58;
        goto B59;

    B194:
        if ((w9 & (1UL << 0)) != 0) goto B59;

    B58:
        UnresolvedCall();

    B59:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if ((w9 & (1UL << 0)) != 0) goto B195;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B63;
        goto B64;

    B195:
        if ((w9 & (1UL << 0)) != 0) goto B64;

    B63:
        UnresolvedCall();

    B64:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B92;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B93;
        // cmp w8, w20
        if (ArmCondition.NE) goto B53;
        if ((w9 & (1UL << 0)) != 0) goto B196;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B71;
        goto B72;

    B196:
        if ((w9 & (1UL << 0)) != 0) goto B72;

    B71:
        UnresolvedCall();

    B72:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B94;
        UIPartsCharacterIconAndCheckBox.set_Check(/* … */);
        goto B53;

    B74:

    B75:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 != 0) goto B138;
        // cmp w21, #0xa
        if (ArmCondition.EQ) goto B78;
        if (w21 != 0) goto B106;

    B78:
        if ((w9 & (1UL << 0)) != 0) goto B197;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B82;
        goto B83;

    B197:
        if ((w9 & (1UL << 0)) != 0) goto B83;

    B82:
        UnresolvedCall();

    B83:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B139;
        UIPartsCheckBox.set_Check(/* … */);
        goto B5;

    B198:
        if ((w9 & (1UL << 0)) != 0) goto B87;

    B86:
        UnresolvedCall();

    B87:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B142;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B140;
        _ = UnityEngine.Transform.parent;
        if (x0 == 0) goto B143;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B141;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B5;

    B92:
        UnresolvedCall();
        goto B144;

    B93:
        UnresolvedCall();
        goto B144;

    B94:
        UnresolvedCall();
        goto B144;
        goto B199;
        goto B199;
        goto B199;
        goto B199;
        goto B199;
        goto B199;
        goto B199;
        goto B199;

    B199:
        // cmp w1, #1
        if (ArmCondition.NE) goto B183;
        UnresolvedCall();
        UnresolvedCall();
        goto B75;

    B105:

    B106:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 != 0) goto B235;

    B107:
        // cmp w21, #0xb
        if (ArmCondition.EQ) goto B109;
        if (w21 != 0) goto B128;

    B109:
        if (w8 == 0) goto B202;
        if (x1 != 0) goto B204;
        goto B113;

    B202:
        UnresolvedCall();
        if (x1 != 0) goto B204;

    B113:
        if (w9 != 0) goto B203;
        UnresolvedCall();

    B203:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B204:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B207;
        if (x1 == 0) goto B208;

    B206:
        System.Linq.Enumerable.All<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 != 0) goto B124;
        goto B215;

    B207:
        UnresolvedCall();
        if (x1 != 0) goto B206;

    B208:
        if (w9 != 0) goto B209;
        UnresolvedCall();

    B209:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.All<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B215;

    B124:
        UIPartsCheckBox.set_Check(/* … */);
        if (x0 == 0) goto B215;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w9 != 0) goto B212;
        UnresolvedCall();

    B212:
        UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(/* … */);

    B128:
        return;

    B183:

    B213:
        UnresolvedCall();

    B214:
        goto B233;

    B129:
        UnresolvedCall();
        goto B144;

    B130:
        UnresolvedCall();
        goto B144;

    B131:
        UnresolvedCall();
        goto B144;

    B132:
        UnresolvedCall();
        goto B144;

    B133:
        UnresolvedCall();
        goto B144;

    B134:
        UnresolvedCall();
        goto B144;

    B135:
        UnresolvedCall();
        goto B144;

    B136:
        UnresolvedCall();
        goto B144;

    B137:
        UnresolvedCall();
        goto B144;

    B138:
        UnresolvedCall();
        goto B144;

    B139:
        UnresolvedCall();
        goto B144;

    B140:
        UnresolvedCall();
        goto B144;

    B141:
        UnresolvedCall();
        goto B144;

    B142:
        UnresolvedCall();
        goto B144;

    B143:
        UnresolvedCall();

    B144:

    B215:
        UnresolvedCall();
        goto B213;
        goto B233;
        goto B233;
        goto B233;
        goto B233;
        goto B233;
        goto B233;
        goto B233;
        goto B232;
        goto B233;
        goto B233;
        goto B233;
        goto B233;
        goto B233;
        goto B233;
        goto B233;
        goto B233;

    B232:
        goto B214;
        goto B233;
        goto B233;
        goto B233;
        goto B233;
        goto B233;
        goto B233;
        goto B233;
        goto B233;
        goto B233;
        goto B233;
        goto B233;
        goto B233;
        goto B233;
        goto B233;
        goto B233;
        goto B233;
        goto B233;
        goto B233;
        goto B233;

    B233:
        // cmp w1, #1
        if (ArmCondition.NE) goto B236;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B107;

    B235:
        UnresolvedCall();

    B236:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupView()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        CardMemorialUtility.IsPublishedMemorializationFeature(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B1;
        return;

    B1:
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    private void UpdateList()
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
        UnresolvedCall();

    B2:
        CardListFilterDialog.SetupUnits(/* … */);
        if (x0 == 0) goto B76;
        UnresolvedCall();
        if (x0 == 0) goto B76;
        UnresolvedCall();
        if (x0 == 0) goto B76;
        UnresolvedCall();
        if (x0 == 0) goto B76;
        UnresolvedCall();
        if (x0 == 0) goto B76;
        UnresolvedCall();
        if (x8 == 0) goto B76;
        if (x0 == 0) goto B76;
        UI.CustomIndexToggleGroup.SetSelectedIndexWithoutNotify(/* … */);
        if (x8 == 0) goto B76;
        if (x0 == 0) goto B76;
        UI.CustomIndexToggleGroup.SetSelectedIndexWithoutNotify(/* … */);
        if (x8 == 0) goto B76;
        Extensions.CardListExtensions.GetDisplayIndex(/* … */);
        if (x20 == 0) goto B76;
        UI.CustomIndexToggleGroup.SetSelectedIndexWithoutNotify(/* … */);
        if (x8 == 0) goto B76;
        if (x0 == 0) goto B76;
        UI.CustomIndexToggleGroup.SetSelectedIndexWithoutNotify(/* … */);
        if (x8 == 0) goto B76;
        if (x0 == 0) goto B76;
        UI.CustomIndexToggleGroup.SetSelectedIndexWithoutNotify(/* … */);
        if (x0 == 0) goto B76;
        UIPartsCheckBox.set_OnPointerClickAction(/* … */);
        if (x8 == 0) goto B76;

    B17:
        // cmp x25, x8
        if (ArmCondition.GE) goto B30;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B76;
        UnresolvedCall();
        CharacterUtility.FilterTypeToUnitType(/* … */);
        if (x8 == 0) goto B76;
        // cmp x25, x9
        if (ArmCondition.HS) goto B74;
        if (x0 == 0) goto B76;
        UIPartsCheckBox.set_OnPointerClickAction(/* … */);
        CharacterUtility.GetUnitCharacters(/* … */);
        if (x8 == 0) goto B76;
        // cmp x25, x9
        if (ArmCondition.HS) goto B74;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B76;
        UIPartsCheckBox.set_Check(/* … */);
        if (x8 == 0) goto B76;
        // cmp x25, x9
        if (ArmCondition.HS) goto B74;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B76;
        UIPartsCheckBox.set_OnPointerClickAction(/* … */);
        if (x8 != 0) goto B17;

    B76:
        UnresolvedCall();

    B30:
        if (x8 == 0) goto B76;
        goto B33;

    B32:
        if (x8 == 0) goto B76;

    B33:
        // cmp w26, w9
        if (ArmCondition.GE) goto B77;
        if (x0 == 0) goto B76;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B76;
        // cmp w8, #1
        if (ArmCondition.LT) goto B32;

    B38:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B76;
        UnresolvedCall();
        // cmp x28, x8
        if (ArmCondition.HS) goto B74;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B76;
        UnresolvedCall();
        if (x8 == 0) goto B76;
        if (x0 == 0) goto B76;
        UIPartsCharacterIconAndCheckBox.set_OnPointerClickAction(/* … */);
        if (x8 == 0) goto B76;
        if (x2 == 0) goto B76;
        if (x0 == 0) goto B76;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x23 == 0) goto B76;
        if (x8 == 0) goto B76;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B76;
        UIPartsCharacterIconAndCheckBox.set_Check(/* … */);
        if (x8 == 0) goto B76;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B76;
        UIPartsCharacterIconAndCheckBox.set_OnPointerClickAction(/* … */);
        // cmp x28, x8
        if (ArmCondition.LT) goto B38;
        goto B32;

    B77:
        CardListFilterDialog.SetRarityFilterType(/* … */);
        CardListFilterDialog.SetupSkillFilterType(/* … */);
        CardListFilterDialog.SetupFilterCostume(/* … */);
        if (w8 != 0) goto B79;
        UnresolvedCall();

    B79:
        if (x1 != 0) goto B81;
        if (w9 != 0) goto B80;
        UnresolvedCall();

    B80:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B81:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B84;
        if (x1 == 0) goto B85;

    B83:
        System.Linq.Enumerable.All<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 != 0) goto B68;
        goto B76;

    B84:
        UnresolvedCall();
        if (x1 != 0) goto B83;

    B85:
        if (w9 != 0) goto B86;
        UnresolvedCall();

    B86:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.All<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B76;

    B68:
        UIPartsCheckBox.set_Check(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B76;
        UIPartsCheckBox.set_OnPointerClickAction(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B76;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B76;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B76;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B76;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B76;
        UnresolvedCall();
        CallIndirect(x9);
        return;

    B74:
        UnresolvedCall();
    }

    public CardListFilterSortSettingData get_SettingResult()
    {
        return Result();
    }

}
