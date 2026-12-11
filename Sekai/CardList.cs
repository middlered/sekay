// Sekai.CardList
namespace Sekai;

class CardList
{
    static CardList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        EnumUtility.GetValues<__Il2CppFullySharedGenericStructType>(/* … */);
        TailCall(Unresolved);
    }

    public CardList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    protected virtual void ApplyExtraFilterToSortResult(CardListFilterSortSettingData result)
    {
        return;
    }

    public void BackupScrollPosition()
    {
        if (x0 == 0) goto B2;
        UI.ListView.GetContentPosition(/* … */);
        return;

    B2:
        UnresolvedCall();
    }

    protected void FilterImageChange()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B5;
        if (x0 == 0) goto B21;
        _ = CardListFilterDialog.ViewData.IsFixedUnitType;
        if (w0 == 0) goto B17;

    B5:
        if (w8 != 0) goto B17;
        if (w8 != 0) goto B17;
        if (w8 != 0) goto B17;
        if (w8 != 0) goto B17;
        CallIndirect(x9);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B17;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B17;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B17;
        // cmp w8, #1
        if (ArmCondition.NE) goto B20;
        if (x20 == 0) goto B21;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        EnumUtility.GetValues<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x0 == 0) goto B21;
        // cmp w8, w9
        goto B18;

    B17:

    B18:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B21;
        TailCall(Sekai.UIPartsFilterButton.Setup);

    B20:
        goto B18;

    B21:
        UnresolvedCall();
    }

    protected CardList.FilterCostumeType[] GetFilterCostumeTypes()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();

    B7:
        if ((w8 & (1UL << 0)) == 0) goto B8;
        return Result();

    B8:
        if (w8 == 0) goto B10;
        TailCall(Sekai.EnumUtility.GetValues<__Il2CppFullySharedGenericStructType>);

    B10:
        UnresolvedCall();
        TailCall(Sekai.EnumUtility.GetValues<__Il2CppFullySharedGenericStructType>);
    }

    protected virtual List<CardList.CellData> GetFilteredCellDataList(CardList.CellData[] cellDatas)
    {
        // Generated implementations: 2, 980 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B11;
        UnresolvedCall();
        CardList.GetFilteredEpisodeStates(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();

    B13:
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B10;

    B14:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        EnumUtility.GetValues<__Il2CppFullySharedGenericStructType>(/* … */);

    B10:
        UnresolvedCall();
        // cmp w8, #0
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B11:
        UnresolvedCall();
    }

    protected CardList.CellData.EpisodeState[] GetFilteredEpisodeStates()
    {
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B24:
        // cmp w8, #3
        if (ArmCondition.GT) goto B30;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B4;
        // cmp w8, #3
        if (ArmCondition.NE) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B23;
        if (w8 == 0) goto B22;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B22;
        return Result();

    B30:
        // cmp w8, #5
        if (ArmCondition.EQ) goto B7;
        // cmp w8, #4
        if (ArmCondition.NE) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B23;
        if (w8 == 0) goto B22;
        return Result();

    B10:
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 != 0) goto B38;
        UnresolvedCall();

    B38:
        System.Enum.GetValues(/* … */);
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
        if (x0 == 0) goto B23;
        if (w8 == 0) goto B22;
        return Result();

    B7:
        UnresolvedCall();
        if (x0 == 0) goto B23;
        if (w8 == 0) goto B22;
        return Result();

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
    }

    protected List<CardList.CellData> GetSortListOrderBy(List<CardList.CellData> sortList)
    {
        // Generated implementations: 13, 948 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B139;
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

    B139:
        // cmp w8, #4
        if (ArmCondition.GT) goto B143;
        // cmp w8, #1
        if (ArmCondition.LE) goto B97;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B167;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B115;
        // cmp w8, #4
        if (ArmCondition.NE) goto B16;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x20 != 0) goto B122;
        if (w9 != 0) goto B95;
        UnresolvedCall();

    B95:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B121;

    B143:
        // cmp w8, #6
        if (ArmCondition.LE) goto B147;
        // cmp w8, #7
        if (ArmCondition.EQ) goto B54;
        // cmp w8, #8
        if (ArmCondition.EQ) goto B123;
        // cmp w8, #9
        if (ArmCondition.NE) goto B16;
        if (w8 != 0) goto B101;
        UnresolvedCall();

    B101:
        if (x20 != 0) goto B122;
        if (w9 != 0) goto B104;
        UnresolvedCall();

    B104:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B121;

    B97:
        if (w8 == 0) goto B155;
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;
        if (w8 != 0) goto B146;
        UnresolvedCall();

    B146:
        if (x1 != 0) goto B174;
        if (w9 != 0) goto B112;
        UnresolvedCall();

    B112:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B173;

    B147:
        // cmp w8, #5
        if (ArmCondition.EQ) goto B161;
        // cmp w8, #6
        if (ArmCondition.NE) goto B16;
        if (w8 != 0) goto B151;
        UnresolvedCall();

    B151:
        if (x1 != 0) goto B135;
        if (w9 != 0) goto B154;
        UnresolvedCall();

    B154:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B134;

    B155:
        if (w8 != 0) goto B157;
        UnresolvedCall();

    B157:
        if (x1 != 0) goto B135;
        if (w9 != 0) goto B160;
        UnresolvedCall();

    B160:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B134;

    B161:
        if (w8 != 0) goto B163;
        UnresolvedCall();

    B163:
        if (x1 != 0) goto B174;
        if (w9 != 0) goto B166;
        UnresolvedCall();

    B166:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B173;

    B167:
        if (w8 != 0) goto B169;
        UnresolvedCall();

    B169:
        if (x1 != 0) goto B174;
        if (w9 != 0) goto B172;
        UnresolvedCall();

    B172:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B173:
        UnresolvedCall();

    B174:
        goto B182;

    B54:
        if (w8 != 0) goto B176;
        UnresolvedCall();

    B176:
        CardUtility.SortSkillEffectOrderBy(/* … */);
        if (w8 != 0) goto B67;
        goto B59;

    B115:
        if (w8 != 0) goto B117;
        UnresolvedCall();

    B117:
        if (x20 != 0) goto B122;
        if (w9 != 0) goto B120;
        UnresolvedCall();

    B120:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B121:
        UnresolvedCall();

    B122:
        goto B180;

    B123:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x20 != 0) goto B179;
        if (w9 != 0) goto B178;
        UnresolvedCall();

    B178:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B179:

    B180:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B67;
        goto B59;

    B16:
        if (w8 != 0) goto B133;
        UnresolvedCall();

    B133:
        if (x1 != 0) goto B135;
        if (w9 != 0) goto B45;
        UnresolvedCall();

    B45:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B134:
        UnresolvedCall();

    B135:

    B182:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B67;

    B59:
        UnresolvedCall();

    B67:
        if (x20 != 0) goto B73;
        if (w9 != 0) goto B72;
        UnresolvedCall();

    B72:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B73:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B76;
        if (x20 != 0) goto B80;
        goto B77;

    B76:
        UnresolvedCall();
        if (x20 != 0) goto B80;

    B77:
        if (w9 != 0) goto B79;
        UnresolvedCall();

    B79:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B80:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B83;
        if (x20 != 0) goto B87;
        goto B84;

    B83:
        UnresolvedCall();
        if (x20 != 0) goto B87;

    B84:
        if (w9 != 0) goto B86;
        UnresolvedCall();

    B86:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B87:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);
    }

    protected List<CardList.CellData> GetSortListOrderByDescending(List<CardList.CellData> sortList)
    {
        // Generated implementations: 13, 948 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B139;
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

    B139:
        // cmp w8, #4
        if (ArmCondition.GT) goto B143;
        // cmp w8, #1
        if (ArmCondition.LE) goto B97;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B167;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B115;
        // cmp w8, #4
        if (ArmCondition.NE) goto B16;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x20 != 0) goto B122;
        if (w9 != 0) goto B95;
        UnresolvedCall();

    B95:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B121;

    B143:
        // cmp w8, #6
        if (ArmCondition.LE) goto B147;
        // cmp w8, #7
        if (ArmCondition.EQ) goto B54;
        // cmp w8, #8
        if (ArmCondition.EQ) goto B123;
        // cmp w8, #9
        if (ArmCondition.NE) goto B16;
        if (w8 != 0) goto B101;
        UnresolvedCall();

    B101:
        if (x20 != 0) goto B122;
        if (w9 != 0) goto B104;
        UnresolvedCall();

    B104:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B121;

    B97:
        if (w8 == 0) goto B155;
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;
        if (w8 != 0) goto B146;
        UnresolvedCall();

    B146:
        if (x1 != 0) goto B174;
        if (w9 != 0) goto B112;
        UnresolvedCall();

    B112:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B173;

    B147:
        // cmp w8, #5
        if (ArmCondition.EQ) goto B161;
        // cmp w8, #6
        if (ArmCondition.NE) goto B16;
        if (w8 != 0) goto B151;
        UnresolvedCall();

    B151:
        if (x1 != 0) goto B135;
        if (w9 != 0) goto B154;
        UnresolvedCall();

    B154:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B134;

    B155:
        if (w8 != 0) goto B157;
        UnresolvedCall();

    B157:
        if (x1 != 0) goto B135;
        if (w9 != 0) goto B160;
        UnresolvedCall();

    B160:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B134;

    B161:
        if (w8 != 0) goto B163;
        UnresolvedCall();

    B163:
        if (x1 != 0) goto B174;
        if (w9 != 0) goto B166;
        UnresolvedCall();

    B166:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B173;

    B167:
        if (w8 != 0) goto B169;
        UnresolvedCall();

    B169:
        if (x1 != 0) goto B174;
        if (w9 != 0) goto B172;
        UnresolvedCall();

    B172:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B173:
        UnresolvedCall();

    B174:
        goto B182;

    B54:
        if (w8 != 0) goto B176;
        UnresolvedCall();

    B176:
        CardUtility.SortSkillEffectOrderByDescending(/* … */);
        if (w8 != 0) goto B67;
        goto B59;

    B115:
        if (w8 != 0) goto B117;
        UnresolvedCall();

    B117:
        if (x20 != 0) goto B122;
        if (w9 != 0) goto B120;
        UnresolvedCall();

    B120:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B121:
        UnresolvedCall();

    B122:
        goto B180;

    B123:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x20 != 0) goto B179;
        if (w9 != 0) goto B178;
        UnresolvedCall();

    B178:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B179:

    B180:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B67;
        goto B59;

    B16:
        if (w8 != 0) goto B133;
        UnresolvedCall();

    B133:
        if (x1 != 0) goto B135;
        if (w9 != 0) goto B45;
        UnresolvedCall();

    B45:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B134:
        UnresolvedCall();

    B135:

    B182:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B67;

    B59:
        UnresolvedCall();

    B67:
        if (x20 != 0) goto B73;
        if (w9 != 0) goto B72;
        UnresolvedCall();

    B72:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B73:
        System.Linq.Enumerable.ThenByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B76;
        if (x20 != 0) goto B80;
        goto B77;

    B76:
        UnresolvedCall();
        if (x20 != 0) goto B80;

    B77:
        if (w9 != 0) goto B79;
        UnresolvedCall();

    B79:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B80:
        System.Linq.Enumerable.ThenByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B83;
        if (x20 != 0) goto B87;
        goto B84;

    B83:
        UnresolvedCall();
        if (x20 != 0) goto B87;

    B84:
        if (w9 != 0) goto B86;
        UnresolvedCall();

    B86:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B87:
        System.Linq.Enumerable.ThenByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);
    }

    protected CardRarityFilterType[] GetUnCheckedFilterRarityTypes()
    {
        return Result();
    }

    protected SkillFilterType[] GetUnCheckedFilterSkillTypes()
    {
        return Result();
    }

    public void Initialize(CardList.CellData[] data, CardList.FilterUnit unit, CardList.FilterAttribute attribute, CardList.FilterEpisode episode, CardList.FilterAnotherCutIn anotherCutIn, CardRarityFilterType[] rarity, SkillFilterType[] skills, CardList.SortKey key, SortOrderBy sortOrderBy, int[] characterIds, CardList.FilterCostumeType[] costumes, bool isUseFilterCostume = false, CardListFilterDialog.ViewData filterDialogViewData, Nullable<int> supportDeckCharacterId, CardList.FilterMemorial memorial = (CardList.FilterMemorial)0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B70;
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

    B70:
        UnresolvedCall();
        if (x25 == 0) goto B6;
        UnresolvedCall();
        if (x24 == 0) goto B12;

    B4:
        UnresolvedCall();
        if (x1 != 0) goto B21;
        goto B18;

    B6:
        if (x8 == 0) goto B54;
        if ((w8 & (1UL << 0)) == 0) goto B55;

    B8:
        if (w8 == 0) goto B56;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        if (x24 != 0) goto B4;

    B12:
        if (x8 == 0) goto B58;
        if ((w8 & (1UL << 0)) == 0) goto B59;

    B14:
        if (w8 == 0) goto B60;

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        if (x1 != 0) goto B21;

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        EnumUtility.GetValues<__Il2CppFullySharedGenericStructType>(/* … */);

    B21:
        UnresolvedCall();
        if (x1 == 0) goto B47;
        UnresolvedCall();
        if (x19 == 0) goto B53;

    B72:
        UnresolvedCall();
        CardList.NormalizeSortKey(/* … */);
        // cmp w0, #6
        if (ArmCondition.NE) goto B25;
        _ = EventUtility.ExistsDisplayableEvent;
        // cmp w0, #0

    B25:
        CardList.SetupSort(/* … */);
        if (x8 != 0) goto B27;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B27:
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();
        UnresolvedCall();

    B29:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B66;
        UIPartsSortOrder.Setup(/* … */);
        CardList.UpdateCellDataList(/* … */);
        if (x0 == 0) goto B66;
        UIPartsMasterLevel.SetupTween(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B66;
        UnresolvedCall();
        if (x21 != 0) goto B34;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B34:
        if (x20 == 0) goto B66;
        UnresolvedCall();
        if (x8 == 0) goto B66;
        if (x0 == 0) goto B66;
        UI.ListView.CreateViewItem(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();

    B39:
        if (x20 == 0) goto B66;
        UI.ListView.SetContentPosition(/* … */);
        // fcmp s0, #0.0
        if (ArmCondition.NE) goto B42;
        // fcmp s1, #0.0
        if (ArmCondition.EQ) goto B73;

    B42:
        if (x0 == 0) goto B66;
        UI.ListView.SetContentPosition(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B45;
        UnresolvedCall();

    B45:

    B73:
        TailJumpIndirect(x2);

    B47:
        if (x8 == 0) goto B62;
        if ((w8 & (1UL << 0)) == 0) goto B63;

    B49:
        if (w8 == 0) goto B64;

    B50:
        if ((w8 & (1UL << 0)) != 0) goto B74;

    B51:
        UnresolvedCall();

    B74:
        UnresolvedCall();
        if (x19 != 0) goto B72;

    B53:
        UnresolvedCall();
        CallConstructor<CardListFilterDialog.ViewData>(/* … */);
        goto B72;

    B54:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B55:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B56:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B58:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B59:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B60:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B62:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B49;

    B63:
        UnresolvedCall();
        if (w8 != 0) goto B50;

    B64:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B51;
        goto B74;

    B66:
        UnresolvedCall();
    }

    public UniTask InitializeAsync(CardList.CellData[] data, CardList.FilterUnit unit, CardList.FilterAttribute attribute, CardList.FilterEpisode episode, CardList.FilterAnotherCutIn anotherCutIn, CardRarityFilterType[] rarities, SkillFilterType[] skills, CardList.SortKey key, SortOrderBy sortOrderBy, int[] characterIds, int frameCount, CancellationToken ctx, CardList.FilterCostumeType[] costumes, bool isUseFilterCostume = false, CardList.FilterMemorial memorial = (CardList.FilterMemorial)0)
    {
        // Async MoveNext: 2436 bytes, 149 blocks, 62 conditional branches.
        // Async call: Sekai.CardList.NormalizeSortKey x2
        // Async call: Sekai.CardList.SetupSort x1
        // Async call: Sekai.CardList.UpdateCellDataList x1
        // Async call: Sekai.CardListFilterDialog.ViewData..ctor x1
        // Async call: Sekai.EnumUtility.GetValues<__Il2CppFullySharedGenericStructType> x1
        // Async call: Sekai.EventUtility.get_CheckPlayableInSession x1
        // Async call: Sekai.UI.ListView.CreateViewItemAsync x1
        // Async call: Sekai.UI.ListView.SetContentPosition x2
        // Async call: Sekai.UIPartsMasterLevel.SetupTween x1
        // Async call: Sekai.UIPartsSortOrder.Setup x1
        // Async call: System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 2, 2448 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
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
        return Result();
    }

    public static bool IsAllFilterIllustVariants(CardList.FilterIllustVariant[] variants)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x8 == 0) goto B8;
        // cmp w9, w8
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    protected bool IsCostumeFilteringTarget(int cardId, CardList.FilterCostumeType[] targetCostumeTypes)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.CardUtility.IsCostumeFilteringTarget);

    B6:
        return Result();
    }

    protected virtual bool IsMatchFilterExtra(CardList.CellData d)
    {
        return Result();
    }

    protected bool IsMatchFilterMemorial(CardList.CellData d)
    {
        // cmp w8, #2
        if (ArmCondition.EQ) goto B6;
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        if (x1 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        return Result();

    B6:
        if (x1 == 0) goto B10;
        if (x8 == 0) goto B10;
        CardMemorialUtility.GetCurrentDisplayState(/* … */);
        // cmp w0, #4
        return Result();

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    private bool IsMatchFilterUnitType(CardList.CellData data)
    {
        if (w8 == 0) goto B21;
        if (x0 == 0) goto B23;
        _ = CardListFilterDialog.ViewData.IsFixedUnitType;
        if (w0 == 0) goto B7;
        if (x20 == 0) goto B23;
        _ = CardList.CellData.Unit;
        if (x0 == 0) goto B23;
        // cmp w9, w8
        if (ArmCondition.NE) goto B8;
        goto B21;

    B7:
        if (x0 == 0) goto B23;

    B8:
        _ = CardListFilterDialog.ViewData.IsFixedUnitType;
        if ((w0 & (1UL << 0)) != 0) goto B11;
        if (x20 == 0) goto B23;
        _ = CardList.CellData.Unit;
        // cmp w8, w0
        if (ArmCondition.EQ) goto B21;

    B11:
        if (x0 == 0) goto B23;
        _ = CardListFilterDialog.ViewData.IsFixedUnitType;
        if (w0 == 0) goto B17;
        if (x20 == 0) goto B23;
        _ = CardList.CellData.SubUnit;
        if (x0 == 0) goto B23;
        // cmp w9, w8
        if (ArmCondition.EQ) goto B21;
        goto B18;

    B17:
        if (x0 == 0) goto B23;

    B18:
        _ = CardListFilterDialog.ViewData.IsFixedUnitType;
        if ((w0 & (1UL << 0)) != 0) goto B22;
        if (x20 == 0) goto B23;
        _ = CardList.CellData.SubUnit;
        // cmp w8, w0
        if (ArmCondition.NE) goto B22;

    B21:
        return Result();

    B22:
        return Result();

    B23:
        UnresolvedCall();
    }

    public static CardList.FilterIllustVariant[] NormalizeFilterIllustVariants(CardList.FilterIllustVariant[] variants)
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B28;
        if (x20 == 0) goto B21;
        goto B7;

    B6:
        // cmp x24, x8
        if (ArmCondition.GE) goto B28;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        System.Type.GetTypeFromHandle(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B12;
        System.Enum.IsDefined(/* … */);
        if (w0 == 0) goto B6;
        goto B13;

    B12:
        UnresolvedCall();
        System.Enum.IsDefined(/* … */);
        if (w0 == 0) goto B6;

    B13:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        goto B6;

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x0 == 0) goto B31;
        System.Array.Clone(/* … */);
        if (x0 == 0) goto B30;
        UnresolvedCall();
        if (x0 != 0) goto B30;
        UnresolvedCall();

    B21:

    B22:
        if (w9 != 0) goto B24;
        UnresolvedCall();

    B24:
        System.Type.GetTypeFromHandle(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        System.Enum.IsDefined(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B31;
        // cmp x24, x8
        if (ArmCondition.LT) goto B22;

    B28:
        if (x20 == 0) goto B31;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);

    B30:
        return Result();

    B31:
        UnresolvedCall();
    }

    private CardList.SortKey NormalizeSortKey(CardList.SortKey key)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        if (x0 == 0) goto B4;
        System.Array.IndexOf<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 31)) != 0) goto B5;

    B4:
        return Result();

    B5:
        CallIndirect(x9);
        System.Array.IndexOf<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 31)) != 0) goto B7;
        CallIndirect(x9);
        return Result();

    B7:
        if (x8 == 0) goto B4;
        if (w8 == 0) goto B10;
        return Result();

    B10:
        UnresolvedCall();
    }

    protected virtual bool NothingMessage()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B19;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;

    B6:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B12;
        if (x0 == 0) goto B17;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x0 == 0) goto B17;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B17;
        UnityEngine.Behaviour.set_enabled(/* … */);
        return Result();

    B12:
        if (x0 == 0) goto B17;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B17;
        UnityEngine.Behaviour.set_enabled(/* … */);

    B19:
        return Result();

    B17:
        UnresolvedCall();
    }

    protected virtual void OnClickFilter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = ScreenManager.Instance;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B20;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        // cmp x0, #0
        if (ArmCondition.GT) goto B18;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        TimeUtility.GetCurrentTimestamp(/* … */);

    B18:
        if (x20 == 0) goto B20;
        CardListFilterDialog.Setup(/* … */);
        CallIndirect(x9);
        TailCall(Unresolved);

    B20:
        UnresolvedCall();
    }

    private void OnClickSortOrderBy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B5;
        // cmp w20, #1
        if (ArmCondition.NE) goto B7;
        goto B6;

    B5:

    B6:

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B16;
        UIPartsSortOrder.Setup(/* … */);
        CardList.UpdateCellDataList(/* … */);
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        UI.ListView.CreateViewItem(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x19 == 0) goto B16;
        TailCall(Sekai.UI.ListView.SetContentPosition);

    B16:
        UnresolvedCall();
    }

    protected virtual void OnCreateCell(ListViewItem item, int listIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
        // cmp w10, w9
        if (ArmCondition.LO) goto B12;
        // cmp x8, x1
        if (ArmCondition.NE) goto B12;
        if (x0 == 0) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        CallIndirect(x9);
        if (w9 == 0) goto B15;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;

    B8:
        return;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B10:
        UI.CardListCell.SetReferenceTween(/* … */);
        return;

    B12:
        UnresolvedCall();

    B11:
        UnresolvedCall();
    }

    protected virtual void OnFilterOK()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B79;
        if (x9 == 0) goto B84;

    B82:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B86;
        if (ArmCondition.NE) goto B82;

    B84:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B87;
        goto B79;

    B86:
        CallIndirect(x8);
        if (x0 == 0) goto B79;

    B87:
        if (x20 == 0) goto B79;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B10;
        goto B79;

    B9:
        CallIndirect(x8);
        if (x0 == 0) goto B79;

    B10:
        if (x20 == 0) goto B79;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B18;
        goto B79;

    B17:
        CallIndirect(x8);
        if (x0 == 0) goto B79;

    B18:
        if (x20 == 0) goto B79;
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B26;
        goto B79;

    B25:
        CallIndirect(x8);
        if (x0 == 0) goto B79;

    B26:
        if (x20 == 0) goto B79;
        if (x9 == 0) goto B31;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B34;
        goto B79;

    B33:
        CallIndirect(x8);
        if (x0 == 0) goto B79;

    B34:
        if (x20 == 0) goto B79;
        if (x9 == 0) goto B39;

    B37:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B41;
        if (ArmCondition.NE) goto B37;

    B39:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B42;
        goto B79;

    B41:
        CallIndirect(x8);
        if (x0 == 0) goto B79;

    B42:
        UnresolvedCall();
        if (x20 == 0) goto B79;
        if (x9 == 0) goto B47;

    B45:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B49;
        if (ArmCondition.NE) goto B45;

    B47:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B50;
        goto B79;

    B49:
        CallIndirect(x8);
        if (x0 == 0) goto B79;

    B50:
        UnresolvedCall();
        if (x20 == 0) goto B79;
        if (x9 == 0) goto B55;

    B53:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B57;
        if (ArmCondition.NE) goto B53;

    B55:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B58;
        goto B79;

    B57:
        CallIndirect(x8);
        if (x0 == 0) goto B79;

    B58:
        UnresolvedCall();
        if (x20 == 0) goto B79;
        if (x9 == 0) goto B63;

    B61:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B65;
        if (ArmCondition.NE) goto B61;

    B63:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B66;
        goto B79;

    B65:
        CallIndirect(x8);
        if (x0 == 0) goto B79;

    B66:
        UnresolvedCall();
        CardList.SetupSort(/* … */);
        CardList.UpdateCellDataList(/* … */);
        if (x8 == 0) goto B79;
        if (x0 == 0) goto B79;
        UI.ListView.CreateViewItem(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B70;
        UnresolvedCall();

    B70:
        if (x20 == 0) goto B79;
        UI.ListView.SetContentPosition(/* … */);
        CallIndirect(x9);
        if (x20 == 0) goto B79;
        if (x9 == 0) goto B76;

    B74:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B77;
        if (ArmCondition.NE) goto B74;

    B76:
        UnresolvedCall();
        goto B78;

    B77:

    B78:
        CallIndirect(x8);
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);

    B79:
        UnresolvedCall();
    }

    private void OnInstantiate(ListViewItem item)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        // cmp w10, w9
        if (ArmCondition.LO) goto B6;
        // cmp x9, x1
        if (ArmCondition.NE) goto B6;
        TailJumpIndirect(x2);

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
    }

    protected virtual void OnSetupFilterDialog(CardListFilterDialog dialog)
    {
        return;
    }

    protected virtual void OnSortCallBack(CardList.SortKey sortKey)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CardList.UpdateCellDataList(/* … */);
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        UI.ListView.CreateViewItem(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x20 == 0) goto B9;
        UI.ListView.SetContentPosition(/* … */);
        CallIndirect(x9);
        if (x8 == 0) goto B9;
        CallIndirect(x9);
        if (x8 == 0) goto B9;
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);

    B9:
        UnresolvedCall();
    }

    public void ResetBackupScrollPosition()
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        return;
    }

    public void ResetListViewContentPosition()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B4;
        TailCall(Sekai.UI.ListView.SetContentPosition);

    B4:
        UnresolvedCall();
    }

    public void SetMemorializationPublishBaseTime(long baseTime)
    {
        return;
    }

    public void SetSortFilterEnabled(bool isEnabled)
    {
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (w8 == 0) goto B12;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B13;

    B3:
        if (w8 == 0) goto B15;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B16;

    B5:
        if (w8 == 0) goto B18;

    B6:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B19;

    B7:
        if (x20 == 0) goto B20;
        if (x0 == 0) goto B20;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        if (x0 == 0) goto B20;
        TailCall(Sekai.UI.CustomDropdown.SetDisabledLook);

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B13:
        if (x0 == 0) goto B20;
        UIPartsFilterButton.SetEnabled(/* … */);
        if (w8 != 0) goto B4;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B16:
        if (x0 == 0) goto B20;
        UIPartsSortOrder.SetEnabled(/* … */);
        if (w8 != 0) goto B6;

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    private void SetupSort(CardList.SortKey key)
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();

    B10:
        CardList.NormalizeSortKey(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallIndirect(x9);
        if (x22 == 0) goto B6;
        CardListSortDropdown.Setup(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    protected virtual List<CardList.CellData> SortCellDataList(List<CardList.CellData> sortList)
    {
        if (w8 == 0) goto B2;
        TailCall(Sekai.CardList.GetSortListOrderByDescending);

    B2:
        TailCall(Sekai.CardList.GetSortListOrderBy);
    }

    public void UpdateCellDataList()
    {
        // Generated implementations: 1, 24 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B43:
        // cmp w8, #5
        if (ArmCondition.GT) goto B47;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B5;
        // cmp w8, #4
        if (ArmCondition.EQ) goto B6;
        // cmp w8, #5
        goto B4;

    B47:
        // cmp w8, #6
        if (ArmCondition.EQ) goto B70;
        // cmp w8, #7
        if (ArmCondition.EQ) goto B4;
        // cmp w8, #8
        if (ArmCondition.NE) goto B4;
        if (x1 == 0) goto B82;
        goto B52;

    B29:
        if (x1 == 0) goto B82;

    B52:
        // cmp w20, w8
        if (ArmCondition.GE) goto B13;
        if (x8 == 0) goto B82;
        if (x8 == 0) goto B82;
        if (x0 == 0) goto B82;
        _ = CardMemorializationViewData.IsDisplayStateOutdated;
        if (w0 == 0) goto B68;
        if (x8 == 0) goto B82;
        // cmp w20, w9
        if (ArmCondition.HS) goto B41;
        if (x8 == 0) goto B82;
        if (x0 == 0) goto B82;
        CardViewDataBase.RefreshMemorialization(/* … */);

    B68:
        if ((w8 & (1UL << 0)) != 0) goto B55;
        UnresolvedCall();

    B55:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B29;
        if (x8 == 0) goto B82;
        // cmp w20, w9
        if (ArmCondition.HS) goto B41;
        if (x8 == 0) goto B82;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x24 == 0) goto B82;
        WorldBloomChapterUtility.GetTotalSupportDeckBonus(/* … */);
        goto B29;

    B4:
        goto B7;

    B5:
        goto B7;

    B70:
        goto B7;

    B6:

    B7:
        if (x1 == 0) goto B82;
        goto B74;

    B72:
        CardViewDataBase.RefreshMemorialization(/* … */);

    B73:
        if (x1 == 0) goto B82;

    B74:
        // cmp w21, w8
        if (ArmCondition.GE) goto B13;
        if (x8 == 0) goto B82;
        if (x8 == 0) goto B82;
        if (x0 == 0) goto B82;
        _ = CardMemorializationViewData.IsDisplayStateOutdated;
        if (w0 == 0) goto B73;
        if (x8 == 0) goto B82;
        // cmp w21, w9
        if (ArmCondition.HS) goto B41;
        if (x8 == 0) goto B82;
        if (x0 != 0) goto B72;

    B82:
        UnresolvedCall();

    B13:
        CallIndirect(x9);
        CallIndirect(x9);
        if (x21 == 0) goto B82;
        UnresolvedCall();
        if (w0 == 0) goto B21;
        // cmp w2, #1
        if (ArmCondition.LT) goto B17;
        System.Array.Clear(/* … */);

    B17:
        if (w8 == 0) goto B22;

    B18:
        if (x22 == 0) goto B23;

    B83:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x21 != 0) goto B26;
        goto B82;

    B21:
        if (w8 != 0) goto B18;

    B22:
        UnresolvedCall();
        if (x22 != 0) goto B83;

    B23:
        if (w9 != 0) goto B85;
        UnresolvedCall();

    B85:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B82;

    B26:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        CardList.FilterImageChange(/* … */);
        return;

    B41:
        UnresolvedCall();
    }

    public void UpdateDialogSetting(CardList.FilterUnit unit, CardList.FilterAttribute attribute, CardList.FilterEpisode episode, CardList.FilterAnotherCutIn anotherCutIn, CardRarityFilterType[] rarities, SkillFilterType[] skills, CardList.SortKey key, int[] characterIds, CardList.FilterCostumeType[] costumes, CardList.FilterMemorial memorial = (CardList.FilterMemorial)0)
    {
        if ((w8 & (1UL << 0)) == 0) goto B46;
        if (x24 == 0) goto B5;

    B2:
        UnresolvedCall();
        if (x23 != 0) goto B43;
        goto B11;

    B46:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x24 != 0) goto B2;

    B5:
        if (x8 == 0) goto B31;
        if ((w8 & (1UL << 0)) == 0) goto B32;

    B7:
        if (w8 == 0) goto B33;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        if (x23 != 0) goto B43;

    B11:
        if (x8 == 0) goto B35;
        if ((w8 & (1UL << 0)) == 0) goto B36;

    B13:
        if (w8 == 0) goto B37;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:

    B43:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B23;
        if (x1 != 0) goto B48;
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        EnumUtility.GetValues<__Il2CppFullySharedGenericStructType>(/* … */);

    B48:
        UnresolvedCall();

    B23:
        if (x20 != 0) goto B30;
        if (x8 == 0) goto B39;
        if ((w8 & (1UL << 0)) == 0) goto B40;

    B26:
        if (w8 == 0) goto B41;

    B27:
        if ((w8 & (1UL << 0)) != 0) goto B29;

    B28:
        UnresolvedCall();

    B29:

    B30:
        TailCall(Unresolved);

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B32:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B33:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B35:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B36:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B37:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B39:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B26;

    B40:
        UnresolvedCall();
        if (w8 != 0) goto B27;

    B41:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B28;
        goto B29;
    }

    public void UpdateListView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.ListView.CreateViewItem);

    B5:
        UnresolvedCall();
    }

    private void UpdateSortOrderByDisplay()
    {
        // Generated implementations: 1, 76 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B4;
        TailCall(Sekai.UIPartsSortOrder.Setup);

    B4:
        UnresolvedCall();
    }

    protected virtual CardList.SortKey[] get_AllowedSortKeys()
    {
        return Result();
    }

    public List<CardThumbnailViewDataBase> get_CellDataList()
    {
        return Result();
    }

    protected virtual CardList.SortKey get_DefaultSortKey()
    {
        return Result();
    }

    protected virtual DialogType get_FilterDialogType()
    {
        return Result();
    }

    public static int get_FilterIllustVariantCount()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    protected virtual bool get_IsExtraFiltered()
    {
        return Result();
    }

}
