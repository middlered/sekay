// Sekai.CharacterArchive.Voice.OneWord.OneWordCategoryVoicePageModel
namespace Sekai.CharacterArchive.Voice.OneWord;

class OneWordCategoryVoicePageModel
{
    public OneWordCategoryVoicePageModel(IReadOnlyList<MasterCharacterArchiveVoiceModel> voiceModels, int pageCharacterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B5;
        // cmp w8, #1
        goto B16;

    B5:

    B16:
        CharacterArchive.Voice.OneWord.OneWordCategoryAllCharacterSortFilterData.LoadFromStorage(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        if (x8 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<CharacterArchive.Voice.OneWord.OneWordCategorySortFilterData>(/* … */);
        if (x21 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B12:
        CharacterArchive.Voice.OneWord.OneWordCategoryVoicePageModel.CreateSortTypeCandidates(/* … */);
        CharacterArchive.Voice.OneWord.OneWordCategoryVoicePageModel.CreateSortFilterDisplayStatus(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        MasterDataManager.GetAllSystemLive2Ds(/* … */);
        CharacterArchive.Voice.OneWord.OneWordCategoryVoicePageModel.CreateOneWordCategoryViewDataList(/* … */);
        UnresolvedCall();
        CharacterArchive.Voice.OneWord.OneWordCategoryVoicePageModel.CreateSortFilteredViewDataList(/* … */);
        UnresolvedCall();
        CharacterArchive.Voice.OneWord.OneWordCategoryVoicePageModel.GetPageCount(/* … */);
        CharacterArchive.Voice.OneWord.OneWordCategoryVoicePageModel.GetPageCount(/* … */);
        CharacterArchive.Voice.OneWord.OneWordCategoryVoicePageModel.GetViewDataList(/* … */);
        UnresolvedCall();
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B15;
        return Result();

    B15:
        UnresolvedCall();
    }

    private VoicePageOneWordCellViewData CreateCommentLiveTopViewData(MasterCharacterArchiveVoiceModel voiceModel, IDictionary<int, MasterSystemLive2D> allSystemLive2Ds)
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
        if (x19 == 0) goto B31;
        _ = MasterCharacterArchiveVoiceModel.ExternalId;
        if (x20 == 0) goto B31;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        goto B10;

    B9:

    B10:
        CallIndirect(x8);
        _ = MasterCharacterArchiveVoiceModel.ExternalId;
        if ((w22 & (1UL << 0)) == 0) goto B16;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B28;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B35;

    B16:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B24;
        if ((w8 & (1UL << 0)) == 0) goto B25;

    B18:
        if (w8 == 0) goto B26;

    B19:
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B25:
        UnresolvedCall();
        if (w8 != 0) goto B19;

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B28:

    B35:
        CallIndirect(x8);
        UnresolvedCall();
        CallConstructor<MasterSystemLive2DModel>(/* … */);
        UnresolvedCall();
        CallConstructor<CharacterArchive.Voice.OneWord.VoicePageOneWordCellViewData>(/* … */);
        return Result();

    B31:
        UnresolvedCall();
    }

    private VoicePageOneWordCellViewData CreateCommentLoginBonusViewData(MasterCharacterArchiveVoiceModel voiceModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B4;
        _ = MasterCharacterArchiveVoiceModel.ExternalId;
        UnresolvedCall();
        CallConstructor<MasterLoginBonusLive2DModel>(/* … */);
        UnresolvedCall();
        CallConstructor<CharacterArchive.Voice.OneWord.VoicePageOneWordCellViewData>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    private VoicePageOneWordCellViewData CreateCommentTitleViewData(MasterCharacterArchiveVoiceModel voiceModel)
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B19;
        _ = MasterCharacterArchiveVoiceModel.GameCharacterId;
        if (x20 == 0) goto B19;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B6;
        _ = MasterCharacterArchiveVoiceModel.AssetName;
        UnresolvedCall();
        CallConstructor<CharacterArchive.Voice.VoiceAssetInfo>(/* … */);
        _ = MasterCharacterArchiveVoiceModel.DisplayPhrase;
        UnresolvedCall();
        CallConstructor<CharacterArchive.Voice.OneWord.VoicePageOneWordCellViewData>(/* … */);
        goto B14;

    B6:
        _ = MasterCharacterArchiveVoiceModel.GameCharacterId;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B8:
        if (w8 == 0) goto B17;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CP.LogUtility.LogError(/* … */);

    B14:
        return Result();

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B19:
        UnresolvedCall();
    }

    private VoicePageOneWordCellViewData CreateOneWordCategoryViewData(MasterCharacterArchiveVoiceModel voiceModel, IDictionary<int, MasterSystemLive2D> allSystemLive2Ds)
    {
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B24:
        if (x1 == 0) goto B21;
        // cmp w8, #5
        if (ArmCondition.EQ) goto B27;
        // cmp w8, #4
        if (ArmCondition.EQ) goto B26;
        // cmp w8, #3
        if (ArmCondition.NE) goto B9;
        TailCall(Sekai.CharacterArchive.Voice.OneWord.OneWordCategoryVoicePageModel.CreateCommentLiveTopViewData);

    B26:
        TailCall(Sekai.CharacterArchive.Voice.OneWord.OneWordCategoryVoicePageModel.CreateCommentTitleViewData);

    B27:
        TailCall(Sekai.CharacterArchive.Voice.OneWord.OneWordCategoryVoicePageModel.CreateCommentLoginBonusViewData);

    B9:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B11:
        if (w8 == 0) goto B19;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B21:
        UnresolvedCall();
    }

    private IReadOnlyList<VoicePageOneWordCellViewData> CreateOneWordCategoryViewDataList(IReadOnlyList<MasterCharacterArchiveVoiceModel> voiceModels, IDictionary<int, MasterSystemLive2D> allSystemLive2Ds)
    {
        // Generated implementations: 2, 68 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B10;
        UnresolvedCall();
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
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B10:
        UnresolvedCall();
    }

    private SortFilterDisplayStatus CreateSortFilterDisplayStatus(List<string> candidates)
    {
        CallConstructor<CharacterArchive.SortFilterDisplayStatus>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B16;
        _ = CharacterArchive.Voice.OneWord.OneWordCategorySortFilterData.IsEnabledFilter;
        CharacterArchive.SortFilterDisplayStatus.SetEnabledFiler(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B16;
        CharacterArchive.SortFilterDisplayStatus.SetSortTypeCandidates(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B16;
        // cmp w8, #0
        CharacterArchive.SortFilterDisplayStatus.SetSortOrder(/* … */);
        return Result();

    B16:
        UnresolvedCall();
    }

    private IReadOnlyList<VoicePageOneWordCellViewData> CreateSortFilteredViewDataList()
    {
        // Generated implementations: 1, 60 bytes total.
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
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B13;
        CharacterArchive.Voice.OneWord.OneWordCategoryVoicePageModel.CreateSortedViewDataList(/* … */);
        return Result();

    B13:
        UnresolvedCall();
    }

    private List<string> CreateSortTypeCandidates()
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        WordingManager.Get(/* … */);
        if (x19 == 0) goto B59;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        WordingManager.Get(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (w9 != 0) goto B75;
        UnresolvedCall();

    B75:
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 != 0) goto B77;
        UnresolvedCall();

    B77:
        System.Enum.GetValues(/* … */);
        System.Linq.Enumerable.Cast<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B59;
        if (x9 == 0) goto B79;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B81;
        if (ArmCondition.NE) goto B12;

    B79:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B17;
        goto B56;

    B81:
        CallIndirect(x9);
        if (x0 == 0) goto B56;

    B17:
        goto B21;

    B18:
        if (w8 == 0) goto B45;

    B19:
        CP.LogUtility.LogError(/* … */);

    B20:
        if (x20 == 0) goto B56;

    B21:
        if (x9 == 0) goto B25;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B23;

    B25:
        UnresolvedCall();
        goto B27;

    B26:

    B27:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B46;
        if (x20 == 0) goto B57;
        if (x9 == 0) goto B33;

    B31:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B34;
        if (ArmCondition.NE) goto B31;

    B33:
        UnresolvedCall();
        goto B35;

    B34:

    B35:
        CallIndirect(x8);
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Keys;
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B39;
        if ((w8 & (1UL << 0)) == 0) goto B40;
        goto B41;

    B39:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B41;

    B40:
        UnresolvedCall();

    B41:
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        goto B18;

    B45:
        UnresolvedCall();
        goto B19;

    B46:
        if (x21 == 0) goto B54;

    B47:
        if (x9 == 0) goto B51;

    B49:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B52;
        if (ArmCondition.NE) goto B49;

    B51:
        UnresolvedCall();
        goto B53;

    B52:

    B53:
        CallIndirect(x8);

    B54:
        if (x20 != 0) goto B60;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B56:
        UnresolvedCall();
        goto B58;

    B57:
        UnresolvedCall();

    B58:

    B59:
        UnresolvedCall();

    B60:
        UnresolvedCall();
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;

    B82:
        // cmp w1, #1
        if (ArmCondition.NE) goto B84;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B47;
        goto B54;

    B84:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private IReadOnlyList<VoicePageOneWordCellViewData> CreateSortedViewDataList(IReadOnlyList<VoicePageOneWordCellViewData> viewDataList, OneWordCategorySortFilterData.SortType sortType, OneWordCategorySortFilterData.OrderBy orderBy)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w21, #1
        if (ArmCondition.EQ) goto B5;
        if (w21 != 0) goto B6;
        TailCall(Sekai.CharacterArchive.Voice.OneWord.OneWordCategoryVoicePageModel.SortDisplayStartAt);

    B5:
        TailCall(Sekai.CharacterArchive.Voice.OneWord.OneWordCategoryVoicePageModel.SortVoiceTag);

    B6:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B8:
        if (w8 == 0) goto B16;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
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
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;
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
        goto B17;

    B8:

    B17:
        CallIndirect(x8);
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B19;
        UnresolvedCall();
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        // fcmp s0, s1
        // cmp w8, #0
        TailCall(System.Math.Max);

    B16:
        UnresolvedCall();
    }

    public VoicePageOneWordCellViewData GetViewData(int pageIndex, int dataIndex)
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

    private IReadOnlyList<VoicePageOneWordCellViewData> GetViewDataList(int pageIndex)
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

    private bool IsMatchUnitTypeFilter(VoicePageOneWordCellViewData viewData)
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        if (x1 == 0) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B9;
        // cmp w19, w8
        return Result();

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    private bool IsMatchVoiceTypeFilter(VoicePageOneWordCellViewData viewData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x8 != 0) goto B6;
        goto B46;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B46;

    B6:
        if (x0 == 0) goto B46;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B46;
        // cmp w8, #1
        if (ArmCondition.LE) goto B55;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B57;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B60;
        // cmp w8, #4
        if (ArmCondition.NE) goto B13;
        if (x19 == 0) goto B46;
        if (x0 == 0) goto B46;
        MasterCharacterArchiveVoiceModel.ContainsTag(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B37;
        return Result();

    B55:
        if (w8 == 0) goto B36;
        // cmp w8, #1
        if (ArmCondition.NE) goto B13;
        if (x19 == 0) goto B46;
        if (x0 == 0) goto B46;
        goto B32;

    B57:
        if (x19 == 0) goto B46;
        if (x0 == 0) goto B46;
        goto B32;

    B60:
        if (x19 == 0) goto B46;
        if (x0 == 0) goto B46;

    B32:
        MasterCharacterArchiveVoiceModel.ContainsTag(/* … */);
        return Result();

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x8 == 0) goto B46;
        if (x0 == 0) goto B46;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B46;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B40;
        if ((w8 & (1UL << 0)) == 0) goto B41;

    B20:
        if (w8 == 0) goto B42;

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        if (w8 != 0) goto B62;
        UnresolvedCall();

    B62:
        CP.LogUtility.LogError(/* … */);

    B36:
        return Result();

    B37:
        if (x0 == 0) goto B46;
        MasterCharacterArchiveVoiceModel.ContainsTag(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B44;
        return Result();

    B40:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B41:
        UnresolvedCall();
        if (w8 != 0) goto B21;

    B42:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B44:
        if (x0 == 0) goto B46;
        MasterCharacterArchiveVoiceModel.ContainsTag(/* … */);
        return Result();

    B46:
        UnresolvedCall();
    }

    public void SetFilterData(OneWordCategorySortFilterData.VoiceType voiceType)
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
        _ = CharacterArchive.Voice.OneWord.OneWordCategorySortFilterData.IsEnabledFilter;
        CharacterArchive.SortFilterDisplayStatus.SetEnabledFiler(/* … */);
        CharacterArchive.Voice.OneWord.OneWordCategoryVoicePageModel.CreateSortFilteredViewDataList(/* … */);
        UnresolvedCall();
        CharacterArchive.Voice.OneWord.OneWordCategoryVoicePageModel.GetPageCount(/* … */);
        return;

    B11:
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
        CharacterArchive.Voice.OneWord.OneWordCategoryVoicePageModel.CreateSortFilteredViewDataList(/* … */);
        UnresolvedCall();
        CharacterArchive.Voice.OneWord.OneWordCategoryVoicePageModel.GetPageCount(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    public void SetSortOrder(SortOrderBy sortOrder)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B16;
        CharacterArchive.Voice.OneWord.OneWordCategorySortFilterData.SetSortOrder(/* … */);
        CharacterArchive.SortFilterDisplayStatus.SetSortOrder(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B16;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B16;
        CharacterArchive.Voice.OneWord.OneWordCategoryVoicePageModel.CreateSortedViewDataList(/* … */);
        UnresolvedCall();
        return;

    B16:
        UnresolvedCall();
    }

    public void SetSortType(int selectedIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CharacterArchive.Voice.OneWord.OneWordCategoryVoicePageModel.TryConvertSortTypeIndexToEnum(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B30;
        CharacterArchive.SortFilterDisplayStatus.SetSortTypeDropdownIndex(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B30;
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B30;
        CharacterArchive.Voice.OneWord.OneWordCategoryVoicePageModel.CreateSortedViewDataList(/* … */);
        UnresolvedCall();
        return;

    B19:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B27;
        if ((w8 & (1UL << 0)) == 0) goto B28;

    B21:
        if (w8 == 0) goto B29;

    B22:
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        CP.LogUtility.LogError(/* … */);
        return;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B28:
        UnresolvedCall();
        if (w8 != 0) goto B22;

    B29:
        UnresolvedCall();
        goto B22;

    B30:
        UnresolvedCall();
    }

    private IReadOnlyList<VoicePageOneWordCellViewData> SortDisplayStartAt(IReadOnlyList<VoicePageOneWordCellViewData> viewDataList, OneWordCategorySortFilterData.OrderBy orderBy)
    {
        // Generated implementations: 6, 192 bytes total.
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

    B2:
        if (w20 == 0) goto B6;
        if (w8 == 0) goto B9;
        if (x20 != 0) goto B13;
        goto B10;

    B6:
        if (w8 == 0) goto B28;
        if (x20 != 0) goto B32;
        goto B29;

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
        if (w8 == 0) goto B16;
        if (x20 != 0) goto B20;
        goto B17;

    B16:
        UnresolvedCall();
        if (x20 != 0) goto B20;

    B17:
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B20:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B23;
        if (x20 != 0) goto B27;
        goto B24;

    B23:
        UnresolvedCall();
        if (x20 != 0) goto B27;

    B24:
        if (w9 != 0) goto B26;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B27:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B28:
        UnresolvedCall();
        if (x20 != 0) goto B32;

    B29:
        if (w9 != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B32:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B35;
        if (x20 != 0) goto B39;
        goto B36;

    B35:
        UnresolvedCall();
        if (x20 != 0) goto B39;

    B36:
        if (w9 != 0) goto B38;
        UnresolvedCall();

    B38:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B39:
        System.Linq.Enumerable.ThenByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B42;
        if (x20 != 0) goto B46;
        goto B43;

    B42:
        UnresolvedCall();
        if (x20 != 0) goto B46;

    B43:
        if (w9 != 0) goto B45;
        UnresolvedCall();

    B45:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B46:
        System.Linq.Enumerable.ThenByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);
    }

    private IReadOnlyList<VoicePageOneWordCellViewData> SortVoiceTag(IReadOnlyList<VoicePageOneWordCellViewData> viewDataList, OneWordCategorySortFilterData.OrderBy orderBy)
    {
        // Generated implementations: 4, 120 bytes total.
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
        if (w20 == 0) goto B6;
        if (w8 == 0) goto B9;
        if (x20 != 0) goto B13;
        goto B10;

    B6:
        if (w8 == 0) goto B21;
        if (x20 != 0) goto B25;
        goto B22;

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
        if (w8 == 0) goto B16;
        if (x20 != 0) goto B20;
        goto B17;

    B16:
        UnresolvedCall();
        if (x20 != 0) goto B20;

    B17:
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B20:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B21:
        UnresolvedCall();
        if (x20 != 0) goto B25;

    B22:
        if (w9 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B25:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B28;
        if (x20 != 0) goto B32;
        goto B29;

    B28:
        UnresolvedCall();
        if (x20 != 0) goto B32;

    B29:
        if (w9 != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B32:
        System.Linq.Enumerable.ThenByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);
    }

    public void SwitchVoicePlayType()
    {
        // cmp w8, #0
        if (x0 == 0) goto B5;
        TailCall(Sekai.Extensions.ApplicationLocalSettingsExtensions.SaveToStorage);

    B5:
        UnresolvedCall();
    }

    private bool TryConvertSortTypeIndexToEnum(int selectedIndex, out OneWordCategorySortFilterData.SortType convertedSortType)
    {
        if ((w8 & (1UL << 0)) == 0) goto B15;
        if (w8 == 0) goto B16;

    B13:
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 == 0) goto B17;

    B14:
        System.Enum.GetValues(/* … */);
        if ((w20 & (1UL << 31)) != 0) goto B9;

    B6:
        if (x0 == 0) goto B10;
        _ = System.Array.Length;
        // cmp w0, w20
        return Result();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B16:
        UnresolvedCall();
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 != 0) goto B14;

    B17:
        UnresolvedCall();
        System.Enum.GetValues(/* … */);
        if ((w20 & (1UL << 31)) == 0) goto B6;

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    public void UpdatePage(int pageIndex)
    {
        CharacterArchive.Voice.OneWord.OneWordCategoryVoicePageModel.GetViewDataList(/* … */);
        TailCall(Unresolved);
    }

    private void UpdateSortFilteredViewDataList()
    {
        CharacterArchive.Voice.OneWord.OneWordCategoryVoicePageModel.CreateSortFilteredViewDataList(/* … */);
        UnresolvedCall();
        CharacterArchive.Voice.OneWord.OneWordCategoryVoicePageModel.GetPageCount(/* … */);
        return;
    }

    public OneWordCategoryAllCharacterSortFilterData get_AllCharacterSortFilterData()
    {
        return Result();
    }

    public OneWordCategorySortFilterData get_CurrentCharacterFilterData()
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

    public IReadOnlyList<VoicePageOneWordCellViewData> get_CurrentPageViewDataList()
    {
        return Result();
    }

    public OneWordCategoryVoicePageModel.VoicePlayType get_CurrentPlayType()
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

    private void set_CurrentPageViewDataList(IReadOnlyList<VoicePageOneWordCellViewData> value)
    {
        TailCall(Unresolved);
    }

    private void set_CurrentPlayType(OneWordCategoryVoicePageModel.VoicePlayType value)
    {
        return;
    }

    private void set_PageCount(int value)
    {
        return;
    }

}
