// Sekai.MusicScoreMaker.OutGame.Common.PublishedMusicScoreList.PublishedMusicScoreListModel
namespace Sekai.MusicScoreMaker.OutGame.Common.PublishedMusicScoreList;

class PublishedMusicScoreListModel
{
    public PublishedMusicScoreListModel(PublishedMusicScoreListViewData viewData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if (x8 == 0) goto B10;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B3:
        if (w8 == 0) goto B12;

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.OutGame.MusicScoreFilterEvaluator>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);

    B9:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B2;

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B12:
        UnresolvedCall();
        goto B4;
    }

    public void ApplyContentType(Defines.ContentType contentType)
    {
        if (x8 == 0) goto B2;
        return;

    B2:
        UnresolvedCall();
    }

    public void ApplyFilter(MusicScoreFilterData filterData)
    {
        UnresolvedCall();
        if (x0 == 0) goto B6;
        MusicScoreMaker.OutGame.MusicScoreFilterData.IsDefault(/* … */);
        if (x20 == 0) goto B6;
        MusicScoreMaker.OutGame.Common.PublishedMusicScoreList.PublishedMusicScoreListModel.ApplyMusicScoreCellDataArray(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x8 == 0) goto B6;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.PublishedMusicScoreList.PublishedMusicScoreListModel.ApplySelectedMusicScore);

    B6:
        UnresolvedCall();
    }

    private void ApplyMusicScoreCellDataArray()
    {
        // Generated implementations: 1, 128 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        MusicScoreMaker.OutGame.MusicScoreFilterEvaluator.Filter(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B6;
        UnresolvedCall();
        if (x8 == 0) goto B6;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.PublishedMusicScoreList.PublishedMusicScoreListModel.ApplySortOrder);

    B6:
        UnresolvedCall();
    }

    private void ApplyPreviewInfoViewData()
    {
        MusicScoreMaker.OutGame.Common.PublishedMusicScoreList.PublishedMusicScoreListModel.GetSelectedMusicScoreData(/* … */);
        if (x19 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    public void ApplySelectedMusicScore(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B13;
        if ((w20 & (1UL << 31)) != 0) goto B8;
        if (x8 == 0) goto B13;
        // cmp w9, w20
        if (ArmCondition.LE) goto B8;
        if (x0 == 0) goto B13;
        _ = MusicScoreMaker.Outgame.MusicScoreListCellData.MusicScoreId;
        goto B11;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:

    B11:
        UnresolvedCall();
        MusicScoreMaker.OutGame.Common.PublishedMusicScoreList.PublishedMusicScoreListModel.GetSelectedMusicScoreData(/* … */);
        if (x20 == 0) goto B13;
        TailCall(Unresolved);

    B13:
        UnresolvedCall();
    }

    public void ApplySortOrder(SortOrderBy sortOrder)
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
        if (x19 == 0) goto B23;
        // cmp w20, #1
        if (ArmCondition.EQ) goto B8;
        if (w20 != 0) goto B11;
        if (w8 == 0) goto B12;
        if (x1 != 0) goto B16;
        goto B13;

    B8:
        if (w8 == 0) goto B17;
        if (x21 != 0) goto B21;
        goto B18;

    B11:
        return;

    B12:
        UnresolvedCall();
        if (x1 != 0) goto B16;

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        goto B22;

    B17:
        UnresolvedCall();
        if (x21 != 0) goto B21;

    B18:
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B21:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);

    B22:
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);

    B23:
        UnresolvedCall();
    }

    private void CreateMusicScoreDataArray()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        MusicScoreMaker.OutGame.MusicScoreDataFactory.CreateMusicScoreDataListByPublished(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);
    }

    public MusicScoreData GetSelectedMusicScoreData()
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B4:
        return Result();
    }

    public void RebuildMusicScoreListData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        MusicScoreMaker.OutGame.MusicScoreDataFactory.CreateMusicScoreDataListByPublished(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        MusicScoreMaker.OutGame.Common.PublishedMusicScoreList.PublishedMusicScoreListModel.ApplyMusicScoreCellDataArray(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x8 == 0) goto B6;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.PublishedMusicScoreList.PublishedMusicScoreListModel.ApplySelectedMusicScore);

    B6:
        UnresolvedCall();
    }

    private void ResetSelectedMusicScore()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.PublishedMusicScoreList.PublishedMusicScoreListModel.ApplySelectedMusicScore);

    B4:
        UnresolvedCall();
    }

    public void Setup()
    {
        MusicScoreMaker.OutGame.MusicScoreDataFactory.CreateDefaultFilterData(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.PublishedMusicScoreList.PublishedMusicScoreListModel.RebuildMusicScoreListData);

    B2:
        UnresolvedCall();
    }

    public MusicScoreFilterData get_MusicScoreFilterData()
    {
        return Result();
    }

}
