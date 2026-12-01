// Sekai.CharacterArchive.Voice.Live.LiveCategoryVoicePageModel
namespace Sekai.CharacterArchive.Voice.Live;

class LiveCategoryVoicePageModel
{
    public LiveCategoryVoicePageModel(IReadOnlyList<MasterCharacterArchiveVoiceModel> voiceModels, int pageCharacterId)
    {
        // Generated implementations: 5, 608 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B42;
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

    B42:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B40;
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B40;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B7;
        // cmp w8, #1
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B8;
        goto B40;

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B40;

    B8:
        MasterDataManager.GetMasterCharacterArchiveVoices(/* … */);
        if (x0 == 0) goto B30;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B44;
        if (x1 != 0) goto B47;
        goto B45;

    B44:
        UnresolvedCall();
        if (x1 != 0) goto B47;

    B45:
        if (w9 != 0) goto B46;
        UnresolvedCall();

    B46:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B47:
        System.Linq.Enumerable.GroupBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B49;
        if (x1 != 0) goto B52;
        goto B50;

    B49:
        UnresolvedCall();
        if (x1 != 0) goto B52;

    B50:
        if (w9 != 0) goto B51;
        UnresolvedCall();

    B51:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B52:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B54;
        UnresolvedCall();

    B54:
        if (x1 != 0) goto B57;
        if (w9 != 0) goto B56;
        UnresolvedCall();

    B56:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B57:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B31;

    B30:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);

    B31:
        UnresolvedCall();
        CharacterArchive.Voice.Live.LiveCategoryAllCharacterSortFilterData.LoadFromStorage(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B40;
        if (x0 == 0) goto B40;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B39;
        if (x8 == 0) goto B40;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();

    B37:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B40;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B39:
        CharacterArchive.Voice.Live.LiveCategoryVoicePageModel.CreateInGameCutIns(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UserLiveCharacterArchiveVoiceModel>(/* … */);
        UnresolvedCall();
        CharacterArchive.Voice.Live.LiveCategoryVoicePageModel.CreateViewDataList(/* … */);
        UnresolvedCall();
        CharacterArchive.Voice.Live.LiveCategoryVoicePageModel.CreateSortFilteredViewDataList(/* … */);
        UnresolvedCall();
        CharacterArchive.Voice.Live.LiveCategoryVoicePageModel.GetPageCount(/* … */);
        CharacterArchive.Voice.Live.LiveCategoryVoicePageModel.CreateSortFilterDisplayStatus(/* … */);
        UnresolvedCall();
        CharacterArchive.Voice.Live.LiveCategoryVoicePageModel.GetViewDataList(/* … */);
        UnresolvedCall();
        return Result();

    B40:
        UnresolvedCall();
    }

    private Dictionary<int, MasterInGameCutInCharactersModel> CreateInGameCutIns()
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
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        MasterDataManager.GetMasterIngameCutinCharacterMap(/* … */);
        if (x0 == 0) goto B21;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B21;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x19 == 0) goto B18;

