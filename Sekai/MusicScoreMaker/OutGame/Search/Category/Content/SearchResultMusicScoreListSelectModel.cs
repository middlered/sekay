// Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchResultMusicScoreListSelectModel
namespace Sekai.MusicScoreMaker.OutGame.Search.Category.Content;

class SearchResultMusicScoreListSelectModel
{
    public SearchResultMusicScoreListSelectModel()
    {
        if ((w8 & (1UL << 0)) == 0) goto B12;
        if (x8 == 0) goto B13;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B3:
        if (w8 == 0) goto B15;

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B5:
        UnresolvedCall();

    B6:
        UnresolvedCall();
        if (x8 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B8:
        if (w8 == 0) goto B19;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.OutGame.MusicScoreFilterEvaluator>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.Content.ContentModelBase<object>..ctor);

    B12:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B2;

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B5;
        goto B6;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B19:
        UnresolvedCall();
        goto B9;
    }

    public void ApplyFilter(MusicScoreFilterData result)
    {
        UnresolvedCall();
        if (x0 == 0) goto B6;
        MusicScoreMaker.OutGame.MusicScoreFilterData.IsDefault(/* … */);
        if (x20 == 0) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x0 == 0) goto B6;
        MusicScoreMaker.OutGame.MusicScoreFilterEvaluator.Filter(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        MusicScoreMaker.OutGame.Search.Category.Content.SearchResultMusicScoreListSelectModel.ApplySortOrderToCellDataArray(/* … */);
        TailCall(Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchResultMusicScoreListSelectModel.ApplySelectedMusicScore);

    B6:
        UnresolvedCall();
    }

    private void ApplyMusicScoreCellDataArray()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        MusicScoreMaker.OutGame.MusicScoreFilterEvaluator.Filter(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchResultMusicScoreListSelectModel.ApplySortOrderToCellDataArray);

