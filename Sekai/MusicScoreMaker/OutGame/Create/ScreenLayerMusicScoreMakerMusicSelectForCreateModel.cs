// Sekai.MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerMusicSelectForCreateModel
namespace Sekai.MusicScoreMaker.OutGame.Create;

class ScreenLayerMusicScoreMakerMusicSelectForCreateModel
{
    public ScreenLayerMusicScoreMakerMusicSelectForCreateModel(bool isCreateFromOfficialScore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<MusicShop.MusicShopSortFilterData>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    public void ApplyFreeWordForFilter(string freeWordForFilter)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Unresolved);

    B3:
        UnresolvedCall();
    }

    public void ApplyMusicCategory(CategoryTabType musicCategory)
    {
        return;
    }

    public void ApplyMusicCellDataArray()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerMusicSelectForCreateModel.CreateMusicCellDataList(/* … */);
        MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerMusicSelectForCreateModel.SortMusicCellDataList(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);
    }

    private CategoryTabType[] CreateMusicCategoryTabArray()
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
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    private IEnumerable<MusicCellData> CreateMusicCellDataList()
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
        MusicUtility.GetMusicTagByCategoryType(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B75;
        MasterDataManager.GetMasterMusicTags(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B12;
        if (x8 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B8:
        if (w8 == 0) goto B19;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        goto B74;

    B12:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B75;
        if (x8 == 0) goto B75;
        if (w8 == 0) goto B21;
        if (x23 != 0) goto B25;
        goto B22;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B21:
        UnresolvedCall();
        if (x23 != 0) goto B25;

    B22:
        if (w9 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B25:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B75;
        // cmp w8, #1
        if (ArmCondition.LT) goto B74;
        goto B29;

    B28:
        // cmp w28, w8
        if (ArmCondition.GE) goto B74;

    B29:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x23 == 0) goto B75;
        if (x0 == 0) goto B75;
        MasterDataManager.GetMasterMusicAll(/* … */);
        if (x0 == 0) goto B28;
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        if (x23 == 0) goto B75;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B75;
        _ = MasterMusicModel.IsAvailableForMusicScoreMaker;
        if (w0 == 0) goto B28;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B75;
        _ = MasterMusicModel.PublishedAt;
        if (w9 == 0) goto B39;
        TimeUtility.IsPassedCurrentTime(/* … */);
        if (w0 == 0) goto B28;
        goto B40;

    B39:
        UnresolvedCall();
        TimeUtility.IsPassedCurrentTime(/* … */);
        if (w0 == 0) goto B28;

    B40:
        _ = MasterMusicAllModel.IsLimitedTimeMusic;
        if ((w0 & (1UL << 0)) != 0) goto B28;
        // cmp w8, #1
        if (ArmCondition.NE) goto B43;
        _ = MasterMusicAllModel.IsForVirtualSinger;
        if (w0 == 0) goto B28;

    B43:
        if (x8 == 0) goto B75;
        if (x8 == 0) goto B75;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B49;
        if (x8 == 0) goto B75;
        if (x8 == 0) goto B75;
        MasterMusicAllModel.ContainsWord(/* … */);
        if (w0 == 0) goto B28;

    B49:
        if (x8 == 0) goto B75;
        if (x9 == 0) goto B75;
        if (w25 == 0) goto B56;
        if (w8 != 0) goto B54;
        UnresolvedCall();

    B54:
        MusicUtility.IsTargetMusicItem(/* … */);
        if (w0 == 0) goto B28;
        if (x8 == 0) goto B75;

    B56:
        if (x8 == 0) goto B75;
        if (x0 == 0) goto B75;
        _ = PublishedFilteredData.IsAD;
        if (w0 == 0) goto B67;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B75;
        if (w8 != 0) goto B62;
        UnresolvedCall();

    B62:
        _ = System.DateTime.Year;
        if (x8 == 0) goto B75;
        if (x9 == 0) goto B75;
        if (x9 == 0) goto B75;
        // cmp w0, w9
        if (ArmCondition.NE) goto B28;
        goto B68;

    B67:
        if (x8 == 0) goto B75;

    B68:
        if (x8 == 0) goto B75;
        MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerMusicSelectForCreateModel.IsFilteredByVocalType(/* … */);
        if (w0 == 0) goto B28;
        if (x8 == 0) goto B75;
        if (x0 == 0) goto B75;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Outgame.MusicCellData>(/* … */);
        if (x21 == 0) goto B75;
        UnresolvedCall();
        goto B28;

    B74:
        return Result();

    B75:
        UnresolvedCall();
    }

    private bool IsFilteredByVocalType(MasterMusicAllModel musicAllModel, VocalTypeFilteredData vocalTypeFilteredData)
    {
        // Generated implementations: 7, 504 bytes total.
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
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B54;
        UnresolvedCall();
        if (x20 == 0) goto B54;
        _ = MasterMusicAllModel.MusicVocals;
        if (w8 == 0) goto B8;
        if (x23 == 0) goto B9;

    B6:
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        goto B51;

    B8:
        UnresolvedCall();
        if (x23 != 0) goto B6;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B51;

    B12:
        if (x8 == 0) goto B54;
        // cmp w8, #1
        if (ArmCondition.NE) goto B30;
        _ = MasterMusicAllModel.MusicVocals;
        if (w8 == 0) goto B17;
        if (x1 != 0) goto B21;
        goto B18;

    B17:
        UnresolvedCall();
        if (x1 != 0) goto B21;

    B18:
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B21:
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B30;
        if (w8 == 0) goto B26;
        if (x1 == 0) goto B27;

    B24:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B51;
        goto B30;

    B26:
        UnresolvedCall();
        if (x1 != 0) goto B24;

    B27:
        if (w9 != 0) goto B29;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B51;

    B30:
        if (x8 == 0) goto B54;
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B41;
        _ = MasterMusicAllModel.MusicVocals;
        if (w9 == 0) goto B35;
        if (x1 != 0) goto B39;
        goto B36;

    B35:
        UnresolvedCall();
        if (x1 != 0) goto B39;

    B36:
        if (w10 != 0) goto B38;
        UnresolvedCall();

    B38:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B39:
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B41;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B51;

    B41:
        if (x8 == 0) goto B54;
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B52;
        _ = MasterMusicAllModel.MusicVocals;
        if (w9 != 0) goto B45;
        UnresolvedCall();

    B45:
        if (x1 != 0) goto B49;
        if (w10 != 0) goto B48;
        UnresolvedCall();

    B48:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B49:
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B52;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B52;

    B51:
        goto B53;

    B52:

    B53:
        return Result();

    B54:
        UnresolvedCall();
    }

    public void SaveSortFilterData()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicShop.MusicShopSortFilterData.Save);

    B2:
        UnresolvedCall();
    }

    public void SetFilteredData(FilteredData filteredData)
    {
        if (x0 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    public void SetSortOrder(SortOrderBy sortOrder)
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        return;

    B3:
        UnresolvedCall();
    }

    public void SetSortType(SortType sortType)
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        return;

    B3:
        UnresolvedCall();
    }

    public void Setup()
    {
        // Generated implementations: 2, 284 bytes total.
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
        MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerMusicSelectForCreateModel.CreateMusicCategoryTabArray(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B28;
        MusicShop.MusicShopSortFilterData.Setup(/* … */);
        if (x8 == 0) goto B28;
        if (x8 == 0) goto B28;
        if (x8 == 0) goto B28;
        if (x8 == 0) goto B8;
        if (x8 != 0) goto B25;

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        MasterDataManager.GetMasterMusicAlls(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x1 != 0) goto B15;
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B15:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Distinct<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x1 != 0) goto B21;
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B21:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B28;
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        PublishedFilteredData.SetData(/* … */);

    B25:
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();

    B27:
        MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerMusicSelectForCreateModel.CreateMusicCellDataList(/* … */);
        MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerMusicSelectForCreateModel.SortMusicCellDataList(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);

    B28:
        UnresolvedCall();
    }

    private IEnumerable<MusicCellData> SortMusicCellDataList(IEnumerable<MusicCellData> source)
    {
        // Generated implementations: 12, 456 bytes total.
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

    B2:
        if (x8 == 0) goto B90;
        if (x8 == 0) goto B90;
        // cmp w9, #1
        if (ArmCondition.EQ) goto B26;
        if (w9 != 0) goto B41;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B58;
        if (w8 != 0) goto B44;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x20 != 0) goto B14;
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B14:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x20 != 0) goto B20;
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B20:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        if (x20 != 0) goto B57;
        if (w9 != 0) goto B25;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B56;

    B26:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B77;
        if (w8 != 0) goto B44;
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        if (x1 != 0) goto B34;
        if (w9 != 0) goto B33;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B34:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        if (x1 != 0) goto B40;
        if (w9 != 0) goto B39;
        UnresolvedCall();

    B39:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B40:
        TailCall(System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>);

    B41:
        if (w8 == 0) goto B45;
        if (x20 != 0) goto B49;
        goto B46;

    B44:
        return Result();

    B45:
        UnresolvedCall();
        if (x20 != 0) goto B49;

    B46:
        if (w9 != 0) goto B48;
        UnresolvedCall();

    B48:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B49:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B52;
        if (x20 != 0) goto B57;
        goto B53;

    B52:
        UnresolvedCall();
        if (x20 != 0) goto B57;

    B53:
        if (w9 != 0) goto B55;
        UnresolvedCall();

    B55:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B56:
        UnresolvedCall();

    B57:
        TailCall(System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>);

    B58:
        if (w8 != 0) goto B60;
        UnresolvedCall();

    B60:
        if (x1 != 0) goto B64;
        if (w9 != 0) goto B63;
        UnresolvedCall();

    B63:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B64:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B66;
        UnresolvedCall();

    B66:
        if (x1 != 0) goto B70;
        if (w9 != 0) goto B69;
        UnresolvedCall();

    B69:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B70:
        System.Linq.Enumerable.ThenByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B72;
        UnresolvedCall();

    B72:
        if (x1 != 0) goto B76;
        if (w9 != 0) goto B75;
        UnresolvedCall();

    B75:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B76:
        TailCall(System.Linq.Enumerable.ThenByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>);

    B77:
        if (w8 != 0) goto B79;
        UnresolvedCall();

    B79:
        if (x20 != 0) goto B83;
        if (w9 != 0) goto B82;
        UnresolvedCall();

    B82:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B83:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B85;
        UnresolvedCall();

    B85:
        if (x20 != 0) goto B89;
        if (w9 != 0) goto B88;
        UnresolvedCall();

    B88:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B89:
        TailCall(System.Linq.Enumerable.ThenByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>);

    B90:
        UnresolvedCall();
    }

    public FilteredData get_FilteredData()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    private bool get_IsFilteredByFreeWord()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        System.String.IsNullOrEmpty(/* … */);
        return Result();

    B3:
        UnresolvedCall();
    }

    public bool get_IsMusicEmpty()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>);
    }

    public CategoryTabType[] get_MusicCategoryTabArray()
    {
        return Result();
    }

    public MusicCellData[] get_MusicCellDataArray()
    {
        return Result();
    }

    public CategoryTabType get_SelectMusicCategoryTab()
    {
        return Result();
    }

    public SortOrderBy get_SortOrder()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        return Result();

    B3:
        UnresolvedCall();
    }

    public SortType get_SortType()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        return Result();

    B3:
        UnresolvedCall();
    }

    private void set_MusicCategoryTabArray(CategoryTabType[] value)
    {
        TailCall(Unresolved);
    }

    private void set_MusicCellDataArray(MusicCellData[] value)
    {
        TailCall(Unresolved);
    }

    private void set_SelectMusicCategoryTab(CategoryTabType value)
    {
        return;
    }

}
