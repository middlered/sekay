// Sekai.CharacterArchive.State.GachaCategoryVoicePageModel
namespace Sekai.CharacterArchive.State;

class GachaCategoryVoicePageModel
{
    public GachaCategoryVoicePageModel(IReadOnlyList<MasterCharacterArchiveVoiceModel> voiceModels, int pageCharacterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        CharacterArchive.Voice.Gacha.GachaCategoryAllCharacterSortFilterData.LoadFromStorage(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        if (x8 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<CharacterArchive.Voice.Gacha.GachaCategorySortFilterData>(/* … */);
        if (x22 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B8:
        CharacterArchive.State.GachaCategoryVoicePageModel.CreateFilterTargetRarities(/* … */);
        UnresolvedCall();
        CharacterArchive.State.GachaCategoryVoicePageModel.CreateSortTypeCandidates(/* … */);
        CharacterArchive.State.GachaCategoryVoicePageModel.CreateSortFilterDisplayStatus(/* … */);
        UnresolvedCall();
        CharacterArchive.State.GachaCategoryVoicePageModel.CreateViewDataList(/* … */);
        UnresolvedCall();
        CharacterArchive.State.GachaCategoryVoicePageModel.CreateSortFilteredViewDataList(/* … */);
        UnresolvedCall();
        CharacterArchive.State.GachaCategoryVoicePageModel.GetPageCount(/* … */);
        CharacterArchive.State.GachaCategoryVoicePageModel.GetPageCount(/* … */);
        CharacterArchive.State.GachaCategoryVoicePageModel.GetViewDataList(/* … */);
        UnresolvedCall();
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B10;
        return Result();

    B10:
        UnresolvedCall();
    }

    private VoicePageGachaCellViewData CreateCollectCardViewData(MasterCharacterArchiveVoiceModel voiceModel, MasterCard masterCard, VoicePageGachaCellViewData.DisplayStatusType displayStatus)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B6;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        AssetBundleNames.GetGachaVoiceBundleName(/* … */);
        UnresolvedCall();
        CallConstructor<CharacterArchive.Voice.VoiceAssetInfo>(/* … */);
        UnresolvedCall();
        CallConstructor<CharacterArchive.State.VoicePageGachaCellViewData>(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    private IReadOnlyDictionary<GachaCategorySortFilterData.RarityType, List<CardRarityType>> CreateFilterTargetRarities()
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B85;
        UnresolvedCall();
        if (x19 == 0) goto B85;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B85;
        UnresolvedCall();
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B85;
        UnresolvedCall();
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (w9 == 0) goto B83;
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 == 0) goto B84;

    B80:
        System.Enum.GetValues(/* … */);
        if (x0 == 0) goto B85;

    B11:
        System.Array.GetEnumerator(/* … */);
        if (x0 == 0) goto B60;
        goto B16;

    B13:
        if (w8 == 0) goto B48;

    B14:
        CP.LogUtility.LogError(/* … */);

    B15:
        if (x20 == 0) goto B60;

    B16:
        if (x9 == 0) goto B20;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B18;

    B20:
        UnresolvedCall();
        goto B22;

    B21:

    B22:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B49;
        if (x20 == 0) goto B62;
        if (x9 == 0) goto B28;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B29;
        if (ArmCondition.NE) goto B26;

    B28:
        UnresolvedCall();
        goto B30;

    B29:

    B30:
        CallIndirect(x8);
        if (x0 == 0) goto B61;
        // cmp x8, x9
        if (ArmCondition.NE) goto B63;
        UnresolvedCall();
        if (x9 == 0) goto B36;

    B34:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B37;
        if (ArmCondition.NE) goto B34;

    B36:
        UnresolvedCall();
        goto B38;

    B37:

    B38:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B42;
        if ((w8 & (1UL << 0)) == 0) goto B43;
        goto B44;

    B42:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B44;

    B43:
        UnresolvedCall();

    B44:
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        goto B13;

    B48:
        UnresolvedCall();
        goto B14;

    B49:

    B50:
        UnresolvedCall();
        if (x0 == 0) goto B58;
        if (x9 == 0) goto B82;

    B53:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B56;
        if (ArmCondition.NE) goto B53;

    B82:
        UnresolvedCall();
        goto B86;

    B83:
        UnresolvedCall();
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 != 0) goto B80;

    B84:
        UnresolvedCall();
        System.Enum.GetValues(/* … */);
        if (x0 != 0) goto B11;

    B85:
        UnresolvedCall();

    B56:

    B86:
        CallIndirect(x9);

    B58:
        if (x20 != 0) goto B66;
        return Result();

    B60:
        UnresolvedCall();
        goto B64;

    B61:
        UnresolvedCall();
        goto B64;

    B62:
        UnresolvedCall();
        goto B64;

    B63:
        UnresolvedCall();

    B64:

    B66:
        UnresolvedCall();
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;

    B87:
        // cmp w1, #1
        if (ArmCondition.NE) goto B89;
        UnresolvedCall();
        UnresolvedCall();
        goto B50;

    B89:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private SortFilterDisplayStatus CreateSortFilterDisplayStatus(List<string> sortTypeCandidates)
    {
        CallConstructor<CharacterArchive.SortFilterDisplayStatus>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B16;
        _ = CharacterArchive.Voice.Gacha.GachaCategorySortFilterData.IsEnabledFilter;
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

    private IReadOnlyList<VoicePageGachaCellViewData> CreateSortFilteredViewDataList()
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
        CharacterArchive.State.GachaCategoryVoicePageModel.CreateSortedViewDataList(/* … */);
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

    private IReadOnlyList<VoicePageGachaCellViewData> CreateSortedViewDataList(IReadOnlyList<VoicePageGachaCellViewData> viewDataList, GachaCategorySortFilterData.SortType sortType, GachaCategorySortFilterData.OrderBy orderBy)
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
        TailCall(Sekai.CharacterArchive.State.GachaCategoryVoicePageModel.SortCardId);

    B5:
        TailCall(Sekai.CharacterArchive.State.GachaCategoryVoicePageModel.SortRarity);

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

    private VoicePageGachaCellViewData CreateViewData(MasterCharacterArchiveVoiceModel voiceModel, MasterCard masterCard, VoicePageGachaCellViewData.DisplayStatusType displayStatus)
    {
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B20:
        if (x1 == 0) goto B17;
        // cmp w8, #7
        if (ArmCondition.NE) goto B5;
        TailCall(Sekai.CharacterArchive.State.GachaCategoryVoicePageModel.CreateCollectCardViewData);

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

    private IReadOnlyList<VoicePageGachaCellViewData> CreateViewDataList(IReadOnlyList<MasterCharacterArchiveVoiceModel> voiceModels)
    {
        // Generated implementations: 1, 32 bytes total.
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

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TimeUtility.GetCurrentTimestamp(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 == 0) goto B12;
        if (x23 == 0) goto B13;

    B6:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B16;

    B93:
        if (x9 == 0) goto B94;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B96;
        if (ArmCondition.NE) goto B9;

    B94:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B19;
        goto B59;

    B12:
        UnresolvedCall();
        if (x23 != 0) goto B6;

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B93;

    B16:
        UnresolvedCall();

    B96:
        CallIndirect(x9);
        if (x0 == 0) goto B59;

    B19:
        goto B21;

    B20:
        if (x22 == 0) goto B59;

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
        if ((w0 & (1UL << 0)) == 0) goto B49;
        if (x22 == 0) goto B62;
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B61;
        _ = MasterCharacterArchiveVoiceModel.ExternalId;
        if (x23 == 0) goto B63;
        MasterDataManager.GetMasterCard(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x23 == 0) goto B60;
        if (x0 == 0) goto B64;
        UserDataManager.GetCard(/* … */);
        _ = MasterCard.ArchiveDisplayType;
        // cmp w0, #2
        if (ArmCondition.EQ) goto B20;
        if (x24 == 0) goto B43;
        CharacterArchive.State.GachaCategoryVoicePageModel.CreateViewData(/* … */);
        if (x19 == 0) goto B65;
        UnresolvedCall();
        goto B20;

    B43:
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:
        TimeUtility.IsPassedTime(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        _ = MasterCard.ArchiveDisplayType;
        // cmp w0, #1
        if (ArmCondition.EQ) goto B20;
        CharacterArchive.State.GachaCategoryVoicePageModel.CreateViewData(/* … */);
        if (x19 == 0) goto B66;
        UnresolvedCall();
        goto B20;

    B49:
        if (x21 == 0) goto B57;

    B50:
        if (x9 == 0) goto B54;

    B52:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B55;
        if (ArmCondition.NE) goto B52;

    B54:
        UnresolvedCall();
        goto B56;

    B55:

    B56:
        CallIndirect(x8);

    B57:
        if (x20 != 0) goto B68;
        return Result();

    B59:
        UnresolvedCall();
        goto B67;

    B60:
        UnresolvedCall();
        goto B67;

    B61:
        UnresolvedCall();
        goto B67;

    B62:
        UnresolvedCall();
        goto B67;

    B63:
        UnresolvedCall();
        goto B67;

    B64:
        UnresolvedCall();
        goto B67;

    B65:
        UnresolvedCall();
        goto B67;

    B66:
        UnresolvedCall();

    B67:

    B68:
        UnresolvedCall();
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;

    B97:
        // cmp w1, #1
        if (ArmCondition.NE) goto B99;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B50;
        goto B57;

    B99:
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

    public VoicePageGachaCellViewData GetViewData(int pageIndex, int dataIndex)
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

    private IReadOnlyList<VoicePageGachaCellViewData> GetViewDataList(int pageIndex)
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

    private bool IsMatchAcquisitionStatus(VoicePageGachaCellViewData viewData)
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
        _ = CharacterArchive.State.VoicePageGachaCellViewData.IsAcquiredCard;
        return Result();

    B13:
        if (x20 == 0) goto B33;
        _ = CharacterArchive.State.VoicePageGachaCellViewData.IsAcquiredCard;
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

    private bool IsMatchRarity(VoicePageGachaCellViewData viewData)
    {
        // Generated implementations: 1, 288 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B17;
        if (x8 == 0) goto B17;
        if (w8 == 0) goto B16;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B16:
        return Result();

    B17:
        UnresolvedCall();
    }

    public void SetFilterData(List<GachaCategorySortFilterData.RarityType> rarityTypes, GachaCategorySortFilterData.AcquisitionStatus acquisitionStatus)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B11;
        CharacterArchive.Voice.Gacha.GachaCategorySortFilterData.SetFilterData(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B11;
        _ = CharacterArchive.Voice.Gacha.GachaCategorySortFilterData.IsEnabledFilter;
        CharacterArchive.SortFilterDisplayStatus.SetEnabledFiler(/* … */);
        CharacterArchive.State.GachaCategoryVoicePageModel.CreateSortFilteredViewDataList(/* … */);
        UnresolvedCall();
        CharacterArchive.State.GachaCategoryVoicePageModel.GetPageCount(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    public void SetSortOrder(SortOrderBy sortOrder)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x8 != 0) goto B6;
        goto B19;

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B19;

    B6:
        if (x0 == 0) goto B19;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B19;
        CharacterArchive.Voice.Gacha.GachaCategorySortFilterData.SetSortOrder(/* … */);
        CharacterArchive.SortFilterDisplayStatus.SetSortOrder(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B19;
        CharacterArchive.State.GachaCategoryVoicePageModel.CreateSortedViewDataList(/* … */);
        UnresolvedCall();
        return;

    B19:
        UnresolvedCall();
    }

    public void SetSortType(int selectedIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CharacterArchive.State.GachaCategoryVoicePageModel.TryConvertSortTypeIndexToEnum(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B30;
        CharacterArchive.SortFilterDisplayStatus.SetSortTypeDropdownIndex(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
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
        CharacterArchive.State.GachaCategoryVoicePageModel.CreateSortedViewDataList(/* … */);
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

    private IReadOnlyList<VoicePageGachaCellViewData> SortCardId(IReadOnlyList<VoicePageGachaCellViewData> viewDataList, GachaCategorySortFilterData.OrderBy orderBy)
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

    private IReadOnlyList<VoicePageGachaCellViewData> SortRarity(IReadOnlyList<VoicePageGachaCellViewData> viewDataList, GachaCategorySortFilterData.OrderBy orderBy)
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
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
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
        System.Linq.Enumerable.ThenByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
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
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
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
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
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

    private bool TryConvertSortTypeIndexToEnum(int selectedIndex, out GachaCategorySortFilterData.SortType convertedSortType)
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
        CharacterArchive.State.GachaCategoryVoicePageModel.GetViewDataList(/* … */);
        TailCall(Unresolved);
    }

    private void UpdateSortFilteredViewDataList()
    {
        CharacterArchive.State.GachaCategoryVoicePageModel.CreateSortFilteredViewDataList(/* … */);
        UnresolvedCall();
        CharacterArchive.State.GachaCategoryVoicePageModel.GetPageCount(/* … */);
        return;
    }

    public GachaCategoryAllCharacterSortFilterData get_AllCharacterSortFilterData()
    {
        return Result();
    }

    public GachaCategorySortFilterData get_CurrentCharacterSortFilter()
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

    public IReadOnlyList<VoicePageGachaCellViewData> get_CurrentPageViewDataList()
    {
        return Result();
    }

    public GachaCategoryVoicePageModel.VoicePlayType get_CurrentPlayType()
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

    public int get_PageCount()
    {
        return Result();
    }

    public SortFilterDisplayStatus get_SortFilterDisplayStatus()
    {
        return Result();
    }

    private void set_CurrentPageViewDataList(IReadOnlyList<VoicePageGachaCellViewData> value)
    {
        TailCall(Unresolved);
    }

    private void set_CurrentPlayType(GachaCategoryVoicePageModel.VoicePlayType value)
    {
        return;
    }

    private void set_PageCount(int value)
    {
        return;
    }

}