    B4:
        UnresolvedCall();
    }

    public UniTask ApplyRankingFilterAsync(int index, CancellationToken ct)
    {
        // Async MoveNext: 2020 bytes, 124 blocks, 55 conditional branches.
        // Async call: CP.LogUtility.LogError x2
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreFilterEvaluator.Filter x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchResultMusicScoreListSelectModel.ApplySelectedMusicScore x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchResultMusicScoreListSelectModel.ApplySortOrderToCellDataArray x1
        // Async call: System.Enum.IsDefined x1
        // Async call: System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType> x1
        // Async call: System.String.Format x1
        // Async call: System.Type.GetTypeFromHandle x1
        // Generated implementations: 2, 2032 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void ApplySelectedIndexToViewData()
    {
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B3;
        if (x8 != 0) goto B11;
        goto B14;

    B3:
        if (x8 == 0) goto B14;
        if (x21 == 0) goto B14;
        // cmp w9, #1
        if (ArmCondition.LT) goto B11;

    B7:
        if (x0 == 0) goto B14;
        _ = MusicScoreMaker.Outgame.MusicScoreListCellData.MusicScoreId;
        System.String.op_Equality(/* … */);
        if (w0 != 0) goto B13;
        // cmp w20, w8
        if (ArmCondition.LT) goto B7;
        if (x8 == 0) goto B14;

    B11:

    B12:
        return;

    B13:
        if (x8 != 0) goto B12;

    B14:
        UnresolvedCall();
    }

    private void ApplySelectedMusicScore()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x8 == 0) goto B9;
        UnresolvedCall();
        TailCall(Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchResultMusicScoreListSelectModel.ApplySelectedIndexToViewData);

    B8:
        TailCall(Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchResultMusicScoreListSelectModel.ApplySelectedMusicScore);

    B9:
        UnresolvedCall();
    }

    public void ApplySelectedMusicScore(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B10;
        if ((w20 & (1UL << 31)) != 0) goto B8;
        if (x8 == 0) goto B10;
        // cmp w9, w20
        if (ArmCondition.LE) goto B8;
        if (x0 == 0) goto B10;
        _ = MusicScoreMaker.Outgame.MusicScoreListCellData.MusicScoreId;
        goto B9;

    B8:

    B9:
        UnresolvedCall();
        TailCall(Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchResultMusicScoreListSelectModel.ApplySelectedIndexToViewData);

    B10:
        UnresolvedCall();
    }

    public void ApplySortOrder(SortOrderBy sortOrder)
    {
        TailCall(Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchResultMusicScoreListSelectModel.ApplySortOrderToCellDataArray);
    }

    private void ApplySortOrderToCellDataArray()
    {
        // Generated implementations: 2, 216 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B7;
        if (w8 != 0) goto B21;
        if (w8 == 0) goto B10;
        if (x22 != 0) goto B19;
        goto B11;

    B7:
        System.Linq.Enumerable.Reverse<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B14;
        if (x22 != 0) goto B19;
        goto B15;

    B10:
        UnresolvedCall();
        if (x22 != 0) goto B19;

    B11:
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B18;

    B14:
        UnresolvedCall();
        if (x22 != 0) goto B19;

    B15:
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B18:
        UnresolvedCall();

    B19:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B22;
        UnresolvedCall();

    B21:
        TailCall(Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchResultMusicScoreListSelectModel.ApplySelectedIndexToViewData);

    B22:
        UnresolvedCall();
    }

    private UniTask CreateMusicScoreDataArrayAsync(CancellationToken ct)
    {
        // Async MoveNext: 1156 bytes, 60 blocks, 23 conditional branches.
        // Async call: Sekai.Api.MusicScoreSearchConditionRequest..ctor x1
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreDataFactory.CreateMusicScoreDataList x1
        // Async call: Sekai.Service.CustomMusicScorePublishedSearchService..ctor x1
        // Async call: Sekai.Service.CustomMusicScorePublishedSearchService.ExecuteAsync x1
        // Async call: System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType> x1
        // Generated implementations: 2, 1168 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UIPartsSelectorCell.ViewData[] CreateRankingFilterTabViewDataArray()
    {
        // Generated implementations: 2, 420 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (w8 == 0) goto B17;
        if (x20 == 0) goto B18;

    B4:
        if (x19 == 0) goto B21;

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        System.Enum.GetValues(/* … */);
        UnresolvedCall();
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B16;
        if (x8 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B23;

    B12:
        if (w8 == 0) goto B24;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        return Result();

    B16:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B17:
        UnresolvedCall();
        if (x20 != 0) goto B4;

    B18:
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B5;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B15;
    }

    public void Dispose()
    {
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

    public void RemoveMusicScore(string id)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x0 == 0) goto B7;
        MusicScoreMaker.OutGame.MusicScoreFilterEvaluator.Filter(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        MusicScoreMaker.OutGame.Search.Category.Content.SearchResultMusicScoreListSelectModel.ApplySortOrderToCellDataArray(/* … */);
        TailCall(Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchResultMusicScoreListSelectModel.ApplySelectedMusicScore);

    B7:
        UnresolvedCall();
    }

    public UniTask SetupAsync(MusicScoreSearchCondition searchCondition, Action onAPIInterruption, CancellationToken ct)
    {
        // Async MoveNext: 1496 bytes, 94 blocks, 41 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreDataFactory.CreateDefaultFilterData x1
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreFilterEvaluator.Filter x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchResultMusicScoreListSelectModel.ApplySelectedMusicScore x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchResultMusicScoreListSelectModel.ApplySortOrderToCellDataArray x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchResultMusicScoreListSelectModel.SetupRankingFilter x1
        // Async call: System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType> x1
        // Generated implementations: 2, 1508 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void SetupRankingFilter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B19;
        // cmp w8, #0
        if (x20 == 0) goto B19;
        if (w8 == 0) goto B12;
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B7:
        if (w8 == 0) goto B17;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B11:
        return;

    B12:
        MusicScoreMaker.OutGame.Search.Category.Content.SearchResultMusicScoreListSelectModel.CreateRankingFilterTabViewDataArray(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B13:
        if (x8 == 0) goto B19;
        return;

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B19:
        UnresolvedCall();
    }

    public void SyncBookmarkStatus()
    {
        MusicScoreMaker.OutGame.MusicScoreMakerUtility.SyncBookmarkStatus(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        MusicScoreMaker.OutGame.MusicScoreFilterEvaluator.Filter(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchResultMusicScoreListSelectModel.ApplySortOrderToCellDataArray);

    B4:
        UnresolvedCall();
    }

    private void UpdateDisplayOrderCategory(Defines.RankingFilterType rankingFilterType)
    {
        if (x8 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.GT) goto B5;
        if (w8 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        return;

    B5:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B10;
        // cmp w8, #3
        if (ArmCondition.NE) goto B8;
        return;

    B8:
        return;

    B9:
        // cmp w1, #0
        return;

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public bool get_IsRankingFilterValid()
    {
        return Result();
    }

    public MusicScoreFilterData get_MusicScoreFilterData()
    {
        return Result();
    }

    public Defines.RankingFilterType get_SelectedRankingFilter()
    {
        return Result();
    }

    private void set_IsRankingFilterValid(bool value)
    {
        return;
    }

    private void set_SelectedRankingFilter(Defines.RankingFilterType value)
    {
        return;
    }

}
