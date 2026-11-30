// Sekai.Mysekai.Site.SiteManager
namespace Sekai.Mysekai.Site;

class SiteManager
{
    public SiteManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public UniTask AddSite(MysekaiSiteType siteType)
    {
        // Async MoveNext: 1344 bytes, 77 blocks, 33 conditional branches.
        // Async call: ImprovedLinq.Any<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.Mysekai.Site.SiteManager.AddSiteController x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 3, 1572 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private ISiteController AddSiteController(MysekaiSiteType siteType)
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

    B2:
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        System.Enum.ToString(/* … */);
        if (x21 == 0) goto B23;
        UnityEngine.Object.set_name(/* … */);
        _ = UnityEngine.GameObject.transform;
        _ = UnityEngine.Component.transform;
        if (x22 == 0) goto B23;
        UnityEngine.Transform.SetParent(/* … */);
        // cmp w19, #8
        if (ArmCondition.HI) goto B8;
        TailJumpIndirect(x10);
        goto B18;
        goto B18;

    B8:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B10:
        if (w8 == 0) goto B21;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        CP.LogUtility.LogError(/* … */);
        return Result();
        goto B18;

    B18:
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        return Result();

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B23:
        UnresolvedCall();
    }

    public bool CanRemoveSite(MysekaiSiteType siteType)
    {
        if (w1 == 0) goto B3;
        // cmp w1, #3
        if (ArmCondition.HI) goto B4;
        // cmp w8, w1
        if (ArmCondition.NE) goto B4;

    B3:
        return Result();

    B4:
        return Result();
    }