    B7:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        if ((w9 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B43:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B28;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        CallConstructor<MasterInGameCutInCharactersModel>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B16:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        CallConstructor<MasterInGameCutInCharactersModel>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        goto B7;

    B18:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B22;

    B19:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B20:
        return Result();

    B21:
        UnresolvedCall();

    B22:
        if ((w9 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        if ((w9 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B29;

    B28:
        UnresolvedCall();
        goto B30;

    B29:
        UnresolvedCall();

    B30:
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;

    B44:
        // cmp w1, #1
        if (ArmCondition.NE) goto B47;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B20;
        UnresolvedCall();

    B47:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private IReadOnlyList<LiveCategoryGroupedCellViewData> CreateLiveCategoryGroupedCellViewDataList(IEnumerable<VoicePageLiveCellViewData> viewDataList)
    {
        // Generated implementations: 2, 136 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x20 != 0) goto B9;
        goto B6;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 != 0) goto B9;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.GroupBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x20 != 0) goto B15;
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B15:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);
    }

    private VoicePageLiveCellViewData CreateLiveCutInNormalViewData(MasterCharacterArchiveVoiceModel voiceModel)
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

    B2:
        if (x19 == 0) goto B28;
        _ = MasterCharacterArchiveVoiceModel.AssetName;
        if (w9 != 0) goto B31;
        UnresolvedCall();

    B31:
        AssetBundleNames.GetLiveCutinVoiceAssetBundleName(/* … */);
        _ = MasterCharacterArchiveVoiceModel.AssetName;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        _ = MasterCharacterArchiveVoiceModel.Id;
        if (x22 == 0) goto B28;
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        goto B12;

    B11:

    B12:
        CallIndirect(x8);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x23 == 0) goto B28;
        _ = MasterInGameCutInCharactersModel.CallGameCharacterUnitId;
        if (x22 == 0) goto B28;
        MasterDataManager.GetMasterGameCharacterUnit(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = MasterInGameCutInCharactersModel.ResponseGameCharacterUnitId;
        if (x24 == 0) goto B28;
        MasterDataManager.GetMasterGameCharacterUnit(/* … */);
        if (x22 == 0) goto B28;
        _ = MasterCharacterArchiveVoiceModel.GameCharacterId;
        // cmp w26, w0
        UnresolvedCall();
        CallConstructor<MasterGameCharacterUnitModel>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = MasterCharacterArchiveVoiceModel.GameCharacterId;
        if (x22 == 0) goto B28;
        System.Enum.ToString(/* … */);
        if (x23 == 0) goto B28;
        MasterDataManager.GetMasterCharacter2D(/* … */);
        UnresolvedCall();
        CallConstructor<Character2DModel>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = MasterCharacterArchiveVoiceModel.GameCharacterId;
        if (x24 == 0) goto B28;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        WordingManager.Get(/* … */);
        CharacterArchive.Voice.Live.LiveCategoryVoicePageModel.CreateLiveCutInReleaseConditionCharacterName(/* … */);
        System.String.Format(/* … */);
        _ = MasterCharacterArchiveVoiceModel.DisplayPhrase;
        _ = MasterCharacterArchiveVoiceModel.GroupId;
        if (x20 == 0) goto B28;
        UserLiveCharacterArchiveVoiceModel.IsAlreadyRead(/* … */);
        if (x26 == 0) goto B28;
        // cmp w10, #1
        if (ArmCondition.NE) goto B25;
        goto B26;

    B25:

    B26:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x26 == 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CharacterArchive.Voice.Live.VoicePageLiveCellViewData>(/* … */);
        return Result();

    B28:
        UnresolvedCall();
    }

    private string CreateLiveCutInReleaseConditionCharacterName(MasterGameCharacter masterGameCharacter, MasterGameCharacterUnitModel characterUnit)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B10;
        _ = MasterGameCharacter.SupportUnitType;
        if (w0 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B10;
        System.Enum.ToString(/* … */);
        if (x21 == 0) goto B10;
        MasterDataManager.GetMasterUnitProfile(/* … */);
        _ = MasterGameCharacter.FullName;
        if (x20 == 0) goto B8;
        System.String.Format(/* … */);

    B8:
        return Result();

    B9:
        TailCall(Sekai.MasterGameCharacter.get_FullName);

    B10:
        UnresolvedCall();
    }

    private VoicePageLiveCellViewData CreateLiveResultViewData(MasterCharacterArchiveVoiceModel voiceModel)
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B31;
        _ = MasterCharacterArchiveVoiceModel.ExternalId;
        if (x21 == 0) goto B31;
        MasterDataManager.GetMasterLiveClearVoice(/* … */);
        if (x0 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<MasterLiveClearVoiceModel>(/* … */);
        if (x21 == 0) goto B31;
        _ = MasterLiveClearVoiceModel.GameCharacterUnitId;
        UnresolvedCall();
        CallConstructor<MasterGameCharacterUnitModel>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B31;
        _ = MasterGameCharacterUnitModel.GameCharacterId;
        System.Enum.ToString(/* … */);
        if (x23 == 0) goto B31;
        MasterDataManager.GetMasterCharacter2D(/* … */);
        if (x0 == 0) goto B31;
        if (w9 != 0) goto B34;
        UnresolvedCall();

    B34:
        AssetBundleNames.GetSystemVoiceBundleName(/* … */);
        _ = MasterLiveClearVoiceModel.VoiceFileName;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = MasterGameCharacterUnitModel.GameCharacterId;
        if (x24 == 0) goto B31;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        _ = MasterCharacterArchiveVoiceModel.DisplayPhrase;
        _ = MasterCharacterArchiveVoiceModel.GroupId;
        if (x20 == 0) goto B31;
        UserLiveCharacterArchiveVoiceModel.IsAlreadyRead(/* … */);
        if (x25 == 0) goto B31;
        // cmp w9, #1
        if (ArmCondition.NE) goto B24;
        goto B25;

    B16:
        _ = MasterCharacterArchiveVoiceModel.ExternalId;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B27;
        if ((w8 & (1UL << 0)) == 0) goto B28;

    B18:
        if (w8 == 0) goto B29;

    B19:
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        CP.LogUtility.LogError(/* … */);
        goto B26;

    B24:

    B25:
        CharacterArchive.Voice.Live.LiveCategoryVoicePageModel.CreateLiveCutInReleaseConditionCharacterName(/* … */);
        CharacterArchive.Voice.Live.LiveCategoryVoicePageModel.CreateResultVoiceReleaseConditionText(/* … */);
        UnresolvedCall();
        CallConstructor<CharacterArchive.Voice.Live.VoicePageLiveCellViewData>(/* … */);

    B26:
        return Result();

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B28:
        UnresolvedCall();
        if (w8 != 0) goto B19;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B31:
        UnresolvedCall();
    }

    private IReadOnlyList<string> CreatePairCutInReleaseCondition(MasterInGameCutInCharactersModel cutIn, MasterCharacter2D callCharacter2D, MasterGameCharacterUnitModel callCharacterUnit, MasterCharacter2D responseCharacter2D, MasterGameCharacterUnitModel responseCharacterUnit)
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B34;
        if (x0 == 0) goto B34;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x24 == 0) goto B34;
        if (x0 == 0) goto B34;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x21 == 0) goto B34;
        _ = MasterInGameCutInCharactersModel.Id;
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #2
        if (ArmCondition.EQ) goto B14;
        // cmp w8, #1
        if (ArmCondition.NE) goto B21;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        CharacterArchive.Voice.Live.LiveCategoryVoicePageModel.CreatePairCutInReleaseConditionFormationText(/* … */);
        if (x21 == 0) goto B34;
        UnresolvedCall();
        if (w23 == 0) goto B29;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        WordingManager.Get(/* … */);
        goto B20;

