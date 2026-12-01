// Sekai.Mysekai.ContentList.SiteEditFixtureContentListView
namespace Sekai.Mysekai.ContentList;

class SiteEditFixtureContentListView
{
    public SiteEditFixtureContentListView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private IEnumerable<UIPartsFixtureThumbnail.FixtureThumbnailData> ConvertUserCanvasesToThumbnailData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        if (x20 == 0) goto B15;
        // cmp w8, #1
        if (x19 == 0) goto B10;
        if (ArmCondition.LT) goto B14;
        goto B8;

    B18:
        // cmp x22, x8
        if (ArmCondition.GE) goto B14;

    B8:
        Mysekai.ContentList.SiteEditFixtureContentListView.TryConvertUserCanvasToThumbnailData(/* … */);
        if (w0 == 0) goto B18;
        UnresolvedCall();
        goto B18;

    B10:
        if (ArmCondition.LT) goto B14;

    B12:
        Mysekai.ContentList.SiteEditFixtureContentListView.TryConvertUserCanvasToThumbnailData(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;
        // cmp x22, x8
        if (ArmCondition.LT) goto B12;

    B14:
        return Result();

    B15:
        UnresolvedCall();
    }

    private IEnumerable<UIPartsFixtureThumbnail.FixtureThumbnailData> ConvertUserFixturesToThumbnailData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        if (x22 == 0) goto B27;
        // cmp w8, #1
        if (x19 == 0) goto B17;
        if (ArmCondition.LT) goto B28;
        goto B9;

    B7:
        UnresolvedCall();

    B31:
        // cmp x24, x8
        if (ArmCondition.GE) goto B28;

    B9:
        Mysekai.ContentList.SiteEditFixtureContentListView.TryConvertUserFixturesToThumbnailData(/* … */);
        if (w0 == 0) goto B31;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B27;
        if (x0 == 0) goto B27;
        Mysekai.FixtureSiteLayoutedManager.GetFixturePlaceableCount(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        Mysekai.MysekaiFixtureUtility.IsSelectableFixture(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        // cmp w21, #1
        if (ArmCondition.LT) goto B31;
        goto B7;

    B17:
        if (ArmCondition.LT) goto B28;
        goto B20;

    B33:
        // cmp x24, x8
        if (ArmCondition.GE) goto B28;

    B20:
        Mysekai.ContentList.SiteEditFixtureContentListView.TryConvertUserFixturesToThumbnailData(/* … */);
        if (w0 == 0) goto B33;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B27;
        if (x0 == 0) goto B27;
        Mysekai.FixtureSiteLayoutedManager.GetFixturePlaceableCount(/* … */);
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        Mysekai.MysekaiFixtureUtility.IsSelectableFixture(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B27;
        // cmp w21, #0
        if (ArmCondition.LE) goto B33;

    B27:
        UnresolvedCall();

    B28:
        return Result();
    }

    private void CreateCellDataList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.ContentList.SiteEditFixtureContentListView.ConvertUserCanvasesToThumbnailData(/* … */);
        Mysekai.ContentList.SiteEditFixtureContentListView.ConvertUserFixturesToThumbnailData(/* … */);
        System.Linq.Enumerable.Concat<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B9;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        if (x0 == 0) goto B9;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange);

    B9:
        UnresolvedCall();
    }