    public void ChangeCurrentSiteOnlyData(MysekaiSiteType siteType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B7;
        if (x20 == 0) goto B7;
        MasterDataManager.GetMasterMysekaiSite(/* … */);
        if (x0 == 0) goto B6;

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public UniTask<ISiteController> ChangeSite(MysekaiSiteType nextType)
    {
        // Async MoveNext: 4012 bytes, 250 blocks, 110 conditional branches.
        // Async call: CP.GameObjectUtility.IsNull<object> x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.MasterDataManager.GetMasterMysekaiSite x1
        // Async call: Sekai.Mysekai.Site.SiteManager.GetSite x2
        // Async call: Sekai.Mysekai.Site.SiteManager.OnCompleteChangedSite x1
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x1
        // Generated implementations: 2, 4104 bytes total.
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

    public ISiteController GetCurrentSite()
    {
        TailCall(Sekai.Mysekai.Site.SiteManager.GetSite);
    }

    public int GetCurrentSiteId()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Mysekai.Site.SiteManager.GetSite(/* … */);
        if (x0 == 0) goto B9;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B11;

    B8:
        TailCall(Sekai.Mysekai.MysekaiSiteModel.get_SiteId);

    B9:
        return Result();

    B10:
        CallIndirect(x8);
        if (x0 != 0) goto B8;

    B11:
        UnresolvedCall();
    }

    public GridData[] GetGridDataAll(int siteId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Mysekai.Site.SiteManager.GetSite(/* … */);
        if (x0 == 0) goto B8;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        TailJumpIndirect(x2);

    B8:
        return Result();

    B9:
        TailJumpIndirect(x2);
    }

    public IReadOnlyList<Camera> GetMysekaiHousingCompetitionCamera(MysekaiSiteType siteType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Mysekai.Site.SiteManager.GetSite(/* … */);
        if (x0 == 0) goto B9;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B11;

    B8:

    B9:
        return Result();

    B10:
        CallIndirect(x8);
        if (x0 != 0) goto B8;

    B11:
        UnresolvedCall();
    }

    private MysekaiSiteType GetRequiredFloorType(MysekaiSiteType playerLocation)
    {
        // cmp w1, #8
        if (ArmCondition.HI) goto B3;
        TailJumpIndirect(x10);
        return Result();

    B3:
        return Result();
        return Result();
    }

    public ISiteController GetSite(MysekaiSiteType type)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B26;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B8:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B23;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B17;

    B16:

    B17:
        CallIndirect(x8);
        if (x0 == 0) goto B24;
        _ = Mysekai.MysekaiSiteModel.SiteType;
        // cmp w0, w19
        if (ArmCondition.NE) goto B4;
        goto B21;

    B20:

    B21:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B22:
        return Result();

    B23:
        UnresolvedCall();
        goto B25;

    B24:
        UnresolvedCall();

    B25:

    B26:
        UnresolvedCall();
        goto B31;
        goto B31;
        goto B31;
        goto B31;
        goto B31;

    B31:
        // cmp w1, #1
        if (ArmCondition.NE) goto B35;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B34;
        goto B22;

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public ISiteController GetSite(int siteId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B26;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B8:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B23;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B17;

    B16:

    B17:
        CallIndirect(x8);
        if (x0 == 0) goto B24;
        _ = Mysekai.MysekaiSiteModel.SiteId;
        // cmp w0, w19
        if (ArmCondition.NE) goto B4;
        goto B21;

    B20:

    B21:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B22:
        return Result();

    B23:
        UnresolvedCall();
        goto B25;

    B24:
        UnresolvedCall();

    B25:

    B26:
        UnresolvedCall();
        goto B31;
        goto B31;
        goto B31;
        goto B31;
        goto B31;

    B31:
        // cmp w1, #1
        if (ArmCondition.NE) goto B35;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B34;
        goto B22;

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public IEnumerable<ISiteController> GetSiteControllerAll()
    {
        return Result();
    }

    public void HideOtherSite(MysekaiSiteType siteType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B32;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B6;

    B4:
        UnresolvedCall();

    B5:
        CallIndirect(x8);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B27;
        if ((w9 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B10:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B29;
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
        if (x0 == 0) goto B30;
        _ = Mysekai.MysekaiSiteModel.SiteType;
        // cmp w0, w19
        if (ArmCondition.EQ) goto B6;
        if (x9 == 0) goto B4;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B23;
        goto B4;

    B26:
        goto B5;

    B27:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B28:
        return;

    B29:
        UnresolvedCall();
        goto B31;

    B30:
        UnresolvedCall();

    B31:

    B32:
        UnresolvedCall();
        goto B38;
        goto B38;
        goto B38;
        goto B38;
        goto B38;
        goto B38;

    B38:
        // cmp w1, #1
        if (ArmCondition.NE) goto B41;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B28;
        UnresolvedCall();

    B41:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public UniTask Initialize(Func<UniTask> onLoadEnvironment)
    {
        // Async MoveNext: 2000 bytes, 120 blocks, 54 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.MasterDataManager.GetMasterMysekaiSite x1
        // Async call: Sekai.Mysekai.Site.SiteManager.SetupEnvironment x1
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x1
        // Generated implementations: 2, 2012 bytes total.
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

    public bool IsDeliverySite()
    {
        // cmp w8, #3
        return Result();
    }

    private bool IsFloorSite(MysekaiSiteType siteType)
    {
        // cmp w8, #3
        return Result();
    }

    public bool IsInHarvestSite()
    {
        // cmp w8, #4
        return Result();
    }

    private UniTask LoadHousingSits()
    {
        // Async MoveNext: 2208 bytes, 140 blocks, 56 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x4
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.Mysekai.FixtureManager.GetAllFixture x1
        // Async call: Sekai.Mysekai.FixtureSiteLayoutedManager.SyncByUserData x1
        // Async call: Sekai.Mysekai.MysekaiFenceDrawManager.RefreshFenceMatrix x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_AssetBundleName x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteId x2
        // Async call: Sekai.Mysekai.Site.SiteManager.GetSite x1
        // Async call: Sekai.Mysekai.SiteEnvironmentManager.CreateEnvironmentAsync x1
        // Async call: Sekai.Mysekai.SiteEnvironmentUtility.GetSiteEnvironment x1
        // Async call: System.String.Format x1
        // Generated implementations: 2, 2220 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnCompleteChangedSite()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.Event.OnCompleteChangedSiteEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B4:
        UnresolvedCall();
    }

    public UniTask RemoveSite(MysekaiSiteType siteType)
    {
        // Async MoveNext: 1668 bytes, 104 blocks, 44 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.Mysekai.Site.SiteManager.GetSite x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove x1
        // Async call: System.String.Format x1
        // Async call: System.Threading.CancellationToken.get_None x1
        // Generated implementations: 2, 1680 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static void SetCurrentFloorAppearanceId(MysekaiSiteModel siteModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
        _ = Mysekai.MysekaiSiteModel.SiteId;
        if (w8 == 0) goto B7;
        Mysekai.SiteLayoutUtility.GetUserMysekaiSiteHousingLayout(/* … */);
        if (x0 == 0) goto B8;

    B5:
        ApiData.UserMysekaiSiteHousingLayout.GetFloorAppearanceData(/* … */);
        if (x0 == 0) goto B10;
        TailCall(Sekai.Mysekai.MysekaiSiteModel.SetSurfaceAppearanceFloorId);

    B7:
        UnresolvedCall();
        Mysekai.SiteLayoutUtility.GetUserMysekaiSiteHousingLayout(/* … */);
        if (x0 != 0) goto B5;

    B8:
        _ = Mysekai.MysekaiSiteModel.SiteType;
        // cmp w0, #1
        if (ArmCondition.NE) goto B10;
        _ = ClientConfig.Mysekai.MyRoomDefaultFloorAppearanceId;
        TailCall(Sekai.Mysekai.MysekaiSiteModel.SetSurfaceAppearanceFloorId);

    B10:
        TailCall(Sekai.Mysekai.Site.SiteManager.SetFloorAppearanceIdFromFirstFloor);

    B11:
        UnresolvedCall();
    }

    private void SetCurrentSiteCategory()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B7;
        if (x20 == 0) goto B7;
        MasterDataManager.GetMasterMysekaiSite(/* … */);
        if (x0 == 0) goto B6;

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private static void SetCurrentWallAppearanceId(MysekaiSiteModel siteModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
        _ = Mysekai.MysekaiSiteModel.SiteId;
        if (w8 == 0) goto B7;
        Mysekai.SiteLayoutUtility.GetUserMysekaiSiteHousingLayout(/* … */);
        if (x0 == 0) goto B8;

    B5:
        ApiData.UserMysekaiSiteHousingLayout.GetWallAppearanceData(/* … */);
        if (x0 == 0) goto B10;
        TailCall(Sekai.Mysekai.MysekaiSiteModel.SetSurfaceAppearanceWallId);

    B7:
        UnresolvedCall();
        Mysekai.SiteLayoutUtility.GetUserMysekaiSiteHousingLayout(/* … */);
        if (x0 != 0) goto B5;

    B8:
        _ = Mysekai.MysekaiSiteModel.SiteType;
        // cmp w0, #1
        if (ArmCondition.NE) goto B10;
        _ = ClientConfig.Mysekai.MyRoomDefaultWallAppearanceId;
        TailCall(Sekai.Mysekai.MysekaiSiteModel.SetSurfaceAppearanceWallId);

    B10:
        TailCall(Sekai.Mysekai.Site.SiteManager.SetWallAppearanceIdFromFirstFloor);

    B11:
        UnresolvedCall();
    }

    private static void SetDefaultFloorAppearanceId(MysekaiSiteModel siteModel)
    {
        _ = ClientConfig.Mysekai.MyRoomDefaultFloorAppearanceId;
        if (x19 == 0) goto B2;
        TailCall(Sekai.Mysekai.MysekaiSiteModel.SetSurfaceAppearanceFloorId);

    B2:
        UnresolvedCall();
    }

    private static void SetDefaultWallAppearanceId(MysekaiSiteModel siteModel)
    {
        _ = ClientConfig.Mysekai.MyRoomDefaultWallAppearanceId;
        if (x19 == 0) goto B2;
        TailCall(Sekai.Mysekai.MysekaiSiteModel.SetSurfaceAppearanceWallId);

    B2:
        UnresolvedCall();
    }

    private static void SetFloorAppearanceIdFromFirstFloor(MysekaiSiteModel siteModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B16;
        Mysekai.Site.SiteManager.GetSite(/* … */);
        if (x0 == 0) goto B14;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B11;
        goto B16;

    B10:
        CallIndirect(x8);
        if (x0 == 0) goto B16;

    B11:
        _ = Mysekai.MysekaiSiteModel.SurfaceAppearanceFloorData;
        if (x0 == 0) goto B14;
        if (x19 == 0) goto B16;
        TailCall(Sekai.Mysekai.MysekaiSiteModel.SetSurfaceAppearanceFloorId);

    B14:
        _ = ClientConfig.Mysekai.MyRoomDefaultFloorAppearanceId;
        if (x19 == 0) goto B16;
        TailCall(Sekai.Mysekai.MysekaiSiteModel.SetSurfaceAppearanceFloorId);

    B16:
        UnresolvedCall();
    }

    private static void SetWallAppearanceIdFromFirstFloor(MysekaiSiteModel siteModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B16;
        Mysekai.Site.SiteManager.GetSite(/* … */);
        if (x0 == 0) goto B14;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B11;
        goto B16;

    B10:
        CallIndirect(x8);
        if (x0 == 0) goto B16;

    B11:
        _ = Mysekai.MysekaiSiteModel.SurfaceAppearanceWallData;
        if (x0 == 0) goto B14;
        if (x19 == 0) goto B16;
        TailCall(Sekai.Mysekai.MysekaiSiteModel.SetSurfaceAppearanceWallId);

    B14:
        _ = ClientConfig.Mysekai.MyRoomDefaultWallAppearanceId;
        if (x19 == 0) goto B16;
        TailCall(Sekai.Mysekai.MysekaiSiteModel.SetSurfaceAppearanceWallId);

    B16:
        UnresolvedCall();
    }

    private void SetupEnvironment()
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
        UnityEngine.Component.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B13;

    B4:
        if (x8 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B6:
        if (w8 == 0) goto B19;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        CP.LogUtility.LogError(/* … */);
        return;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B4;

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        if (x8 == 0) goto B20;
        if (x20 == 0) goto B20;
        Mysekai.SiteEnvironmentManager.Setup(/* … */);
        return;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B19:
        UnresolvedCall();
        goto B7;

    B20:
        UnresolvedCall();
    }

    public static UniTask SetupRoom(ISiteController nextSite)
    {
        // Async MoveNext: 1356 bytes, 79 blocks, 35 conditional branches.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static UniTask SetupRoom(MysekaiSiteView nextSiteView, MysekaiSiteModel nextSiteModel)
    {
        // Async MoveNext: 1444 bytes, 106 blocks, 41 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiSiteModel.ResetSurfaceAppearanceFloorData x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.ResetSurfaceAppearanceWallData x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteId x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteType x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SurfaceAppearanceFloorData x2
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SurfaceAppearanceWallData x2
        // Async call: Sekai.Mysekai.MysekaiSiteView.SetupRoom x1
        // Async call: Sekai.Mysekai.MysekaiSiteView.ShowDoor x1
        // Async call: Sekai.Mysekai.MysekaiUtility.GetMysekaiSiteUnlockedLevel x1
        // Async call: Sekai.Mysekai.Site.SiteManager.SetCurrentFloorAppearanceId x1
        // Async call: Sekai.Mysekai.Site.SiteManager.SetCurrentWallAppearanceId x1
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

    private UniTask UpdateLoadedFloor(MysekaiSiteType newSiteType)
    {
        // Async MoveNext: 1280 bytes, 74 blocks, 37 conditional branches.
        // Generated implementations: 2, 1292 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public MysekaiSiteCategory get_CurrentSiteCategory()
    {
        return Result();
    }

    public MysekaiSiteType get_CurrentSiteType()
    {
        return Result();
    }

    public static SiteManager get_Instance()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;
        goto B11;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B11;

    B6:
        UnityEngine.GameObject.Find(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B12;
        if (x19 == 0) goto B13;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();

    B11:

    B12:
        return Result();

    B13:
        UnresolvedCall();
    }

    public static bool get_IsExistInstance()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        return Result();
    }

    public MysekaiSiteType get_PrevSiteType()
    {
        return Result();
    }

    private void set_CurrentSiteCategory(MysekaiSiteCategory value)
    {
        return;
    }

    private void set_CurrentSiteType(MysekaiSiteType value)
    {
        return;
    }

    private void set_PrevSiteType(MysekaiSiteType value)
    {
        return;
    }

    // Generated implementations without a unique parent method: 4.
}
