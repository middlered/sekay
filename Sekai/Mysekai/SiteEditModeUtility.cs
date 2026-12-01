// Sekai.Mysekai.SiteEditModeUtility
namespace Sekai.Mysekai;

class SiteEditModeUtility
{
    private static int CalculateCountForAlreadyPlaced(int remainingPutCost, int secondPutCost)
    {
        // cmp w1, #1
        if (ArmCondition.LT) goto B3;
        // cmp w8, w1
        if (ArmCondition.LT) goto B3;

    B3:
        return Result();
    }

    private static int CalculateCountForNewFixture(int remainingPutCost, int firstPutCost, int secondPutCost)
    {
        if (ArmCondition.GE) goto B2;
        return Result();

    B2:
        // cmp w2, #1
        if (ArmCondition.LT) goto B5;
        // cmp w8, w2
        if (ArmCondition.LT) goto B5;

    B5:
        return Result();
    }

    private static int CalculateMaxPlaceableCount(int remainingCost, MasterMysekaiFixture masterFixture, bool isAlreadyPlaced)
    {
        if (x1 == 0) goto B16;
        if (w2 == 0) goto B4;
        // cmp w8, #1
        // ccmp w8, w0, #0, ge
        if (ArmCondition.LE) goto B14;
        return Result();

    B4:
        if (ArmCondition.GE) goto B7;
        return Result();

    B14:
        return Result();

    B7:
        // cmp w8, #1
        // ccmp w9, w8, #8, ge
        if (ArmCondition.GE) goto B3;
        return Result();

    B3:
        return Result();

    B16:
        UnresolvedCall();
    }

    private static int CalculatePlanningCost(MysekaiSiteModel siteModel, int fixtureId, int colorId, int planningCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        // cmp w19, #1
        if (ArmCondition.LT) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B7;
        Mysekai.SiteEditModeUtility.IsFixtureAlreadyPlaced(/* … */);
        if (w0 == 0) goto B13;

    B7:
        return Result();

    B8:
        return Result();

    B13:
        if (ArmCondition.EQ) goto B7;
        return Result();

    B11:
        UnresolvedCall();
    }

    private static int CalculatePlanningPutCostByPlacementStatus(MysekaiSiteModel siteModel, int fixtureId, int colorId, MasterMysekaiFixture masterFixture, int planningCount)
    {
        Mysekai.SiteEditModeUtility.IsFixtureAlreadyPlaced(/* … */);
        if (w0 == 0) goto B4;
        if (x20 == 0) goto B7;

    B3:
        return Result();

    B4:
        if (x20 == 0) goto B7;
        // cmp w19, #2
        if (ArmCondition.LT) goto B3;
        return Result();

    B7:
        UnresolvedCall();
    }

    public static bool CanPutFixtureInCurrentSite(int fixtureId, int colorId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B15;
        Mysekai.Site.SiteManager.GetCurrentSite(/* … */);
        if (x0 == 0) goto B15;
        if (x9 == 0) goto B17;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B17:
        UnresolvedCall();
        goto B18;

    B9:

    B18:
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiSiteModel>(/* … */);
        if (x21 == 0) goto B15;
        Mysekai.MysekaiSiteModel.AddLayoutedPutCostData(/* … */);
        Mysekai.MysekaiSiteModel.GetTotalLayoutedCost(/* … */);
        Mysekai.SiteEditModeUtility.GetCurrentFixturePutLimitLevel(/* … */);
        if (x0 == 0) goto B13;
        goto B14;

    B13:

    B14:
        // cmp w19, w8
        return Result();

    B15:
        UnresolvedCall();
    }

    public static bool CanReplaceFixture(int addCost, int removeCost)
    {
        Mysekai.SiteEditModeUtility.GetCurrentSiteTotalPutCost(/* … */);
        Mysekai.SiteEditModeUtility.GetCurrentFixturePutLimitLevel(/* … */);
        if (x0 == 0) goto B2;
        goto B3;

    B2:

    B3:
        // cmp w9, w8
        return Result();
    }

