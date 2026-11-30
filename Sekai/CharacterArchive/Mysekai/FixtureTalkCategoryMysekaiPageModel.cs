// Sekai.CharacterArchive.Mysekai.FixtureTalkCategoryMysekaiPageModel
namespace Sekai.CharacterArchive.Mysekai;

class FixtureTalkCategoryMysekaiPageModel
{
    public FixtureTalkCategoryMysekaiPageModel(int pageCharacterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        UnresolvedCall();
        CharacterArchive.Mysekai.FixtureTalkCategoryMysekaiPageSortFilterData.LoadFromStorage(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        if (x8 == 0) goto B12;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B11:
        CharacterArchive.Mysekai.FixtureTalkCategoryMysekaiPageModel.CreateSortFilterDisplayStatus(/* … */);
        UnresolvedCall();
        CharacterArchive.Mysekai.FixtureTalkCategoryMysekaiPageModel.CreateFilteredViewDataList(/* … */);
        CharacterArchive.Mysekai.FixtureTalkCategoryMysekaiPageModel.CreateSortedViewDataList(/* … */);
        UnresolvedCall();
        CharacterArchive.Mysekai.FixtureTalkCategoryMysekaiPageModel.GetPageCount(/* … */);
        CharacterArchive.Mysekai.FixtureTalkCategoryMysekaiPageModel.GetCellDataList(/* … */);
        UnresolvedCall();
        return Result();

    B12:
        UnresolvedCall();
    }

    private FixtureTalkCategoryMysekaiPageCellData[] CreateCellDataArray(IEnumerable<CharacterArchiveMysekaiCharacterTalkData> characterTalks, IReadOnlyDictionary<int, Character2DModel> character2DModels)
    {
        // Generated implementations: 2, 148 bytes total.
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
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B10;
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x21 != 0) goto B9;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B10:
        UnresolvedCall();
    }

    private IEnumerable<FixtureTalkCategoryMysekaiPageCellData> CreateFilteredViewDataList()
    {
        // Generated implementations: 2, 240 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        _ = MasterGameCharacter.SupportUnitType;
        // cmp w0, #1
        if (ArmCondition.NE) goto B5;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);