    B14:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = MasterInGameCutInCharactersModel.ReleaseConditionId;
        if (x25 == 0) goto B34;
        MasterDataManager.GetMasterReleaseCondition(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        CharacterArchive.Voice.Live.LiveCategoryVoicePageModel.CreatePairCutInReleaseConditionBondsText(/* … */);
        if (x21 == 0) goto B34;
        UnresolvedCall();
        CharacterArchive.Voice.Live.LiveCategoryVoicePageModel.CreatePairCutInReleaseConditionFormationText(/* … */);
        UnresolvedCall();
        if (w23 == 0) goto B29;
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        WordingManager.Get(/* … */);

    B20:
        UnresolvedCall();
        goto B29;

    B21:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B30;
        if ((w8 & (1UL << 0)) == 0) goto B31;

    B23:
        if (w8 == 0) goto B32;

    B24:
        if ((w8 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        CP.LogUtility.LogError(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);

    B29:
        return Result();

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B31:
        UnresolvedCall();
        if (w8 != 0) goto B24;

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B34:
        UnresolvedCall();
    }

    private string CreatePairCutInReleaseConditionBondsText(MasterGameCharacter callCharacter, MasterGameCharacter responseCharacter, MasterReleaseCondition releaseCondition)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        WordingManager.Get(/* … */);
        if (x21 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        WordingManager.Get(/* … */);
        if (x21 == 0) goto B9;

    B6:
        _ = MasterGameCharacter.FullName;
        if (x20 == 0) goto B9;
        _ = MasterGameCharacter.FullName;
        if (x19 == 0) goto B9;
        UnresolvedCall();
        System.String.Format(/* … */);
        return Result();

    B9:
        UnresolvedCall();
    }

    private string CreatePairCutInReleaseConditionFormationText(MasterGameCharacter callCharacter, MasterGameCharacterUnitModel callCharacterUnit, MasterGameCharacter responseCharacter, MasterGameCharacterUnitModel responseCharacterUnit)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        WordingManager.Get(/* … */);
        CharacterArchive.Voice.Live.LiveCategoryVoicePageModel.CreateLiveCutInReleaseConditionCharacterName(/* … */);
        CharacterArchive.Voice.Live.LiveCategoryVoicePageModel.CreateLiveCutInReleaseConditionCharacterName(/* … */);
        TailCall(System.String.Format);
    }

    private VoicePageLiveCellViewData CreatePairLiveCuntInViewData(MasterCharacterArchiveVoiceModel voiceModel)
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
        if (x19 == 0) goto B19;
        _ = MasterCharacterArchiveVoiceModel.ExternalId;
        UnresolvedCall();
        CallConstructor<MasterInGameCutInCharactersModel>(/* … */);
        if (x28 == 0) goto B19;
        _ = MasterInGameCutInCharactersModel.CallGameCharacterUnitId;
        UnresolvedCall();
        CallConstructor<MasterGameCharacterUnitModel>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x25 == 0) goto B19;
        _ = MasterGameCharacterUnitModel.GameCharacterId;
        System.Enum.ToString(/* … */);
        if (x20 == 0) goto B19;
        MasterDataManager.GetMasterCharacter2D(/* … */);
        _ = MasterInGameCutInCharactersModel.ResponseGameCharacterUnitId;
        UnresolvedCall();
        CallConstructor<MasterGameCharacterUnitModel>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x24 == 0) goto B19;
        _ = MasterGameCharacterUnitModel.GameCharacterId;
        System.Enum.ToString(/* … */);
        if (x20 == 0) goto B19;
        MasterDataManager.GetMasterCharacter2D(/* … */);
        _ = MasterCharacterArchiveVoiceModel.ExternalId;
        UnresolvedCall();
        CallConstructor<MasterInGameCutInCharactersModel>(/* … */);
        if (x27 == 0) goto B19;
        _ = MasterInGameCutInCharactersModel.AssetBundleName1;
        if (w9 != 0) goto B22;
        UnresolvedCall();

    B22:
        AssetBundleNames.GetLiveCutinVoiceAssetBundleName(/* … */);
        _ = MasterInGameCutInCharactersModel.AssetBundleName1;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        _ = MasterInGameCutInCharactersModel.AssetBundleName2;
        AssetBundleNames.GetLiveCutinVoiceAssetBundleName(/* … */);
        _ = MasterInGameCutInCharactersModel.AssetBundleName2;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = MasterCharacterArchiveVoiceModel.GameCharacterId;
        if (x20 == 0) goto B19;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B19;
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;
        _ = MasterCharacterArchiveVoiceModel.GameCharacterId;
        if (x22 == 0) goto B19;
        // cmp w0, w8
        goto B17;

    B16:

    B17:
        _ = MasterCharacterArchiveVoiceModel.DisplayPhrase;
        _ = MasterCharacterArchiveVoiceModel.DisplayPhrase2;
        UnresolvedCall();
        CallConstructor<Character2DModel>(/* … */);
        UnresolvedCall();
        CallConstructor<Character2DModel>(/* … */);
        _ = MasterCharacterArchiveVoiceModel.GroupId;
        if (x21 == 0) goto B19;
        UserLiveCharacterArchiveVoiceModel.IsAlreadyRead(/* … */);
        CharacterArchive.Voice.Live.LiveCategoryVoicePageModel.CreatePairCutInReleaseCondition(/* … */);
        UnresolvedCall();
        CallConstructor<CharacterArchive.Voice.Live.VoicePageLiveCellViewData>(/* … */);
        return Result();

    B19:
        UnresolvedCall();
    }

    private IReadOnlyList<string> CreateResultVoiceReleaseConditionText(MasterLiveClearVoiceModel liveClearVoice, string characterName)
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

    B2:
        if (x19 == 0) goto B47;
        // cmp w8, #1
        if (ArmCondition.GT) goto B60;
        if (w8 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B47;
        if (x20 == 0) goto B56;
        UnresolvedCall();
        if (x0 == 0) goto B49;

    B56:
        if (w8 == 0) goto B48;
        UnresolvedCall();
        if (w8 != 0) goto B59;
        UnresolvedCall();

    B59:
        goto B41;

    B60:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B27;
        // cmp w8, #3
        if (ArmCondition.NE) goto B12;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B47;
        if (x20 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B49;

    B8:
        if (w8 == 0) goto B48;
        UnresolvedCall();
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        goto B41;

    B12:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B43;
        if ((w8 & (1UL << 0)) == 0) goto B44;

    B14:
        if (w8 == 0) goto B45;

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        CP.LogUtility.LogError(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B20:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B47;
        if (x20 == 0) goto B23;
        UnresolvedCall();
        if (x0 == 0) goto B49;

    B23:
        if (w8 == 0) goto B48;
        UnresolvedCall();
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        goto B41;

    B27:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B47;
        if (x20 == 0) goto B30;
        UnresolvedCall();
        if (x0 == 0) goto B49;

    B30:
        if (w8 == 0) goto B48;
        UnresolvedCall();
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:

    B41:
        WordingManager.GetFormat(/* … */);
        if (x19 == 0) goto B47;
        UnresolvedCall();
        return Result();

    B43:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B44:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B45:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B47:
        UnresolvedCall();

    B48:
        UnresolvedCall();

    B49:
        UnresolvedCall();
        UnresolvedCall();
    }

    private SortFilterDisplayStatus CreateSortFilterDisplayStatus()
    {
        CallConstructor<CharacterArchive.SortFilterDisplayStatus>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B16;
        if (w9 != 0) goto B24;
        if (w9 == 0) goto B13;

    B24:
        CharacterArchive.SortFilterDisplayStatus.SetEnabledFiler(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B16;
        // cmp w8, #0
        CharacterArchive.SortFilterDisplayStatus.SetSortOrder(/* … */);
        return Result();

    B13:
        if (x8 == 0) goto B16;
        // cmp w8, #0
        CharacterArchive.SortFilterDisplayStatus.SetEnabledFiler(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B8;
        goto B9;

    B16:
        UnresolvedCall();
    }

    private IReadOnlyList<VoicePageLiveCellViewData> CreateSortFilteredViewDataList()
    {
        // Generated implementations: 1, 96 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        CharacterArchive.Voice.Live.LiveCategoryVoicePageModel.CreateLiveCategoryGroupedCellViewDataList(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B8;
        CharacterArchive.Voice.Live.LiveCategoryVoicePageModel.CreateSortedViewDataList(/* … */);
        return Result();

    B8:
        UnresolvedCall();
    }

    private IReadOnlyList<VoicePageLiveCellViewData> CreateSortedViewDataList(IEnumerable<LiveCategoryGroupedCellViewData> sortDataList, LiveCategorySortFilterData.OrderBy orderBy)
    {
        // Generated implementations: 8, 760 bytes total.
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

    B2:
        if (w20 == 0) goto B6;
        if (w8 == 0) goto B9;
        if (x20 != 0) goto B13;
        goto B10;

    B6:
        if (w8 == 0) goto B27;
        if (x20 != 0) goto B31;
        goto B28;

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
        if (x20 != 0) goto B46;
        goto B24;

    B23:
        UnresolvedCall();
        if (x20 != 0) goto B46;

    B24:
        if (w9 != 0) goto B26;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B45;

    B27:
        UnresolvedCall();
        if (x20 != 0) goto B31;

    B28:
        if (w9 != 0) goto B30;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B31:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B34;
        if (x20 != 0) goto B38;
        goto B35;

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
        if (w8 == 0) goto B41;
        if (x20 != 0) goto B46;
        goto B42;

    B41:
        UnresolvedCall();
        if (x20 != 0) goto B46;

    B42:
        if (w9 != 0) goto B44;
        UnresolvedCall();

    B44:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B45:
        UnresolvedCall();

    B46:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);
    }

    private VoicePageLiveCellViewData CreateViewData(MasterCharacterArchiveVoiceModel voiceModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B24:
        if (x1 == 0) goto B21;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B27;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B26;
        if (w8 != 0) goto B9;
        TailCall(Sekai.CharacterArchive.Voice.Live.LiveCategoryVoicePageModel.CreateLiveCutInNormalViewData);

    B26:
        TailCall(Sekai.CharacterArchive.Voice.Live.LiveCategoryVoicePageModel.CreatePairLiveCuntInViewData);

    B27:
        TailCall(Sekai.CharacterArchive.Voice.Live.LiveCategoryVoicePageModel.CreateLiveResultViewData);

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

    private IReadOnlyList<VoicePageLiveCellViewData> CreateViewDataList(IReadOnlyList<MasterCharacterArchiveVoiceModel> voiceModels)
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

    private string GetSpiritAreaName(UnitType unitType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B29;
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

    B29:
        // cmp w19, #3
        if (ArmCondition.LE) goto B35;
        // cmp w19, #4
        if (ArmCondition.EQ) goto B39;
        // cmp w19, #6
        if (ArmCondition.EQ) goto B41;
        // cmp w19, #5
        if (ArmCondition.NE) goto B6;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;
        goto B20;

    B35:
        // cmp w19, #2
        if (ArmCondition.EQ) goto B4;
        // cmp w19, #3
        if (ArmCondition.NE) goto B6;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;
        goto B20;

    B39:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;
        goto B20;

    B41:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;
        goto B20;

    B4:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;

    B24:
        return Result();

    B6:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B25;
        if ((w8 & (1UL << 0)) == 0) goto B26;

    B8:
        if (w8 == 0) goto B27;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        CP.LogUtility.LogError(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        WordingManager.Get(/* … */);
        return Result();

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B26:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;
    }

    public VoicePageLiveCellViewData GetViewData(int pageIndex, int dataIndex)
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

    private IReadOnlyList<VoicePageLiveCellViewData> GetViewDataList(int pageIndex)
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

    private bool IsMatchCharacterFilter(VoicePageLiveCellViewData viewData)
    {
        // Generated implementations: 1, 228 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x8 != 0) goto B6;
        goto B13;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B13;

    B6:
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;
        if (x20 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.All<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B12:
        return Result();

    B13:
        UnresolvedCall();
    }

    private bool IsMatchReadStatusFilter(VoicePageLiveCellViewData viewData)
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
        if (w8 == 0) goto B36;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B13;
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        if (x20 == 0) goto B33;
        return Result();

    B13:
        if (x20 == 0) goto B33;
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

    B36:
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

    private bool IsMatchUnitTypeFilter(VoicePageLiveCellViewData viewData)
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

    private bool IsMatchVoiceTypeFilter(VoicePageLiveCellViewData viewData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x8 != 0) goto B6;
        goto B35;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B35;

    B6:
        if (x0 == 0) goto B35;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B35;
        if (w8 == 0) goto B30;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B14;
        // cmp w8, #1
        if (ArmCondition.NE) goto B17;
        if (x20 == 0) goto B35;
        if (x8 == 0) goto B35;
        // cmp w8, #2
        return Result();

    B14:
        if (x20 == 0) goto B35;
        if (x8 == 0) goto B35;
        // cmp w8, #2
        return Result();

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B35;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B35;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B31;
        if ((w8 & (1UL << 0)) == 0) goto B32;

    B24:
        if (w8 == 0) goto B33;

    B25:
        if ((w8 & (1UL << 0)) != 0) goto B27;

    B26:
        UnresolvedCall();

    B27:
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        CP.LogUtility.LogError(/* … */);

    B30:
        return Result();

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B32:
        UnresolvedCall();
        if (w8 != 0) goto B25;

    B33:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B26;
        goto B27;

    B35:
        UnresolvedCall();
    }

    public void SetFilterData(LiveCategorySortFilterData.ReadStatus readStatus, LiveCategorySortFilterData.VoiceType voiceType, int[] unCheckedCharacterIds)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B16;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B16;
        if (w9 != 0) goto B12;
        if (w9 == 0) goto B14;

    B12:

    B18:
        CharacterArchive.SortFilterDisplayStatus.SetEnabledFiler(/* … */);
        CharacterArchive.Voice.Live.LiveCategoryVoicePageModel.CreateSortFilteredViewDataList(/* … */);
        UnresolvedCall();
        CharacterArchive.Voice.Live.LiveCategoryVoicePageModel.GetPageCount(/* … */);
        return;

    B14:
        if (x8 == 0) goto B16;
        // cmp w8, #0
        goto B18;

    B16:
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
        CharacterArchive.Voice.Live.LiveCategoryVoicePageModel.CreateSortFilteredViewDataList(/* … */);
        UnresolvedCall();
        CharacterArchive.Voice.Live.LiveCategoryVoicePageModel.GetPageCount(/* … */);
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
        if (x8 == 0) goto B11;
        // cmp w20, #0
        CharacterArchive.SortFilterDisplayStatus.SetSortOrder(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B11;
        CharacterArchive.Voice.Live.LiveCategoryVoicePageModel.CreateSortedViewDataList(/* … */);
        UnresolvedCall();
        return;

    B11:
        UnresolvedCall();
    }

    public void UpdatePage(int pageIndex)
    {
        CharacterArchive.Voice.Live.LiveCategoryVoicePageModel.GetViewDataList(/* … */);
        TailCall(Unresolved);
    }

    private void UpdateSortFilteredViewDataList()
    {
        CharacterArchive.Voice.Live.LiveCategoryVoicePageModel.CreateSortFilteredViewDataList(/* … */);
        UnresolvedCall();
        CharacterArchive.Voice.Live.LiveCategoryVoicePageModel.GetPageCount(/* … */);
        return;
    }

    public LiveCategoryAllCharacterSortFilterData get_AllCharacterSortFilterData()
    {
        return Result();
    }

    public LiveCategorySortFilterData get_CurrentCharacterFilterData()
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

    public IReadOnlyList<VoicePageLiveCellViewData> get_CurrentPageViewDataList()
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

    private void set_CurrentPageViewDataList(IReadOnlyList<VoicePageLiveCellViewData> value)
    {
        TailCall(Unresolved);
    }

    private void set_PageCount(int value)
    {
        return;
    }

}
