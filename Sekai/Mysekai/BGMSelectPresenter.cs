// Sekai.Mysekai.BGMSelectPresenter
namespace Sekai.Mysekai;

class BGMSelectPresenter
{
    public BGMSelectPresenter(MysekaiBGMSelectView view)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiBGMSelectSortFilterDataModel>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    private void CreateData()
    {
        Mysekai.BGMSelectPresenter.CreateTabData(/* … */);
        Mysekai.BGMSelectPresenter.CreateDisplayMusicData(/* … */);
        if (x19 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    private List<MysekaiMusicRecordModel> CreateDisplayMusicData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B23;
        Mysekai.BGMSelectPresenter.GetFilteredCellDataList(/* … */);
        if (x8 == 0) goto B23;
        Mysekai.BGMSelectPresenter.SortDisplayDataList(/* … */);
        if (x0 == 0) goto B23;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B7;

    B6:
        // cmp w9, w10

    B7:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        if ((w9 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B30:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (x9 == 0) goto B20;
        if (x9 == 0) goto B16;
        if (x8 != 0) goto B6;

    B16:
        if (x8 == 0) goto B21;
        goto B7;

    B18:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B19:
        return Result();

    B20:
        UnresolvedCall();
        goto B22;

    B21:
        UnresolvedCall();

    B22:

    B23:
        UnresolvedCall();
        goto B32;
        goto B32;
        goto B32;

    B32:
        // cmp w1, #1
        if (ArmCondition.NE) goto B35;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B19;
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private CategoryTabType[] CreateFilteringTabDataList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    private void CreateSelectMusicCellData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B15;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B15;
        UnresolvedCall();

    B6:
        if (x8 == 0) goto B15;
        if (x9 == 0) goto B10;
        if (w9 == 0) goto B10;
        return;

    B10:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B13;
        if (x19 == 0) goto B15;
        TailCall(Unresolved);

    B13:
        if (x19 == 0) goto B15;
        System.Linq.Enumerable.First<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;

    B15:
        UnresolvedCall();
    }

    private void CreateTabData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.BGMSelectPresenter.CreateFilteringTabDataList(/* … */);
        if (x20 == 0) goto B15;
        UnresolvedCall();
        if (x8 == 0) goto B15;
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B15;

    B9:
        if (x8 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B15;
        UnresolvedCall();
        if (x9 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        MusicSelectUnitTabList.Initialize(/* … */);
        return;

    B15:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B17;
        if (x9 == 0) goto B8;
        if ((w9 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        if (x8 == 0) goto B17;

    B6:
        if (x9 == 0) goto B9;
        // cmp x10, x8
        Mysekai.BGMSelectPresenter.PlayBgm(/* … */);
        goto B9;

    B8:
        Mysekai.BGMSelectPresenter.PlayDefaultBGM(/* … */);

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        Mysekai.MysekaiBGMManager.SetFadeTime(/* … */);
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        Mysekai.MysekaiRecordSettingDataList.SaveToStorage(/* … */);
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        Mysekai.MysekaiBGMPlayerView.Dispose(/* … */);
        Mysekai.BGMSelectPresenter.UnloadAssetBundle(/* … */);
        Mysekai.BGMSelectPresenter.SaveSelectedConfig(/* … */);
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        TailCall(Sekai.FreeWordFilterContent.Clear);

    B17:
        UnresolvedCall();
    }

    public UniTask ExecuteMysekaiMusicPlaySetApiIfNeeded()
    {
        // Async MoveNext: 1496 bytes, 94 blocks, 41 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiBGMSelectUtility.ExecuteMysekaiMusicPlayEjectApiIfNeeded x1
        // Async call: Sekai.Mysekai.MysekaiBGMSelectUtility.ExecuteMysekaiMusicPlaySetApiIfNeeded x1
        // Generated implementations: 2, 1508 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private List<MysekaiMusicRecordModel> GetFilteredCellDataList(CategoryTabType categoryTabType)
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
        if (x8 == 0) goto B45;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B45;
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
        if (x0 == 0) goto B41;
        goto B13;

    B12:
        if (x23 == 0) goto B41;

    B13:
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        goto B19;

    B18:

    B19:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B31;
        if (x23 == 0) goto B42;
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
        Mysekai.BGMSelectPresenter.IsTabFilterExist(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        Mysekai.BGMSelectPresenter.IsFilterDialogExist(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if (x19 == 0) goto B43;
        UnresolvedCall();
        goto B12;

    B31:
        if (x21 == 0) goto B39;

    B32:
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

    B39:
        if (x20 != 0) goto B46;
        return Result();

    B41:
        UnresolvedCall();
        goto B44;

    B42:
        UnresolvedCall();
        goto B44;

    B43:
        UnresolvedCall();

    B44:

    B45:
        UnresolvedCall();

    B46:
        UnresolvedCall();
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;

    B58:
        // cmp w1, #1
        if (ArmCondition.NE) goto B60;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B32;
        goto B39;

    B60:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void InitBGMPlayerView(bool isInit)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B6;
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B7;
        Mysekai.MysekaiBGMPlayerView.Init(/* … */);

    B6:
        TailCall(Sekai.Mysekai.BGMSelectPresenter.SetupBGMPlayerView);

    B7:
        UnresolvedCall();
    }

    public void Initialize(int mysekaiSiteId, int musicPlayFixtureId, int musicPlayFixtureColorId)
    {
        if (x20 == 0) goto B2;
        Mysekai.MysekaiRecordSettingDataList.GetOrCreateSettingDataList(/* … */);
        UnresolvedCall();
        Mysekai.BGMSelectPresenter.LoadSettingFromSaveData(/* … */);
        TailCall(Sekai.Mysekai.BGMSelectPresenter.Resume);

    B2:
        UnresolvedCall();
    }

    private static bool IsCharacterExist(MysekaiMusicRecordModel musicRecordModel, BGMFilterData filterData)
    {
        // Generated implementations: 5, 160 bytes total.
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
        if (x20 == 0) goto B46;
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        return Result();

    B5:
        if (x0 == 0) goto B46;
        _ = MasterMusicAllModel.MusicVocals;
        if (w8 == 0) goto B9;
        if (x21 != 0) goto B13;
        goto B10;

    B9:
        UnresolvedCall();
        if (x21 != 0) goto B13;

    B10:
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B13:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B16;
        if (x21 != 0) goto B20;
        goto B17;

    B16:
        UnresolvedCall();
        if (x21 != 0) goto B20;

    B17:
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B20:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B46;
        // cmp w8, #1
        if (ArmCondition.NE) goto B31;
        if (w8 == 0) goto B51;
        if (x1 == 0) goto B26;

    B49:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B31;

    B50:
        return Result();

    B51:
        UnresolvedCall();
        if (x1 != 0) goto B49;

    B26:
        if (w9 != 0) goto B52;
        UnresolvedCall();

    B52:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B50;

    B31:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B53;
        return Result();

    B53:
        if (w8 == 0) goto B56;
        if (x1 != 0) goto B58;
        goto B36;

    B56:
        UnresolvedCall();
        if (x1 != 0) goto B58;

    B36:
        if (w9 != 0) goto B57;
        UnresolvedCall();

    B57:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B58:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B61;
        if (x1 != 0) goto B63;
        goto B42;

    B61:
        UnresolvedCall();
        if (x1 != 0) goto B63;

    B42:
        if (w9 != 0) goto B62;
        UnresolvedCall();

    B62:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B63:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Distinct<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B46:
        UnresolvedCall();
    }

    private static bool IsFilterDialogExist(CategoryTabType categoryTabType, MysekaiMusicRecordModel musicRecordModel, BGMFilterData filterData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B26;
        _ = Mysekai.BGMFilterData.IsFiltered;
        if (w0 == 0) goto B7;
        if (x20 == 0) goto B28;
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        return Result();

    B7:
        // cmp w8, #1
        if (ArmCondition.NE) goto B19;
        if (x20 == 0) goto B28;
        if (x0 == 0) goto B12;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B12;
        _ = MasterMusicModel.IsNewlyWrittenMusic;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B13;

    B12:

    B13:
        if ((w9 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B17;
        goto B30;

    B29:
        if ((w9 & (1UL << 0)) != 0) goto B30;

    B17:
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B27;

    B19:
        // cmp w21, #5
        if (ArmCondition.LE) goto B23;
        // cmp w21, #0x11
        if (ArmCondition.EQ) goto B26;
        Mysekai.BGMSelectPresenter.IsCharacterExist(/* … */);
        if (w0 != 0) goto B26;
        return Result();

    B23:
        if (x20 == 0) goto B28;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B26;
        Mysekai.BGMSelectPresenter.IsCharacterExist(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B27;

    B26:
        return Result();

    B27:
        return Result();

    B28:
        UnresolvedCall();
    }

    private bool IsTabFilterExist(CategoryTabType categoryTabType, MysekaiMusicRecordModel data)
    {
        // Generated implementations: 2, 120 bytes total.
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
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B43;
        UnresolvedCall();
        if (x0 == 0) goto B15;
        _ = Mysekai.MysekaiMusicRecordModel.IsSoundTrack;
        // cmp w19, #0x11
        if (w0 == 0) goto B16;
        if (ArmCondition.EQ) goto B7;
        if (w19 != 0) goto B17;

    B7:
        if (x8 == 0) goto B43;
        if (x0 == 0) goto B43;
        _ = FreeWordFilterContent.IsFiltered;
        if (w0 == 0) goto B14;
        if (x8 == 0) goto B43;
        if (x0 == 0) goto B43;
        _ = FreeWordFilterContent.FreeWord;
        if (x19 == 0) goto B43;
        Mysekai.MysekaiMusicRecordModel.ContainsWord(/* … */);
        if (w0 == 0) goto B15;

    B14:

    B15:
        return Result();

    B16:
        if (ArmCondition.NE) goto B18;

    B17:
        return Result();

    B18:
        if (x0 == 0) goto B43;
        _ = MusicViewDataBase.IsPublished;
        if (w0 == 0) goto B15;
        if (x8 == 0) goto B43;
        if (x0 == 0) goto B43;
        _ = FreeWordFilterContent.IsFiltered;
        if (w0 == 0) goto B27;
        if (x8 == 0) goto B43;
        if (x0 == 0) goto B43;
        _ = FreeWordFilterContent.FreeWord;
        if (x21 == 0) goto B43;
        Mysekai.MysekaiMusicRecordModel.ContainsWord(/* … */);
        if (w0 == 0) goto B15;

    B27:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        MusicUtility.GetMusicTagByCategoryType(/* … */);
        if (x21 == 0) goto B43;
        MasterDataManager.GetMasterMusicTags(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        // cmp w19, #1
        if (ArmCondition.NE) goto B14;
        if (x8 == 0) goto B43;
        if (x0 == 0) goto B43;
        _ = MasterMusicAllModel.MusicVocals;
        if (w9 == 0) goto B48;
        if (x1 == 0) goto B49;

    B46:
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        goto B17;

    B48:
        UnresolvedCall();
        if (x1 != 0) goto B46;

    B49:
        if (w10 != 0) goto B51;
        UnresolvedCall();

    B51:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        goto B17;

    B43:
        UnresolvedCall();
    }

    public void LoadAssetBundle()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.MysekaiBGMPlayerView.LoadAssetBundle);

    B3:
        UnresolvedCall();
    }

    private void LoadSettingFromSaveData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B17;
        if (x20 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<MysekaiMusicRecordSelectLastConfig>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B17;
        if (x8 == 0) goto B17;
        if (x8 == 0) goto B17;
        Mysekai.MysekaiBGMSelectUtility.CreateMusicRecordModelList(/* … */);
        UnresolvedCall();
        Mysekai.BGMSelectPresenter.CreateDisplayMusicData(/* … */);
        if (x20 == 0) goto B17;
        UnresolvedCall();
        if (x8 == 0) goto B17;
        Mysekai.MysekaiBGMSelectUtility.GetDefaultSelectedData(/* … */);
        if ((w20 & (1UL << 0)) == 0) goto B10;
        if (x0 != 0) goto B22;
        goto B17;

    B10:
        if (x0 == 0) goto B17;

    B22:
        UnresolvedCall();
        if (x0 == 0) goto B17;
        UnresolvedCall();
        if (x8 == 0) goto B17;
        TailCall(Sekai.Mysekai.BGMSelectPresenter.CreateSelectMusicCellData);

    B17:
        UnresolvedCall();
    }

    private void OnChangeSort(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        SoundManager.PlaySEOneShot(/* … */);
        if (x8 == 0) goto B5;
        TailCall(Sekai.Mysekai.BGMSelectPresenter.UpdateMusicListView);

    B5:
        UnresolvedCall();
    }

    private void OnChangedVocal(int vocalId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B32;
        if (x20 == 0) goto B32;
        // cmp x10, x9
        if (ArmCondition.NE) goto B32;
        if (x0 == 0) goto B32;
        Mysekai.MysekaiRecordSettingDataList.GetOrCreateSettingData(/* … */);
        if (x0 == 0) goto B32;
        if (x8 == 0) goto B32;
        if (x0 == 0) goto B32;
        Mysekai.MysekaiRecordSettingDataList.UpdateSettingData(/* … */);
        Mysekai.MysekaiMusicRecordModel.SetupMusicVocalInfo(/* … */);
        Mysekai.BGMSelectPresenter.SetupChangeVocalDialog(/* … */);
        if (x8 == 0) goto B32;
        if (x0 == 0) goto B12;
        _ = MusicViewDataBase.MusicId;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B13;

    B12:

    B13:
        _ = MusicViewDataBase.MusicId;
        if ((w9 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B33:
        if ((w9 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        // cmp w22, w21
        if (ArmCondition.NE) goto B24;
        if ((w8 & (1UL << 0)) == 0) goto B24;
        if (x0 == 0) goto B32;
        UnresolvedCall();

    B24:
        if (x8 == 0) goto B32;
        Mysekai.BGMSelectPresenter.UpdateBGMStatus(/* … */);
        Mysekai.BGMSelectPresenter.SetupBGMPlayerView(/* … */);
        if (x20 == 0) goto B32;
        Mysekai.MysekaiBGMSelectUtility.CreateMusicRecordModelList(/* … */);
        UnresolvedCall();
        Mysekai.BGMSelectPresenter.UpdateMusicListView(/* … */);
        if (x8 == 0) goto B32;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B29;
        return;

    B29:
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B32:
        UnresolvedCall();
    }

    private void OnClickFilter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B11;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;

    B14:
        return;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;

    B9:
        if (x19 == 0) goto B11;
        TailCall(Sekai.Mysekai.BGMFilterDialog.Setup);

    B11:
        UnresolvedCall();
    }

    private void OnConfirmBGMFilterDialog()
    {
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B6;
        if (x9 == 0) goto B6;
        if (x9 == 0) goto B6;
        if (x8 == 0) goto B6;
        TailCall(Sekai.Mysekai.BGMSelectPresenter.Resume);

    B6:
        UnresolvedCall();
    }

    public void OnFinishStartAnimation()
    {
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B7;
        Mysekai.BGMSelectPresenter.UpdateSettingBGMData(/* … */);
        Mysekai.BGMSelectPresenter.SetupBGMPlayerView(/* … */);
        if (x8 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        TailCall(Sekai.Mysekai.MysekaiBGMPlayerView.SetPlaying);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void OnSelectCellCategoryTabList(CategoryTabType tabType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B13;
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        if (x8 != 0) goto B10;
        goto B13;

    B6:
        if (x8 == 0) goto B13;
        if (x9 == 0) goto B13;
        if (w10 == 0) goto B14;

    B10:
        if (x9 == 0) goto B13;
        if (x9 == 0) goto B13;
        Mysekai.BGMSelectPresenter.UpdateMusicListView(/* … */);
        return;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
    }

    private void OnSelectMusic(MusicViewDataBase musicData)
    {
        if (x0 == 0) goto B5;
        UnresolvedCall();
        if (x8 == 0) goto B5;
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        MusicSelect.SetMysekaiSettingBGM(/* … */);
        TailCall(Sekai.Mysekai.BGMSelectPresenter.SetupBGMPlayerView);

    B5:
        UnresolvedCall();
    }

    private void OnSwitchPlayStatus()
    {
        Mysekai.BGMSelectPresenter.SwitchBGMStatus(/* … */);
        TailCall(Sekai.Mysekai.BGMSelectPresenter.SetupBGMPlayerView);
    }

    private void PlayBgm(MysekaiMusicRecordModel model)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B5;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        Mysekai.MysekaiBGMManager.IsPlayingBGM(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B7:
        return;

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        Mysekai.MysekaiBGMManager.PlayBGMAsync(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B11:
        UnresolvedCall();
    }

    private void PlayDefaultBGM()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B6;
        Mysekai.SiteEnvironmentUtility.GetSiteEnvironmentId(/* … */);
        if (x20 == 0) goto B6;
        Mysekai.MysekaiBGMManager.PlayDefaultBGMAsync(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B6:
        UnresolvedCall();
    }

    public UniTask PlayOutAsync(CancellationToken token)
    {
        // Async MoveNext: 1568 bytes, 107 blocks, 44 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiBGMPlayerView.PlayOutAsync x1
        // Async call: Sekai.Mysekai.MysekaiBGMPlayerView.PlayPauseAsync x1
        // Generated implementations: 2, 1580 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void PlaySelectBgm()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x9 == 0) goto B6;
        if (x8 == 0) goto B5;
        // cmp x10, x9
        TailCall(Sekai.Mysekai.BGMSelectPresenter.PlayBgm);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private void PlaySettingBgm()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x9 == 0) goto B6;
        if (x8 == 0) goto B5;
        // cmp x10, x9
        TailCall(Sekai.Mysekai.BGMSelectPresenter.PlayBgm);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void Resume(bool isInit = false)
    {
        // Generated implementations: 1, 56 bytes total.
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
        Mysekai.BGMFilterData.LoadFromStorage(/* … */);
        if (x21 == 0) goto B23;
        UnresolvedCall();
        Mysekai.BGMSelectPresenter.UpdateFilterIcon(/* … */);
        Mysekai.BGMSelectPresenter.CreateTabData(/* … */);
        Mysekai.BGMSelectPresenter.CreateDisplayMusicData(/* … */);
        if (x21 == 0) goto B23;
        UnresolvedCall();
        if (x21 == 0) goto B23;
        if (x8 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.All<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B9;
        if (x21 == 0) goto B23;

    B8:
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();

    B9:
        Mysekai.BGMSelectPresenter.SetupFilterContent(/* … */);
        Mysekai.BGMSelectPresenter.InitBGMPlayerView(/* … */);
        Mysekai.BGMSelectPresenter.SetSortOptions(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();

    B11:
        if (x8 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        Mysekai.MysekaiBGMManager.SetFadeTime(/* … */);
        if (x8 == 0) goto B23;
        if (x9 == 0) goto B23;
        if (x9 == 0) goto B23;
        if (x9 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B23;
        MusicSelect.Initialize(/* … */);
        if (x8 == 0) goto B23;
        if (x9 == 0) goto B23;
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B23;
        if (x20 == 0) goto B23;
        MusicSelect.Setup(/* … */);
        return;

    B23:
        UnresolvedCall();
    }

    private void SaveSelectedConfig()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<MysekaiMusicRecordSelectLastConfig>(/* … */);
        if (x20 == 0) goto B8;
        if (x8 == 0) goto B8;
        if (x9 == 0) goto B8;
        if (x8 == 0) goto B8;
        if (x9 == 0) goto B8;
        TailCall(Sekai.MysekaiMusicRecordSelectLastConfig.Save);

    B8:
        UnresolvedCall();
    }

    private void SetFilterButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B4:
        UnresolvedCall();
    }

    private void SetSortOptions()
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

    B2:
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        TMPro.TMP_Dropdown.ClearOptions(/* … */);
        if (x8 == 0) goto B19;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        WordingManager.Get(/* … */);
        if (x21 == 0) goto B19;
        UnresolvedCall();
        WordingManager.Get(/* … */);
        UnresolvedCall();
        WordingManager.Get(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B19;
        TMPro.TMP_Dropdown.AddOptions(/* … */);
        if (x8 == 0) goto B19;
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x9 == 0) goto B19;
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        TMPro.TMP_Dropdown.set_value(/* … */);
        if (x8 == 0) goto B19;
        if (x8 == 0) goto B19;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B19;
        TailCall(UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener);

    B19:
        UnresolvedCall();
    }

    public void Setup()
    {
        Mysekai.BGMSelectPresenter.SetupBGMPlayerView(/* … */);
        if (x8 == 0) goto B7;
        // cmp w9, #1
        if (ArmCondition.NE) goto B6;
        if ((w9 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        if (x8 == 0) goto B7;

    B4:
        if (x9 == 0) goto B6;
        // cmp x10, x8
        TailCall(Sekai.Mysekai.BGMSelectPresenter.PlayBgm);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private void SetupBGMPlayerView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B32;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B5:
        return;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B7:
        if (x8 == 0) goto B32;
        // cmp w9, #1
        if (ArmCondition.NE) goto B12;
        if (x9 == 0) goto B12;
        if (x10 == 0) goto B12;
        // cmp w9, w10
        goto B13;

    B12:

    B13:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B15;
        // cmp x9, x8
        goto B16;

    B15:

    B16:
        Mysekai.MysekaiBGMSelectUtility.CreateBGMPlayerViewDataModel(/* … */);
        if (x8 == 0) goto B32;
        if (x0 == 0) goto B32;
        Mysekai.MysekaiBGMPlayerView.Setup(/* … */);
        if (x20 == 0) goto B28;
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        if (x9 == 0) goto B32;
        if (x8 == 0) goto B34;
        // cmp x10, x9
        Mysekai.BGMSelectPresenter.PlayBgm(/* … */);

    B34:
        Extensions.CancellationTokenSourceExtensions.SafeCreate(/* … */);
        if (x8 == 0) goto B32;
        if (x0 == 0) goto B32;
        _ = System.Threading.CancellationTokenSource.Token;
        if (x19 == 0) goto B32;
        Mysekai.MysekaiBGMPlayerView.PlayResumeAsync(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B28:
        Extensions.CancellationTokenSourceExtensions.SafeCreate(/* … */);
        if (x0 == 0) goto B32;
        _ = System.Threading.CancellationTokenSource.Token;
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B32:
        UnresolvedCall();
    }

    private void SetupChangeVocalDialog(int selectedVocalId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        _ = MusicViewDataBase.MusicId;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        Mysekai.MysekaiBGMSelectUtility.CreateBGMSelectChangeVocalListCellDataList(/* … */);
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        TailCall(Sekai.Mysekai.MysekaiBGMSelectChangeVocalDialog.Setup);

    B7:
        UnresolvedCall();
    }

    private void SetupFilterContent()
    {
        // Generated implementations: 1, 8 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B5;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    private void ShowChangeVocalDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B14;
        if (x21 == 0) goto B14;
        // cmp x9, x8
        if (ArmCondition.NE) goto B14;
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B13;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        Mysekai.BGMSelectPresenter.SetupChangeVocalDialog(/* … */);

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    private List<MysekaiMusicRecordModel> SortDisplayDataList(List<MysekaiMusicRecordModel> cellDatas, MusicVideoSortKey musicSelectSortType)
    {
        // Generated implementations: 6, 148 bytes total.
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
        // cmp w20, #2
        if (ArmCondition.EQ) goto B11;
        // cmp w20, #1
        if (ArmCondition.EQ) goto B8;
        if (w20 != 0) goto B49;
        if (w8 == 0) goto B39;
        if (x20 != 0) goto B52;
        goto B40;

    B8:
        if (w8 == 0) goto B14;
        if (x20 != 0) goto B18;
        goto B15;

    B11:
        if (w8 == 0) goto B28;
        if (x20 != 0) goto B32;
        goto B29;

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
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B21;
        if (x20 != 0) goto B48;
        goto B22;

    B21:
        UnresolvedCall();
        if (x20 != 0) goto B48;

    B22:
        if (w9 != 0) goto B50;
        UnresolvedCall();

    B50:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B47;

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
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B35;
        if (x20 != 0) goto B48;
        goto B36;

    B35:
        UnresolvedCall();
        if (x20 != 0) goto B48;

    B36:
        if (w9 != 0) goto B38;
        UnresolvedCall();

    B38:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B47;

    B39:
        UnresolvedCall();
        if (x20 != 0) goto B52;

    B40:
        if (w9 != 0) goto B51;
        UnresolvedCall();

    B51:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B52:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B43;
        if (x20 != 0) goto B48;
        goto B44;

    B43:
        UnresolvedCall();
        if (x20 != 0) goto B48;

    B44:
        if (w9 != 0) goto B46;
        UnresolvedCall();

    B46:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B47:
        UnresolvedCall();

    B48:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);

    B49:
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);
    }

    private void SwitchBGMStatus()
    {
        if (x0 == 0) goto B10;
        // cmp w9, #1
        if (ArmCondition.NE) goto B12;
        // cmp x1, x10
        if (ArmCondition.EQ) goto B12;
        UnresolvedCall();
        Mysekai.BGMSelectPresenter.UpdateBGMStatus(/* … */);
        if (x8 != 0) goto B8;
        goto B10;

    B12:
        if ((w9 & (1UL << 0)) == 0) goto B14;
        UnresolvedCall();
        Mysekai.BGMSelectPresenter.UpdateBGMStatus(/* … */);
        if (x8 != 0) goto B8;
        goto B10;

    B14:
        UnresolvedCall();
        Mysekai.BGMSelectPresenter.UpdateBGMStatus(/* … */);
        if (x8 == 0) goto B10;

    B8:
        if (x0 == 0) goto B10;
        TailCall(Sekai.MusicSelect.SetMysekaiSettingBGM);

    B10:
        UnresolvedCall();
    }

    public void UnloadAssetBundle()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        AssetManager.DisposeImmediate(/* … */);
        if (w8 == 0) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B5:
        if (w8 == 0) goto B10;

    B6:
        if (x0 == 0) goto B11;

    B7:
        TailCall(Sekai.LruAssetCache<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear);

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B10:
        UnresolvedCall();
        if (x0 != 0) goto B7;

    B11:
        UnresolvedCall();
    }

    private void UpdateBGMStatus()
    {
        if (x8 == 0) goto B11;
        Extensions.CancellationTokenSourceExtensions.SafeCreate(/* … */);
        // cmp w20, #1
        if (ArmCondition.NE) goto B6;
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        _ = System.Threading.CancellationTokenSource.Token;
        if (x20 == 0) goto B11;
        Mysekai.MysekaiBGMPlayerView.PlayResumeAsync(/* … */);
        goto B14;

    B6:
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        _ = System.Threading.CancellationTokenSource.Token;
        if (x20 == 0) goto B11;
        Mysekai.MysekaiBGMPlayerView.PlayPauseAsync(/* … */);

    B14:
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        Mysekai.BGMSelectPresenter.UpdateSettingBGMData(/* … */);
        TailCall(Sekai.Mysekai.BGMSelectPresenter.SetupBGMPlayerView);

    B11:
        UnresolvedCall();
    }

    private void UpdateFilterIcon()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B21;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B10;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B7:
        if (x8 == 0) goto B21;
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;

    B10:
        return;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B12:
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B16;
        _ = Mysekai.BGMFilterData.IsFiltered;
        if (x8 != 0) goto B17;
        goto B21;

    B16:
        if (x8 == 0) goto B21;

    B17:
        if (x0 == 0) goto B21;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B21:
        UnresolvedCall();
    }

    private void UpdateHighlightedCellData(bool changeCategory = false)
    {
        // Generated implementations: 2, 156 bytes total.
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
        if (x8 == 0) goto B87;
        if (x9 == 0) goto B77;
        if (x9 == 0) goto B77;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if ((w20 & (1UL << 0)) != 0) goto B78;
        if (x1 != 0) goto B78;
        if (x0 == 0) goto B87;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B87;
        Mysekai.BGMSelectPresenter.SortDisplayDataList(/* … */);
        if (x0 == 0) goto B87;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        System.Array.FindIndex<__Il2CppFullySharedGenericType>(/* … */);
        // cmn w0, #1
        if (ArmCondition.EQ) goto B80;
        // cmp w21, w8
        if (ArmCondition.GE) goto B82;
        goto B15;

    B13:

    B14:
        // cmp w21, w8
        if (ArmCondition.GE) goto B83;

    B15:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x27 == 0) goto B13;
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B87;
        if (x22 == 0) goto B87;
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        CallIndirect(x8);
        if (x0 != 0) goto B28;

    B26:
        UnresolvedCall();
        goto B89;

    B27:
        if (x22 == 0) goto B26;

    B28:
        if (x9 == 0) goto B32;

    B30:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B30;

    B32:
        UnresolvedCall();
        goto B34;

    B33:

    B34:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B50;
        if (x22 == 0) goto B62;
        if (x9 == 0) goto B40;

    B38:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B41;
        if (ArmCondition.NE) goto B38;

    B40:
        UnresolvedCall();
        goto B42;

    B41:

    B42:
        CallIndirect(x8);
        if (x0 == 0) goto B63;
        if (x8 == 0) goto B27;
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B65;
        _ = MasterMusicAllModel.Id;
        if (x0 == 0) goto B64;
        _ = MasterMusicAllModel.Id;
        // cmp w23, w0
        if (ArmCondition.NE) goto B27;
        if (x24 != 0) goto B51;
        goto B58;

    B50:
        if (x24 == 0) goto B58;

    B51:
        if (x9 == 0) goto B55;

    B53:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B56;
        if (ArmCondition.NE) goto B53;

    B55:
        UnresolvedCall();
        goto B57;

    B56:

    B57:
        CallIndirect(x8);

    B58:
        if (x23 != 0) goto B88;
        // cmp w27, #0xc
        if (ArmCondition.EQ) goto B14;
        if (w27 == 0) goto B14;
        goto B86;

    B62:
        UnresolvedCall();
        goto B89;

    B63:
        UnresolvedCall();
        goto B89;

    B64:
        UnresolvedCall();
        goto B89;

    B65:
        UnresolvedCall();
        goto B89;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;

    B74:
        // cmp w1, #1
        if (ArmCondition.NE) goto B90;
        UnresolvedCall();
        UnresolvedCall();
        if (x24 != 0) goto B51;
        goto B58;

    B77:
        TailCall(Unresolved);

    B78:
        if (x0 == 0) goto B87;
        goto B85;

    B80:
        if (x0 == 0) goto B87;
        goto B85;

    B82:

    B83:
        if (x0 == 0) goto B87;

    B85:
        UnresolvedCall();

    B86:
        return;

    B87:
        UnresolvedCall();

    B88:
        UnresolvedCall();

    B89:

    B90:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void UpdateMusicListView(bool changeCategory = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Mysekai.BGMSelectPresenter.CreateDisplayMusicData(/* … */);
        if (x21 == 0) goto B8;
        UnresolvedCall();
        Mysekai.BGMSelectPresenter.UpdateHighlightedCellData(/* … */);
        if (x8 == 0) goto B8;
        if (x9 == 0) goto B8;
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B8;
        if (x20 == 0) goto B8;
        MusicSelect.UpdateMusicDataList(/* … */);
        TailCall(Sekai.Mysekai.BGMSelectPresenter.SetupBGMPlayerView);

    B8:
        UnresolvedCall();
    }

    private void UpdateSettingBGMData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        if (x9 == 0) goto B10;
        if (x20 == 0) goto B11;

    B5:
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        goto B13;

    B10:
        if (x20 != 0) goto B5;

    B11:
        UnresolvedCall();

    B12:

    B13:
        CallIndirect(x8);
        if (x0 == 0) goto B35;
        goto B17;

    B15:
        if (x0 == 0) goto B49;
        // cmp w8, w21
        if (x20 == 0) goto B35;

    B17:
        if (x9 == 0) goto B21;

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B19;

    B21:
        UnresolvedCall();
        goto B23;

    B22:

    B23:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B36;
        if (x20 == 0) goto B47;
        if (x9 == 0) goto B29;

    B27:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B30;
        if (ArmCondition.NE) goto B27;

    B29:
        UnresolvedCall();
        goto B31;

    B30:

    B31:
        CallIndirect(x8);
        if (x8 == 0) goto B46;
        if ((w8 & (1UL << 0)) != 0) goto B15;
        if (x0 == 0) goto B48;
        if (x20 != 0) goto B17;

    B35:
        UnresolvedCall();
        goto B50;

    B36:
        if (x20 == 0) goto B44;

    B37:
        if (x9 == 0) goto B41;

    B39:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B42;
        if (ArmCondition.NE) goto B39;

    B41:
        UnresolvedCall();
        goto B43;

    B42:

    B43:
        CallIndirect(x8);

    B44:
        if (x19 != 0) goto B51;
        return;

    B46:
        UnresolvedCall();
        goto B50;

    B47:
        UnresolvedCall();
        goto B50;

    B48:
        UnresolvedCall();
        goto B50;

    B49:
        UnresolvedCall();

    B50:

    B51:
        UnresolvedCall();
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;

    B63:
        // cmp w1, #1
        if (ArmCondition.NE) goto B65;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B37;
        goto B44;

    B65:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
