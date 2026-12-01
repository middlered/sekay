// Sekai.ScreenLayerFreeLiveMusicSelect
namespace Sekai;

class ScreenLayerFreeLiveMusicSelect
{
    public ScreenLayerFreeLiveMusicSelect()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Service.LimitedTimeMusicService>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.ScreenLayerSoloLiveMusicSelectBase..ctor);
    }

    private bool CheckNeedRecreateTab()
    {
        if ((w8 & (1UL << 0)) != 0) goto B1;
        UnresolvedCall();

    B1:
        _ = PreliminaryTournamentUtility.CheckPlayableInSession;
        // cmp w20, w0
        if (ArmCondition.NE) goto B6;
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        SpecialSeasonUtility.IsAprilFool(/* … */);
        // cmp w19, w0
        return Result();

    B6:
        return Result();
    }

    protected override void CreateData()
    {
        ScreenLayerMusicSelectBase.CreateData(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicSelect.SetMusicCustomScoreDataDic);

    B2:
        UnresolvedCall();
    }

    protected override CategoryTabType[] CreateFilteringTabDataList()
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Insert(/* … */);

    B19:
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        UnresolvedCall();

    B7:

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        // cmp w20, w8
        if (ArmCondition.GE) goto B16;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        MusicUtility.MyListIndexToCategoryType(/* … */);
        MusicUtility.GetMyList(/* … */);
        if (x0 == 0) goto B8;
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B8;
        UnresolvedCall();
        goto B8;

    B16:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        return Result();

    B17:
        UnresolvedCall();
    }

    private Dictionary<int, MusicSelectMusicCustomScoreData> CreateMusicCustomScoreDataDic()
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
        MusicScoreMaker.OutGame.MusicScoreMakerUtility.CreateMusicCustomScoreDataDic(/* … */);
        MusicSettingDataList.LoadFromStorage(/* … */);
        if (x0 == 0) goto B131;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B131;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B59;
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
        System.Collections.Generic.KeyValuePair<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Deconstruct(/* … */);
        if (x21 == 0) goto B122;
        if (x8 == 0) goto B5;
        System.Collections.Generic.CollectionExtensions.GetValueOrDefault<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B124;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B16;

    B15:
        MusicSettingData.SetCustomMusicScoreId(/* … */);

    B16:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B32;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B20:
        if ((w9 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.KeyValuePair<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Deconstruct(/* … */);
        if (x22 == 0) goto B38;
        UnresolvedCall();
        if (x26 == 0) goto B15;
        if (x0 == 0) goto B39;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B30;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B40;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        if (x2 == 0) goto B31;
        if (x0 == 0) goto B41;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B16;

    B30:
        MusicSettingData.SetCustomMusicScoreId(/* … */);
        goto B16;

    B31:
        MusicSettingData.SetCustomMusicScoreId(/* … */);
        goto B16;

    B32:

    B33:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x0 != 0) goto B123;
        // cmp w22, #9
        if (ArmCondition.EQ) goto B36;
        if (w22 != 0) goto B60;

    B36:
        if (x0 == 0) goto B125;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B5;

    B38:
        UnresolvedCall();
        goto B130;

    B39:
        UnresolvedCall();
        goto B130;

    B40:
        UnresolvedCall();
        goto B130;

    B41:
        UnresolvedCall();
        goto B130;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;

    B57:
        // cmp w23, #1
        if (ArmCondition.NE) goto B133;
        UnresolvedCall();
        UnresolvedCall();
        goto B33;

    B59:

    B60:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 != 0) goto B164;

    B61:
        // cmp w22, #0xa
        if (ArmCondition.EQ) goto B63;
        if (w22 != 0) goto B119;

    B63:
        if (x25 == 0) goto B131;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B65:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B115;
        if ((w9 & (1UL << 0)) != 0) goto B69;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B70;
        goto B71;

    B69:
        if ((w9 & (1UL << 0)) != 0) goto B71;

    B70:
        UnresolvedCall();

    B71:
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.KeyValuePair<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Deconstruct(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B126;
        MasterDataManager.GetMasterMusicAll(/* … */);
        if (x20 == 0) goto B127;
        if (x0 == 0) goto B128;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B75:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B91;
        if ((w9 & (1UL << 0)) != 0) goto B79;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B80;
        goto B81;

    B79:
        if ((w9 & (1UL << 0)) != 0) goto B81;

    B80:
        UnresolvedCall();

    B81:
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.KeyValuePair<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Deconstruct(/* … */);
        if (x24 == 0) goto B75;
        if (w8 == 0) goto B75;
        if (x22 == 0) goto B85;
        MasterMusicAll.ExistDifficulty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B75;

    B85:
        if (x0 == 0) goto B96;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B75;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B97;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        MusicSettingDataList.GetOrCreateSettingData(/* … */);
        if (x24 == 0) goto B99;
        if (x0 == 0) goto B98;
        MusicSettingData.SetCustomMusicScoreId(/* … */);
        goto B75;

    B91:

    B92:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 != 0) goto B129;
        // cmp w20, #0xb
        if (ArmCondition.EQ) goto B65;
        if (w20 == 0) goto B65;
        goto B116;

    B96:
        UnresolvedCall();
        goto B130;

    B97:
        UnresolvedCall();
        goto B130;

    B98:
        UnresolvedCall();
        goto B130;

    B99:
        UnresolvedCall();
        goto B130;
        goto B103;
        goto B112;
        goto B103;

    B103:
        goto B113;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;

    B112:

    B113:
        // cmp w1, #1
        if (ArmCondition.NE) goto B120;
        UnresolvedCall();
        UnresolvedCall();
        goto B92;

    B115:

    B116:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 != 0) goto B164;

    B117:
        // cmp w8, #0x10
        if (ArmCondition.NE) goto B119;
        MusicSettingDataList.SaveToStorage(/* … */);

    B119:
        return Result();

    B120:

    B121:
        UnresolvedCall();
        goto B156;

    B122:
        UnresolvedCall();
        goto B130;

    B123:
        UnresolvedCall();
        goto B130;

    B124:
        UnresolvedCall();
        goto B130;

    B125:
        UnresolvedCall();
        goto B130;

    B126:
        UnresolvedCall();
        goto B130;

    B127:
        UnresolvedCall();
        goto B130;

    B128:
        UnresolvedCall();
        goto B130;

    B129:
        UnresolvedCall();

    B130:

    B131:
        UnresolvedCall();
        goto B121;

    B133:
        UnresolvedCall();
        goto B162;
        goto B140;
        goto B140;
        goto B155;
        goto B155;
        goto B140;
        goto B140;

    B140:
        goto B156;
        goto B155;
        goto B155;
        goto B155;
        goto B161;
        goto B161;
        goto B161;
        goto B161;
        goto B161;
        goto B161;
        goto B161;
        goto B161;
        goto B161;
        goto B161;
        goto B161;

    B155:

    B156:
        // cmp w1, #1
        if (ArmCondition.NE) goto B160;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B117;
        goto B164;

    B160:
        UnresolvedCall();
        goto B166;

    B161:

    B162:
        // cmp w23, #1
        if (ArmCondition.NE) goto B165;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B61;

    B164:
        UnresolvedCall();

    B165:
        UnresolvedCall();

    B166:
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void CreateTabData()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        ScreenLayerMusicSelectBase.ClearTabDataList(/* … */);

    B5:
        TailCall(Sekai.ScreenLayerMusicSelectBase.CreateTabData);
    }

    protected override LiveType GetLiveType()
    {
        return Result();
    }

    private MusicSelectMusicCustomScoreData GetMusicCustomScoreData(int musicId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Collections.Generic.CollectionExtensions.GetValueOrDefault<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    protected override Dictionary<int, MusicSelectMusicCustomScoreData> GetMusicCustomScoreDataDic()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        return Result();

    B2:
        return Result();
    }

    protected override MusicPlayType GetMusicPlayType()
    {
        return Result();
    }

    protected override MusicSelect.CellViewMode GetMusicSelectCellViewMode()
    {
        return Result();
    }

    protected override MenuScreenType GetNextUIForward()
    {
        // cmp w8, #1
        return Result();
    }

    private void HideTournamentHighScore()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B7:
        if (x0 == 0) goto B10;
        TailCall(Sekai.ScreenLayerFreeLiveCellPhone.HideTournamentHighScore);

    B10:
        UnresolvedCall();
    }

    protected override void LoadSettingFromSaveData()
    {
        ScreenLayerMusicSelectBase.LoadSettingFromSaveData(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;

    B2:
        return;
    }

    protected override void LoadSortFilterConfig()
    {
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<FreeLiveMusicSelectSortFilterConfig>(/* … */);
        UnresolvedCall();
        CallConstructor<MusicSelectSortFilterData>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B17;
        MusicSelectSortFilterData.SetEnableExistCustomMusicScore(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B17;
        ScreenManager.GetPrevUIScreenType(/* … */);
        // cmp w0, #0x65
        if (ArmCondition.NE) goto B22;
        if (x8 == 0) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B8:
        if (w8 == 0) goto B15;

    B9:
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B10:
        if (x19 == 0) goto B17;

    B21:
        TailCall(Sekai.MusicSelectSortFilterData.SetFilterType);

    B22:
        return;

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B16:
        UnresolvedCall();
        if (x19 != 0) goto B21;

    B17:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        // Generated implementations: 1, 24 bytes total.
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
        if (w8 == 0) goto B5;
        if (x19 != 0) goto B63;
        goto B12;

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B69;
        ScreenManager.GetPrevUIScreenType(/* … */);
        // cmp w0, #0x65
        if (x19 == 0) goto B12;

    B63:
        // cmp w11, w10
        if (ArmCondition.LO) goto B12;
        // cmp x9, x8
        if (ArmCondition.NE) goto B12;
        if (w8 == 0) goto B70;

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B69;
        ScreenManager.AddScreen(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        _ = PreliminaryTournamentUtility.CheckPlayableInSession;
        // cmp w21, w0
        if (ArmCondition.NE) goto B23;
        if (w8 == 0) goto B39;
        SpecialSeasonUtility.IsAprilFool(/* … */);
        // cmp w21, w0
        if (ArmCondition.NE) goto B24;

    B20:
        _ = PreliminaryTournamentUtility.CheckPlayableInSession;
        if (w8 == 0) goto B25;

    B21:
        SpecialSeasonUtility.IsAprilFool(/* … */);
        if (w0 != 0) goto B26;
        goto B46;

    B23:

    B24:
        _ = PreliminaryTournamentUtility.CheckPlayableInSession;
        if (w8 != 0) goto B21;

    B25:
        UnresolvedCall();
        SpecialSeasonUtility.IsAprilFool(/* … */);
        if (w0 == 0) goto B46;

    B26:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        SpecialSeasonUtility.GetCurrentSpecialSeason(/* … */);
        if (x21 == 0) goto B69;
        MasterDataManager.GetSpecialSeasonMusicVocals(/* … */);
        if (x0 == 0) goto B46;
        if (w9 == 0) goto B58;
        if (x21 != 0) goto B62;
        goto B59;

    B39:
        UnresolvedCall();
        SpecialSeasonUtility.IsAprilFool(/* … */);
        // cmp w21, w0
        if (ArmCondition.EQ) goto B20;
        goto B24;

    B58:
        UnresolvedCall();
        if (x21 != 0) goto B62;

    B59:
        if (w10 != 0) goto B61;
        UnresolvedCall();

    B61:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B62:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B47;

    B46:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);

    B47:
        if (x0 == 0) goto B69;
        Service.LimitedTimeMusicService.GetOpenedLimitedTimeMusicIds(/* … */);
        if (x0 == 0) goto B51;
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B51;
        goto B65;

    B51:
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);

    B65:
        PreliminaryTournamentUtility.CheckCurrentTournamentReleaseCondition(/* … */);
        ScreenLayerFreeLiveMusicSelect.CreateMusicCustomScoreDataDic(/* … */);
        UnresolvedCall();
        TailCall(Sekai.ScreenLayerSoloLiveMusicSelectBase.OnBoot);

    B70:
        UnresolvedCall();
        CallConstructor<ScreenLayerFreeLiveCellPhone.BootArg>(/* … */);
        if (x21 == 0) goto B69;
        UnresolvedCall();
        if (w8 != 0) goto B67;
        UnresolvedCall();

    B67:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B69;
        ScreenManager.AddScreen(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B69:
        UnresolvedCall();
    }

    private void OnChangeDifficulty(MusicDifficulty difficulty)
    {
        // cmp w8, #1
        if (ArmCondition.EQ) goto B3;

    B3:
        TailCall(Sekai.ScreenLayerMusicSelectBase.UpdateDifficulty);
    }

    private void OnClickChangeMusicScore(MusicDifficulty difficulty)
    {
        // Generated implementations: 1, 40 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B35;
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

    B35:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B30;
        UnresolvedCall();
        if (x0 == 0) goto B20;
        _ = MusicViewDataBase.MusicId;
        System.Collections.Generic.CollectionExtensions.GetValueOrDefault<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B21;
        if (x22 == 0) goto B30;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B8;
        if (x8 != 0) goto B9;

    B8:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B9:
        if (x21 == 0) goto B30;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (x8 == 0) goto B12;
        if (x21 != 0) goto B13;

    B12:

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x24 == 0) goto B30;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B29;
        MasterMusicAllModel.ExistDifficulty(/* … */);
        if (x19 == 0) goto B30;

    B19:
        Dialog.ChangeFreeLiveMusicScoreSubWindowDialog.Setup(/* … */);

    B20:
        return;

    B21:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B31;
        if ((w8 & (1UL << 0)) == 0) goto B32;

    B23:
        if (w8 == 0) goto B33;

    B24:
        if ((w8 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        CP.LogUtility.LogError(/* … */);
        return;

    B29:
        if (x19 != 0) goto B19;

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B32:
        UnresolvedCall();
        if (w8 != 0) goto B24;

    B33:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B25;
        goto B26;
    }

    public override void OnClickDecide()
    {
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B24:
        if ((w8 & (1UL << 0)) != 0) goto B3;
        ScreenLayerSoloLiveMusicSelectBase.OnClickDecide(/* … */);
        // cmp w8, #1
        if (ArmCondition.EQ) goto B14;
        if (w8 != 0) goto B3;
        UnresolvedCall();
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        _ = MasterMusicVocalModel.Id;
        if (x0 == 0) goto B23;
        _ = MusicViewDataBase.MusicId;
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        System.Collections.Generic.CollectionExtensions.GetValueOrDefault<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B32;
        UnresolvedCall();
        goto B33;

    B14:
        if (x20 == 0) goto B23;
        if (x0 == 0) goto B23;
        _ = MasterMusicVocalModel.Id;
        CallConstructor<ScreenLayerTournamentFinalConfirmation.DataShip>(/* … */);
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B23;
        ScreenManager.PushUIScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B23;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B23;
        goto B25;

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B23;
        ScreenManager.PushUIScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B23;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B23;

    B25:
        UnresolvedCall();

    B3:
        return;

    B23:
        UnresolvedCall();
    }

    private void OnClickGoToMusicShop()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        ScreenLayerSoloLiveMusicSelectBase.ForceStopShuffle(/* … */);
        if (w8 == 0) goto B5;

    B3:
        TailCall(Sekai.AreaUtility.TransitionMusicShop);

    B4:
        UnresolvedCall();
        ScreenLayerSoloLiveMusicSelectBase.ForceStopShuffle(/* … */);
        if (w8 != 0) goto B3;

    B5:
        UnresolvedCall();
        TailCall(Sekai.AreaUtility.TransitionMusicShop);
    }

    public void OnClickPreliminaryScoreDetail()
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B3;
        if (x8 == 0) goto B11;
        PreliminaryTournamentUtility.GetCurrentPreliminaryTournamentResult(/* … */);
        if (x0 == 0) goto B3;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B11;
        TailCall(Sekai.PreliminaryTournamentHighScoreDialog.Setup);

    B3:
        return;

    B11:
        UnresolvedCall();
    }

    private void OnClickShuffleButton()
    {
        if (x0 == 0) goto B2;
        TournamentModeToggle.SetActive(/* … */);
        TailCall(Sekai.ScreenLayerSoloLiveMusicSelectBase.OnClickShuffleButton);

    B2:
        UnresolvedCall();
    }

    private void OnCloseChangeMusicScoreDialog(ChangeFreeLiveMusicScoreSubWindowDialog dialog, int musicId, MusicDifficulty difficulty, List<UserCustomMusicScorePublishedResponse> selectableList)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B10;
        _ = Dialog.ChangeFreeLiveMusicScoreSubWindowDialog.SelectMusicScoreId;
        if (x24 == 0) goto B10;
        UnresolvedCall();
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);

    B7:
        ScreenLayerFreeLiveMusicSelect.SetSelectedCustomMusicScore(/* … */);
        ScreenLayerFreeLiveMusicSelect.SaveSelectedCustomMusicScore(/* … */);
        if (x0 == 0) goto B10;
        MusicSelect.SetMusicCustomScoreDataDic(/* … */);
        if (x0 == 0) goto B10;
        MusicSelect.UpdateDifficulty(/* … */);
        CallIndirect(x9);
        return;

    B10:
        UnresolvedCall();
    }

    protected override void OnExitStart()
    {
        ScreenLayerMusicSelectBase.OnExitStart(/* … */);
        ScreenLayerFreeLiveMusicSelect.RemoveCellPhoneIfNeeded(/* … */);
        TailCall(Sekai.ScreenLayerMusicSelectBase.UpdateDifficulty);
    }

    protected override void OnExited()
    {
        ScreenLayerSoloLiveMusicSelectBase.OnExited(/* … */);
        TailCall(Unresolved);
    }

    protected override void OnFinishStartAnimation()
    {
        // Generated implementations: 1, 124 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayerMusicSelectBase.OnFinishStartAnimation(/* … */);
        AutoLiveUtility.IsRunningConsecutiveAutoLive(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        AutoLiveUtility.IsExistAutoLiveFrontScreen(/* … */);
        if (w0 == 0) goto B5;

    B4:
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.DOVirtual.DelayedCall);

    B5:
        return;
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B18;
        goto B17;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B17;

    B18:
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        ScreenLayerSoloLiveMusicSelectBase.OnInitComponent(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        if (x8 == 0) goto B11;
        if (x0 != 0) goto B12;
        goto B17;

    B10:
        goto B19;

    B11:
        if (x0 == 0) goto B17;

    B12:
        TournamentModeToggle.IsTournamentMode(/* … */);

    B19:
        ScreenLayerFreeLiveMusicSelect.SetupCellPhone(/* … */);
        ScreenLayerFreeLiveMusicSelect.SwitchViewMode(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x8 == 0) goto B16;
        if (x20 == 0) goto B17;

    B15:
        TailCall(Sekai.TournamentModeToggle.Initialize);

    B16:
        if (x20 != 0) goto B15;

    B17:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        TailCall(Sekai.ScreenLayerMusicSelectBase.OnScreenStart);
    }

    protected override void OnSelectCellCategoryTabList(CategoryTabType data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w19, #0x10
        if (ArmCondition.NE) goto B8;
        if (x0 == 0) goto B9;
        Service.LimitedTimeMusicService.GetOpenedLimitedTimeMusicIds(/* … */);
        if (x0 == 0) goto B8;
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B8;
        if (x0 == 0) goto B9;
        Service.LimitedTimeMusicService.GetMusicDifficulty(/* … */);

    B8:
        TailCall(Sekai.ScreenLayerSoloLiveMusicSelectBase.OnSelectCellCategoryTabList);

    B9:
        UnresolvedCall();
    }

    private void OnTournamentModeToggleOff()
    {
        if (x0 == 0) goto B4;
        _ = MusicViewDataBase.MusicId;
        PreliminaryTournamentUtility.SetCurrentTournamentModeEnable(/* … */);
        ScreenLayerFreeLiveMusicSelect.SwitchViewMode(/* … */);
        CallIndirect(x9);
        if (x0 == 0) goto B4;
        TailCall(Sekai.ScreenLayerFreeLiveCellPhone.SelectDifficulty);

    B4:
        UnresolvedCall();
    }

    private void OnTournamentModeToggleOn()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        MasterDataManager.GetActivePreliminaryTournament(/* … */);
        if (x0 == 0) goto B16;
        if (x0 == 0) goto B21;
        MusicViewDataBase.GetSelectedCellTournamentMusicDifficulty(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;
        if (x0 == 0) goto B21;
        MusicViewDataBase.IsReleased(/* … */);
        if (w0 == 0) goto B12;
        if (x0 == 0) goto B21;
        _ = MusicViewDataBase.MusicId;
        PreliminaryTournamentUtility.SetCurrentTournamentModeEnable(/* … */);
        ScreenLayerFreeLiveMusicSelect.SwitchViewMode(/* … */);
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B21;
        // cmp w8, w9
        if (ArmCondition.NE) goto B24;
        return;

    B12:
        if (x0 == 0) goto B21;
        TournamentModeToggle.SetToggleState(/* … */);
        PreliminaryTournamentUtility.GetReleaseConditionSentence(/* … */);
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        TailCall(Sekai.UI.UIPartsCommonBalloon.Setup);

    B16:
        TailCall(Sekai.ScreenLayerMusicSelectBase.UpdateMusicListView);

    B24:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B21;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        TailCall(Sekai.ApplicationLocalSettings.SaveToStorage);

    B21:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayerMusicSelectBase.OnWillExit);
    }

    private void RemoveCellPhoneIfNeeded()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B15;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;

    B6:
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #0x11
        if (ArmCondition.EQ) goto B14;
        // cmp w0, #0xcc
        if (ArmCondition.EQ) goto B14;
        // cmp w0, #0x102
        if (ArmCondition.EQ) goto B14;
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B11:
        if (x0 == 0) goto B15;
        TailCall(Sekai.ScreenLayerLiveCellPhoneBase.RemoveScreen);

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    protected override void SaveSelectedConfig()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<LastSelectedMusicConfig>(/* … */);
        if (x20 == 0) goto B7;
        _ = ScreenLayerMusicSelectBase.SelectedMusicId;
        if (x21 == 0) goto B7;
        if (x21 == 0) goto B7;
        _ = ScreenLayerMusicSelectBase.MusicSelectViewMode;
        if (x8 == 0) goto B7;
        TailJumpIndirect(x2);

    B7:
        UnresolvedCall();
    }

    private void SaveSelectedCustomMusicScore(int musicId, MusicDifficulty difficulty, string customMusicScoreId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        MusicSettingDataList.LoadFromStorage(/* … */);
        if (x0 == 0) goto B6;
        MusicSettingDataList.GetOrCreateSettingData(/* … */);
        if (x0 == 0) goto B6;
        MusicSettingData.SetCustomMusicScoreId(/* … */);
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        MusicSettingDataList.SaveToStorage(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    public void SetSelectedCustomMusicScore(int musicId, MusicDifficulty difficulty, UserCustomMusicScorePublishedResponse customScore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Collections.Generic.CollectionExtensions.GetValueOrDefault<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        if (x19 == 0) goto B19;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        return;

    B8:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B10:
        if (w8 == 0) goto B18;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        CP.LogUtility.LogError(/* … */);
        return;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B18:
        UnresolvedCall();
        goto B11;

    B19:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        return;
    }

    private void SetupCellPhone()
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
        if (x0 == 0) goto B32;
        _ = MusicViewDataBase.MusicId;
        if (x8 == 0) goto B52;
        if (x0 == 0) goto B21;
        _ = MasterMusicVocalModel.Id;
        if ((w8 & (1UL << 0)) == 0) goto B33;
        goto B34;

    B32:
        if ((w8 & (1UL << 0)) != 0) goto B34;

    B33:
        UnresolvedCall();

    B34:
        System.Collections.Generic.CollectionExtensions.GetValueOrDefault<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #1
        if (ArmCondition.EQ) goto B51;
        if (x8 == 0) goto B36;

    B36:
        if (x0 == 0) goto B21;

    B37:
        _ = MusicSelectSortFilterData.SortType;
        CallIndirect(x9);
        _ = ScreenLayerMusicSelectBase.ExistsReleasedMusic;
        UnresolvedCall();
        CallConstructor<ScreenLayerFreeLiveCellPhone.MusicSelectData>(/* … */);
        if (x0 == 0) goto B21;
        ScreenLayerFreeLiveCellPhone.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B21;
        ScreenLayerFreeLiveCellPhone.set_OnClickRandom(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B21;
        ScreenLayerFreeLiveCellPhone.set_OnClickRank(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B21;
        ScreenLayerFreeLiveCellPhone.set_OnClickDecide(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B21;
        ScreenLayerFreeLiveCellPhone.set_OnClickDifficulty(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B21;
        ScreenLayerFreeLiveCellPhone.set_OnClickChangeVocal(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B21;
        ScreenLayerFreeLiveCellPhone.set_OnClickChangeMusicScore(/* … */);
        return;

    B51:
        if (x0 != 0) goto B37;

    B21:
        UnresolvedCall();

    B52:
        if ((w8 & (1UL << 0)) == 0) goto B33;
        goto B34;
    }

    protected override void SetupCellPhoneView(MusicViewDataBase cellData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B16;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;

    B6:
        if (x20 == 0) goto B17;
        _ = MusicViewDataBase.MusicId;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        System.Collections.Generic.CollectionExtensions.GetValueOrDefault<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #1
        if (ArmCondition.EQ) goto B19;
        if (x8 == 0) goto B12;

    B12:
        if (x0 == 0) goto B20;

    B13:
        _ = MasterMusicVocalModel.Id;
        if (x0 == 0) goto B20;
        _ = MusicSelectSortFilterData.SortType;
        CallIndirect(x9);
        _ = ScreenLayerMusicSelectBase.ExistsReleasedMusic;
        UnresolvedCall();
        CallConstructor<ScreenLayerFreeLiveCellPhone.MusicSelectData>(/* … */);
        if (x0 == 0) goto B20;
        ScreenLayerFreeLiveCellPhone.SetMusicData(/* … */);

    B16:
        return;

    B17:
        if (x0 == 0) goto B20;
        TailCall(Sekai.ScreenLayerFreeLiveCellPhone.SetupEmpty);

    B19:
        if (x0 != 0) goto B13;

    B20:
        UnresolvedCall();
    }

    protected override void SetupInitialDataFromSetting()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<LastSelectedMusicConfig>(/* … */);
        if (x20 == 0) goto B5;
        if (x8 == 0) goto B5;
        TailCall(Sekai.ScreenLayerMusicSelectBase.SetupInitialDataFromSetting);

    B5:
        UnresolvedCall();
    }

    private void ShowTournamentHighScore()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B7:
        if (x0 == 0) goto B10;
        TailCall(Sekai.ScreenLayerFreeLiveCellPhone.ShowTournamentHighScore);

    B10:
        UnresolvedCall();
    }

    private void SwitchViewMode(ScreenLayerFreeLiveMusicSelect.Mode mode, MusicDifficulty musicDifficulty = (MusicDifficulty)5, bool forceUpdate = false)
    {
        if (x0 == 0) goto B8;
        // cmp w1, #1
        TournamentModeToggle.SetToggleState(/* … */);
        CallIndirect(x9);
        // cmp w8, #1
        if (ArmCondition.NE) goto B37;
        if (x0 == 0) goto B8;
        MusicSelect.SetMusicCustomScoreDataDic(/* … */);
        if (x0 == 0) goto B8;
        MusicSelectSortFilterData.SetEnableExistCustomMusicScore(/* … */);
        ScreenLayerMusicSelectBase.UpdateDifficulty(/* … */);
        if (x0 == 0) goto B8;
        ScreenLayerFreeLiveCellPhone.RefreshDifficultyView(/* … */);
        if (x0 == 0) goto B8;
        ScreenLayerFreeLiveCellPhone.ConfirmDifficulty(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B54;
        if (w9 == 0) goto B55;

    B44:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B56;
        goto B57;

    B37:
        if (x0 == 0) goto B8;
        MusicSelect.SetMusicCustomScoreDataDic(/* … */);
        if (x0 == 0) goto B8;
        MusicSelectSortFilterData.SetEnableExistCustomMusicScore(/* … */);
        ScreenLayerMusicSelectBase.UpdateDifficulty(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B50;
        if (w9 == 0) goto B51;

    B48:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B52;
        goto B56;

    B50:
        UnresolvedCall();
        if (w9 != 0) goto B48;

    B51:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B56;

    B52:
        if (x0 == 0) goto B8;
        TailCall(Sekai.ScreenLayerFreeLiveCellPhone.HideTournamentHighScore);

    B54:
        UnresolvedCall();
        if (w9 != 0) goto B44;

    B55:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B57;

    B56:
        return;

    B57:
        if (x0 == 0) goto B8;
        TailCall(Sekai.ScreenLayerFreeLiveCellPhone.ShowTournamentHighScore);

    B8:
        UnresolvedCall();
    }

    private void UpdateDifficulty()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        MasterMusicAllModel.GetDefaultDifficulty(/* … */);
        return;

    B3:
        UnresolvedCall();
    }

    protected override void UpdateSelectedDataDisplay()
    {
        if (x0 == 0) goto B5;
        MusicViewDataBase.ExistsDifficulty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        if (x0 == 0) goto B32;
        _ = MusicViewDataBase.MusicId;
        ScreenLayerMusicSelectBase.HasSelectableCustomMusicScore(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        if (x8 == 0) goto B32;
        if (x0 == 0) goto B32;
        MasterMusicAllModel.GetDefaultDifficulty(/* … */);

    B5:
        ScreenLayerMusicSelectBase.UpdateSelectedDataDisplay(/* … */);
        if (x8 == 0) goto B9;
        PreliminaryTournamentUtility.IsSpecifiedMusic(/* … */);
        if (w9 == 0) goto B40;
        if (w0 == 0) goto B40;
        if (x8 == 0) goto B32;
        if (x0 != 0) goto B15;
        goto B32;

    B9:
        if (x8 == 0) goto B32;
        goto B17;

    B40:
        if (x8 == 0) goto B42;
        if (x0 == 0) goto B32;

    B15:
        if ((w11 & (1UL << 0)) == 0) goto B20;

    B17:
        if (x0 == 0) goto B32;
        ScreenLayerFreeLiveCellPhone.SelectDifficulty(/* … */);
        ScreenLayerFreeLiveMusicSelect.SwitchViewMode(/* … */);
        if (x0 == 0) goto B32;
        TailCall(Sekai.TournamentModeToggle.SetActive);

    B20:
        if ((w9 & (1UL << 0)) == 0) goto B27;
        TournamentModeToggle.IsTournamentMode(/* … */);
        if (w8 != 0) goto B28;

    B22:
        if (x0 == 0) goto B32;
        TournamentModeToggle.SetActive(/* … */);
        ScreenLayerFreeLiveMusicSelect.SwitchViewMode(/* … */);
        if (w1 == 0) goto B31;
        ScreenLayerMusicSelectBase.UpdateDifficulty(/* … */);
        if (x0 == 0) goto B32;
        TailCall(Sekai.ScreenLayerFreeLiveCellPhone.SelectDifficulty);

    B27:
        TournamentModeToggle.IsTournamentMode(/* … */);
        if (w8 == 0) goto B22;

    B28:
        if (x0 == 0) goto B32;
        TournamentModeToggle.SetActive(/* … */);
        if (x0 == 0) goto B32;
        MusicViewDataBase.GetSelectedCellTournamentMusicDifficulty(/* … */);
        TailCall(Sekai.ScreenLayerFreeLiveMusicSelect.SwitchViewMode);

    B42:
        if (x0 != 0) goto B15;

    B32:
        UnresolvedCall();

    B31:
        return;
    }

    protected override bool get_EnabledShuffle()
    {
        return Result();
    }

}
