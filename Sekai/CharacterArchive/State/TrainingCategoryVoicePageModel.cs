// Sekai.CharacterArchive.State.TrainingCategoryVoicePageModel
namespace Sekai.CharacterArchive.State;

class TrainingCategoryVoicePageModel
{
    public TrainingCategoryVoicePageModel(IReadOnlyList<MasterCharacterArchiveVoiceModel> voiceModels, int pageCharacterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B5;
        // cmp w8, #1
        goto B6;

    B5:

    B6:
        CharacterArchive.Voice.Training.TrainingCategoryAllCharacterSortData.LoadFromStorage(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        if (x8 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<CharacterArchive.Voice.Training.TrainingCategorySortData>(/* … */);
        if (x22 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B12:
        CharacterArchive.State.TrainingCategoryVoicePageModel.CreateSortFilterDisplayStatus(/* … */);
        UnresolvedCall();
        CharacterArchive.State.TrainingCategoryVoicePageModel.CreateViewDataList(/* … */);
        UnresolvedCall();
        CharacterArchive.State.TrainingCategoryVoicePageModel.CreateSortFilteredViewDataList(/* … */);
        UnresolvedCall();
        CharacterArchive.State.TrainingCategoryVoicePageModel.GetPageCount(/* … */);
        CharacterArchive.State.TrainingCategoryVoicePageModel.GetPageCount(/* … */);
        CharacterArchive.State.TrainingCategoryVoicePageModel.GetViewDataList(/* … */);
        UnresolvedCall();
        return Result();

    B13:
        UnresolvedCall();
    }

    private VoicePageTrainingCellViewData CreatePracticeViewData(MasterCharacterArchiveVoiceModel voiceModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B13;
        _ = MasterCharacterArchiveVoiceModel.GameCharacterId;
        if (x20 == 0) goto B13;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        _ = MasterCharacterArchiveVoiceModel.ExistsUnitType;
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B8;

    B6:
        if (x20 == 0) goto B13;

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = MasterCharacterArchiveVoiceModel.GameCharacterId;
        System.Enum.ToString(/* … */);
        if (x20 == 0) goto B13;
        MasterDataManager.GetMasterCharacter2D(/* … */);
        UnresolvedCall();
        CallConstructor<Character2DModel>(/* … */);
        if (x21 == 0) goto B13;
        _ = Character2DModel.AssetName;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        AssetBundleNames.GetSystemVoiceBundleName(/* … */);
        _ = MasterCharacterArchiveVoiceModel.AssetName;
        UnresolvedCall();
        CallConstructor<CharacterArchive.Voice.VoiceAssetInfo>(/* … */);
        UnresolvedCall();
        CallConstructor<Character2DModel>(/* … */);
        _ = MasterCharacterArchiveVoiceModel.DisplayPhrase;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B13:
        UnresolvedCall();
    }

    private SortFilterDisplayStatus CreateSortFilterDisplayStatus()
    {
        CallConstructor<CharacterArchive.SortFilterDisplayStatus>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B6;
        // cmp w8, #0
        CharacterArchive.SortFilterDisplayStatus.SetSortOrder(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    private IReadOnlyList<VoicePageTrainingCellViewData> CreateSortFilteredViewDataList()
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
        CharacterArchive.State.TrainingCategoryVoicePageModel.Sort(/* … */);
        return Result();

    B8:
        UnresolvedCall();
    }

    private VoicePageTrainingCellViewData CreateViewData(MasterCharacterArchiveVoiceModel voiceModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B17;
        // cmp w8, #6
        if (ArmCondition.NE) goto B5;
        TailCall(Sekai.CharacterArchive.State.TrainingCategoryVoicePageModel.CreatePracticeViewData);

    B5:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B7:
        if (w8 == 0) goto B15;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B17:
        UnresolvedCall();
    }

    private IReadOnlyList<VoicePageTrainingCellViewData> CreateViewDataList(IReadOnlyList<MasterCharacterArchiveVoiceModel> voiceModels)
    {
        // Generated implementations: 1, 36 bytes total.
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x21 != 0) goto B8;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B8:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);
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

    public VoicePageTrainingCellViewData GetViewData(int pageIndex, int dataIndex)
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

    private IReadOnlyList<VoicePageTrainingCellViewData> GetViewDataList(int pageIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        return Result();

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

    private bool IsMatchUnitTypeFilter(VoicePageTrainingCellViewData viewData)
    {
        if (w8 == 0) goto B8;
        if (x1 == 0) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B9;
        // cmp w20, w8
        return Result();

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    public void SetFilterUnitType(UnitType unitType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B6;
        CharacterArchive.State.TrainingCategoryVoicePageModel.CreateSortFilteredViewDataList(/* … */);
        UnresolvedCall();
        CharacterArchive.State.TrainingCategoryVoicePageModel.GetPageCount(/* … */);
        return;

    B6:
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
        if (x0 == 0) goto B11;
        CharacterArchive.Voice.Training.TrainingCategorySortData.SetSortOrder(/* … */);
        CharacterArchive.SortFilterDisplayStatus.SetSortOrder(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B11;
        CharacterArchive.State.TrainingCategoryVoicePageModel.Sort(/* … */);
        UnresolvedCall();
        return;

    B11:
        UnresolvedCall();
    }

    private IReadOnlyList<VoicePageTrainingCellViewData> Sort(IReadOnlyList<VoicePageTrainingCellViewData> viewDataList, TrainingCategorySortData.OrderBy orderBy)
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

    public void UpdatePage(int pageIndex)
    {
        CharacterArchive.State.TrainingCategoryVoicePageModel.GetViewDataList(/* … */);
        TailCall(Unresolved);
    }

    private void UpdateSortFilteredViewDataList()
    {
        CharacterArchive.State.TrainingCategoryVoicePageModel.CreateSortFilteredViewDataList(/* … */);
        UnresolvedCall();
        CharacterArchive.State.TrainingCategoryVoicePageModel.GetPageCount(/* … */);
        return;
    }

    public TrainingCategoryAllCharacterSortData get_AllCharacterSortData()
    {
        return Result();
    }

    public TrainingCategorySortData get_CurrentCharacterSortData()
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

    public IReadOnlyList<VoicePageTrainingCellViewData> get_CurrentPageViewDataList()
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

    public bool get_IsEnabledUnitFilter()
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

    private void set_CurrentPageViewDataList(IReadOnlyList<VoicePageTrainingCellViewData> value)
    {
        TailCall(Unresolved);
    }

    private void set_PageCount(int value)
    {
        return;
    }

}