    public override void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x23 == 0) goto B9;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B10;
        System.Array.Clear(/* … */);
        goto B10;

    B6:

    B10:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B9;
        TailCall(Sekai.Mysekai.EventDispatcher.Remove);

    B9:
        UnresolvedCall();
    }

    private List<UIPartsFixtureThumbnail.FixtureThumbnailData> GetFilteredCellDataList(List<UIPartsFixtureThumbnail.FixtureThumbnailData> cellDataList)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);
    }

    private int GetSortTypeCountOrderValue(UIPartsFixtureThumbnail.FixtureThumbnailData sort)
    {
        // Generated implementations: 2, 768 bytes total.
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
        if (x19 == 0) goto B13;
        UnresolvedCall();
        if (x9 == 0) goto B13;
        if (x9 == 0) goto B9;
        // cmp w9, #7
        if (ArmCondition.NE) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B12;
        return Result();

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B12;
        return Result();

    B12:
        return Result();

    B13:
        UnresolvedCall();
    }

    private long GetSortTypeGetOrderValue(UIPartsFixtureThumbnail.FixtureThumbnailData sort)
    {
        // Generated implementations: 2, 768 bytes total.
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
        if (x19 == 0) goto B12;
        UnresolvedCall();
        if (x9 == 0) goto B12;
        if (x9 == 0) goto B9;
        // cmp w9, #7
        if (ArmCondition.NE) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 != 0) goto B11;

    B8:
        return Result();

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B8;

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

    private int GetSortTypeLayoutCostOrderValue(UIPartsFixtureThumbnail.FixtureThumbnailData sort)
    {
        if (x1 == 0) goto B8;
        if (x8 == 0) goto B7;
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    protected override bool HasCellDataList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    public void Initialize(ContentListType contentListType, Action<UIPartsFixtureThumbnail.FixtureThumbnailData, int> onSelectCell)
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
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        if (x21 == 0) goto B5;
        Mysekai.ContentList.ContentListSortDropDown.Initialize(/* … */);
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B5;
        TailCall(Sekai.Mysekai.EventDispatcher.Register);

    B5:
        UnresolvedCall();
    }

    protected override void InitializeListView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        TailCall(Sekai.Mysekai.ContentList.SiteEditContentListViewBase.InitializeListView);

    B5:
        UnresolvedCall();
    }

    private bool IsFilteredByContentListType(UIPartsFixtureThumbnail.FixtureThumbnailData thumbnailData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B7;
        if (x21 == 0) goto B7;
        if (w8 == 0) goto B8;
        Mysekai.MysekaiFixtureUtility.IsGateFixture(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;

    B6:
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsGateFixture(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B9:
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B25;
        Mysekai.Site.SiteManager.GetCurrentSite(/* … */);
        if (x0 == 0) goto B25;
        if (x9 == 0) goto B28;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B29;
        if (ArmCondition.NE) goto B13;

    B28:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 == 0) goto B25;

    B16:
        _ = Mysekai.MysekaiSiteModel.SiteType;
        if (w8 == 0) goto B22;
        Mysekai.MysekaiFixtureUtility.IsCurrentFixtureMysekaiSettableSiteType(/* … */);
        if (w0 == 0) goto B23;

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        Mysekai.MysekaiFixtureUtility.GetFixturePlaceableFlags(/* … */);
        // cmp w8, #4
        if (ArmCondition.EQ) goto B26;
        // cmp w8, #0
        // cmp w8, #3
        return Result();

    B22:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsCurrentFixtureMysekaiSettableSiteType(/* … */);
        if (w0 != 0) goto B18;

    B23:
        return Result();

    B29:
        CallIndirect(x9);
        if (x0 != 0) goto B16;

    B25:
        UnresolvedCall();

    B26:
        return Result();
    }

    private bool IsFilteredByGenreSelection(UIPartsFixtureThumbnail.FixtureThumbnailData thumbnailData)
    {
        // Generated implementations: 2, 68 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B23;
        UnresolvedCall();
        if (x8 == 0) goto B23;
        // cmp w9, #1
        if (ArmCondition.NE) goto B6;
        TailCall(Sekai.Mysekai.ContentList.SiteEditFixtureContentListView.IsFilteredBySubGenreSelection);

    B6:
        if (w8 == 0) goto B9;
        if (x23 != 0) goto B13;
        goto B10;

    B9:
        UnresolvedCall();
        if (x23 != 0) goto B13;

    B10:
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B13:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B21;
        if (x0 == 0) goto B23;
        _ = Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData.MysekaiFixtureMainGenreId;
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        MasterDataManager.GetMysekaiFixtureMainGenre(/* … */);
        if (x0 == 0) goto B20;
        // cmn w9, #2
        // ccmp w8, #2, #0, lo
        // ccmp w19, #0xb, #4, hi

    B20:
        return Result();

    B21:
        if (x8 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B23:
        UnresolvedCall();
    }

    private bool IsFilteredBySubGenreSelection(UIPartsFixtureThumbnail.FixtureThumbnailData thumbnailData)
    {
        // Generated implementations: 2, 68 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B16;
        UnresolvedCall();
        if (x8 == 0) goto B16;
        if (w8 == 0) goto B10;
        if (x23 == 0) goto B11;

    B6:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B14;

    B7:
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        _ = Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData.MysekaiFixtureMainGenreId;
        TailCall(Sekai.Mysekai.ContentList.SiteEditFixtureContentListView.IsValidMainGenreFilter);

    B10:
        UnresolvedCall();
        if (x23 != 0) goto B6;

    B11:
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 != 0) goto B7;

    B14:
        if (x8 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B16:
        UnresolvedCall();
    }

    private bool IsValidAllGenreFilter(int mainGenreId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMysekaiFixtureMainGenre(/* … */);
        if (x0 == 0) goto B5;
        // cmn w9, #2
        // ccmp w8, #2, #0, lo
        // ccmp w19, #0xb, #4, hi

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    private bool IsValidFilter(UIPartsFixtureThumbnail.FixtureThumbnailData thumbnailData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B19;
        if (x21 == 0) goto B19;
        // cmp w8, #0
        if (ArmCondition.LE) goto B8;

    B5:
        if (w8 == 0) goto B11;
        Mysekai.MysekaiFixtureUtility.IsFiltered(/* … */);
        if (w0 != 0) goto B12;
        goto B19;

    B8:
        if (w8 == 0) goto B14;
        Mysekai.MysekaiFixtureUtility.IsHomeFixture(/* … */);
        if (w0 != 0) goto B15;
        goto B19;

    B11:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsFiltered(/* … */);
        if (w0 == 0) goto B19;

    B12:
        Mysekai.ContentList.SiteEditFixtureContentListView.IsFilteredByContentListType(/* … */);
        if (w0 == 0) goto B19;
        TailCall(Sekai.Mysekai.ContentList.SiteEditFixtureContentListView.IsFilteredByGenreSelection);

    B14:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsHomeFixture(/* … */);
        if (w0 == 0) goto B19;

    B15:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        Mysekai.FixtureManager.GetHomeFixture(/* … */);
        if (x0 == 0) goto B20;
        _ = Mysekai.FixtureController.FixtureId;
        if (x21 == 0) goto B20;
        // cmp w0, w8
        if (ArmCondition.EQ) goto B5;

    B19:
        return Result();

    B20:
        UnresolvedCall();
    }

    private bool IsValidMainGenreFilter(List<int> selectedGenreIds, int mainGenreId)
    {
        // Generated implementations: 1, 176 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B4:
        UnresolvedCall();
    }

    private void OnCellNotFound(MysekaiEventDataBase dataBase)
    {
        // Generated implementations: 3, 1668 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B6;

    B5:
        return;

    B6:
        if (x20 == 0) goto B33;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 != 0) goto B5;
        if ((w9 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        goto B11;

    B10:

    B11:
        if ((w9 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w21 == 0) goto B18;
        if (x0 == 0) goto B33;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x1 == 0) goto B5;
        Mysekai.ContentList.SiteEditFixtureContentListView.TryConvertUserCanvasToThumbnailData(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        goto B21;

    B18:
        if (x0 == 0) goto B33;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B5;
        Mysekai.ContentList.SiteEditFixtureContentListView.TryConvertUserFixturesToThumbnailData(/* … */);
        if (w0 == 0) goto B5;

    B21:
        if (x1 == 0) goto B5;
        Mysekai.ContentList.SiteEditFixtureContentListView.IsValidFilter(/* … */);
        if (w0 == 0) goto B5;
        if (x1 == 0) goto B33;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;
        if (x0 == 0) goto B33;
        UnresolvedCall();
        if (x0 == 0) goto B33;
        _ = Mysekai.ContentList.ContentListSortDropDown.SortType;
        if (x0 == 0) goto B33;
        _ = Mysekai.ContentList.ContentListSortDropDown.SortOrderBy;
        Mysekai.ContentList.SiteEditFixtureContentListView.SortCellDataList(/* … */);
        if (x0 == 0) goto B33;
        UnresolvedCall();
        if (x0 == 0) goto B33;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        UI.ListView.CreateViewItem(/* … */);
        return;

    B33:
        UnresolvedCall();
    }

    private void OnClickCell(int index)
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
        if (x0 == 0) goto B31;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B14;
        if (w8 == 0) goto B15;
        Mysekai.MysekaiFixtureUtility.IsHomeFixture(/* … */);
        if (w0 == 0) goto B16;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        Mysekai.FixtureManager.GetHomeFixture(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B31;
        _ = Mysekai.FixtureController.FixtureId;
        if (x23 == 0) goto B31;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B19;
        if (x8 == 0) goto B31;
        _ = Mysekai.FixtureController.FixtureId;
        // cmp w24, w0
        if (ArmCondition.NE) goto B17;
        if (x8 == 0) goto B31;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;

    B14:
        return;

    B15:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsHomeFixture(/* … */);
        if (w0 != 0) goto B6;

    B16:
        // cmp w8, #1
        if (ArmCondition.LT) goto B14;

    B17:
        if (x8 == 0) goto B14;
        CallIndirect(x9);
        return;

    B19:
        _ = Mysekai.FixtureController.FixtureId;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B27;
        if ((w8 & (1UL << 0)) == 0) goto B28;

    B21:
        if (w8 == 0) goto B29;

    B22:
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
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
        if ((w8 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B31:
        UnresolvedCall();
    }

    private void OnCreateCell(ListViewItem item, int listIndex)
    {
        // Generated implementations: 3, 112 bytes total.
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
        if (x20 == 0) goto B25;
        UnresolvedCall();
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;
        if (x0 == 0) goto B25;
        // cmp w8, w1
        if (ArmCondition.LE) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B13;
        // cmp w10, w8
        if (ArmCondition.LO) goto B26;
        // cmp x9, x1
        if (ArmCondition.NE) goto B26;
        // cmp w10, w8
        if (ArmCondition.LO) goto B26;
        // cmp x8, x1
        if (ArmCondition.NE) goto B26;
        UnresolvedCall();
        if (x22 != 0) goto B30;
        goto B25;

    B13:
        UnresolvedCall();
        if (x22 == 0) goto B25;

    B30:
        if (w9 == 0) goto B32;
        Mysekai.MysekaiFixtureUtility.IsHomeFixture(/* … */);
        if (w0 == 0) goto B19;

    B16:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B25;
        UI.FixtureSelectCell.SetupHideInerText(/* … */);
        goto B21;

    B32:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsHomeFixture(/* … */);
        if (w0 != 0) goto B16;

    B19:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B25;
        UI.FixtureSelectCell.Setup(/* … */);

    B21:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        CallConstructor<Mysekai.MysekaiEventAction>(/* … */);
        if (x21 == 0) goto B25;
        UI.FixtureSelectCell.RemoveAllAndSetupEventDispatcher(/* … */);
        if (x8 == 0) goto B24;
        CallIndirect(x9);

    B24:
        return;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
    }

    private void OnInstantiate(ListViewItem item)
    {
        return;
    }

    private UIPartsFixtureThumbnail.FixtureThumbnailData RefreshCanvasCellData(UIPartsFixtureThumbnail.FixtureThumbnailData cellData)
    {
        // Generated implementations: 1, 620 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x1 == 0) goto B6;
        Mysekai.ContentList.SiteEditFixtureContentListView.TryConvertUserCanvasToThumbnailData(/* … */);
        // cmp w0, #0
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    private UIPartsFixtureThumbnail.FixtureThumbnailData RefreshCellData(UIPartsFixtureThumbnail.FixtureThumbnailData cellData)
    {
        if (x1 == 0) goto B4;
        if (x8 == 0) goto B4;
        // cmp w8, #7
        if (ArmCondition.NE) goto B5;
        TailCall(Sekai.Mysekai.ContentList.SiteEditFixtureContentListView.RefreshCanvasCellData);

    B4:
        return Result();

    B5:
        TailCall(Sekai.Mysekai.ContentList.SiteEditFixtureContentListView.RefreshFixtureCellData);
    }

    private UIPartsFixtureThumbnail.FixtureThumbnailData RefreshFixtureCellData(UIPartsFixtureThumbnail.FixtureThumbnailData cellData)
    {
        // Generated implementations: 1, 84 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B6;
        Mysekai.ContentList.SiteEditFixtureContentListView.TryConvertUserFixturesToThumbnailData(/* … */);
        // cmp w0, #0

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public void SetOnSearch(Action onSearch)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsFilterButton.SetCallback);

    B5:
        UnresolvedCall();
    }

    public void SetTabCellData(ContentTabViewData contentTabViewData)
    {
        TailCall(Unresolved);
    }

    private void SetupTagFilteredBalloon()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if (x0 == 0) goto B12;
        _ = Mysekai.MysekaiFixtureFilteredData.IsFilteredTag;
        if (w8 == 0) goto B10;
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        UI.UIPartsHashTagFilteredBalloon.Setup(/* … */);
        if (x0 == 0) goto B12;
        UI.UIPartsHashTagFilteredBalloon.PlayAsync(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B10:
        if (x0 == 0) goto B12;
        TailCall(Sekai.UI.UIPartsHashTagFilteredBalloon.Hide);

    B12:
        UnresolvedCall();
    }

    private List<UIPartsFixtureThumbnail.FixtureThumbnailData> SortCellDataList(List<UIPartsFixtureThumbnail.FixtureThumbnailData> sortList, SortType sortType, SortOrderBy sortOrder)
    {
        // Generated implementations: 2, 184 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B27;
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

    B27:
        // cmp w22, #2
        if (ArmCondition.GT) goto B29;
        if (ArmCondition.HS) goto B32;
        if (w8 == 0) goto B18;
        if (x22 != 0) goto B22;
        goto B19;

    B29:
        // cmp w22, #3
        if (ArmCondition.EQ) goto B12;
        // cmp w22, #4
        if (ArmCondition.EQ) goto B33;
        // cmp w22, #6
        if (ArmCondition.NE) goto B26;
        UnresolvedCall();
        goto B13;

    B32:
        // cmp w22, #2
        if (ArmCondition.NE) goto B26;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B23;

    B33:
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        if (x22 != 0) goto B6;
        if (w9 != 0) goto B38;
        UnresolvedCall();

    B38:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B6:
        goto B23;

    B12:
        UnresolvedCall();

    B13:
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B23;

    B18:
        UnresolvedCall();
        if (x22 != 0) goto B22;

    B19:
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B22:

    B23:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (w19 == 0) goto B25;
        System.Linq.Enumerable.Reverse<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B25:
        return Result();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool TryConvertUserCanvasToThumbnailData(UserMysekaiCanvas canvas, out UIPartsFixtureThumbnail.FixtureThumbnailData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        Mysekai.FixtureSiteLayoutedManager.GetCanvasPlaceableCount(/* … */);
        if ((w0 & (1UL << 31)) != 0) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        MasterDataManager.GetMasterFixture(/* … */);
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B13;
        Mysekai.Site.SiteManager.GetCurrentSiteId(/* … */);
        if (x22 == 0) goto B13;
        Mysekai.MysekaiMissionRequireData.IsMissionPutFixture(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData>(/* … */);
        goto B12;

    B10:

    B11:

    B12:
        UnresolvedCall();
        return Result();

    B13:
        UnresolvedCall();
    }

    private static bool TryConvertUserFixturesToThumbnailData(UserMysekaiFixture fixture, out UIPartsFixtureThumbnail.FixtureThumbnailData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B23;
        if (w8 == 0) goto B9;
        Mysekai.MysekaiFixtureUtility.IsCustomFixture(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        goto B23;

    B8:
        goto B24;

    B9:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsCustomFixture(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B23;

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        Mysekai.FixtureSiteLayoutedManager.GetFixturePlaceableCount(/* … */);
        if ((w0 & (1UL << 31)) != 0) goto B23;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B19;
        Mysekai.Site.SiteManager.GetCurrentSiteId(/* … */);
        if (x23 == 0) goto B19;
        Mysekai.MysekaiMissionRequireData.IsMissionPutFixture(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData>(/* … */);
        goto B24;

    B23:

    B24:
        UnresolvedCall();
        return Result();

    B19:
        UnresolvedCall();
    }

    private void UpdateCellDataEvent(FixtureSelectCell cell, int index, MysekaiEventDataBase dataBase)
    {
        // Generated implementations: 2, 64 bytes total.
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
        if (x22 == 0) goto B34;
        UnresolvedCall();
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B33;
        if (x0 == 0) goto B34;
        // cmp w8, w1
        if (ArmCondition.LE) goto B33;
        if (x20 == 0) goto B33;
        // cmp w11, w10
        if (ArmCondition.LO) goto B33;
        // cmp x9, x8
        if (ArmCondition.NE) goto B33;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B34;
        if (x8 == 0) goto B34;
        // cmp w8, w9
        if (ArmCondition.NE) goto B33;
        // cmp w8, w9
        if (ArmCondition.NE) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp w25, w26
        if (ArmCondition.NE) goto B33;
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp w25, w26
        if (ArmCondition.NE) goto B33;
        if ((w8 & (1UL << 0)) != 0) goto B33;
        Mysekai.ContentList.SiteEditFixtureContentListView.IsValidFilter(/* … */);
        if (w0 == 0) goto B33;
        Mysekai.ContentList.SiteEditFixtureContentListView.RefreshCellData(/* … */);
        if (x0 == 0) goto B34;
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        Mysekai.MysekaiFixtureUtility.IsHomeFixture(/* … */);
        if (w0 == 0) goto B25;
        if (x0 == 0) goto B34;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x19 == 0) goto B34;
        UI.FixtureSelectCell.SetupHideInerText(/* … */);
        UI.FixtureSelectCell.SetSelected(/* … */);
        goto B33;

    B25:
        // cmp w8, #0
        if (ArmCondition.LE) goto B29;
        if (x0 == 0) goto B34;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x19 == 0) goto B34;
        UI.FixtureSelectCell.Setup(/* … */);
        goto B33;

    B29:
        if (x0 == 0) goto B34;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);
        if (x8 == 0) goto B34;
        if (x0 == 0) goto B34;
        UI.ListView.CreateViewItem(/* … */);

    B33:
        return;

    B34:
        UnresolvedCall();
    }

    private void UpdateCellDataList(SortType sortType, SortOrderBy sortOrder)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.ContentList.SiteEditFixtureContentListView.CreateCellDataList(/* … */);
        Mysekai.MysekaiFixtureFilteredData.LoadFromStorage(/* … */);
        UnresolvedCall();
        Mysekai.ContentList.SiteEditFixtureContentListView.GetFilteredCellDataList(/* … */);
        Mysekai.ContentList.SiteEditFixtureContentListView.SortCellDataList(/* … */);
        if (x21 == 0) goto B14;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        if (x0 == 0) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        UI.ListView.CreateViewItem(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x20 == 0) goto B14;
        UI.ListView.SetContentPosition(/* … */);
        TailCall(Sekai.Mysekai.ContentList.SiteEditContentListViewBase.SetNothingMessage);

    B14:
        UnresolvedCall();
    }

    private void UpdateFixtureFilteredData()
    {
        Mysekai.MysekaiFixtureFilteredData.LoadFromStorage(/* … */);
        TailCall(Unresolved);
    }

    public override void UpdateView()
    {
        if (x0 == 0) goto B5;
        _ = Mysekai.ContentList.ContentListSortDropDown.SortType;
        if (x0 == 0) goto B5;
        _ = Mysekai.ContentList.ContentListSortDropDown.SortOrderBy;
        Mysekai.ContentList.SiteEditFixtureContentListView.UpdateCellDataList(/* … */);
        if (x0 == 0) goto B5;
        _ = Mysekai.MysekaiFixtureFilteredData.IsFiltered;
        if (x20 == 0) goto B5;
        UIPartsFilterButton.set_Filter(/* … */);
        TailCall(Sekai.Mysekai.ContentList.SiteEditFixtureContentListView.SetupTagFilteredBalloon);

    B5:
        UnresolvedCall();
    }

    public UIPartsFilterButton get_SearchButton()
    {
        return Result();
    }

}
