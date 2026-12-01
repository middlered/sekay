// Sekai.Mysekai.FixtureSiteLayoutedManager
namespace Sekai.Mysekai;

class FixtureSiteLayoutedManager
{
    public FixtureSiteLayoutedManager()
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
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiSingletonMonoBehaviour<object>..ctor);
    }

    private void AddCanvasSiteLayoutedData(FixtureController fixtureController)
    {
        if (x1 == 0) goto B4;
        if (x8 == 0) goto B4;
        _ = Mysekai.FixtureController.FixtureId;
        if (x8 == 0) goto B5;
        TailCall(Sekai.Mysekai.FixtureSiteLayoutedManager.AddCanvasSiteLayoutedData);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    private void AddCanvasSiteLayoutedData(int fixtureId, int cardId, bool isSpecialTraining)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.FixtureSiteLayoutedManager.GetCanvasSiteLayoutedData(/* … */);
        if (x0 != 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x0 == 0) goto B6;
        UnresolvedCall();

    B5:
        TailJumpIndirect(x2);

    B6:
        UnresolvedCall();
    }

    private void AddCustomFixtureSiteLayoutedData(int customFixtureId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterCustomFixture(/* … */);
        if (x0 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B7;
        TailCall(Sekai.Mysekai.FixtureSiteLayoutedManager.AddFixtureSiteLayoutedData);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void AddCustomPhotoSiteLayoutedData(FixtureController fixtureController)
    {
        if (x1 == 0) goto B4;
        _ = Mysekai.FixtureController.CustomData;
        if (x0 == 0) goto B4;
        _ = Mysekai.FixtureController.CustomData;
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.FixtureSiteLayoutedManager.AddCustomPhotoSiteLayoutedData);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    private void AddCustomPhotoSiteLayoutedData(int photoSeq)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();

    B7:
        Mysekai.FixtureSiteLayoutedManager.GetCustomPhotoSiteLayoutedData(/* … */);
        if (x0 != 0) goto B9;
        UnresolvedCall();
        CallConstructor<Mysekai.CustomPhotoSiteLayoutedData>(/* … */);
        if (x0 == 0) goto B6;
        UnresolvedCall();
        if (x21 == 0) goto B6;

    B9:
        TailJumpIndirect(x2);

    B6:
        UnresolvedCall();
    }

    private void AddCustomProfileCollectionResourceSiteLayoutedData(FixtureController fixtureController)
    {
        if (x1 == 0) goto B4;
        _ = Mysekai.FixtureController.CustomData;
        if (x0 == 0) goto B4;
        _ = Mysekai.FixtureController.CustomData;
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.FixtureSiteLayoutedManager.AddCustomProfileCollectionResourceSiteLayoutedData);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    private void AddCustomProfileCollectionResourceSiteLayoutedData(int resourceId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.FixtureSiteLayoutedManager.GetCustomProfileCollectionResourceSiteLayoutedData(/* … */);
        if (x0 != 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x0 == 0) goto B6;
        UnresolvedCall();

    B5:
        TailJumpIndirect(x2);

    B6:
        UnresolvedCall();
    }

    private void AddFixtureSiteLayoutedData(int fixtureId, int textureId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.FixtureSiteLayoutedManager.GetFixtureSiteLayoutedData(/* … */);
        if (x0 != 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x0 == 0) goto B6;
        UnresolvedCall();

    B5:
        TailJumpIndirect(x2);

    B6:
        UnresolvedCall();
    }

    public void AddFixtureSiteLayoutedData(FixtureController fixtureController)
    {
        if (x1 == 0) goto B2;
        _ = Mysekai.FixtureController.FixtureId;
        _ = Mysekai.FixtureController.ColorId;
        TailCall(Sekai.Mysekai.FixtureSiteLayoutedManager.AddFixtureSiteLayoutedData);

    B2:
        return;
    }

    private void AddGrowingPlantSiteLayoutedData(int fixtureId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.FixtureSiteLayoutedManager.AddFixtureSiteLayoutedData);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void AddSiteLayoutedData(FixtureController fixtureController)
    {
        if (x1 == 0) goto B15;
        _ = Mysekai.FixtureController.FixtureType;
        // cmp w0, #7
        if (ArmCondition.NE) goto B7;
        if (x8 == 0) goto B5;
        _ = Mysekai.FixtureController.FixtureId;
        if (x8 == 0) goto B15;
        Mysekai.FixtureSiteLayoutedManager.AddCanvasSiteLayoutedData(/* … */);

    B5:
        _ = Mysekai.FixtureController.FixtureType;
        // cmp w0, #1
        if (ArmCondition.EQ) goto B8;
        goto B14;

    B7:
        _ = Mysekai.FixtureController.FixtureId;
        _ = Mysekai.FixtureController.ColorId;
        Mysekai.FixtureSiteLayoutedManager.AddFixtureSiteLayoutedData(/* … */);
        _ = Mysekai.FixtureController.FixtureType;
        // cmp w0, #1
        if (ArmCondition.NE) goto B14;

    B8:
        _ = Mysekai.FixtureController.CustomData;
        if (x0 == 0) goto B11;
        _ = Mysekai.FixtureController.CustomData;
        if (x0 == 0) goto B15;
        Mysekai.FixtureSiteLayoutedManager.AddCustomProfileCollectionResourceSiteLayoutedData(/* … */);

    B11:
        _ = Mysekai.FixtureController.CustomData;
        if (x0 == 0) goto B14;
        _ = Mysekai.FixtureController.CustomData;
        if (x0 == 0) goto B15;
        TailCall(Sekai.Mysekai.FixtureSiteLayoutedManager.AddCustomPhotoSiteLayoutedData);

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    public void Clear()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B23;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        if (x20 == 0) goto B23;
        UnresolvedCall();
        if (w0 == 0) goto B11;
        // cmp w2, #1
        if (ArmCondition.LT) goto B12;
        System.Array.Clear(/* … */);
        goto B12;

    B11:

    B12:
        if (x20 == 0) goto B23;
        UnresolvedCall();
        if (w0 == 0) goto B16;
        // cmp w2, #1
        if (ArmCondition.LT) goto B17;
        System.Array.Clear(/* … */);
        goto B17;

    B16:

    B17:
        if (x19 == 0) goto B23;
        UnresolvedCall();
        if (w0 == 0) goto B21;
        // cmp w2, #1
        if (ArmCondition.LT) goto B22;
        TailCall(System.Array.Clear);

    B21:

    B22:
        return;

    B23:
        UnresolvedCall();
    }

    public int GetCanvasPlaceableCount(int fixtureId, int cardId, bool isSpecialTraining)
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        Mysekai.FixtureSiteLayoutedManager.GetCanvasSiteLayoutedData(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        UserDataManager.GetUserMysekaiCanvas(/* … */);
        if (x0 == 0) goto B5;

    B5:
        if (x22 == 0) goto B7;

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public int GetCanvasPlacedCount(int fixtureId, int cardId, bool isSpecialTraining)
    {
        Mysekai.FixtureSiteLayoutedManager.GetCanvasSiteLayoutedData(/* … */);
        if (x0 == 0) goto B2;

    B2:
        return Result();
    }

    private CanvasSiteLayoutedData GetCanvasSiteLayoutedData(int fixtureId, int cardId, bool isSpecialTraining)
    {
        // Generated implementations: 1, 76 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    private CustomPhotoSiteLayoutedData GetCustomPhotoSiteLayoutedData(int photoSeq)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public int GetCustomProfileCollectionResourcePlaceableCount(int resourceId)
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
        if (x21 == 0) goto B10;
        Mysekai.FixtureSiteLayoutedManager.GetCustomProfileCollectionResourceSiteLayoutedData(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B8;
        if (x19 == 0) goto B7;

    B6:

    B7:
        return Result();

    B8:
        if (x19 != 0) goto B6;
        goto B7;

    B10:
        UnresolvedCall();
    }

    public int GetCustomProfileCollectionResourcePlacedCount(int resourceId)
    {
        Mysekai.FixtureSiteLayoutedManager.GetCustomProfileCollectionResourceSiteLayoutedData(/* … */);
        if (x0 == 0) goto B2;

    B2:
        return Result();
    }

    private CustomProfileCollectionResourceSiteLayoutedData GetCustomProfileCollectionResourceSiteLayoutedData(int resourceId)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public int GetFixturePlaceableCount(int fixtureId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        Mysekai.FixtureSiteLayoutedManager.GetFixtureSiteLayoutedData(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        UserDataManager.GetUserMysekaiFixture(/* … */);
        if (x0 == 0) goto B5;

    B5:
        if (x20 == 0) goto B7;

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public int GetFixturePlaceableCount(int fixtureId, int fixtureColorId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        Mysekai.FixtureSiteLayoutedManager.GetFixtureSiteLayoutedData(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        UserDataManager.GetUserMysekaiFixture(/* … */);
        if (x0 == 0) goto B5;

    B5:
        if (x21 == 0) goto B7;

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public int GetFixturePlacedCount(int fixtureId, int fixtureColorId)
    {
        Mysekai.FixtureSiteLayoutedManager.GetFixtureSiteLayoutedData(/* … */);
        if (x0 == 0) goto B2;

    B2:
        return Result();
    }

    private FixtureSiteLayoutedData GetFixtureSiteLayoutedData(int fixtureId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    private FixtureSiteLayoutedData GetFixtureSiteLayoutedData(int fixtureId, int fixtureColorId)
    {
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
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public int GetLayoutedCount()
    {
        // Generated implementations: 1, 24 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Concat<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B5;
        if (x20 != 0) goto B9;
        goto B6;

    B5:
        UnresolvedCall();
        if (x20 != 0) goto B9;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        TailCall(System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType>);
    }

    public IEnumerable<SiteLayoutedDataBase> GetLayoutedDataList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.Concat<__Il2CppFullySharedGenericType>);
    }

    public override bool IsDontDestroy()
    {
        return Result();
    }

    public bool IsPlaceableCustomPhoto(int photoSeq)
    {
        Mysekai.FixtureSiteLayoutedManager.GetCustomPhotoSiteLayoutedData(/* … */);
        // cmp x0, #0
        return Result();
    }

    public bool IsPlaceableCustomProfileCollectionResource(int resourceId)
    {
        Mysekai.FixtureSiteLayoutedManager.GetCustomProfileCollectionResourcePlaceableCount(/* … */);
        // cmp w0, #0
        return Result();
    }

    private void RemoveCanvasSiteLayoutedData(FixtureController fixtureController)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B7;
        if (x8 == 0) goto B7;
        _ = Mysekai.FixtureController.FixtureId;
        if (x8 == 0) goto B10;
        Mysekai.FixtureSiteLayoutedManager.GetCanvasSiteLayoutedData(/* … */);
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        // cmp w8, #0
        if (ArmCondition.LE) goto B8;

    B7:
        return;

    B8:
        if (x0 == 0) goto B10;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove);

    B10:
        UnresolvedCall();
    }

    private void RemoveCustomPhotoSiteLayoutedData(FixtureController fixtureController)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B7;
        _ = Mysekai.FixtureController.CustomData;
        if (x0 == 0) goto B7;
        _ = Mysekai.FixtureController.CustomData;
        if (x0 == 0) goto B10;
        Mysekai.FixtureSiteLayoutedManager.GetCustomPhotoSiteLayoutedData(/* … */);
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        // cmp w8, #0
        if (ArmCondition.LE) goto B8;

    B7:
        return;

    B8:
        if (x0 == 0) goto B10;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove);

    B10:
        UnresolvedCall();
    }

    private void RemoveCustomProfileCollectionResourceSiteLayoutedData(FixtureController fixtureController)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B7;
        _ = Mysekai.FixtureController.CustomData;
        if (x0 == 0) goto B7;
        _ = Mysekai.FixtureController.CustomData;
        if (x0 == 0) goto B10;
        Mysekai.FixtureSiteLayoutedManager.GetCustomProfileCollectionResourceSiteLayoutedData(/* … */);
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        // cmp w8, #0
        if (ArmCondition.LE) goto B8;

    B7:
        return;

    B8:
        if (x0 == 0) goto B10;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove);

    B10:
        UnresolvedCall();
    }

    private void RemoveFixtureSiteLayoutedData(FixtureController fixtureController)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B5;
        _ = Mysekai.FixtureController.FixtureId;
        _ = Mysekai.FixtureController.ColorId;
        Mysekai.FixtureSiteLayoutedManager.GetFixtureSiteLayoutedData(/* … */);
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        // cmp w8, #0
        if (ArmCondition.LE) goto B6;

    B5:
        return;

    B6:
        if (x0 == 0) goto B8;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove);

    B8:
        UnresolvedCall();
    }

    public void RemoveSiteLayoutedData(FixtureController fixtureController)
    {
        if (x1 == 0) goto B5;
        _ = Mysekai.FixtureController.FixtureType;
        // cmp w0, #7
        if (ArmCondition.NE) goto B3;
        Mysekai.FixtureSiteLayoutedManager.RemoveCanvasSiteLayoutedData(/* … */);
        goto B4;

    B3:
        Mysekai.FixtureSiteLayoutedManager.RemoveFixtureSiteLayoutedData(/* … */);

    B4:
        Mysekai.FixtureSiteLayoutedManager.RemoveCustomProfileCollectionResourceSiteLayoutedData(/* … */);
        TailCall(Sekai.Mysekai.FixtureSiteLayoutedManager.RemoveCustomPhotoSiteLayoutedData);

    B5:
        UnresolvedCall();
    }

    public void SyncByUserData()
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.FixtureSiteLayoutedManager.Clear(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B430;
        if (x9 == 0) goto B430;
        // cmp w8, #1
        if (ArmCondition.LT) goto B429;

    B6:
        if (x8 == 0) goto B430;
        if (x0 == 0) goto B430;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B9:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B345;
        if ((w9 & (1UL << 0)) != 0) goto B434;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B434:
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B352;
        if (x0 == 0) goto B353;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B19;

    B18:
        CallIndirect(x9);

    B19:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B42;
        if ((w9 & (1UL << 0)) != 0) goto B435;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B435:
        if ((w9 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B35;
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();

    B28:
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B30:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x26 == 0) goto B34;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x26 != 0) goto B18;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x0 == 0) goto B34;
        UnresolvedCall();
        goto B18;

    B34:
        UnresolvedCall();
        goto B431;

    B35:
        UnresolvedCall();
        goto B431;
        goto B40;
        goto B40;
        goto B40;
        goto B40;

    B40:
        // cmp w22, #1
        if (ArmCondition.NE) goto B382;
        UnresolvedCall();
        UnresolvedCall();

    B42:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x0 != 0) goto B350;
        if (x0 == 0) goto B354;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B46;

    B45:
        CallIndirect(x9);

    B46:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B61;
        if ((w9 & (1UL << 0)) != 0) goto B436;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B51;
        goto B52;

    B436:
        if ((w9 & (1UL << 0)) != 0) goto B52;

    B51:
        UnresolvedCall();

    B52:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B283;
        if ((w8 & (1UL << 0)) != 0) goto B55;
        UnresolvedCall();
        UnresolvedCall();

    B55:
        if ((w8 & (1UL << 0)) != 0) goto B57;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B57:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x26 == 0) goto B281;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x26 != 0) goto B45;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x0 == 0) goto B281;
        UnresolvedCall();
        goto B45;

    B61:

    B62:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x0 != 0) goto B351;
        // cmp w25, #0xb
        if (ArmCondition.EQ) goto B65;
        if (w25 != 0) goto B458;

    B65:
        if (x0 == 0) goto B355;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B68;

    B67:
        CallIndirect(x9);

    B68:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B98;
        if ((w9 & (1UL << 0)) != 0) goto B439;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B73;
        goto B74;

    B439:
        if ((w9 & (1UL << 0)) != 0) goto B74;

    B73:
        UnresolvedCall();

    B74:
        UnresolvedCall();
        UnresolvedCall();
        if (x25 == 0) goto B284;
        if ((w8 & (1UL << 0)) != 0) goto B77;
        UnresolvedCall();

    B77:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B274;
        MasterDataManager.GetMasterCustomFixture(/* … */);
        if (x0 == 0) goto B90;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B274;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B90;
        if ((w8 & (1UL << 0)) != 0) goto B83;
        UnresolvedCall();
        UnresolvedCall();

    B83:
        if ((w8 & (1UL << 0)) != 0) goto B85;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B85:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x26 == 0) goto B274;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x26 != 0) goto B89;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x0 == 0) goto B274;
        UnresolvedCall();

    B89:
        CallIndirect(x9);

    B90:
        if ((w8 & (1UL << 0)) != 0) goto B92;
        UnresolvedCall();
        UnresolvedCall();

    B92:
        if ((w8 & (1UL << 0)) != 0) goto B94;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B94:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x26 == 0) goto B282;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x26 != 0) goto B67;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x0 == 0) goto B282;
        UnresolvedCall();
        goto B67;

    B98:

    B99:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x0 != 0) goto B356;
        // cmp w25, #0xe
        if (ArmCondition.EQ) goto B102;
        if (w25 != 0) goto B458;

    B102:
        if (x0 == 0) goto B357;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B105;

    B104:
        CallIndirect(x9);

    B105:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B126;
        if ((w9 & (1UL << 0)) != 0) goto B442;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B110;
        goto B111;

    B442:
        if ((w9 & (1UL << 0)) != 0) goto B111;

    B110:
        UnresolvedCall();

    B111:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B285;
        if ((w8 & (1UL << 0)) != 0) goto B114;
        UnresolvedCall();

    B114:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B275;
        MasterDataManager.GetMasterCustomFixture(/* … */);
        if (x0 == 0) goto B105;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B275;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B105;
        if ((w8 & (1UL << 0)) != 0) goto B120;
        UnresolvedCall();
        UnresolvedCall();

    B120:
        if ((w8 & (1UL << 0)) != 0) goto B122;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B122:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x26 == 0) goto B275;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x26 != 0) goto B104;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x0 == 0) goto B275;
        UnresolvedCall();
        goto B104;

    B126:

    B127:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x0 != 0) goto B358;
        // cmp w25, #0x11
        if (ArmCondition.EQ) goto B130;
        if (w25 != 0) goto B458;

    B130:
        if (x0 == 0) goto B359;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B133;

    B132:
        CallIndirect(x9);

    B133:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B154;
        if ((w9 & (1UL << 0)) != 0) goto B445;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B138;
        goto B139;

    B445:
        if ((w9 & (1UL << 0)) != 0) goto B139;

    B138:
        UnresolvedCall();

    B139:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B286;
        if ((w8 & (1UL << 0)) != 0) goto B142;
        UnresolvedCall();

    B142:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B276;
        MasterDataManager.GetMasterCustomFixture(/* … */);
        if (x0 == 0) goto B133;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B276;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B133;
        if ((w8 & (1UL << 0)) != 0) goto B148;
        UnresolvedCall();
        UnresolvedCall();

    B148:
        if ((w8 & (1UL << 0)) != 0) goto B150;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B150:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x26 == 0) goto B276;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x26 != 0) goto B132;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x0 == 0) goto B276;
        UnresolvedCall();
        goto B132;

    B154:

    B155:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x0 != 0) goto B360;
        // cmp w25, #0x14
        if (ArmCondition.EQ) goto B158;
        if (w25 != 0) goto B458;

    B158:
        if (x0 == 0) goto B362;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B161;

    B160:
        CallIndirect(x9);

    B161:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B182;
        if ((w9 & (1UL << 0)) != 0) goto B448;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B166;
        goto B167;

    B448:
        if ((w9 & (1UL << 0)) != 0) goto B167;

    B166:
        UnresolvedCall();

    B167:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B287;
        if ((w8 & (1UL << 0)) != 0) goto B170;
        UnresolvedCall();

    B170:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B277;
        MasterDataManager.GetMasterCustomFixture(/* … */);
        if (x0 == 0) goto B161;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B277;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B161;
        if ((w8 & (1UL << 0)) != 0) goto B176;
        UnresolvedCall();
        UnresolvedCall();

    B176:
        if ((w8 & (1UL << 0)) != 0) goto B178;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B178:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x26 == 0) goto B277;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x26 != 0) goto B160;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x0 == 0) goto B277;
        UnresolvedCall();
        goto B160;

    B182:

    B183:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x0 != 0) goto B361;
        // cmp w25, #0x17
        if (ArmCondition.EQ) goto B186;
        if (w25 != 0) goto B458;

    B186:
        if (x0 == 0) goto B364;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B189;

    B188:
        CallIndirect(x9);

    B189:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B210;
        if ((w9 & (1UL << 0)) != 0) goto B451;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B194;
        goto B195;

    B451:
        if ((w9 & (1UL << 0)) != 0) goto B195;

    B194:
        UnresolvedCall();

    B195:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B288;
        if ((w8 & (1UL << 0)) != 0) goto B198;
        UnresolvedCall();

    B198:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B278;
        MasterDataManager.GetMasterCustomFixture(/* … */);
        if (x0 == 0) goto B189;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B278;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B189;
        if ((w8 & (1UL << 0)) != 0) goto B204;
        UnresolvedCall();
        UnresolvedCall();

    B204:
        if ((w8 & (1UL << 0)) != 0) goto B206;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B206:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x26 == 0) goto B278;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x26 != 0) goto B188;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x0 == 0) goto B278;
        UnresolvedCall();
        goto B188;

    B210:

    B211:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x0 != 0) goto B363;
        // cmp w25, #0x1a
        if (ArmCondition.EQ) goto B214;
        if (w25 != 0) goto B458;

    B214:
        if (x0 == 0) goto B365;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B217;

    B216:
        CallIndirect(x9);

    B217:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B236;
        if ((w9 & (1UL << 0)) != 0) goto B454;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B222;
        goto B223;

    B454:
        if ((w9 & (1UL << 0)) != 0) goto B223;

    B222:
        UnresolvedCall();

    B223:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B289;
        if ((w8 & (1UL << 0)) != 0) goto B226;
        UnresolvedCall();

    B226:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B280;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B217;
        if ((w8 & (1UL << 0)) != 0) goto B230;
        UnresolvedCall();
        UnresolvedCall();

    B230:
        if ((w8 & (1UL << 0)) != 0) goto B232;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B232:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x26 == 0) goto B280;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x26 != 0) goto B216;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x0 == 0) goto B280;
        UnresolvedCall();
        goto B216;

    B236:

    B237:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x0 != 0) goto B366;
        // cmp w25, #0x1d
        if (ArmCondition.EQ) goto B240;
        if (w25 != 0) goto B458;

    B240:
        if (x0 == 0) goto B367;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B243;

    B242:
        CallIndirect(x9);

    B243:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B339;
        if ((w9 & (1UL << 0)) != 0) goto B457;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B248;
        goto B249;

    B457:
        if ((w9 & (1UL << 0)) != 0) goto B249;

    B248:
        UnresolvedCall();

    B249:
        UnresolvedCall();
        UnresolvedCall();
        if (x25 == 0) goto B290;
        if ((w8 & (1UL << 0)) != 0) goto B252;
        UnresolvedCall();

    B252:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B279;
        MasterDataManager.GetMasterCustomFixture(/* … */);
        if (x0 == 0) goto B265;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B279;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B265;
        if ((w8 & (1UL << 0)) != 0) goto B258;
        UnresolvedCall();
        UnresolvedCall();

    B258:
        if ((w8 & (1UL << 0)) != 0) goto B260;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B260:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x26 == 0) goto B279;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x26 != 0) goto B264;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x0 == 0) goto B279;
        UnresolvedCall();

    B264:
        CallIndirect(x9);

    B265:
        if ((w8 & (1UL << 0)) != 0) goto B267;
        UnresolvedCall();
        UnresolvedCall();

    B267:
        if ((w8 & (1UL << 0)) != 0) goto B269;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B269:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x26 == 0) goto B273;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x26 != 0) goto B242;
        UnresolvedCall();
        CallConstructor<Mysekai.CustomPhotoSiteLayoutedData>(/* … */);
        if (x0 == 0) goto B273;
        UnresolvedCall();
        if (x26 != 0) goto B242;

    B273:
        UnresolvedCall();
        goto B431;

    B274:
        UnresolvedCall();
        goto B431;

    B275:
        UnresolvedCall();
        goto B431;

    B276:
        UnresolvedCall();
        goto B431;

    B277:
        UnresolvedCall();
        goto B431;

    B278:
        UnresolvedCall();
        goto B431;

    B279:
        UnresolvedCall();
        goto B431;

    B280:
        UnresolvedCall();
        goto B431;

    B281:
        UnresolvedCall();
        goto B431;

    B282:
        UnresolvedCall();
        goto B431;

    B283:
        UnresolvedCall();
        goto B431;

    B284:
        UnresolvedCall();
        goto B431;

    B285:
        UnresolvedCall();
        goto B431;

    B286:
        UnresolvedCall();
        goto B431;

    B287:
        UnresolvedCall();
        goto B431;

    B288:
        UnresolvedCall();
        goto B431;

    B289:
        UnresolvedCall();
        goto B431;

    B290:
        UnresolvedCall();
        goto B431;
        goto B337;
        goto B335;
        goto B337;
        goto B326;
        goto B335;
        goto B328;
        goto B326;
        goto B330;
        goto B328;
        goto B332;
        goto B341;
        goto B330;
        goto B332;
        goto B343;
        goto B341;
        goto B343;
        goto B341;
        goto B343;
        goto B337;
        goto B335;
        goto B337;
        goto B335;
        goto B326;
        goto B328;
        goto B330;
        goto B337;
        goto B332;
        goto B341;
        goto B326;
        goto B343;
        goto B328;
        goto B330;
        goto B332;
        goto B341;
        goto B337;

    B326:
        // cmp w22, #1
        if (ArmCondition.NE) goto B372;
        UnresolvedCall();
        UnresolvedCall();
        goto B211;

    B328:
        // cmp w22, #1
        if (ArmCondition.NE) goto B374;
        UnresolvedCall();
        UnresolvedCall();
        goto B183;

    B330:
        // cmp w22, #1
        if (ArmCondition.NE) goto B376;
        UnresolvedCall();
        UnresolvedCall();
        goto B155;

    B332:
        // cmp w22, #1
        if (ArmCondition.NE) goto B378;
        UnresolvedCall();
        UnresolvedCall();
        goto B127;
        goto B341;

    B335:
        // cmp w22, #1
        if (ArmCondition.NE) goto B370;
        UnresolvedCall();
        UnresolvedCall();
        goto B237;

    B337:
        // cmp w22, #1
        if (ArmCondition.NE) goto B384;
        UnresolvedCall();
        UnresolvedCall();

    B339:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x0 == 0) goto B9;
        goto B368;

    B341:
        // cmp w22, #1
        if (ArmCondition.NE) goto B386;
        UnresolvedCall();
        UnresolvedCall();
        goto B99;

    B343:
        // cmp w22, #1
        if (ArmCondition.NE) goto B380;
        UnresolvedCall();
        UnresolvedCall();
        goto B62;

    B345:

    B458:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x24 != 0) goto B428;

    B347:
        // cmp w8, #0x20
        if (ArmCondition.NE) goto B429;
        // cmp w10, w8
        if (ArmCondition.LT) goto B6;
        goto B429;

    B350:
        UnresolvedCall();
        goto B431;

    B351:
        UnresolvedCall();
        goto B431;

    B352:
        UnresolvedCall();
        goto B431;

    B353:
        UnresolvedCall();
        goto B431;

    B354:
        UnresolvedCall();
        goto B431;

    B355:
        UnresolvedCall();
        goto B431;

    B356:
        UnresolvedCall();
        goto B431;

    B357:
        UnresolvedCall();
        goto B431;

    B358:
        UnresolvedCall();
        goto B431;

    B359:
        UnresolvedCall();
        goto B431;

    B360:
        UnresolvedCall();
        goto B431;

    B361:
        UnresolvedCall();
        goto B431;

    B362:
        UnresolvedCall();
        goto B431;

    B363:
        UnresolvedCall();
        goto B431;

    B364:
        UnresolvedCall();
        goto B431;

    B365:
        UnresolvedCall();
        goto B431;

    B366:
        UnresolvedCall();
        goto B431;

    B367:
        UnresolvedCall();
        goto B431;

    B368:
        UnresolvedCall();
        goto B431;

    B370:
        UnresolvedCall();
        goto B426;

    B372:
        UnresolvedCall();
        goto B426;

    B374:
        UnresolvedCall();
        goto B426;

    B376:
        UnresolvedCall();
        goto B426;

    B378:
        UnresolvedCall();
        goto B426;

    B380:
        UnresolvedCall();
        goto B426;

    B382:
        UnresolvedCall();
        goto B426;

    B384:
        UnresolvedCall();
        goto B426;

    B386:
        UnresolvedCall();
        goto B426;
        goto B425;
        goto B425;
        goto B425;
        goto B425;
        goto B425;
        goto B425;
        goto B425;
        goto B425;
        goto B425;
        goto B425;
        goto B425;
        goto B425;
        goto B425;
        goto B425;
        goto B425;
        goto B425;
        goto B425;
        goto B425;
        goto B425;
        goto B425;
        goto B425;
        goto B425;
        goto B425;
        goto B425;
        goto B425;
        goto B425;
        goto B425;
        goto B425;
        goto B425;
        goto B425;
        goto B425;
        goto B425;
        goto B425;
        goto B425;
        goto B425;
        goto B425;
        goto B425;
        goto B425;

    B425:

    B426:
        // cmp w22, #1
        if (ArmCondition.NE) goto B432;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x24 == 0) goto B347;

    B428:
        UnresolvedCall();

    B429:
        return;

    B430:
        UnresolvedCall();

    B431:
        UnresolvedCall();

    B432:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 2.
}
