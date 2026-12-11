// Sekai.CharacterArchive.State.CardMemorialCategoryVoicePageModel
namespace Sekai.CharacterArchive.State;

class CardMemorialCategoryVoicePageModel
{
    public CardMemorialCategoryVoicePageModel(IReadOnlyList<MasterCharacterArchiveVoiceModel> voiceModels, int pageCharacterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        CharacterArchive.Voice.CardMemorial.CardMemorialCategoryAllCharacterSortFilterData.LoadFromStorage(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        if (x8 == 0) goto B20;
        UnresolvedCall();
        CallConstructor<CharacterArchive.Voice.CardMemorial.CardMemorialCategorySortFilterData>(/* … */);
        if (x23 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B8:
        CallConstructor<CharacterArchive.SortFilterDisplayStatus>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B20;
        _ = CharacterArchive.Voice.CardMemorial.CardMemorialCategorySortFilterData.IsEnabledFilter;
        CharacterArchive.SortFilterDisplayStatus.SetEnabledFiler(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B20;
        CharacterArchive.SortFilterDisplayStatus.SetSortOrder(/* … */);
        CharacterArchive.State.CardMemorialCategoryVoicePageModel.CreateViewDataList(/* … */);
        UnresolvedCall();
        CharacterArchive.State.CardMemorialCategoryVoicePageModel.UpdateFilteredViewDataList(/* … */);
        CharacterArchive.State.CardMemorialCategoryVoicePageModel.GetViewDataList(/* … */);
        UnresolvedCall();
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B20;
        return Result();

    B20:
        UnresolvedCall();
    }

    private static Dictionary<int, MasterCardMemorialization> CreateCardMemorializationMapById()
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
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMasterCardMemorializationMap(/* … */);
        if (x0 == 0) goto B17;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x19 == 0) goto B15;

    B7:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        if ((w9 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B11:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (x2 == 0) goto B25;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B7;

    B15:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B19;

    B16:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B17:
        return Result();

    B18:
        UnresolvedCall();

    B19:
        if ((w9 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();
        goto B22;

    B21:

    B22:
        if ((w9 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B26;

    B25:
        UnresolvedCall();
        goto B27;

    B26:
        UnresolvedCall();

    B27:
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;

    B33:
        // cmp w1, #1
        if (ArmCondition.NE) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B17;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private IReadOnlyList<CardMemorialVoicePageCellViewData> CreateSortedViewDataList(IReadOnlyList<CardMemorialVoicePageCellViewData> viewDataList, SortOrderBy orderBy)
    {
        // Generated implementations: 2, 72 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B6;
        if (w8 == 0) goto B9;
        if (x20 != 0) goto B13;
        goto B10;

    B6:
        if (w8 == 0) goto B14;
        if (x20 != 0) goto B18;
        goto B15;

    B9:
        UnresolvedCall();
        if (x20 != 0) goto B13;

    B10:
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B13:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B14:
        UnresolvedCall();
        if (x20 != 0) goto B18;

    B15:
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B18:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);
    }

    private IReadOnlyList<CardMemorialVoicePageCellViewData> CreateViewDataList(IReadOnlyList<MasterCharacterArchiveVoiceModel> voiceModels)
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        CharacterArchive.State.CardMemorialCategoryVoicePageModel.CreateCardMemorializationMapById(/* … */);
        if (x21 == 0) goto B57;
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
        if (x0 == 0) goto B47;
        goto B12;

    B11:
        if (x21 == 0) goto B47;

    B12:
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        goto B18;

    B17:

    B18:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B37;
        if (x21 == 0) goto B49;
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        goto B26;

    B25:

    B26:
        CallIndirect(x8);
        if (x0 == 0) goto B48;
        // cmp w8, #8
        if (ArmCondition.NE) goto B11;
        _ = MasterCharacterArchiveVoiceModel.ExternalId;
        if (x20 == 0) goto B50;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        CharacterArchive.State.CardMemorialCategoryVoicePageModel.IsDisplayData(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B51;
        if (x0 == 0) goto B52;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B54;
        if (x0 == 0) goto B53;
        UserDataManager.GetUserCardMemorialization(/* … */);
        UnresolvedCall();
        CallConstructor<CharacterArchive.Voice.CardMemorial.CardMemorialVoicePageCellViewData>(/* … */);
        if (x19 == 0) goto B55;
        UnresolvedCall();
        goto B11;

    B37:
        if (x21 == 0) goto B45;

    B38:
        if (x9 == 0) goto B42;

    B40:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B43;
        if (ArmCondition.NE) goto B40;

    B42:
        UnresolvedCall();
        goto B44;

    B43:

    B44:
        CallIndirect(x8);

    B45:
        if (x20 != 0) goto B58;
        return Result();

    B47:
        UnresolvedCall();
        goto B56;

    B48:
        UnresolvedCall();
        goto B56;

    B49:
        UnresolvedCall();
        goto B56;

    B50:
        UnresolvedCall();
        goto B56;

    B51:
        UnresolvedCall();
        goto B56;

    B52:
        UnresolvedCall();
        goto B56;

    B53:
        UnresolvedCall();
        goto B56;

    B54:
        UnresolvedCall();
        goto B56;

    B55:
        UnresolvedCall();

    B56:

    B57:
        UnresolvedCall();

    B58:
        UnresolvedCall();
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;

    B76:
        // cmp w1, #1
        if (ArmCondition.NE) goto B79;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B38;
        goto B45;

    B79:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private int GetPageCount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B15;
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
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B14;
        UnresolvedCall();
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        // fcmp s0, s1
        // cmp w8, #0
        TailCall(System.Math.Max);

    B15:
        UnresolvedCall();
    }

    public CardMemorialVoicePageCellViewData GetViewData(int pageIndex, int dataIndex)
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

    private IReadOnlyList<CardMemorialVoicePageCellViewData> GetViewDataList(int pageIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B19;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, w20
        if (ArmCondition.GE) goto B14;

    B8:
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B10:
        if (w8 == 0) goto B17;

    B11:
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B12:
        return Result();

    B13:
        CallIndirect(x8);
        // cmp w0, w20
        if (ArmCondition.LT) goto B8;

    B14:
        System.Linq.Enumerable.Skip<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Take<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B18:
        UnresolvedCall();
        return Result();

    B19:
        UnresolvedCall();
    }

    private bool IsDisplayData(MasterCardMemorialization cardMemorialMaster)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        UserDataManager.GetCard(/* … */);
        if (x0 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        UserDataManager.GetUserCardMemorialization(/* … */);
        // cmp x0, #0
        CardMemorialUtility.GetDisplayState(/* … */);
        // cmp w0, #1
        // ccmp w0, #4, #4, ne

    B7:
        return Result();

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    private bool IsMatchViewStatus(CardMemorialVoicePageCellViewData viewData)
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
        _ = CharacterArchive.Voice.CardMemorial.CardMemorialVoicePageCellViewData.IsMemorialized;
        return Result();

    B13:
        if (x20 == 0) goto B33;
        _ = CharacterArchive.Voice.CardMemorial.CardMemorialVoicePageCellViewData.IsLocked;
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

    public void SetFilterData(CardMemorialCategorySortFilterData.ViewStatus viewStatus)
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
        if (x0 == 0) goto B11;
        _ = CharacterArchive.Voice.CardMemorial.CardMemorialCategorySortFilterData.IsEnabledFilter;
        CharacterArchive.SortFilterDisplayStatus.SetEnabledFiler(/* … */);
        CharacterArchive.State.CardMemorialCategoryVoicePageModel.UpdateFilteredViewDataList(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    public void SetSortOrder(SortOrderBy sortOrder)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B6;
        CharacterArchive.SortFilterDisplayStatus.SetSortOrder(/* … */);
        CharacterArchive.State.CardMemorialCategoryVoicePageModel.UpdateFilteredViewDataList(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    public void SwitchVoicePlayType()
    {
        if (x0 == 0) goto B3;
        // cmp w8, #0
        if (x0 == 0) goto B3;
        TailCall(Sekai.Extensions.ApplicationLocalSettingsExtensions.SaveToStorage);

    B3:
        UnresolvedCall();
    }

    private void UpdateFilteredViewDataList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B8;
        CharacterArchive.State.CardMemorialCategoryVoicePageModel.CreateSortedViewDataList(/* … */);
        UnresolvedCall();
        CharacterArchive.State.CardMemorialCategoryVoicePageModel.GetPageCount(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    public void UpdatePage(int pageIndex)
    {
        CharacterArchive.State.CardMemorialCategoryVoicePageModel.GetViewDataList(/* … */);
        TailCall(Unresolved);
    }

    public CardMemorialCategoryAllCharacterSortFilterData get_AllCharacterSortFilterData()
    {
        return Result();
    }

    public CardMemorialCategorySortFilterData get_CurrentCharacterSortFilter()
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

    public IReadOnlyList<CardMemorialVoicePageCellViewData> get_CurrentPageViewDataList()
    {
        return Result();
    }

    public CardMemorialCategoryVoicePageModel.VoicePlayType get_CurrentPlayType()
    {
        return Result();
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

    public bool get_IsFilterEnabled()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B6;
        _ = CharacterArchive.Voice.CardMemorial.CardMemorialCategorySortFilterData.IsEnabledFilter;
        return Result();

    B6:
        UnresolvedCall();
    }

    public int get_PageCount()
    {
        return Result();
    }

    public SortFilterDisplayStatus get_SortFilterDisplayStatus()
    {
        return Result();
    }

    private void set_CurrentPageViewDataList(IReadOnlyList<CardMemorialVoicePageCellViewData> value)
    {
        TailCall(Unresolved);
    }

    private void set_CurrentPlayType(CardMemorialCategoryVoicePageModel.VoicePlayType value)
    {
        return;
    }

    private void set_PageCount(int value)
    {
        return;
    }

}
