// Sekai.MusicScoreMaker.OutGame.Search.Category.Content.RankingMusicScoreListSelectModel
namespace Sekai.MusicScoreMaker.OutGame.Search.Category.Content;

class RankingMusicScoreListSelectModel
{
    public RankingMusicScoreListSelectModel()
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.Content.ContentModelBase<object>..ctor);

    B12:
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

    private void AddToCache(ValueTuple<Defines.RankingFilterType, MusicDifficulty> key, MusicScoreData[] data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B9;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Enqueue(/* … */);
        if (x0 == 0) goto B9;
        // cmp w8, #8
        if (ArmCondition.LT) goto B8;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Dequeue(/* … */);
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void ApplyFilter(MusicScoreFilterData result)
    {
        UnresolvedCall();
        if (x0 == 0) goto B3;
        MusicScoreMaker.OutGame.MusicScoreFilterData.IsDefault(/* … */);
        if (x20 == 0) goto B3;
        MusicScoreMaker.OutGame.Search.Category.Content.RankingMusicScoreListSelectModel.ApplyMusicScoreCellDataArray(/* … */);
        TailCall(Sekai.MusicScoreMaker.OutGame.Search.Category.Content.RankingMusicScoreListSelectModel.ApplySelectedMusicScore);

    B3:
        UnresolvedCall();
    }

    public UniTask ApplyFilterAsync(int tabIndex, CancellationToken ct)
    {
        // Async MoveNext: 1452 bytes, 90 blocks, 37 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.Category.Content.RankingMusicScoreListSelectModel.ApplyMusicScoreCellDataArray x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.Category.Content.RankingMusicScoreListSelectModel.ApplySelectedMusicScore x1
        // Async call: System.String.Format x1
        // Generated implementations: 2, 1464 bytes total.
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

    private void ApplyMusicScoreCellDataArray()
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);

    B4:
        if (x0 == 0) goto B6;
        MusicScoreMaker.OutGame.MusicScoreFilterEvaluator.Filter(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.MusicScoreMaker.OutGame.Search.Category.Content.RankingMusicScoreListSelectModel.ApplySortOrderToCellDataArray);

    B6:
        UnresolvedCall();
    }

    public UniTask ApplyRankingFilterAsync(int index, CancellationToken ct)
    {
        // Async MoveNext: 1104 bytes, 66 blocks, 27 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.Category.Content.RankingMusicScoreListSelectModel.ApplyMusicScoreCellDataArray x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.Category.Content.RankingMusicScoreListSelectModel.ApplySelectedMusicScore x1
        // Generated implementations: 2, 1116 bytes total.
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
        TailCall(Sekai.MusicScoreMaker.OutGame.Search.Category.Content.RankingMusicScoreListSelectModel.ApplySelectedIndexToViewData);

    B8:
        TailCall(Sekai.MusicScoreMaker.OutGame.Search.Category.Content.RankingMusicScoreListSelectModel.ApplySelectedMusicScore);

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
        TailCall(Sekai.MusicScoreMaker.OutGame.Search.Category.Content.RankingMusicScoreListSelectModel.ApplySelectedIndexToViewData);

    B10:
        UnresolvedCall();
    }

    public void ApplySortOrder(SortOrderBy sortOrder)
    {
        TailCall(Sekai.MusicScoreMaker.OutGame.Search.Category.Content.RankingMusicScoreListSelectModel.ApplySortOrderToCellDataArray);
    }

    private void ApplySortOrderToCellDataArray()
    {
        // Generated implementations: 2, 352 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B5;
        if (w8 != 0) goto B8;
        UnresolvedCall();
        goto B6;

    B5:
        System.Linq.Enumerable.Reverse<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();

    B6:
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B9;
        UnresolvedCall();

    B8:
        TailCall(Sekai.MusicScoreMaker.OutGame.Search.Category.Content.RankingMusicScoreListSelectModel.ApplySelectedIndexToViewData);

    B9:
        UnresolvedCall();
    }

    private void CreateFilterTabs()
    {
        // Generated implementations: 1, 124 bytes total.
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
        if (x20 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.OutGame.Common.MusicScoreFilterTab.MusicScoreFilterTabData>(/* … */);
        if (x21 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x19 == 0) goto B8;
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    private UniTask CreateMusicScoreDataArrayAsync(CancellationToken ct)
    {
        // Async MoveNext: 3320 bytes, 170 blocks, 67 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreDataFactory.CreateMusicScoreDataList x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.Category.Content.RankingMusicScoreListSelectModel.AddToCache x1
        // Async call: Sekai.Service.CustomMusicScorePublishedRankingDailyService..ctor x1
        // Async call: Sekai.Service.CustomMusicScorePublishedRankingDailyService.ExecuteAsync x1
        // Async call: Sekai.Service.CustomMusicScorePublishedRankingService..ctor x1
        // Async call: Sekai.Service.CustomMusicScorePublishedRankingService.ExecuteAsync x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x4
        // Async call: System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x2
        // Async call: System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.ToDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x2
        // Async call: System.String.Format x1
        // Async call: System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 8, 3628 bytes total.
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

    public bool IsCachedFilter(int tabIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B10;
        if ((w20 & (1UL << 31)) != 0) goto B9;
        if (x8 == 0) goto B10;
        // cmp w9, w20
        if (ArmCondition.LE) goto B9;
        if (x8 == 0) goto B10;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        return Result();

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    public bool IsCachedRankingFilter(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        return Result();

    B4:
        UnresolvedCall();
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B7:
        MusicScoreMaker.OutGame.Search.Category.Content.RankingMusicScoreListSelectModel.ApplyMusicScoreCellDataArray(/* … */);
        MusicScoreMaker.OutGame.Search.Category.Content.RankingMusicScoreListSelectModel.ApplySelectedMusicScore(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    public UniTask SetupAsync(CancellationToken ct)
    {
        // Async MoveNext: 1148 bytes, 67 blocks, 27 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreDataFactory.CreateDefaultFilterData x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.Category.Content.RankingMusicScoreListSelectModel.ApplyMusicScoreCellDataArray x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.Category.Content.RankingMusicScoreListSelectModel.ApplySelectedMusicScore x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.Category.Content.RankingMusicScoreListSelectModel.CreateFilterTabs x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.Category.Content.RankingMusicScoreListSelectModel.CreateRankingFilterTabViewDataArray x1
        // Generated implementations: 2, 1160 bytes total.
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

    public void SyncBookmarkStatus()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        MusicScoreMaker.OutGame.MusicScoreMakerUtility.SyncBookmarkStatus(/* … */);
        UnresolvedCall();
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B6:
        MusicScoreMaker.OutGame.Search.Category.Content.RankingMusicScoreListSelectModel.ApplyMusicScoreCellDataArray(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    public MusicScoreFilterData get_MusicScoreFilterData()
    {
        return Result();
    }

    public MusicDifficulty get_SelectedMusicDifficulty()
    {
        return Result();
    }

    public Defines.RankingFilterType get_SelectedRankingFilter()
    {
        return Result();
    }

    private void set_SelectedMusicDifficulty(MusicDifficulty value)
    {
        return;
    }

    private void set_SelectedRankingFilter(Defines.RankingFilterType value)
    {
        return;
    }

}
