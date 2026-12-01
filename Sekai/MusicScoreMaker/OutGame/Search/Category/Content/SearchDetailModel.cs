// Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetailModel
namespace Sekai.MusicScoreMaker.OutGame.Search.Category.Content;

class SearchDetailModel
{
    public SearchDetailModel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.OutGame.Search.Category.Content.SearchDetail.MusicFilterModel>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.Content.ContentModelBase<object>..ctor);
    }

    public void ApplyFilteredMusicElement(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        MusicScoreMaker.OutGame.Search.Category.Content.SearchDetail.MusicFilterModel.ApplyFilteredMusic(/* … */);
        if (x9 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        if (x9 == 0) goto B9;
        _ = MasterMusicAll.ArtistName;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.OutGame.Search.Category.Content.SearchDetail.FilteredMusicElementData>(/* … */);
        if (x19 == 0) goto B9;
        TailCall(Unresolved);

    B9:
        UnresolvedCall();
    }

    public void ApplyFilteredTag(int tagId)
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
        if (x0 == 0) goto B34;
        MasterDataManager.GetMasterCustomMusicScoreTags(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B12;
        if (x8 == 0) goto B26;
        if ((w8 & (1UL << 0)) == 0) goto B27;

    B6:
        if (w8 == 0) goto B28;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        TailCall(CP.LogUtility.LogError);

    B12:
        if (x21 == 0) goto B34;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        if (x8 == 0) goto B34;
        if (x9 == 0) goto B34;
        if (x0 == 0) goto B34;
        MusicScoreMaker.OutGame.Search.Category.Content.SearchDetail.MusicScoreTagFilterViewData.ApplyFilteredTagName(/* … */);
        return;

    B18:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B30;
        if ((w8 & (1UL << 0)) == 0) goto B31;

    B20:
        if (w8 == 0) goto B32;

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        CP.LogUtility.LogError(/* … */);
        return;

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B27:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B28:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B8;
        goto B9;

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B31:
        UnresolvedCall();
        if (w8 != 0) goto B21;

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B34:
        UnresolvedCall();
    }

    public void ApplyMusicFilterFreeWord(string word)
    {
        // Generated implementations: 1, 144 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B16:
        if (x0 == 0) goto B15;
        MusicScoreMaker.OutGame.Search.Category.Content.SearchDetail.MusicFilterModel.ApplyFreeWord(/* … */);
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        UnresolvedCall();
        if (x8 == 0) goto B15;
        if (x9 == 0) goto B15;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x1 != 0) goto B13;
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B13:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B15;
        TailCall(Unresolved);

    B15:
        UnresolvedCall();
    }

    public void ApplySortCategory(int index)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        EnumUtility.GetValues<__Il2CppFullySharedGenericStructType>(/* … */);
        if ((w20 & (1UL << 31)) == 0) goto B6;
        goto B8;

    B4:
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
        EnumUtility.GetValues<__Il2CppFullySharedGenericStructType>(/* … */);
        if ((w20 & (1UL << 31)) != 0) goto B8;

    B6:
        if (x21 == 0) goto B24;
        // cmp w8, w20
        if (ArmCondition.GT) goto B17;

    B8:
        UnresolvedCall();
        if (x21 == 0) goto B24;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B21;
        if ((w8 & (1UL << 0)) == 0) goto B22;

    B11:
        if (w8 == 0) goto B23;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        CP.LogUtility.LogError(/* … */);

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        System.Math.Min(/* … */);
        System.Math.Max(/* … */);
        // cmp w0, w8
        if (ArmCondition.HS) goto B25;
        return;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B23:
        UnresolvedCall();
        goto B12;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
    }

    public void ClearFilteredTag()
    {
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetail.MusicScoreTagFilterViewData.Clear);

    B5:
        UnresolvedCall();
    }

    public void ClearMusicFilter()
    {
        if (x0 == 0) goto B4;
        MusicScoreMaker.OutGame.Search.Category.Content.SearchDetail.MusicFilterModel.Clear(/* … */);
        if (x8 == 0) goto B4;
        if (x0 == 0) goto B4;
        TailCall(Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetail.MusicFilterViewData.Clear);

    B4:
        UnresolvedCall();
    }

    public IEnumerable<int> GetMusicIdsByWord(string word)
    {
        // Generated implementations: 2, 428 bytes total.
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
        if (x20 == 0) goto B12;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterMusicAlls(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B7;
        if (x20 != 0) goto B11;
        goto B8;

    B7:
        UnresolvedCall();
        if (x20 != 0) goto B11;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        TailCall(System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>);

    B12:
        UnresolvedCall();
    }

    public UniTask<MusicScoreData> SearchMusicScoreByIdAsync(string musicScoreId)
    {
        // Async MoveNext: 812 bytes, 32 blocks, 10 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreDataFactory.ConvertToMusicScoreData x1
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreDataFactory.CreateBookmarkedIdSet x1
        // Async call: Sekai.Service.CustomMusicScorePublishedSearchByIdService..ctor x1
        // Async call: Sekai.Service.CustomMusicScorePublishedSearchByIdService.ExecuteAsync x1
        // Async call: System.String.IsNullOrEmpty x1
        // Generated implementations: 2, 904 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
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

    public void SetMusicDifficulty(MusicDifficulty musicDifficulty)
    {
        return;
    }

    public void Setup()
    {
        if (x0 == 0) goto B6;
        MusicScoreMaker.OutGame.Search.Category.Content.SearchDetail.MusicFilterModel.Setup(/* … */);
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        TailCall(Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetail.MusicScoreTagFilterViewData.Clear);

    B6:
        UnresolvedCall();
    }

    public int get_SelectedMusicId()
    {
        if (x8 == 0) goto B4;
        if (x8 == 0) goto B3;
        return Result();

    B3:
        return Result();

    B4:
        UnresolvedCall();
    }

    public SearchDetailDefines.SortCategoryType get_SelectedSortCategory()
    {
        return Result();
    }

    public int get_SelectedTagId()
    {
        return Result();
    }

    public MusicDifficulty get_SettingMusicDifficulty()
    {
        return Result();
    }

    private void set_SelectedSortCategory(SearchDetailDefines.SortCategoryType value)
    {
        return;
    }

    private void set_SelectedTagId(int value)
    {
        return;
    }

    private void set_SettingMusicDifficulty(MusicDifficulty value)
    {
        return;
    }

}
