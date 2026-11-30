// Sekai.Mysekai.SiteLayoutLoader
namespace Sekai.Mysekai;

class SiteLayoutLoader
{
    static SiteLayoutLoader()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        TailCall(Unresolved);
    }

    private static void AddDummyPutDataIfNeeded(UserMysekaiFixtureLayout fixtureData, MysekaiLayoutType layoutType, MysekaiSiteModel model)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B18;
        if (w8 == 0) goto B6;
        Mysekai.MysekaiFixtureUtility.IsGateFixture(/* … */);
        if (w0 != 0) goto B7;
        goto B17;

    B6:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsGateFixture(/* … */);
        if (w0 == 0) goto B17;

    B7:
        if (w8 == 0) goto B16;
        if (w8 == 0) goto B17;

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B18;
        ApiData.UserMysekaiFixturePosition.ToGridPosition(/* … */);
        if (x22 == 0) goto B18;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        Mysekai.MysekaiFixtureUtility.RotationToDirection(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.FixtureLayoutData>(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiUniqueID>(/* … */);
        if (x20 == 0) goto B18;
        TailCall(Sekai.Mysekai.MysekaiSiteModel.AddTileData);

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    private static UniTask LoadLayoutData(MysekaiSiteView view, MysekaiSiteModel model, IEnumerable<UserMysekaiSiteHousingLayoutData> targetLayoutList)
    {
        // Async MoveNext: 2796 bytes, 177 blocks, 71 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Sekai.Mysekai.FixtureManager.UpdateCutsceneAreaWithinGridAll x1
        // Async call: Sekai.Mysekai.FixtureManager.UpdateMotionAreaOverlapState x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.ClearAllTileData x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteId x2
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteType x2
        // Async call: Sekai.Mysekai.MysekaiSiteView.RemoveFixtureAll x1
        // Async call: Sekai.Mysekai.MysekaiSiteView.ShowFixtureAll x1
        // Async call: Sekai.Mysekai.SiteLayoutUtility.UpdateConnectFence x1
        // Async call: Sekai.Mysekai.SiteLayoutUtility.UpdateConnectRoad x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType> x2
        // Generated implementations: 2, 2808 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static UniTask LoadPlayerLayoutDataAsync(MysekaiSiteView view, MysekaiSiteModel model)
    {
        // Async MoveNext: 1112 bytes, 68 blocks, 30 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteId x1
        // Async call: Sekai.Mysekai.SiteLayoutLoader.LoadLayoutData x1
        // Async call: Sekai.Mysekai.SiteLayoutUtility.GetUserMysekaiSiteHousingLayout x1
        // Generated implementations: 2, 1124 bytes total.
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

    private static UniTask PutCanvasFixtureCaseNormal(UserMysekaiSiteHousingLayoutData layoutData, MysekaiSiteView view, MysekaiSiteModel model)
    {
        // Async MoveNext: 2280 bytes, 127 blocks, 43 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.ApiData.UserMysekaiFixturePosition.ToGridPosition x1
        // Async call: Sekai.MasterDataManager.GetMasterFixture x1
        // Async call: Sekai.Mysekai.FixtureController.SetupLayout x1
        // Async call: Sekai.Mysekai.FixtureController.get_LayoutData x1
        // Async call: Sekai.Mysekai.FixtureController.get_UId x1
        // Async call: Sekai.Mysekai.MysekaiFixtureUtility.RotationToDirection x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.AddTileData x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteType x1
        // Async call: Sekai.Mysekai.MysekaiSiteView.CreateCanvasFixture x1
        // Async call: Sekai.Mysekai.MysekaiUniqueID..ctor x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Generated implementations: 2, 2292 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static UniTask PutFloorFixtureAll(UserMysekaiSiteHousingLayoutData layoutData, MysekaiSiteView view, MysekaiSiteModel model)
    {
        // Async MoveNext: 2056 bytes, 120 blocks, 48 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Sekai.Mysekai.SiteLayoutLoader.PutCanvasFixtureCaseNormal x1
        // Async call: Sekai.Mysekai.SiteLayoutLoader.PutFloorFixtureCaseBondsHonor x1
        // Async call: Sekai.Mysekai.SiteLayoutLoader.PutFloorFixtureCaseCollection x1
        // Async call: Sekai.Mysekai.SiteLayoutLoader.PutFloorFixtureCaseGrowingPlant x1
        // Async call: Sekai.Mysekai.SiteLayoutLoader.PutFloorFixtureCaseHonor x1
        // Async call: Sekai.Mysekai.SiteLayoutLoader.PutFloorFixtureCaseNormal x1
        // Async call: Sekai.Mysekai.SiteLayoutLoader.PutFloorFixtureCasePenlight x1
        // Async call: Sekai.Mysekai.SiteLayoutLoader.PutFloorFixtureCasePhoto x1
        // Async call: Sekai.Mysekai.SiteLayoutLoader.SetupStackedFixtures x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 2, 2068 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static UniTask PutFloorFixtureCaseBondsHonor(UserMysekaiSiteHousingLayoutData layoutData, MysekaiSiteView view, MysekaiSiteModel model, CancellationToken token)
    {
        // Async MoveNext: 2716 bytes, 166 blocks, 54 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.ApiData.UserMysekaiFixturePosition.ToGridPosition x1
        // Async call: Sekai.BondsUtility.GetBondsHonorViewType x1
        // Async call: Sekai.HonorUtility.ViewData..ctor x2
        // Async call: Sekai.MasterDataManager.GetMasterBondsHonor x1
        // Async call: Sekai.MasterDataManager.GetMasterCustomFixture x1
        // Async call: Sekai.Mysekai.FixtureController.SetupLayout x1
        // Async call: Sekai.Mysekai.FixtureController.get_LayoutData x1
        // Async call: Sekai.Mysekai.FixtureController.get_UId x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner x1
        // Async call: Sekai.Mysekai.MysekaiFixtureUtility.RotationToDirection x1
        // Async call: Sekai.Mysekai.MysekaiOtherPlayerRoomEntryModel.GetUserBondsHonor x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.AddTileData x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteType x1
        // Async call: Sekai.Mysekai.MysekaiSiteView.CreateCustomizedBondsHonorFixture x1
        // Async call: Sekai.Mysekai.MysekaiUniqueID..ctor x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Generated implementations: 2, 2728 bytes total.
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

    private static UniTask PutFloorFixtureCaseCollection(UserMysekaiSiteHousingLayoutData layoutData, MysekaiSiteView view, MysekaiSiteModel model)
    {
        // Async MoveNext: 2312 bytes, 131 blocks, 44 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.ApiData.UserMysekaiFixturePosition.ToGridPosition x1
        // Async call: Sekai.MasterDataManager.GetMasterCustomFixture x1
        // Async call: Sekai.Mysekai.FixtureController.RotateCustomFixtureAttach x1
        // Async call: Sekai.Mysekai.FixtureController.SetupLayout x1
        // Async call: Sekai.Mysekai.FixtureController.get_LayoutData x1
        // Async call: Sekai.Mysekai.FixtureController.get_UId x1
        // Async call: Sekai.Mysekai.MysekaiFixtureUtility.RotationToDirection x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.AddTileData x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteType x1
        // Async call: Sekai.Mysekai.MysekaiSiteView.CreateCustomizedFixture x1
        // Async call: Sekai.Mysekai.MysekaiUniqueID..ctor x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Generated implementations: 2, 2324 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static UniTask PutFloorFixtureCaseGrowingPlant(UserMysekaiSiteHousingLayoutData layoutData, MysekaiSiteView view, MysekaiSiteModel model)
    {
        // Async MoveNext: 2300 bytes, 134 blocks, 45 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.ApiData.UserMysekaiFixturePosition.ToGridPosition x1
        // Async call: Sekai.MasterDataManager.GetMasterFixture x1
        // Async call: Sekai.Mysekai.FixtureController.SetupLayout x1
        // Async call: Sekai.Mysekai.FixtureController.get_LayoutData x1
        // Async call: Sekai.Mysekai.FixtureController.get_UId x1
        // Async call: Sekai.Mysekai.FixtureManager.AddFixture x1
        // Async call: Sekai.Mysekai.MysekaiFixtureUtility.RotationToDirection x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.AddTileData x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteType x1
        // Async call: Sekai.Mysekai.MysekaiSiteView.CreateFixture x1
        // Async call: Sekai.Mysekai.MysekaiUniqueID..ctor x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Generated implementations: 2, 2312 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static UniTask PutFloorFixtureCaseHonor(UserMysekaiSiteHousingLayoutData layoutData, MysekaiSiteView view, MysekaiSiteModel model)
    {
        // Async MoveNext: 2732 bytes, 170 blocks, 54 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.ApiData.UserMysekaiFixturePosition.ToGridPosition x1
        // Async call: Sekai.HonorUtility.TryFindUserHonorMissionProgress x1
        // Async call: Sekai.HonorUtility.ViewData..ctor x2
        // Async call: Sekai.MasterDataManager.GetMasterCustomFixture x1
        // Async call: Sekai.MasterDataManager.GetMasterHonor x1
        // Async call: Sekai.Mysekai.FixtureController.SetupLayout x1
        // Async call: Sekai.Mysekai.FixtureController.get_LayoutData x1
        // Async call: Sekai.Mysekai.FixtureController.get_UId x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner x1
        // Async call: Sekai.Mysekai.MysekaiFixtureUtility.RotationToDirection x1
        // Async call: Sekai.Mysekai.MysekaiOtherPlayerRoomEntryModel.GetUserHonor x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.AddTileData x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteType x1
        // Async call: Sekai.Mysekai.MysekaiSiteView.CreateCustomizedHonorFixture x1
        // Async call: Sekai.Mysekai.MysekaiUniqueID..ctor x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Generated implementations: 2, 2744 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static UniTask PutFloorFixtureCaseNormal(UserMysekaiSiteHousingLayoutData layoutData, MysekaiSiteView view, MysekaiSiteModel model)
    {
        // Async MoveNext: 2848 bytes, 166 blocks, 54 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.ApiData.UserMysekaiFixturePosition.ToGridPosition x1
        // Async call: Sekai.Mysekai.FixtureController.SetupLayout x1
        // Async call: Sekai.Mysekai.FixtureController.get_FixtureId x1
        // Async call: Sekai.Mysekai.FixtureController.get_LayoutData x2
        // Async call: Sekai.Mysekai.FixtureController.get_UId x2
        // Async call: Sekai.Mysekai.FixtureManager.AddFixture x1
        // Async call: Sekai.Mysekai.MysekaiFixtureUtility.GetPutLayoutType x1
        // Async call: Sekai.Mysekai.MysekaiFixtureUtility.IsJoint x1
        // Async call: Sekai.Mysekai.MysekaiFixtureUtility.RotationToDirection x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.AddJointData x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.AddTileData x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteType x1
        // Async call: Sekai.Mysekai.MysekaiSiteView.CreateFixture x1
        // Async call: Sekai.Mysekai.MysekaiUniqueID..ctor x1
        // Async call: Sekai.Mysekai.SiteLayoutLoader.AddDummyPutDataIfNeeded x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort x1
        // Async call: System.Comparison<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: UnityEngine.Time.get_realtimeSinceStartup x2
        // Generated implementations: 3, 2916 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static UniTask PutFloorFixtureCasePenlight(UserMysekaiSiteHousingLayoutData layoutData, MysekaiSiteView view, MysekaiSiteModel model)
    {
        // Async MoveNext: 2312 bytes, 131 blocks, 44 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.ApiData.UserMysekaiFixturePosition.ToGridPosition x1
        // Async call: Sekai.MasterDataManager.GetMasterCustomFixture x1
        // Async call: Sekai.Mysekai.FixtureController.RotateCustomFixtureAttach x1
        // Async call: Sekai.Mysekai.FixtureController.SetupLayout x1
        // Async call: Sekai.Mysekai.FixtureController.get_LayoutData x1
        // Async call: Sekai.Mysekai.FixtureController.get_UId x1
        // Async call: Sekai.Mysekai.MysekaiFixtureUtility.RotationToDirection x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.AddTileData x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteType x1
        // Async call: Sekai.Mysekai.MysekaiSiteView.CreateCustomizedFixture x1
        // Async call: Sekai.Mysekai.MysekaiUniqueID..ctor x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Generated implementations: 2, 2324 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static UniTask PutFloorFixtureCasePhoto(UserMysekaiSiteHousingLayoutData layoutData, MysekaiSiteView view, MysekaiSiteModel model, CancellationToken token)
    {
        // Async MoveNext: 2684 bytes, 151 blocks, 50 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.ApiData.UserMysekaiFixturePosition.ToGridPosition x1
        // Async call: Sekai.MasterDataManager.GetMasterCustomFixture x1
        // Async call: Sekai.Mysekai.FixtureController.SetupLayout x1
        // Async call: Sekai.Mysekai.FixtureController.get_LayoutData x1
        // Async call: Sekai.Mysekai.FixtureController.get_UId x1
        // Async call: Sekai.Mysekai.MysekaiFixtureUtility.RotationToDirection x1
        // Async call: Sekai.Mysekai.MysekaiPhotoShotUtility.GetUserMysekaiPhoto x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.AddTileData x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteType x1
        // Async call: Sekai.Mysekai.MysekaiSiteView.CreateCustomizedPhotoFixture x1
        // Async call: Sekai.Mysekai.MysekaiUniqueID..ctor x1
        // Async call: Sekai.Mysekai.SiteLayoutLoader.<>c__DisplayClass22_0..ctor x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 2744 bytes total.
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

    private static UniTask PutWallCustomFixtureBondsHonor(UserMysekaiSiteHousingLayoutData layoutData, MysekaiSiteView view, MysekaiSiteModel model, CancellationToken token)
    {
        // Async MoveNext: 2820 bytes, 180 blocks, 58 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.ApiData.UserMysekaiFixturePosition.ToGridPosition x1
        // Async call: Sekai.BondsUtility.GetBondsHonorViewType x1
        // Async call: Sekai.HonorUtility.ViewData..ctor x2
        // Async call: Sekai.MasterDataManager.GetMasterBondsHonor x1
        // Async call: Sekai.MasterDataManager.GetMasterCustomFixture x1
        // Async call: Sekai.Mysekai.FieldUtility.ConvertWallPositionToPosition x1
        // Async call: Sekai.Mysekai.FixtureController.SetupLayout x1
        // Async call: Sekai.Mysekai.FixtureController.get_LayoutData x2
        // Async call: Sekai.Mysekai.FixtureController.get_UId x1
        // Async call: Sekai.Mysekai.FixtureLayoutData.SetLayoutType x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner x1
        // Async call: Sekai.Mysekai.MysekaiOtherPlayerRoomEntryModel.GetUserBondsHonor x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.AddTileData x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteId x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteType x1
        // Async call: Sekai.Mysekai.MysekaiSiteView.CreateCustomizedBondsHonorFixture x1
        // Async call: Sekai.Mysekai.SiteLayoutUtility.GetDirectionFromLayerType x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Generated implementations: 2, 2832 bytes total.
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

    private static UniTask PutWallCustomFixtureCanvas(UserMysekaiSiteHousingLayoutData layoutData, MysekaiSiteView view, MysekaiSiteModel model, CancellationToken tokken)
    {
        // Async MoveNext: 2408 bytes, 146 blocks, 48 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.ApiData.UserMysekaiFixturePosition.ToGridPosition x1
        // Async call: Sekai.MasterDataManager.GetMasterFixture x1
        // Async call: Sekai.Mysekai.FieldUtility.ConvertWallPositionToPosition x1
        // Async call: Sekai.Mysekai.FixtureController.SetupLayout x1
        // Async call: Sekai.Mysekai.FixtureController.get_FixtureId x1
        // Async call: Sekai.Mysekai.FixtureController.get_LayoutData x2
        // Async call: Sekai.Mysekai.FixtureController.get_UId x1
        // Async call: Sekai.Mysekai.FixtureLayoutData.SetLayoutType x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.AddTileData x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteId x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteType x1
        // Async call: Sekai.Mysekai.MysekaiSiteView.CreateCanvasFixture x1
        // Async call: Sekai.Mysekai.SiteLayoutUtility.GetDirectionFromLayerType x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Generated implementations: 2, 2420 bytes total.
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

    private static UniTask PutWallCustomFixtureCollection(UserMysekaiSiteHousingLayoutData layoutData, MysekaiSiteView view, MysekaiSiteModel model)
    {
        // Async MoveNext: 2392 bytes, 144 blocks, 48 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.ApiData.UserMysekaiFixturePosition.ToGridPosition x1
        // Async call: Sekai.MasterDataManager.GetMasterCustomFixture x1
        // Async call: Sekai.Mysekai.FieldUtility.ConvertWallPositionToPosition x1
        // Async call: Sekai.Mysekai.FixtureController.SetupLayout x1
        // Async call: Sekai.Mysekai.FixtureController.get_FixtureId x1
        // Async call: Sekai.Mysekai.FixtureController.get_LayoutData x2
        // Async call: Sekai.Mysekai.FixtureController.get_UId x1
        // Async call: Sekai.Mysekai.FixtureLayoutData.SetLayoutType x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.AddTileData x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteId x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteType x1
        // Async call: Sekai.Mysekai.MysekaiSiteView.CreateCustomizedFixture x1
        // Async call: Sekai.Mysekai.SiteLayoutUtility.GetDirectionFromLayerType x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Generated implementations: 2, 2404 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static UniTask PutWallCustomFixtureHonor(UserMysekaiSiteHousingLayoutData layoutData, MysekaiSiteView view, MysekaiSiteModel model)
    {
        // Async MoveNext: 2840 bytes, 183 blocks, 59 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.ApiData.UserMysekaiFixturePosition.ToGridPosition x1
        // Async call: Sekai.HonorUtility.TryFindUserHonorMissionProgress x1
        // Async call: Sekai.HonorUtility.ViewData..ctor x2
        // Async call: Sekai.MasterDataManager.GetMasterCustomFixture x1
        // Async call: Sekai.MasterDataManager.GetMasterHonor x1
        // Async call: Sekai.Mysekai.FieldUtility.ConvertWallPositionToPosition x1
        // Async call: Sekai.Mysekai.FixtureController.SetupLayout x1
        // Async call: Sekai.Mysekai.FixtureController.get_LayoutData x2
        // Async call: Sekai.Mysekai.FixtureController.get_UId x1
        // Async call: Sekai.Mysekai.FixtureLayoutData.SetLayoutType x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner x1
        // Async call: Sekai.Mysekai.MysekaiOtherPlayerRoomEntryModel.GetUserHonor x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.AddTileData x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteId x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteType x1
        // Async call: Sekai.Mysekai.MysekaiSiteView.CreateCustomizedHonorFixture x1
        // Async call: Sekai.Mysekai.SiteLayoutUtility.GetDirectionFromLayerType x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Generated implementations: 2, 2852 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static UniTask PutWallCustomFixturePenlight(UserMysekaiSiteHousingLayoutData layoutData, MysekaiSiteView view, MysekaiSiteModel model)
    {
        // Async MoveNext: 2392 bytes, 144 blocks, 48 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.ApiData.UserMysekaiFixturePosition.ToGridPosition x1
        // Async call: Sekai.MasterDataManager.GetMasterCustomFixture x1
        // Async call: Sekai.Mysekai.FieldUtility.ConvertWallPositionToPosition x1
        // Async call: Sekai.Mysekai.FixtureController.SetupLayout x1
        // Async call: Sekai.Mysekai.FixtureController.get_FixtureId x1
        // Async call: Sekai.Mysekai.FixtureController.get_LayoutData x2
        // Async call: Sekai.Mysekai.FixtureController.get_UId x1
        // Async call: Sekai.Mysekai.FixtureLayoutData.SetLayoutType x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.AddTileData x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteId x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteType x1
        // Async call: Sekai.Mysekai.MysekaiSiteView.CreateCustomizedFixture x1
        // Async call: Sekai.Mysekai.SiteLayoutUtility.GetDirectionFromLayerType x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Generated implementations: 2, 2404 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static UniTask PutWallCustomFixtureRecordJacket(UserMysekaiSiteHousingLayoutData layoutData, MysekaiSiteView view, MysekaiSiteModel model, CancellationToken tokken)
    {
        // Async MoveNext: 2400 bytes, 146 blocks, 48 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.ApiData.UserMysekaiFixturePosition.ToGridPosition x1
        // Async call: Sekai.MasterDataManager.GetMasterCustomFixture x1
        // Async call: Sekai.Mysekai.FieldUtility.ConvertWallPositionToPosition x1
        // Async call: Sekai.Mysekai.FixtureController.SetupLayout x1
        // Async call: Sekai.Mysekai.FixtureController.get_FixtureId x1
        // Async call: Sekai.Mysekai.FixtureController.get_LayoutData x2
        // Async call: Sekai.Mysekai.FixtureController.get_UId x1
        // Async call: Sekai.Mysekai.FixtureLayoutData.SetLayoutType x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.AddTileData x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteId x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteType x1
        // Async call: Sekai.Mysekai.MysekaiSiteView.CreateCustomizedMusicRecordFixture x1
        // Async call: Sekai.Mysekai.SiteLayoutUtility.GetDirectionFromLayerType x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Generated implementations: 2, 2412 bytes total.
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

    private static UniTask PutWallFixtureAll(UserMysekaiSiteHousingLayoutData layoutData, MysekaiSiteView view, MysekaiSiteModel model)
    {
        // Async MoveNext: 4672 bytes, 298 blocks, 133 conditional branches.
        // Async call: Sekai.Mysekai.SiteLayoutLoader.PutWallCustomFixtureBondsHonor x1
        // Async call: Sekai.Mysekai.SiteLayoutLoader.PutWallCustomFixtureCanvas x1
        // Async call: Sekai.Mysekai.SiteLayoutLoader.PutWallCustomFixtureCollection x1
        // Async call: Sekai.Mysekai.SiteLayoutLoader.PutWallCustomFixtureHonor x1
        // Async call: Sekai.Mysekai.SiteLayoutLoader.PutWallCustomFixturePenlight x1
        // Async call: Sekai.Mysekai.SiteLayoutLoader.PutWallCustomFixtureRecordJacket x1
        // Async call: Sekai.Mysekai.SiteLayoutLoader.PutWallNormalFixture x1
        // Generated implementations: 2, 4684 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static UniTask PutWallNormalFixture(UserMysekaiSiteHousingLayoutData layoutData, MysekaiSiteView view, MysekaiSiteModel model)
    {
        // Async MoveNext: 2448 bytes, 143 blocks, 48 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.ApiData.UserMysekaiFixturePosition.ToGridPosition x1
        // Async call: Sekai.Mysekai.FieldUtility.ConvertWallPositionToPosition x1
        // Async call: Sekai.Mysekai.FixtureController.SetupLayout x1
        // Async call: Sekai.Mysekai.FixtureController.get_FixtureId x1
        // Async call: Sekai.Mysekai.FixtureController.get_LayoutData x2
        // Async call: Sekai.Mysekai.FixtureController.get_UId x1
        // Async call: Sekai.Mysekai.FixtureLayoutData.SetLayoutType x1
        // Async call: Sekai.Mysekai.FixtureManager.AddFixture x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.AddTileData x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteId x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteType x1
        // Async call: Sekai.Mysekai.MysekaiSiteView.CreateFixture x1
        // Async call: Sekai.Mysekai.MysekaiUniqueID..ctor x1
        // Async call: Sekai.Mysekai.SiteLayoutUtility.GetDirectionFromLayerType x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Generated implementations: 2, 2460 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static UniTask ReloadPlayerLayoutDataAsync(MysekaiSiteView view, MysekaiSiteModel model)
    {
        // Async MoveNext: 2200 bytes, 136 blocks, 59 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Sekai.Mysekai.FixtureController.Dispose x1
        // Async call: Sekai.Mysekai.FixtureManager.ClearCachedFixtureData x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_IsIndoor x1
        // Async call: Sekai.Mysekai.Site.SiteManager.SetupRoom x1
        // Async call: Sekai.Mysekai.SiteLayoutLoader.LoadPlayerLayoutDataAsync x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Generated implementations: 2, 2212 bytes total.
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

    public static UniTask ReloadPlayerLayoutDataAsyncAll()
    {
        // Async MoveNext: 1964 bytes, 134 blocks, 57 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Mysekai.FixtureSiteLayoutedManager.SyncByUserData x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.ClearAllTileData x1
        // Async call: Sekai.Mysekai.MysekaiSiteView.RemoveFixtureAll x1
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x1
        // Async call: Sekai.Mysekai.SiteLayoutLoader.ReloadPlayerLayoutDataAsync x1
        // Async call: System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType> x1
        // Generated implementations: 2, 1976 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static UniTask ReloadPlayerLayoutDataAsyncBy(MysekaiSiteType siteType)
    {
        // Async MoveNext: 1508 bytes, 95 blocks, 41 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Mysekai.FixtureSiteLayoutedManager.SyncByUserData x1
        // Async call: Sekai.Mysekai.Site.SiteManager.GetSite x1
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x1
        // Async call: Sekai.Mysekai.SiteLayoutLoader.ReloadPlayerLayoutDataAsync x1
        // Generated implementations: 2, 1520 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static void RemoveFixture(MysekaiSiteView view, MysekaiSiteModel siteModel, UserMysekaiSiteHousingLayoutData layoutData, FixtureController fixture)
    {
        if (x2 == 0) goto B6;
        if (x3 == 0) goto B6;
        _ = Mysekai.FixtureController.UId;
        if (x22 == 0) goto B6;
        Mysekai.MysekaiSiteModel.RemoveTileData(/* … */);
        _ = Mysekai.FixtureController.UId;
        if (x21 == 0) goto B6;
        Mysekai.MysekaiSiteView.RemoveFixture(/* … */);
        _ = Mysekai.FixtureController.UId;
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        ApiData.UserMysekaiSiteHousingLayoutData.RemoveFixture(/* … */);
        TailCall(Sekai.Mysekai.FixtureController.Dispose);

    B6:
        UnresolvedCall();
    }

    private static void RemoveFloatingFixture(MysekaiSiteView view, MysekaiSiteModel siteModel, UserMysekaiSiteHousingLayoutData layoutData, FixtureController fixture)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B27;
        _ = Mysekai.FixtureController.LayoutData;
        if (x0 == 0) goto B27;
        if (x20 == 0) goto B27;
        // cmp w8, w9
        if (ArmCondition.NE) goto B10;
        _ = Mysekai.FixtureController.LocatedSiteType;
        if (x21 == 0) goto B27;
        _ = Mysekai.MysekaiSiteModel.SiteType;
        // cmp w23, w0
        if (ArmCondition.NE) goto B10;
        _ = Mysekai.FixtureController.FixtureId;
        if (w8 == 0) goto B11;
        Mysekai.MysekaiFixtureUtility.IsPutTarget(/* … */);
        if (w0 != 0) goto B12;

    B10:
        return;

    B11:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsPutTarget(/* … */);
        if (w0 == 0) goto B10;

    B12:
        _ = Mysekai.FixtureController.Center;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;
        _ = Mysekai.FixtureController.LayoutData;
        if (x0 == 0) goto B27;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        Mysekai.GridPosition.op_Addition(/* … */);
        Mysekai.MysekaiSiteModel.GetTileData(/* … */);
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        _ = Mysekai.TileData.IsNull;
        if ((w0 & (1UL << 0)) != 0) goto B10;
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        _ = Mysekai.TileData.IsExists;
        if ((w0 & (1UL << 0)) != 0) goto B10;
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        Mysekai.SiteLayoutLoader.RemoveStackFixtures(/* … */);
        Mysekai.SiteLayoutLoader.RemoveFixture(/* … */);
        return;

    B27:
        UnresolvedCall();
    }

    private static void RemoveStackFixtures(MysekaiSiteView view, MysekaiSiteModel siteModel, UserMysekaiSiteHousingLayoutData layoutData, FixtureController fixture)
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
        if (x22 == 0) goto B20;
        Mysekai.FixtureController.GetStackFixtureUidList(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B18;
        if (x22 == 0) goto B20;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B7;

    B6:
        Mysekai.SiteLayoutLoader.RemoveFixture(/* … */);

    B7:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B11:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        Mysekai.FixtureManager.GetFixture(/* … */);
        if (x0 == 0) goto B7;
        if (w8 != 0) goto B6;
        UnresolvedCall();
        goto B6;

    B17:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B18:
        return;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        goto B25;
        goto B25;
        goto B25;
        goto B25;
        goto B25;

    B25:
        // cmp w1, #1
        if (ArmCondition.NE) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B18;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static void SetupStackedFixture(MysekaiSiteModel siteModel, UserMysekaiSiteHousingLayoutData layoutData, FixtureController fixture)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B29;
        _ = Mysekai.FixtureController.LayoutData;
        if (x0 == 0) goto B29;
        if (x21 == 0) goto B29;
        // cmp w8, w9
        if (ArmCondition.NE) goto B10;
        _ = Mysekai.FixtureController.LocatedSiteType;
        if (x20 == 0) goto B29;
        _ = Mysekai.MysekaiSiteModel.SiteType;
        // cmp w22, w0
        if (ArmCondition.NE) goto B10;
        _ = Mysekai.FixtureController.FixtureId;
        if (w8 == 0) goto B11;
        Mysekai.MysekaiFixtureUtility.IsPutTarget(/* … */);
        if (w0 != 0) goto B12;

    B10:
        return;

    B11:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsPutTarget(/* … */);
        if (w0 == 0) goto B10;

    B12:
        _ = Mysekai.FixtureController.Center;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;
        _ = Mysekai.FixtureController.LayoutData;
        if (x0 == 0) goto B29;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        Mysekai.GridPosition.op_Addition(/* … */);
        Mysekai.MysekaiSiteModel.GetTileData(/* … */);
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        _ = Mysekai.TileData.IsNull;
        if ((w0 & (1UL << 0)) != 0) goto B10;
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        _ = Mysekai.TileData.IsExists;
        if (w0 == 0) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        _ = Mysekai.TileData.UId;
        if (x20 == 0) goto B29;
        Mysekai.FixtureManager.GetFixture(/* … */);
        if (x0 == 0) goto B10;
        _ = Mysekai.FixtureController.UId;
        Mysekai.FixtureController.AddStackFixtureUid(/* … */);
        _ = Mysekai.FixtureController.UId;
        Mysekai.FixtureController.SetUnderFixtureUid(/* … */);
        return;

    B29:
        UnresolvedCall();
    }

    private static void SetupStackedFixtures(MysekaiSiteView view, MysekaiSiteModel siteModel, UserMysekaiSiteHousingLayoutData layoutData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        Mysekai.FixtureManager.GetAllFixture(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B17;
        if (ArmCondition.MI) goto B15;
        goto B7;

    B6:
        Mysekai.SiteLayoutLoader.SetupStackedFixture(/* … */);
        // cmp w25, #0
        if (ArmCondition.LE) goto B10;

    B7:
        // cmp w25, w8
        if (ArmCondition.HS) goto B16;
        if (w8 != 0) goto B6;
        UnresolvedCall();
        goto B6;

    B10:
        // cmp w8, #1
        if (ArmCondition.LT) goto B15;
        goto B13;

    B12:
        Mysekai.SiteLayoutLoader.RemoveFloatingFixture(/* … */);
        // cmp x25, x8
        if (ArmCondition.GE) goto B15;

    B13:
        if (w8 != 0) goto B12;
        UnresolvedCall();
        goto B12;

    B15:
        return;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
    }

}
