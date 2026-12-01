// Sekai.Mysekai.MysekaiSiteView
namespace Sekai.Mysekai;

class MysekaiSiteView
{
    public MysekaiSiteView()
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

    public FixtureController AddFixture(int fixtureId, int colorId, FixtureController clone, GridPosition axis, Direction dir, MysekaiLayoutType layoutType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        Mysekai.FixtureManager.CreateUniqueId(/* … */);
        Mysekai.FixtureController.Setup(/* … */);
        if (x0 == 0) goto B9;
        _ = UnityEngine.GameObject.transform;
        Mysekai.FixtureController.SetParent(/* … */);
        Mysekai.FixtureController.ForceSetRotate(/* … */);
        Mysekai.FixtureController.SetGridPosition(/* … */);
        if (x0 == 0) goto B9;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        Mysekai.FixtureManager.AddFixture(/* … */);
        if (x8 == 0) goto B9;
        CallIndirect(x9);

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    public UniTask<FixtureController> AddFixture(int fixtureId, int colorId, GridPosition axis, Direction dir, MysekaiLayoutType layoutType)
    {
        // Async MoveNext: 792 bytes, 31 blocks, 10 conditional branches.
        // Async call: Sekai.Mysekai.FixtureFactory.CreateFixtureAsync x1
        // Async call: Sekai.Mysekai.MysekaiSiteView.AddFixture x1
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask<FixtureController> CreateCanvasFixture(int fixtureId, int colorId, string assetBundleName, int cardId, bool isTraining, MysekaiLayoutType layoutType, CancellationToken token)
    {
        // Async MoveNext: 788 bytes, 30 blocks, 9 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Mysekai.FixtureManager.CreateUniqueId x1
        // Async call: Sekai.Mysekai.MysekaiSiteView.CreateCanvasFixture x1
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask<FixtureController> CreateCanvasFixture(int fixtureId, int colorId, string assetBundleName, int cardId, bool isTraining, MysekaiLayoutType layoutType, MysekaiUniqueID uid, CancellationToken token)
    {
        // Async MoveNext: 1016 bytes, 47 blocks, 14 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Mysekai.FixtureController.ForceSetRotate x1
        // Async call: Sekai.Mysekai.FixtureController.SetParent x1
        // Async call: Sekai.Mysekai.FixtureController.Setup x1
        // Async call: Sekai.Mysekai.FixtureFactory.CreateCanvasFixtureAsync x1
        // Async call: Sekai.Mysekai.FixtureManager.AddFixture x1
        // Async call: UnityEngine.GameObject.get_transform x1
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask<FixtureController> CreateCustomizedBondsHonorFixture(int customFixtureId, int resourceId, int level, int wordID, HonorViewType honorViewType, int fixtureID, MysekaiLayoutType layoutType, CancellationToken token)
    {
        // Async MoveNext: 780 bytes, 30 blocks, 9 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Mysekai.FixtureManager.CreateUniqueId x1
        // Async call: Sekai.Mysekai.MysekaiSiteView.CreateCustomizedBondsHonorFixture x1
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask<FixtureController> CreateCustomizedBondsHonorFixture(int customFixtureId, int resourceId, int level, int wordID, HonorViewType honorViewType, int fixtureID, MysekaiLayoutType layoutType, MysekaiUniqueID uid, CancellationToken token)
    {
        // Async MoveNext: 1024 bytes, 47 blocks, 14 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Mysekai.FixtureController.ForceSetRotate x1
        // Async call: Sekai.Mysekai.FixtureController.HidePreviewObject x1
        // Async call: Sekai.Mysekai.FixtureController.SetParent x1
        // Async call: Sekai.Mysekai.FixtureFactory.CreateCustomBondsHonorFixtureAsync x1
        // Async call: Sekai.Mysekai.FixtureManager.AddFixture x1
        // Async call: UnityEngine.GameObject.get_transform x1
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask<FixtureController> CreateCustomizedFixture(int fixtureId, int resourceId, int customFixtureId, MysekaiLayoutType layoutType, MysekaiUniqueID uid, int attachFixtureAngle = 0, CancellationToken token)
    {
        // Async MoveNext: 1004 bytes, 47 blocks, 14 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Mysekai.FixtureController.ForceSetRotate x1
        // Async call: Sekai.Mysekai.FixtureController.HidePreviewObject x1
        // Async call: Sekai.Mysekai.FixtureController.SetParent x1
        // Async call: Sekai.Mysekai.FixtureFactory.CreateCustomFixtureAsync x1
        // Async call: Sekai.Mysekai.FixtureManager.AddFixture x1
        // Async call: UnityEngine.GameObject.get_transform x1
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask<FixtureController> CreateCustomizedFixture(int fixtureId, int resourceId, int customFixtureId, MysekaiLayoutType layoutType, int attachFixtureAngle = 0, CancellationToken token)
    {
        // Async MoveNext: 796 bytes, 29 blocks, 9 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Mysekai.FixtureManager.CreateUniqueId x1
        // Async call: Sekai.Mysekai.MysekaiSiteView.CreateCustomizedFixture x1
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask<FixtureController> CreateCustomizedHonorFixture(int customFixtureId, int resourceId, int honorLevel, int missionProgress, int fixtureID, MysekaiLayoutType layoutType, CancellationToken token, int honorBackgroundId = 0, int honorWordId = 0)
    {
        // Async MoveNext: 784 bytes, 30 blocks, 9 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Mysekai.FixtureManager.CreateUniqueId x1
        // Async call: Sekai.Mysekai.MysekaiSiteView.CreateCustomizedHonorFixture x1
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
        UnresolvedCall();
        return Result();
    }

    public UniTask<FixtureController> CreateCustomizedHonorFixture(int customFixtureId, int resourceId, int honorLevel, int missionProgress, int fixtureID, MysekaiLayoutType layoutType, MysekaiUniqueID uid, CancellationToken token, int honorBackgroundId = 0, int honorWordId = 0)
    {
        // Async MoveNext: 1044 bytes, 47 blocks, 14 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Mysekai.FixtureController.ForceSetRotate x1
        // Async call: Sekai.Mysekai.FixtureController.HidePreviewObject x1
        // Async call: Sekai.Mysekai.FixtureController.SetParent x1
        // Async call: Sekai.Mysekai.FixtureFactory.CreateCustomHonorFixtureAsync x1
        // Async call: Sekai.Mysekai.FixtureManager.AddFixture x1
        // Async call: UnityEngine.GameObject.get_transform x1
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
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask<FixtureController> CreateCustomizedMusicRecordFixture(int recordId, int fixtureId, int customFixtureId, Nullable<int> musicAssetVariantId, MysekaiLayoutType layoutType, CancellationToken token)
    {
        // Async MoveNext: 1356 bytes, 76 blocks, 21 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x5
        // Async call: Sekai.MasterDataManager.GetMasterMusicAll x1
        // Async call: Sekai.MasterDataManager.GetMasterMusicAssetVariant x1
        // Async call: Sekai.MasterDataManager.GetMasterMysekaiMusicRecord x1
        // Async call: Sekai.MasterMusicAllModel..ctor x1
        // Async call: Sekai.MusicUtility.GetJacketResourceInfo x1
        // Async call: Sekai.Mysekai.FixtureController.ForceSetRotate x1
        // Async call: Sekai.Mysekai.FixtureController.HidePreviewObject x1
        // Async call: Sekai.Mysekai.FixtureController.SetParent x1
        // Async call: Sekai.Mysekai.FixtureFactory.CreateCustomRecordJacketFixtureAsync x1
        // Async call: Sekai.Mysekai.FixtureManager.AddFixture x1
        // Async call: Sekai.Mysekai.FixtureManager.CreateUniqueId x1
        // Async call: UnityEngine.GameObject.get_transform x1
        // Generated implementations: 2, 1448 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask<FixtureController> CreateCustomizedPhotoFixture(int fixtureID, int customFixtureId, string texturePath, int photoSeq, int photoFilmId, MysekaiLayoutType layoutType, CancellationToken token)
    {
        // Async MoveNext: 780 bytes, 30 blocks, 9 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Mysekai.FixtureManager.CreateUniqueId x1
        // Async call: Sekai.Mysekai.MysekaiSiteView.CreateCustomizedPhotoFixture x1
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask<FixtureController> CreateCustomizedPhotoFixture(int fixtureID, int customFixtureId, string texturePath, int photoSeq, int photoFilmId, MysekaiLayoutType layoutType, MysekaiUniqueID uid, CancellationToken token)
    {
        // Async MoveNext: 1020 bytes, 47 blocks, 14 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Mysekai.FixtureController.ForceSetRotate x1
        // Async call: Sekai.Mysekai.FixtureController.HidePreviewObject x1
        // Async call: Sekai.Mysekai.FixtureController.SetParent x1
        // Async call: Sekai.Mysekai.FixtureFactory.CreateCustomPhotoFixtureAsync x1
        // Async call: Sekai.Mysekai.FixtureManager.AddFixture x1
        // Async call: UnityEngine.GameObject.get_transform x1
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask<FixtureController> CreateDummy(int fixtureId, int colorId)
    {
        // Async MoveNext: 820 bytes, 35 blocks, 11 conditional branches.
        // Async call: Sekai.Mysekai.FixtureController.SetParent x1
        // Async call: Sekai.Mysekai.FixtureController.SetupDummy x1
        // Async call: Sekai.Mysekai.FixtureFactory.CreateDummyFixtureAsync x1
        // Async call: UnityEngine.GameObject.get_transform x1
        // Generated implementations: 2, 912 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask<FixtureController> CreateFixture(int fixtureId, int colorId, MysekaiLayoutType layoutType, CancellationToken ct)
    {
        // Async MoveNext: 772 bytes, 29 blocks, 9 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Mysekai.FixtureManager.CreateUniqueId x1
        // Async call: Sekai.Mysekai.MysekaiSiteView.CreateFixture x1
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask<FixtureController> CreateFixture(int fixtureId, int colorId, MysekaiUniqueID uid, MysekaiLayoutType layoutType, CancellationToken ct)
    {
        // Async MoveNext: 948 bytes, 41 blocks, 13 conditional branches.
        // Async call: Sekai.Mysekai.FixtureController.SetParent x1
        // Async call: Sekai.Mysekai.FixtureController.Setup x1
        // Async call: Sekai.Mysekai.FixtureFactory.CreateFixtureAsync x1
        // Async call: UnityEngine.GameObject.get_transform x1
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public IEnumerable<FixtureController> GetFixturesWithoutByType(MysekaiFixtureHandleType type)
    {
        // Generated implementations: 9, 1340 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = System.Environment.CurrentManagedThreadId;
        UnresolvedCall();
        return Result();
    }

    public Wall GetWall(MysekaiLayoutType layoutType)
    {
        if (x0 == 0) goto B7;
        TailCall(Sekai.Mysekai.RoomController.GetWall);

    B7:
        UnresolvedCall();
    }

    public void HideFixtureAll()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B21:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B14;
        Mysekai.FixtureController.SetVisible(/* … */);
        goto B4;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        return;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        goto B17;
        goto B17;

    B17:
        // cmp w1, #1
        if (ArmCondition.NE) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B13;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void HideSite(bool isDeactiveFixtures = true)
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w20 == 0) goto B3;
        TailCall(Sekai.Mysekai.MysekaiSiteView.SetAllFixtureRendererActive);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public void Initialize(Action<FixtureController> onPutFixture, Action<FixtureController> onRemoveFixture)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B9;
        _ = UnityEngine.GameObject.transform;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B9;
        _ = UnityEngine.Transform.parent;
        if (x23 == 0) goto B9;
        UnityEngine.Transform.SetParent(/* … */);
        if (x0 == 0) goto B9;
        _ = UnityEngine.GameObject.transform;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B9;
        _ = UnityEngine.Transform.position;
        if (x22 == 0) goto B9;
        UnityEngine.Transform.set_position(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailJumpIndirect(x2);

    B9:
        UnresolvedCall();
    }

    protected virtual void OnInitialize()
    {
        return;
    }

    public void RemoveFixture(MysekaiUniqueID uuid)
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        Mysekai.FixtureManager.GetFixture(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return;

    B5:
        if (x20 == 0) goto B23;
        _ = Mysekai.FixtureController.ViewObject;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if (w0 == 0) goto B24;
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B9:
        if (w8 == 0) goto B21;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        TailCall(CP.LogUtility.LogError);

    B24:
        Mysekai.FixtureController.SetVisible(/* … */);
        Mysekai.FixtureController.RemoveObjectCollisionTarget(/* … */);
        if (x0 == 0) goto B23;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        if (x8 == 0) goto B23;
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        TailCall(Sekai.Mysekai.FixtureManager.RemoveFixture);

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B23:
        UnresolvedCall();
    }

    public void RemoveFixtureAll()
    {
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B22:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B23:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B14;
        _ = Mysekai.FixtureController.UId;
        Mysekai.MysekaiSiteView.RemoveFixture(/* … */);
        goto B4;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        return;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        goto B24;
        goto B24;
        goto B24;

    B24:
        // cmp w1, #1
        if (ArmCondition.NE) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B13;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void ReplaceFixture(FixtureController fixture, FixtureLayoutData layoutData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B7;
        if (x19 == 0) goto B7;
        Mysekai.FixtureController.ForceSetRotate(/* … */);
        Mysekai.FixtureController.SetGridPosition(/* … */);
        if (x0 == 0) goto B7;
        UnresolvedCall();
        if (x8 == 0) goto B7;
        TailJumpIndirect(x3);

    B7:
        UnresolvedCall();
    }

    public void ResetAllFixturesDither()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B23:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B16;
        Mysekai.FixtureController.SetDither(/* … */);
        goto B4;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        Mysekai.FixtureManager.GetHouseView(/* … */);
        if (x0 == 0) goto B17;
        Mysekai.HouseView.ResetHouseDither(/* … */);
        return;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        goto B19;
        goto B19;

    B19:
        // cmp w1, #1
        if (ArmCondition.NE) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B13;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetAllFixtureRendererActive(bool visible)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B37:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B15;
        Mysekai.FixtureController.SetRendererActive(/* … */);
        goto B4;

    B12:

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B17;
        return;

    B15:
        UnresolvedCall();
        goto B42;

    B16:
        UnresolvedCall();
        goto B42;

    B17:
        UnresolvedCall();
        goto B42;
        goto B20;
        goto B20;

    B20:
        goto B41;
        goto B38;
        goto B38;
        goto B38;

    B38:
        // cmp w19, #1
        if (ArmCondition.NE) goto B40;
        UnresolvedCall();
        UnresolvedCall();
        goto B13;

    B40:
        UnresolvedCall();

    B41:
        // cmp w19, #1
        if (ArmCondition.NE) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        CP.LogUtility.LogException(/* … */);
        return;

    B33:
        UnresolvedCall();
        UnresolvedCall();

    B42:
        UnresolvedCall();

    B36:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetTransparentBlockRendererActive(bool visible)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B24:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B15;
        _ = Mysekai.FixtureController.FixtureHandleType;
        // cmp w0, #6
        if (ArmCondition.NE) goto B4;
        Mysekai.FixtureController.SetRendererActive(/* … */);
        goto B4;

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        return;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        goto B25;
        goto B25;
        goto B25;
        goto B25;

    B25:
        // cmp w1, #1
        if (ArmCondition.NE) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B14;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public UniTask SetupRoom(int level, int floorId, int wallId, int floorColorId, int wallColorId)
    {
        // Async MoveNext: 968 bytes, 60 blocks, 25 conditional branches.
        // Async call: Sekai.Mysekai.RoomController.SetupRoom x1
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void SetupRoom()
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<Mysekai.RoomController>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B4;
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    public void ShowDoor()
    {
        if (x0 == 0) goto B7;
        TailCall(Sekai.Mysekai.RoomController.ShowDoor);

    B7:
        UnresolvedCall();
    }

    public void ShowFixtureAll()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B21:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B14;
        Mysekai.FixtureController.SetVisible(/* … */);
        goto B4;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        return;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        goto B17;
        goto B17;

    B17:
        // cmp w1, #1
        if (ArmCondition.NE) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B13;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void ShowPutEffect(FixtureController updatedFixture)
    {
        if (x1 == 0) goto B2;
        Mysekai.FixtureController.PlayScaleAnimation(/* … */);
        TailCall(Sekai.Mysekai.FixtureController.ShowPutEffect);

    B2:
        UnresolvedCall();
    }

    public void ShowSite(bool isActiveFixtures = true)
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w20 == 0) goto B3;
        Mysekai.MysekaiSiteView.SetAllFixtureRendererActive(/* … */);

    B3:
        TailCall(Sekai.Mysekai.MysekaiSiteView.SetTransparentBlockRendererActive);

    B4:
        UnresolvedCall();
    }

    public UniTask<FixtureController> UpdateFixture(FixtureController current, int fixtureId, int colorId, MysekaiLayoutType layoutType, CancellationToken ct, bool putEffect = true)
    {
        // Async MoveNext: 1004 bytes, 47 blocks, 14 conditional branches.
        // Async call: Sekai.Mysekai.FixtureController.AddObjectCollisionTarget x1
        // Async call: Sekai.Mysekai.FixtureController.GetGridPosition x1
        // Async call: Sekai.Mysekai.FixtureController.PlayScaleAnimation x1
        // Async call: Sekai.Mysekai.FixtureController.SetVisible x1
        // Async call: Sekai.Mysekai.FixtureController.ShowPutEffect x1
        // Async call: Sekai.Mysekai.FixtureController.get_FixtureDirection x1
        // Async call: Sekai.Mysekai.FixtureController.get_UId x1
        // Async call: Sekai.Mysekai.FixtureFactory.CreateFixtureAsync x1
        // Async call: Sekai.Mysekai.MysekaiSiteView.AddFixture x1
        // Async call: Sekai.Mysekai.MysekaiSiteView.RemoveFixture x1
        // Generated implementations: 2, 1096 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public List<FixtureController> get_Fixtures()
    {
        return Result();
    }

    public bool get_IsShow()
    {
        return Result();
    }

    public IReadOnlyList<Camera> get_MysekaiHousingCompetitionCameras()
    {
        return Result();
    }

    public RoomController get_Room()
    {
        return Result();
    }

    public MeshFilter get_SoundWaveMesh()
    {
        return Result();
    }

    private void set_IsShow(bool value)
    {
        return;
    }

    private void set_Room(RoomController value)
    {
        TailCall(Unresolved);
    }

    // Generated implementations without a unique parent method: 28.
}