    private static MasterMysekaiFixturePutLimitLevel GetCurrentFixturePutLimitLevel()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        Mysekai.MysekaiUtility.GetMysekaiRank(/* … */);
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 != 0) goto B6;
        goto B16;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        Mysekai.MysekaiUtility.GetMysekaiRank(/* … */);
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B16;

    B6:
        Mysekai.Site.SiteManager.GetCurrentSite(/* … */);
        if (x0 == 0) goto B16;
        if (x9 == 0) goto B18;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B9;

    B18:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B14;
        goto B16;

    B19:
        CallIndirect(x9);
        if (x0 == 0) goto B16;

    B14:
        _ = Mysekai.MysekaiSiteModel.SiteCategory;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        TailCall(Sekai.MasterDataManager.GetMasterMysekaiFixturePutLimitLevelFromMysekaiRankRelease);

    B16:
        UnresolvedCall();
    }

    public static int GetCurrentSiteTotalPutCost()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B10;
        Mysekai.Site.SiteManager.GetCurrentSite(/* … */);
        if (x0 == 0) goto B10;
        if (x9 == 0) goto B12;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B6;

    B12:
        UnresolvedCall();
        TailJumpIndirect(x2);

    B13:
        TailJumpIndirect(x2);

    B10:
        UnresolvedCall();
    }

    public static int GetCurrentTotalPutCostIncludingPlanning(int fixtureId, int colorId, int planningCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B35;
        Mysekai.Site.SiteManager.GetCurrentSite(/* … */);
        if (x0 == 0) goto B37;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B37;

    B9:
        if (x9 == 0) goto B13;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B11;

    B13:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B18;
        goto B35;

    B15:
        CallIndirect(x8);
        if (x0 != 0) goto B9;

    B37:
        return Result();

    B17:
        CallIndirect(x8);
        if (x0 == 0) goto B35;

    B18:
        Mysekai.MysekaiSiteModel.GetTotalLayoutedCost(/* … */);
        if (x9 == 0) goto B22;

    B20:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B20;

    B22:
        UnresolvedCall();
        goto B24;

    B23:

    B24:
        CallIndirect(x8);
        if ((w8 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();

    B38:
        // cmp w19, #1
        if (ArmCondition.LT) goto B32;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B35;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B32;
        Mysekai.SiteEditModeUtility.IsFixtureAlreadyPlaced(/* … */);
        if (w0 == 0) goto B40;
        return Result();

    B32:
        return Result();

    B40:
        if (ArmCondition.NE) goto B41;
        return Result();

    B41:
        return Result();

    B35:
        UnresolvedCall();
    }

    public static int GetFixturePlaceableCount(int fixtureId, int fixtureColorId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        UserDataManager.GetUserMysekaiFixture(/* … */);
        if (x0 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        Mysekai.FixtureSiteLayoutedManager.GetFixturePlacedCount(/* … */);

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public static int GetFixturePutLimitPutCost()
    {
        Mysekai.SiteEditModeUtility.GetCurrentFixturePutLimitLevel(/* … */);
        if (x0 == 0) goto B2;

    B2:
        return Result();
    }

    public static int GetMaxPlaceableFixtureCountInCurrentSite(int fixtureId, int colorId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B30;
        Mysekai.Site.SiteManager.GetCurrentSite(/* … */);
        if (x0 == 0) goto B28;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B11;
        goto B28;

    B10:
        CallIndirect(x8);
        if (x0 == 0) goto B28;

    B11:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B30;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B28;
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B29;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B30;

    B18:
        Mysekai.MysekaiSiteModel.GetTotalLayoutedCost(/* … */);
        Mysekai.SiteEditModeUtility.GetCurrentFixturePutLimitLevel(/* … */);
        if (x0 == 0) goto B21;
        // cmp w23, #1
        if (ArmCondition.GE) goto B22;
        goto B28;

    B21:
        // cmp w23, #1
        if (ArmCondition.LT) goto B28;

    B22:
        // cmp w8, #1
        if (ArmCondition.LT) goto B28;
        if (x9 == 0) goto B27;

    B25:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B25;

    B27:
        UnresolvedCall();
        goto B32;

    B28:
        return Result();

    B29:
        CallIndirect(x8);
        if (x0 != 0) goto B18;

    B30:
        UnresolvedCall();

    B31:

    B32:
        CallIndirect(x8);
        Mysekai.SiteEditModeUtility.IsFixtureAlreadyPlaced(/* … */);
        // cmp w10, w9
        // cmp w9, #1
        // cmp w23, w8
        // cmp w9, w23
        // cmp w9, #1
        // cmp w0, #0
        Mysekai.SiteEditModeUtility.GetFixturePlaceableCount(/* … */);
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        TailCall(System.Math.Min);
    }

    private static int GetRemainingPutCost(MysekaiSiteModel siteModel)
    {
        if (x0 == 0) goto B4;
        Mysekai.MysekaiSiteModel.GetTotalLayoutedCost(/* … */);
        Mysekai.SiteEditModeUtility.GetCurrentFixturePutLimitLevel(/* … */);
        if (x0 == 0) goto B3;
        return Result();

    B3:
        return Result();

    B4:
        UnresolvedCall();
    }

    public static bool IsFixtureAlreadyPlaced(MysekaiSiteModel siteModel, int fixtureId, int colorId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B19;
        if (x0 == 0) goto B19;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if ((w9 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B26:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B18;
        // cmp w9, w20
        if (ArmCondition.NE) goto B5;
        // cmp w9, w19
        if (ArmCondition.NE) goto B5;
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        goto B16;

    B15:

    B16:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B17:
        return Result();

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        goto B22;
        goto B22;
        goto B22;

    B22:
        // cmp w1, #1
        if (ArmCondition.NE) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B17;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static UniTask OpenScreenLayerSiteEditMode(SiteLayoutEditor siteLayoutEditor, CancellationToken ct)
    {
        // Async MoveNext: 1260 bytes, 67 blocks, 25 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.ScreenManager.GetLayerComponent<object> x1
        // Async call: Sekai.ScreenManager.PushUIScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 3, 1400 bytes total.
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

    public static void UpdateLayoutCountWithPlanning(ContentListType contentListType, int fixtureId, int colorId, int planningCount)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B7;

    B3:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.Mysekai.ScreenLayerSiteEditMode.RefreshWithPlanning);

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B7:
        UnresolvedCall();

    B8:
        return;
    }

    public static void UpdateRemainCount(int fixtureId, int colorId, int planningCount)
    {
        if ((w8 & (1UL << 0)) == 0) goto B11;
        Mysekai.SiteEditModeUtility.GetFixturePlaceableCount(/* … */);
        if (w8 == 0) goto B12;

    B4:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;

    B5:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B7;
        TailCall(Sekai.Mysekai.ScreenLayerSiteEditMode.UpdatePlanningQuantity);

    B11:
        UnresolvedCall();
        UnresolvedCall();
        Mysekai.SiteEditModeUtility.GetFixturePlaceableCount(/* … */);
        if (w8 != 0) goto B4;

    B12:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B5;

    B13:
        UnresolvedCall();

    B7:
        return;
    }

}
