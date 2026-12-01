// Sekai.MusicScoreMaker.OutGame.Create.Content.BookMarkMusicScoreListSelectForCreateModel
namespace Sekai.MusicScoreMaker.OutGame.Create.Content;

class BookMarkMusicScoreListSelectForCreateModel
{
    public BookMarkMusicScoreListSelectForCreateModel()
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
        if (x0 == 0) goto B3;
        MusicScoreMaker.OutGame.MusicScoreFilterData.IsDefault(/* … */);
        if (x20 == 0) goto B3;
        MusicScoreMaker.OutGame.Create.Content.BookMarkMusicScoreListSelectForCreateModel.ApplyMusicScoreCellDataArray(/* … */);
        TailCall(Sekai.MusicScoreMaker.OutGame.Create.Content.BookMarkMusicScoreListSelectForCreateModel.ApplySelectedMusicScore);

    B3:
        UnresolvedCall();
    }

    public void ApplyFilter(int tabIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B19;
        if ((w20 & (1UL << 31)) != 0) goto B8;
        if (x8 == 0) goto B19;
        // cmp w9, w20
        if (ArmCondition.LE) goto B8;
        if (x8 == 0) goto B19;
        MusicScoreMaker.OutGame.MusicScoreDataFactory.CreateDefaultFilterData(/* … */);
        UnresolvedCall();
        MusicScoreMaker.OutGame.Create.Content.BookMarkMusicScoreListSelectForCreateModel.CreateFilterTabs(/* … */);
        MusicScoreMaker.OutGame.Create.Content.BookMarkMusicScoreListSelectForCreateModel.CreateMusicScoreDataArray(/* … */);
        MusicScoreMaker.OutGame.Create.Content.BookMarkMusicScoreListSelectForCreateModel.ApplyMusicScoreCellDataArray(/* … */);
        MusicScoreMaker.OutGame.Create.Content.BookMarkMusicScoreListSelectForCreateModel.ApplySelectedMusicScore(/* … */);
        MusicScoreMaker.OutGame.Create.Content.BookMarkMusicScoreListSelectForCreateModel.ApplyMusicScoreCellDataArray(/* … */);
        TailCall(Sekai.MusicScoreMaker.OutGame.Create.Content.BookMarkMusicScoreListSelectForCreateModel.ApplySelectedMusicScore);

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
        UnresolvedCall();
    }

    private void ApplyMusicScoreCellDataArray()
    {
        // Generated implementations: 4, 216 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();
        if (w8 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);

    B5:
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B10;
        if (x23 == 0) goto B11;

    B7:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B14;

    B8:
        MusicScoreMaker.OutGame.MusicScoreFilterEvaluator.Filter(/* … */);
        if (w8 == 0) goto B15;
        goto B16;

    B10:
        UnresolvedCall();
        if (x23 != 0) goto B7;

    B11:
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x22 != 0) goto B8;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();

    B16:
        if (x23 != 0) goto B20;
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B20:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.MusicScoreMaker.OutGame.Create.Content.BookMarkMusicScoreListSelectForCreateModel.ApplySortOrderToCellDataArray);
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
        TailCall(Sekai.MusicScoreMaker.OutGame.Create.Content.BookMarkMusicScoreListSelectForCreateModel.ApplySelectedIndexToViewData);

    B8:
        TailCall(Sekai.MusicScoreMaker.OutGame.Create.Content.BookMarkMusicScoreListSelectForCreateModel.ApplySelectedMusicScore);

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
        TailCall(Sekai.MusicScoreMaker.OutGame.Create.Content.BookMarkMusicScoreListSelectForCreateModel.ApplySelectedIndexToViewData);

    B10:
        UnresolvedCall();
    }

    public void ApplySortOrder(SortOrderBy sortOrder)
    {
        if (x8 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.OutGame.Create.Content.BookMarkMusicScoreListSelectForCreateModel.ApplySortOrderToCellDataArray);

    B2:
        UnresolvedCall();
    }

    private void ApplySortOrderToCellDataArray()
    {
        // Generated implementations: 6, 352 bytes total.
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
        // cmp w8, #1
        if (ArmCondition.EQ) goto B7;
        if (w8 != 0) goto B49;
        if (w8 == 0) goto B10;
        if (x22 != 0) goto B14;
        goto B11;

    B7:
        if (w8 == 0) goto B28;
        if (x22 != 0) goto B32;
        goto B29;

    B10:
        UnresolvedCall();
        if (x22 != 0) goto B14;

    B11:
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B14:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B17;
        if (x22 != 0) goto B21;
        goto B18;

    B17:
        UnresolvedCall();
        if (x22 != 0) goto B21;

    B18:
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B21:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B24;
        if (x22 != 0) goto B47;
        goto B25;

    B24:
        UnresolvedCall();
        if (x22 != 0) goto B47;

    B25:
        if (w9 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B46;

    B28:
        UnresolvedCall();
        if (x22 != 0) goto B32;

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
        if (x22 != 0) goto B39;
        goto B36;

    B35:
        UnresolvedCall();
        if (x22 != 0) goto B39;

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
        if (x22 != 0) goto B47;
        goto B43;

    B42:
        UnresolvedCall();
        if (x22 != 0) goto B47;

    B43:
        if (w9 != 0) goto B45;
        UnresolvedCall();

    B45:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B46:
        UnresolvedCall();

    B47:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B50;
        UnresolvedCall();

    B49:
        TailCall(Sekai.MusicScoreMaker.OutGame.Create.Content.BookMarkMusicScoreListSelectForCreateModel.ApplySelectedIndexToViewData);

    B50:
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

    private void CreateMusicScoreDataArray()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        UserDataManager.GetAllCustomMusicScoreBookmarks(/* … */);
        MusicScoreMaker.OutGame.MusicScoreDataFactory.CreateBookmarkedMusicScoreDataList(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    public MusicScoreData GetSelectedMusicScoreData()
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B5;
        return Result();

    B5:
        return Result();
    }

    public void RemoveMusicScore(string id)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        MusicScoreMaker.OutGame.Create.Content.BookMarkMusicScoreListSelectForCreateModel.ApplyMusicScoreCellDataArray(/* … */);
        TailCall(Sekai.MusicScoreMaker.OutGame.Create.Content.BookMarkMusicScoreListSelectForCreateModel.ApplySelectedMusicScore);

    B4:
        UnresolvedCall();
    }

    public void Setup()
    {
        MusicScoreMaker.OutGame.MusicScoreDataFactory.CreateDefaultFilterData(/* … */);
        UnresolvedCall();
        MusicScoreMaker.OutGame.Create.Content.BookMarkMusicScoreListSelectForCreateModel.CreateFilterTabs(/* … */);
        MusicScoreMaker.OutGame.Create.Content.BookMarkMusicScoreListSelectForCreateModel.CreateMusicScoreDataArray(/* … */);
        MusicScoreMaker.OutGame.Create.Content.BookMarkMusicScoreListSelectForCreateModel.ApplyMusicScoreCellDataArray(/* … */);
        TailCall(Sekai.MusicScoreMaker.OutGame.Create.Content.BookMarkMusicScoreListSelectForCreateModel.ApplySelectedMusicScore);
    }

    public MusicScoreFilterData get_MusicScoreFilterData()
    {
        return Result();
    }

    public MusicDifficulty get_SelectedMusicDifficulty()
    {
        return Result();
    }

    private void set_SelectedMusicDifficulty(MusicDifficulty value)
    {
        return;
    }

}