    B5:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>);

    B6:
        UnresolvedCall();
    }

    private SortFilterDisplayStatus CreateSortFilterDisplayStatus()
    {
        CallConstructor<CharacterArchive.SortFilterDisplayStatus>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B15;
        if (w9 == 0) goto B12;
        CharacterArchive.SortFilterDisplayStatus.SetEnabledFiler(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B7:
        UnresolvedCall();

    B8:
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B15;
        CharacterArchive.SortFilterDisplayStatus.SetSortOrder(/* … */);
        return Result();

    B12:
        if (x8 == 0) goto B15;
        // cmp w8, #0
        CharacterArchive.SortFilterDisplayStatus.SetEnabledFiler(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B7;
        goto B8;

    B15:
        UnresolvedCall();
    }

    private IReadOnlyList<FixtureTalkCategoryMysekaiPageCellData> CreateSortedViewDataList(IEnumerable<FixtureTalkCategoryMysekaiPageCellData> filteredCellDataList)
    {
        // Generated implementations: 4, 272 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x8 != 0) goto B6;
        goto B40;

    B4:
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
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B40;

    B6:
        if (x0 == 0) goto B40;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B40;
        // cmp w9, #1
        if (ArmCondition.NE) goto B12;
        if (w8 == 0) goto B15;
        if (x20 != 0) goto B19;
        goto B16;

    B12:
        if (w8 == 0) goto B22;
        if (x20 != 0) goto B26;
        goto B23;

    B15:
        UnresolvedCall();
        if (x20 != 0) goto B19;

    B16:
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B19:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B29;
        if (x20 != 0) goto B33;
        goto B30;

    B22:
        UnresolvedCall();
        if (x20 != 0) goto B26;

    B23:
        if (w9 != 0) goto B25;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B26:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B34;
        if (x20 != 0) goto B38;
        goto B35;

    B29:
        UnresolvedCall();
        if (x20 != 0) goto B33;

    B30:
        if (w9 != 0) goto B32;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B33:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        goto B39;

    B34:
        UnresolvedCall();
        if (x20 != 0) goto B38;

    B35:
        if (w9 != 0) goto B37;
        UnresolvedCall();

    B37:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B38:
        System.Linq.Enumerable.ThenByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);

    B39:
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B40:
        UnresolvedCall();
    }

    public FixtureTalkCategoryMysekaiPageCellData GetCellData(int pageIndex, int dataIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B18;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w19, w0
        if (ArmCondition.GE) goto B15;

    B8:
        if (x20 == 0) goto B18;
        if (x9 == 0) goto B13;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B11;

    B13:
        UnresolvedCall();
        goto B17;

    B14:
        CallIndirect(x8);
        // cmp w19, w0
        if (ArmCondition.LT) goto B8;

    B15:
        return Result();

    B16:

    B17:
        TailJumpIndirect(x3);

    B18:
        UnresolvedCall();
    }

    private IReadOnlyList<FixtureTalkCategoryMysekaiPageCellData> GetCellDataList(int pageIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B27;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, w8
        if (ArmCondition.GE) goto B15;

    B8:
        if (x21 == 0) goto B27;
        if (x9 == 0) goto B13;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B11;

    B13:
        UnresolvedCall();
        goto B17;

    B14:
        CallIndirect(x8);
        // cmp w0, w8
        if (ArmCondition.LT) goto B8;

    B15:
        goto B18;

    B16:

    B17:
        CallIndirect(x8);

    B18:
        if (x22 == 0) goto B27;
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, w20
        if (ArmCondition.GE) goto B26;

    B24:
        TailCall(Unresolved);

    B25:
        CallIndirect(x8);
        // cmp w0, w20
        if (ArmCondition.LT) goto B24;

    B26:
        System.Linq.Enumerable.Skip<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Take<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B27:
        UnresolvedCall();
    }

    private int GetPageCount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B16;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);
        if (w8 == 0) goto B12;
        if (w8 != 0) goto B15;
        goto B13;

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        // fcmp s1, s0
        // cmp w8, #0
        TailCall(System.Math.Max);

    B16:
        UnresolvedCall();
    }

    private bool IsMachUnitType(Character2DModel character2D)
    {
        if (x0 == 0) goto B13;
        _ = MasterGameCharacter.SupportUnitType;
        // cmp w0, #1
        if (ArmCondition.NE) goto B11;
        if (x20 == 0) goto B13;
        _ = Character2DModel.CharacterId;
        if (x8 == 0) goto B13;
        // cmp w0, w8
        if (ArmCondition.NE) goto B12;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B13;
        // cmp w20, w8
        return Result();

    B11:
        return Result();

    B12:
        return Result();

    B13:
        UnresolvedCall();
    }

    private bool IsMatchCharacterFilter(FixtureTalkCategoryMysekaiPageCellData cellData)
    {
        // Generated implementations: 4, 308 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B24;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B24;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B24;
        CharacterUtility.UncheckedCharacterIdsToCheckedCharacterIds(/* … */);
        if (x0 == 0) goto B24;
        // cmp w8, #1
        if (ArmCondition.NE) goto B19;
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B19;
        if (x19 == 0) goto B24;
        UnresolvedCall();
        goto B23;

    B19:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B24;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B22;

    B21:
        return Result();

    B22:
        UnresolvedCall();

    B23:
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B24:
        UnresolvedCall();
    }

    private bool IsMatchReadStateFilter(FixtureTalkCategoryMysekaiPageCellData cellData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x8 != 0) goto B6;
        goto B33;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B33;

    B6:
        if (x0 == 0) goto B33;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B33;
        if (w8 == 0) goto B28;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B13;
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        if (x20 == 0) goto B33;
        _ = CharacterArchive.Mysekai.FixtureTalkCategoryMysekaiPageCellData.IsAlreadyRead;
        return Result();

    B13:
        if (x20 == 0) goto B33;
        _ = CharacterArchive.Mysekai.FixtureTalkCategoryMysekaiPageCellData.IsAlreadyRead;
        return Result();

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B33;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B29;
        if ((w8 & (1UL << 0)) == 0) goto B30;

    B22:
        if (w8 == 0) goto B31;

    B23:
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        CP.LogUtility.LogError(/* … */);

    B28:
        return Result();

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B30:
        UnresolvedCall();
        if (w8 != 0) goto B23;

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B33:
        UnresolvedCall();
    }

    public void SaveSortFilterData()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.PersistentDataUtility.Save<__Il2CppFullySharedGenericType>);

    B3:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.PersistentDataUtility.Save<__Il2CppFullySharedGenericType>);
    }

    public void SetFilterData(CharacterArchiveMysekaiSortFilterData.ReadStatus readStatus, int[] unCheckedCharacterIds)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B15;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B15;
        if (w9 == 0) goto B12;
        goto B14;

    B12:
        if (x8 == 0) goto B15;
        // cmp w8, #0

    B14:
        CharacterArchive.SortFilterDisplayStatus.SetEnabledFiler(/* … */);
        CharacterArchive.Mysekai.FixtureTalkCategoryMysekaiPageModel.CreateFilteredViewDataList(/* … */);
        CharacterArchive.Mysekai.FixtureTalkCategoryMysekaiPageModel.CreateSortedViewDataList(/* … */);
        UnresolvedCall();
        CharacterArchive.Mysekai.FixtureTalkCategoryMysekaiPageModel.GetPageCount(/* … */);
        return;

    B15:
        UnresolvedCall();
    }

    public void SetSortOrder(SortOrderBy sortOrder)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B11;
        CharacterArchive.SortFilterDisplayStatus.SetSortOrder(/* … */);
        CharacterArchive.Mysekai.FixtureTalkCategoryMysekaiPageModel.CreateFilteredViewDataList(/* … */);
        CharacterArchive.Mysekai.FixtureTalkCategoryMysekaiPageModel.CreateSortedViewDataList(/* … */);
        UnresolvedCall();
        CharacterArchive.Mysekai.FixtureTalkCategoryMysekaiPageModel.GetPageCount(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    public void SetTalkDataList(IReadOnlyList<CharacterArchiveMysekaiCharacterTalkData> characterTalks, IReadOnlyDictionary<int, Character2DModel> character2Ds)
    {
        CharacterArchive.Mysekai.FixtureTalkCategoryMysekaiPageModel.CreateCellDataArray(/* … */);
        UnresolvedCall();
        CharacterArchive.Mysekai.FixtureTalkCategoryMysekaiPageModel.CreateFilteredViewDataList(/* … */);
        CharacterArchive.Mysekai.FixtureTalkCategoryMysekaiPageModel.CreateSortedViewDataList(/* … */);
        UnresolvedCall();
        CharacterArchive.Mysekai.FixtureTalkCategoryMysekaiPageModel.GetPageCount(/* … */);
        CharacterArchive.Mysekai.FixtureTalkCategoryMysekaiPageModel.GetCellDataList(/* … */);
        TailCall(Unresolved);
    }

    public void SetUnitType(UnitType unitType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B6;
        CharacterArchive.Mysekai.FixtureTalkCategoryMysekaiPageModel.CreateFilteredViewDataList(/* … */);
        CharacterArchive.Mysekai.FixtureTalkCategoryMysekaiPageModel.CreateSortedViewDataList(/* … */);
        UnresolvedCall();
        CharacterArchive.Mysekai.FixtureTalkCategoryMysekaiPageModel.GetPageCount(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    public void UpdatePage(int pageIndex)
    {
        CharacterArchive.Mysekai.FixtureTalkCategoryMysekaiPageModel.GetCellDataList(/* … */);
        TailCall(Unresolved);
    }

    private void UpdateSortFilteredViewDataList()
    {
        CharacterArchive.Mysekai.FixtureTalkCategoryMysekaiPageModel.CreateFilteredViewDataList(/* … */);
        CharacterArchive.Mysekai.FixtureTalkCategoryMysekaiPageModel.CreateSortedViewDataList(/* … */);
        UnresolvedCall();
        CharacterArchive.Mysekai.FixtureTalkCategoryMysekaiPageModel.GetPageCount(/* … */);
        return;
    }

    public IReadOnlyList<FixtureTalkCategoryMysekaiPageCellData> get_CurrentPageViewDataList()
    {
        return Result();
    }

    public CharacterArchiveMysekaiSortFilterData get_CurrentSortFilterData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B5:
        UnresolvedCall();
    }

    public bool get_ExistsViewData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B10;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);
        // cmp w0, #0
        return Result();

    B10:
        UnresolvedCall();
    }

    public bool get_IsEnabledUnitFilter()
    {
        if (x0 == 0) goto B2;
        _ = MasterGameCharacter.SupportUnitType;
        // cmp w0, #1
        return Result();

    B2:
        UnresolvedCall();
    }

    public int get_PageCharacterId()
    {
        return Result();
    }

    public int get_PageCount()
    {
        return Result();
    }

    public SortFilterDisplayStatus get_SortFilterDisplayStatus()
    {
        return Result();
    }

    private void set_CurrentPageViewDataList(IReadOnlyList<FixtureTalkCategoryMysekaiPageCellData> value)
    {
        TailCall(Unresolved);
    }

    private void set_PageCount(int value)
    {
        return;
    }

}
