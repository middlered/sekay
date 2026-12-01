// Sekai.Mysekai.MysekaiBlueprint3DPreview
namespace Sekai.Mysekai;

class MysekaiBlueprint3DPreview
{
    static MysekaiBlueprint3DPreview()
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B10;
        if (w8 == 0) goto B9;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B9;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B9;
        UnresolvedCall();
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        TailCall(Unresolved);

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
    }

    public MysekaiBlueprint3DPreview()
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

    private float CalcPreviewScale()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B6;
        // cmp x9, x8
        if (ArmCondition.NE) goto B6;
        _ = UnityEngine.RectTransform.rect;
        if (x0 == 0) goto B6;
        _ = Mysekai.Object3DPreview.PreviewSize;
        return Result();

    B6:
        UnresolvedCall();
    }

    public void CancelSetupAsync()
    {
        TailCall(Sekai.Extensions.CancellationTokenSourceExtensions.SafeDisposeNotAssignNull);
    }

    private void CreateDoor(AssetBundleLoader loader, GameObject dummy, string assetBundleName)
    {
        // Generated implementations: 2, 160 bytes total.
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
        if (x21 == 0) goto B37;
        UnresolvedCall();
        if (x20 == 0) goto B37;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x25 != 0) goto B10;
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        goto B36;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B36;

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        AssetBundleNames.GetMysekaiHouseDoorAssetName(/* … */);
        if (x22 == 0) goto B37;
        UnresolvedCall();
        CallIndirect(x8);
        if (w8 == 0) goto B20;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        goto B36;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B36;

    B21:
        CP.GameObjectUtility.Instantiate(/* … */);
        _ = UnityEngine.GameObject.layer;
        Extensions.GameObjectExtensions.SetLayer(/* … */);
        if (x22 == 0) goto B37;
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w9 == 0) goto B42;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B43;

    B40:
        if (w9 == 0) goto B46;

    B41:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B32;
        goto B34;

    B42:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B40;

    B43:
        if (w9 != 0) goto B45;
        UnresolvedCall();

    B45:
        UnityEngine.Object.Destroy(/* … */);
        UnresolvedCall();
        if (w9 != 0) goto B41;

    B46:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B34;

    B32:
        if (x0 == 0) goto B37;
        _ = UnityEngine.Renderer.material;
        UnresolvedCall();
        Mysekai.MysekaiBlueprint3DPreview.SetDoorTexture(/* … */);

    B34:
        if (x0 == 0) goto B37;
        Mysekai.FixtureView.SetupRendererForPreview(/* … */);

    B36:
        return;

    B37:
        UnresolvedCall();
    }

    public UniTask<Texture2D> CreateTextureAsync(MasterMysekaiBlueprint masterMysekaiBlueprint, int colorId, bool isNeedRotator, CancellationToken ct)
    {
        // Async MoveNext: 1796 bytes, 95 blocks, 33 conditional branches.
        // Async call: Cysharp.Threading.Tasks.EnumeratorAsyncExtensions.ToUniTask x1
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Sekai.Mysekai.MysekaiBlueprint3DPreview.SetupAsync x1
        // Async call: Sekai.Mysekai.MysekaiBlueprint3DPreview.<WaitEndOfFrame>d__79..ctor x1
        // Async call: Sekai.Mysekai.Object3DPreview.CreateTextureAsync x1
        // Generated implementations: 2, 1888 bytes total.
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

    private UniTask<GameObject> CreateToolModelAsync(string assetbundleName, CancellationToken token)
    {
        // Async MoveNext: 888 bytes, 33 blocks, 10 conditional branches.
        // Async call: CP.GameObjectUtility.Instantiate x1
        // Async call: Sekai.AssetBundleUtility.LoadOrDownloadAsset_Old<object> x1
        // Async call: System.String.Concat x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 980 bytes total.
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

    private void DiposeAssetBundle(string assetBundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        System.String.Concat(/* … */);
        if (x20 == 0) goto B4;
        TailCall(Sekai.AssetManager.DisposeImmediate);

    B4:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.Object3DPreview.Release);

    B5:
        UnresolvedCall();
    }

    private void DisposeFixtureController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        Mysekai.FixtureController.Dispose(/* … */);
        UnresolvedCall();

    B4:
        if (x20 == 0) goto B24;
        UnresolvedCall();
        if (w0 == 0) goto B8;
        // cmp w2, #1
        if (ArmCondition.LT) goto B9;
        System.Array.Clear(/* … */);
        goto B9;

    B8:

    B9:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B16;
        // cmp w8, #1
        if (ArmCondition.LT) goto B15;
        goto B13;

    B12:
        // cmp x24, w8, sxtw
        if (ArmCondition.GE) goto B15;

    B13:
        if (x0 == 0) goto B12;
        Mysekai.FixtureController.Dispose(/* … */);
        goto B12;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B19;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B25;
        goto B28;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B28;

    B25:
        if (w9 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnityEngine.Object.Destroy(/* … */);
        UnresolvedCall();

    B28:
        UnresolvedCall();
        TailCall(Unresolved);

    B24:
        UnresolvedCall();
    }

    private void DisposeToolModelClone()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Object.Destroy(/* … */);
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B8:
        return;
    }

    public int GetColorCount()
    {
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B8;
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public FixtureColorData[] GetColors()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        return Result();

    B5:
        if (x8 == 0) goto B11;
        if ((w8 & (1UL << 0)) == 0) goto B12;

    B7:
        if (w8 == 0) goto B13;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        return Result();

    B11:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;
    }

    public Texture GetPreviewTexture()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.Object3DPreview.GetTexture);

    B5:
        UnresolvedCall();
    }

    public Texture GetTexture()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.Object3DPreview.GetTexture);

    B5:
        UnresolvedCall();
    }

    private void Initialize()
    {
        return;
    }

    private UniTask<Shader> LoadShader(MysekaiBlueprint3DPreview.ShaderNameStringsCollection data, CancellationToken token)
    {
        // Async MoveNext: 1112 bytes, 50 blocks, 18 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.AssetBundleUtility.LoadOrDownloadAsset_Old<object> x1
        // Async call: System.String.Concat x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 1204 bytes total.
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

    private void OnEnable()
    {
        return;
    }

    private void OnFloorAppearanceAssetBundleLoaded(AssetBundleLoader loader)
    {
        // Generated implementations: 2, 188 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B17;
        UnresolvedCall();
        if (x21 == 0) goto B17;
        UnresolvedCall();
        CallIndirect(x8);
        CP.GameObjectUtility.Instantiate(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B17;
        _ = UnityEngine.Component.gameObject;
        Extensions.GameObjectExtensions.GetComponentOrAdd<object>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B17;
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        Mysekai.MysekaiFixtureUtility.GetSurfaceAppearanceAssetBundleName(/* … */);
        UnresolvedCall();
        if (w9 != 0) goto B22;
        UnresolvedCall();

    B22:
        AssetBundleNames.GetMyRoomSkinAssetBundleName(/* … */);
        UnresolvedCall();
        Mysekai.MysekaiBlueprint3DPreview.CalcPreviewScale(/* … */);
        if (x21 == 0) goto B17;
        Mysekai.Object3DPreview.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x19 == 0) goto B17;
        Mysekai.Object3DPreview.SetExDisposeCallback(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B17;
        AssetManager.LoadAssetBundleAsync(/* … */);
        return;

    B17:
        UnresolvedCall();
    }

    private void OnLoadedGroundPreview(AssetLoader loader, Action<GameObject> callback)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        if (x20 == 0) goto B6;
        UnresolvedCall();
        CallIndirect(x8);
        TailJumpIndirect(x3);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private void OnMyRoomSkinAssetBundleLoaded(AssetBundleLoader loader, GameObject dummy, string wallAssetBundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B40;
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

    B40:
        UnresolvedCall();
        UnresolvedCall();
        _ = ClientConfig.Mysekai.MyRoomWallAppearanceAssetName;
        if (w9 != 0) goto B42;
        UnresolvedCall();

    B42:
        AssetBundleNames.GetMyRoomSurfaceAppearanceAssetBundleName(/* … */);
        UnresolvedCall();
        CallConstructor<System.Text.RegularExpressions.Regex>(/* … */);
        if (x21 == 0) goto B21;
        UnresolvedCall();
        CallIndirect(x8);
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;
        goto B26;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B26;

    B9:
        if (x0 == 0) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B11:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        if ((w9 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B43:
        if ((w9 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B20;
        Mysekai.WallView.ChangeWallAppearance(/* … */);
        goto B11;

    B19:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        goto B34;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        goto B24;
        goto B24;
        goto B24;

    B24:
        // cmp w1, #1
        if (ArmCondition.NE) goto B39;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x24 != 0) goto B38;

    B26:
        System.String.Concat(/* … */);
        if (x8 == 0) goto B35;
        if ((w8 & (1UL << 0)) == 0) goto B36;

    B28:
        if (w8 == 0) goto B37;

    B29:
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:
        CP.LogUtility.LogError(/* … */);

    B34:
        Mysekai.MysekaiBlueprint3DPreview.CreateDoor(/* … */);
        return;

    B35:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B28;

    B36:
        UnresolvedCall();
        if (w8 != 0) goto B29;

    B37:
        UnresolvedCall();
        goto B29;

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnMyRoomSkinAssetBundleLoaded(GameObject dummy, AssetBundleLoader loader, string floorAssetBundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();

    B8:
        UnresolvedCall();
        UnresolvedCall();
        _ = ClientConfig.Mysekai.MyRoomFloorAssetName;
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        AssetBundleNames.GetMyRoomSurfaceAppearanceAssetBundleName(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        TailCall(Sekai.Mysekai.MysekaiFixtureUtility.SetFloorTextureAndMaterial);
    }

    private void OnWallAppearanceAssetBundleLoaded(AssetBundleLoader loader)
    {
        // Generated implementations: 4, 388 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B31;
        UnresolvedCall();
        if (x21 == 0) goto B31;
        UnresolvedCall();
        CallIndirect(x8);
        CP.GameObjectUtility.Instantiate(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B31;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B33;
        if (x1 != 0) goto B36;
        goto B34;

    B33:
        UnresolvedCall();
        if (x1 != 0) goto B36;

    B34:
        if (w9 != 0) goto B35;
        UnresolvedCall();

    B35:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B36:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B39;
        if (x1 == 0) goto B40;

    B38:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B20;
        goto B31;

    B39:
        UnresolvedCall();
        if (x1 != 0) goto B38;

    B40:
        if (w9 != 0) goto B41;
        UnresolvedCall();

    B41:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B31;

    B20:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B31;
        if (x0 == 0) goto B31;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B31;
        if (w9 != 0) goto B44;
        UnresolvedCall();

    B44:
        Mysekai.MysekaiFixtureUtility.GetSurfaceAppearanceAssetBundleName(/* … */);
        UnresolvedCall();
        if (w9 != 0) goto B46;
        UnresolvedCall();

    B46:
        AssetBundleNames.GetMyRoomSkinAssetBundleName(/* … */);
        UnresolvedCall();
        Mysekai.MysekaiBlueprint3DPreview.CalcPreviewScale(/* … */);
        if (x21 == 0) goto B31;
        Mysekai.Object3DPreview.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x19 == 0) goto B31;
        Mysekai.Object3DPreview.SetExDisposeCallback(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B31;
        TailCall(Sekai.AssetManager.LoadAssetBundleAsync);

    B31:
        UnresolvedCall();
    }

    public void ResetRotation()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.Object3DPreview.ResetRotation);

    B5:
        UnresolvedCall();
    }

    public void SetColorId(int colorTextureId)
    {
        // Generated implementations: 1, 8 bytes total.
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

    B2:
        if (x0 == 0) goto B4;
        Mysekai.FixtureController.SetColorId(/* … */);

    B4:
        if (x8 == 0) goto B63;
        // cmp w8, #1
        if (ArmCondition.LT) goto B15;
        if (x8 == 0) goto B29;
        _ = ClientConfig.Mysekai.MyRoomWallAppearanceAssetName;
        if (w9 != 0) goto B66;
        UnresolvedCall();

    B66:
        AssetBundleNames.GetMyRoomSurfaceAppearanceAssetBundleName(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        Mysekai.MysekaiFixtureUtility.SetWallTextureAndMaterial(/* … */);
        if (w8 != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B15;
        Mysekai.MysekaiBlueprint3DPreview.SetDoorTexture(/* … */);

    B15:
        if (w8 == 0) goto B21;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B22;

    B17:
        if (w8 == 0) goto B46;

    B18:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B79;
        goto B82;

    B21:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B22:
        if (x8 == 0) goto B38;
        _ = ClientConfig.Mysekai.MyRoomFloorAssetName;
        if (w9 != 0) goto B74;
        UnresolvedCall();

    B74:
        AssetBundleNames.GetMyRoomSurfaceAppearanceAssetBundleName(/* … */);
        if (w8 != 0) goto B76;
        UnresolvedCall();

    B76:
        Mysekai.MysekaiFixtureUtility.SetFloorTextureAndMaterial(/* … */);
        if (w8 != 0) goto B18;
        goto B46;

    B29:
        if (x8 == 0) goto B55;
        if ((w8 & (1UL << 0)) == 0) goto B56;

    B31:
        if (w8 == 0) goto B57;

    B32:
        if ((w8 & (1UL << 0)) != 0) goto B34;

    B33:
        UnresolvedCall();

    B34:
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        CP.LogUtility.LogError(/* … */);
        if (w8 != 0) goto B13;
        goto B12;

    B38:
        if (x8 == 0) goto B59;
        if ((w8 & (1UL << 0)) == 0) goto B60;

    B40:
        if (w8 == 0) goto B61;

    B41:
        if ((w8 & (1UL << 0)) != 0) goto B43;

    B42:
        UnresolvedCall();

    B43:
        if (w8 != 0) goto B78;
        UnresolvedCall();

    B78:
        CP.LogUtility.LogError(/* … */);
        if (w8 != 0) goto B18;

    B46:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B82;

    B79:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B82;
        System.String.Concat(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B63;
        AssetManager.LoadAssetBundleAsync(/* … */);

    B82:
        if (x20 == 0) goto B54;
        // cmp w8, #1
        if (ArmCondition.LT) goto B54;
        goto B52;

    B51:
        // cmp x21, w8, sxtw
        if (ArmCondition.GE) goto B54;

    B52:
        if (x0 == 0) goto B51;
        Mysekai.FixtureController.SetColorId(/* … */);
        goto B51;

    B54:
        return;

    B55:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B31;

    B56:
        UnresolvedCall();
        if (w8 != 0) goto B32;

    B57:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B33;
        goto B34;

    B59:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B40;

    B60:
        UnresolvedCall();
        if (w8 != 0) goto B41;

    B61:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B42;
        goto B43;

    B63:
        UnresolvedCall();
    }

    private void SetCurrentColorOnWindowPreview(AssetBundleLoader loader, GameObject dummy)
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

    B2:
        if (x0 == 0) goto B35;
        System.String.Replace(/* … */);
        System.String.Concat(/* … */);
        if (x22 == 0) goto B35;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B35;
        // cmp w8, #1
        if (ArmCondition.LT) goto B34;
        goto B8;

    B7:
        // cmp w10, w8
        if (ArmCondition.GE) goto B34;

    B8:
        if (x0 == 0) goto B35;
        _ = UnityEngine.Renderer.sharedMaterials;
        if (x0 == 0) goto B35;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;
        goto B14;

    B12:
        UnityEngine.Material.SetTexture(/* … */);

    B13:
        // cmp w28, w8
        if (ArmCondition.GE) goto B7;

    B14:
        if (x24 == 0) goto B35;
        _ = UnityEngine.Object.name;
        if (x0 == 0) goto B35;
        System.String.Contains(/* … */);
        if (w0 == 0) goto B25;
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        CallConstructor<System.Text.RegularExpressions.Regex>(/* … */);
        if (x19 == 0) goto B35;
        UnresolvedCall();
        CallIndirect(x8);
        if (w8 == 0) goto B21;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B22;
        goto B25;

    B21:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B25;

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnityEngine.Material.SetTexture(/* … */);

    B25:
        _ = UnityEngine.Object.name;
        if (x0 == 0) goto B35;
        System.String.Contains(/* … */);
        if (w0 == 0) goto B13;
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        CallConstructor<System.Text.RegularExpressions.Regex>(/* … */);
        if (x19 == 0) goto B35;
        UnresolvedCall();
        CallIndirect(x8);
        if (w8 == 0) goto B31;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;
        goto B32;

    B31:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B32:
        if (w8 != 0) goto B12;
        UnresolvedCall();
        goto B12;

    B34:
        return;

    B35:
        UnresolvedCall();
    }

    private void SetDoorTexture(int colorTextureId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B22;
        _ = ClientConfig.Mysekai.MyRoomDoorAppearanceAssetName;
        if (w9 == 0) goto B23;

    B20:
        AssetBundleNames.GetMyRoomSurfaceAppearanceAssetBundleName(/* … */);
        if (x21 != 0) goto B5;
        goto B17;

    B22:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = ClientConfig.Mysekai.MyRoomDoorAppearanceAssetName;
        if (w9 != 0) goto B20;

    B23:
        UnresolvedCall();
        AssetBundleNames.GetMyRoomSurfaceAppearanceAssetBundleName(/* … */);
        if (x21 == 0) goto B17;

    B5:
        UnresolvedCall();
        CallIndirect(x8);
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        goto B24;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;

    B9:
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;

    B24:
        return;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x19 == 0) goto B17;
        TailCall(UnityEngine.Material.SetTexture);

    B17:
        UnresolvedCall();
    }

    private UniTask SetFixtureAsync(CancellationToken token)
    {
        // Async MoveNext: 1028 bytes, 65 blocks, 26 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.MasterDataManager.GetMasterFixture x1
        // Async call: Sekai.Mysekai.MysekaiBlueprint3DPreview.SetFixtureAsync x1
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

    private UniTask SetFixtureAsync(CancellationToken token, MasterMysekaiFixture master)
    {
        // Async MoveNext: 1160 bytes, 74 blocks, 25 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiBlueprint3DPreview.DisposeFixtureController x1
        // Async call: Sekai.Mysekai.MysekaiBlueprint3DPreview.SetupFixturePreviewAsync x1
        // Async call: Sekai.Mysekai.MysekaiBlueprint3DPreview.SetupFloorAppearancePreview x1
        // Async call: Sekai.Mysekai.MysekaiBlueprint3DPreview.SetupWallAppearancePreview x1
        // Async call: Sekai.Mysekai.MysekaiBlueprint3DPreview.SetupWindowPreview x1
        // Async call: Sekai.Mysekai.MysekaiFixtureUtility.IsFloorAppearance x1
        // Async call: Sekai.Mysekai.MysekaiFixtureUtility.IsWallAppearance x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue x1
        // Async call: System.String.IsNullOrEmpty x1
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

    private void SetMinLength(MasterMysekaiBlueprint masterMysekaiBlueprint)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B21;
        _ = ApiData.MasterMysekaiBlueprint.MysekaiCraftType;
        if (w0 == 0) goto B6;
        _ = ApiData.MasterMysekaiBlueprint.MysekaiCraftType;
        // cmp w0, #2
        if (ArmCondition.NE) goto B18;
        goto B19;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B20;
        if (w8 == 0) goto B11;
        Mysekai.MysekaiFixtureUtility.IsBlock(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        goto B19;

    B11:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsBlock(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;

    B12:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        MasterDataManager.GetMysekaiFixtureMainGenre(/* … */);
        if (x0 == 0) goto B15;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;

    B15:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        MasterDataManager.GetMysekaiFixtureSubGenre(/* … */);
        if (x0 == 0) goto B18;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;

    B18:

    B19:

    B20:
        return;

    B21:
        UnresolvedCall();
    }

    private UniTask SetShader(CancellationToken ct)
    {
        // Async MoveNext: 2532 bytes, 184 blocks, 66 conditional branches.
        // Async call: CP.GameObjectUtility.GetHierarchyPath x1
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Sekai.Extensions.TransformExtensions.FindDeep x1
        // Async call: Sekai.Mysekai.FixtureController.get_ViewObject x2
        // Async call: Sekai.Mysekai.MysekaiBlueprint3DPreview.LoadShader x1
        // Async call: Sekai.Mysekai.MysekaiMaterialUtility.ReplaceMaterialShader x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue x1
        // Async call: System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType> x1
        // Async call: System.String.Concat x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x3
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.Component.get_transform x1
        // Async call: UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Async call: UnityEngine.GameObject.get_transform x1
        // Async call: UnityEngine.Material.get_shader x1
        // Async call: UnityEngine.Object.get_name x3
        // Async call: UnityEngine.Object.op_Equality x2
        // Async call: UnityEngine.Object.op_Inequality x1
        // Async call: UnityEngine.Renderer.get_materials x1
        // Async call: UnityEngine.Renderer.get_sharedMaterials x2
        // Async call: UnityEngine.Renderer.set_materials x1
        // Generated implementations: 2, 2544 bytes total.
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

    private UniTask SetToolAsync(CancellationToken token)
    {
        // Async MoveNext: 1316 bytes, 65 blocks, 22 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.MasterDataManager.GetMysekaiTool x1
        // Async call: Sekai.Mysekai.MysekaiBlueprint3DPreview.CalcPreviewScale x1
        // Async call: Sekai.Mysekai.MysekaiBlueprint3DPreview.CreateToolModelAsync x1
        // Async call: Sekai.Mysekai.MysekaiBlueprint3DPreview.DisposeToolModelClone x1
        // Async call: Sekai.Mysekai.Object3DPreview.SetExDisposeCallback x1
        // Async call: Sekai.Mysekai.Object3DPreview.Setup x1
        // Async call: System.Action..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 3, 1492 bytes total.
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

    public UniTask SetupAsync(MasterMysekaiBlueprint masterMysekaiBlueprint, int colorId, bool isNeedRotator = true, MasterMysekaiBlueprintTerm term)
    {
        // Async MoveNext: 3784 bytes, 228 blocks, 92 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Sekai.ApiData.MasterMysekaiBlueprint.get_MysekaiCraftType x1
        // Async call: Sekai.Mysekai.MysekaiBlueprint3DPreview.SetMinLength x1
        // Async call: Sekai.Mysekai.MysekaiBlueprint3DPreview.SetupFixtureColorData x1
        // Async call: Sekai.Mysekai.MysekaiBlueprint3DPreview.WaitLoading x1
        // Async call: Sekai.Mysekai.Object3DPreview.HidePreviewImage x1
        // Async call: Sekai.Mysekai.Object3DPreview.ShowLoadingCircle x1
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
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

    public UniTask SetupAsync(MasterMysekaiFixture fixture, int colorId, bool isNeedRotator = true)
    {
        // Async MoveNext: 2392 bytes, 150 blocks, 60 conditional branches.
        // Async call: CP.GameObjectUtility.IsNull<object> x2
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose x1
        // Async call: Sekai.Mysekai.MysekaiBlueprint3DPreview.SetFixtureAsync x1
        // Async call: Sekai.Mysekai.MysekaiBlueprint3DPreview.SetShader x1
        // Async call: Sekai.Mysekai.MysekaiBlueprint3DPreview.SetupFixtureColorData x1
        // Async call: Sekai.Mysekai.MysekaiBlueprint3DPreview.WaitLoading x1
        // Async call: Sekai.Mysekai.MysekaiBlueprint3DPreview.LoadTarget..ctor x2
        // Async call: Sekai.UIPartsLoadingCircle.set_Enable x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x2
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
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

    public UniTask SetupCanvasAsync(int canvasId, int cardId, bool isTraining, bool isNeedRotator, CancellationToken token)
    {
        // Async MoveNext: 1500 bytes, 83 blocks, 30 conditional branches.
        // Async call: CP.GameObjectUtility.IsNull<object> x2
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.MasterDataManager.GetMasterFixtures x1
        // Async call: Sekai.Mysekai.FixtureController.get_ViewObject x1
        // Async call: Sekai.Mysekai.FixtureFactory.CreateCanvasFixtureAsync x1
        // Async call: Sekai.Mysekai.MysekaiBlueprint3DPreview.CalcPreviewScale x1
        // Async call: Sekai.Mysekai.MysekaiBlueprint3DPreview.DisposeFixtureController x1
        // Async call: Sekai.Mysekai.MysekaiBlueprint3DPreview.<>c__DisplayClass49_0..ctor x1
        // Async call: Sekai.Mysekai.Object3DPreview.Release x1
        // Async call: Sekai.Mysekai.Object3DPreview.Setup x1
        // Async call: Sekai.UIPartsLoadingCircle.set_Enable x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Generated implementations: 3, 1568 bytes total.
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

    private UniTask<GameObject> SetupCanvasFixtureAsync(MasterMysekaiFixture master, CancellationToken token)
    {
        // Async MoveNext: 816 bytes, 35 blocks, 11 conditional branches.
        // Async call: Sekai.Mysekai.FixtureController.get_ViewObject x1
        // Async call: Sekai.Mysekai.FixtureFactory.CreateCanvasSampleFixtureAsync x1
        // Generated implementations: 2, 908 bytes total.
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

    private UniTask<GameObject> SetupCustomFixtureAsync(MasterMysekaiFixture master, CancellationToken token)
    {
        // Async MoveNext: 888 bytes, 41 blocks, 13 conditional branches.
        // Async call: Sekai.Mysekai.FixtureController.get_ViewObject x1
        // Async call: Sekai.Mysekai.FixtureFactory.CreateCustomFixtureSampleAsync x1
        // Async call: Sekai.Mysekai.MysekaiFixtureUtility.GetSampleCustomFixture x1
        // Generated implementations: 2, 980 bytes total.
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

    private UniTask<GameObject> SetupDefaultFixtureAsync(MasterMysekaiFixture master, int colorId, CancellationToken token)
    {
        // Async MoveNext: 2272 bytes, 122 blocks, 38 conditional branches.
        // Async call: Sekai.Mysekai.FixtureController.SetupCharacterFixturePreview x1
        // Async call: Sekai.Mysekai.FixtureController.get_ViewObject x2
        // Async call: Sekai.Mysekai.FixtureFactory.CreateFixtureAsync x2
        // Async call: Sekai.Mysekai.MysekaiBlueprint3DPreview.SetupFenceFixtureAsync x1
        // Async call: Sekai.Mysekai.MysekaiBlueprint3DPreview.SetupRoadFixtureAsync x1
        // Async call: Sekai.Mysekai.MysekaiFixtureUtility.IsFence x1
        // Async call: Sekai.Mysekai.MysekaiFixtureUtility.IsRoad x1
        // Generated implementations: 2, 2364 bytes total.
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

    private UniTask<GameObject> SetupFenceFixtureAsync(MasterMysekaiFixture master, int colorId, CancellationToken token)
    {
        // Async MoveNext: 1644 bytes, 76 blocks, 25 conditional branches.
        // Async call: CP.GameObjectUtility.Instantiate x1
        // Async call: Sekai.Mysekai.FixtureFactory.CreateFixtureAsync x1
        // Async call: Sekai.Mysekai.MysekaiBlueprint3DPreview.SetupFencePreview x1
        // Async call: Sekai.Mysekai.MysekaiBlueprint3DPreview.SetupGroundPreviewAsync x1
        // Async call: UnityEngine.GameObject.get_transform x1
        // Generated implementations: 2, 1736 bytes total.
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

    private void SetupFencePreview(FixtureController[] fences, Transform parent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B15;
        // cmp w8, #1
        if (ArmCondition.LT) goto B16;
        goto B7;

    B5:
        UnityEngine.Transform.SetParent(/* … */);
        Mysekai.FenceView.SetupPreview(/* … */);

    B6:
        // cmp w21, w8
        if (ArmCondition.GE) goto B16;

    B7:
        if (x0 == 0) goto B15;
        _ = Mysekai.FixtureController.ViewObject;
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        goto B13;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B13:
        if (x22 == 0) goto B15;
        _ = UnityEngine.Component.transform;
        if (x0 != 0) goto B5;

    B15:
        UnresolvedCall();

    B16:
        return;
    }

    private void SetupFixtureColorData(MasterMysekaiBlueprint selectedBlueprint, MasterMysekaiBlueprintTerm term)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B12;
        if (w8 == 0) goto B6;
        Mysekai.MysekaiFixtureUtility.IsCustomFixture(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B8;

    B6:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsCustomFixture(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B7:
        _ = ApiData.MasterMysekaiBlueprint.MysekaiCraftType;
        // cmp w0, #2
        if (ArmCondition.NE) goto B9;

    B8:
        TailCall(Unresolved);

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B12;
        Mysekai.FixtureColorDataCollectionFactory.CreateByResourceName(/* … */);
        TailCall(Unresolved);

    B12:
        UnresolvedCall();
    }

    private void SetupFixtureColorData(MasterMysekaiFixture master, MasterMysekaiBlueprintTerm term)
    {
        if (x1 == 0) goto B2;
        Mysekai.FixtureColorDataCollectionFactory.CreateByResourceName(/* … */);
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    private UniTask<FixtureController> SetupFixturePreviewAsync(MasterMysekaiFixture master, int colorId, CancellationToken token)
    {
        // Async MoveNext: 1500 bytes, 78 blocks, 24 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiBlueprint3DPreview.SetupCanvasFixtureAsync x1
        // Async call: Sekai.Mysekai.MysekaiBlueprint3DPreview.SetupCustomFixtureAsync x1
        // Async call: Sekai.Mysekai.MysekaiBlueprint3DPreview.SetupDefaultFixtureAsync x1
        // Async call: Sekai.Mysekai.MysekaiBlueprint3DPreview.SetupObject3DPreview x1
        // Async call: Sekai.Mysekai.Object3DPreview.Release x1
        // Generated implementations: 2, 1592 bytes total.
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

    private void SetupFloorAppearancePreview()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B4;
        TailCall(Sekai.AssetManager.LoadAssetBundleAsync);

    B4:
        UnresolvedCall();
    }

    private void SetupGroundPreview(Action<GameObject> callback)
    {
        // Generated implementations: 1, 200 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B5;
        TailCall(Sekai.AssetManager.LoadAssetBundleAsync);

    B5:
        UnresolvedCall();
    }

    private UniTask<GameObject> SetupGroundPreviewAsync(CancellationToken token)
    {
        // Async MoveNext: 1168 bytes, 56 blocks, 21 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.Mysekai.MysekaiBlueprint3DPreview.SetupGroundPreview x1
        // Async call: Sekai.Mysekai.MysekaiBlueprint3DPreview.<>c__DisplayClass56_0..ctor x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 4, 1376 bytes total.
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

    private void SetupObject3DPreview(GameObject model)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B6:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;

    B8:
        return;

    B12:
        Mysekai.MysekaiBlueprint3DPreview.CalcPreviewScale(/* … */);
        if (x22 == 0) goto B11;
        TailCall(Sekai.Mysekai.Object3DPreview.Setup);

    B11:
        UnresolvedCall();
    }

    private UniTask<GameObject> SetupRoadFixtureAsync(MasterMysekaiFixture master, int colorId, CancellationToken token)
    {
        // Async MoveNext: 1644 bytes, 76 blocks, 25 conditional branches.
        // Async call: CP.GameObjectUtility.Instantiate x1
        // Async call: Sekai.Mysekai.FixtureFactory.CreateFixtureAsync x1
        // Async call: Sekai.Mysekai.MysekaiBlueprint3DPreview.SetupGroundPreviewAsync x1
        // Async call: Sekai.Mysekai.MysekaiBlueprint3DPreview.SetupRoadPreview x1
        // Async call: UnityEngine.GameObject.get_transform x1
        // Generated implementations: 2, 1736 bytes total.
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

    private void SetupRoadPreview(FixtureController[] roads, Transform parent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B30;
        // cmp w8, #1
        if (ArmCondition.LT) goto B18;
        goto B24;

    B22:
        UnityEngine.GameObject.SetActive(/* … */);
        Mysekai.RoadView.SetupRenderer(/* … */);

    B23:
        // cmp w22, w8
        if (ArmCondition.GE) goto B18;

    B24:
        if (x0 == 0) goto B30;
        _ = Mysekai.FixtureController.ViewObject;
        if (x0 == 0) goto B30;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B26;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B23;
        goto B27;

    B26:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B23;

    B27:
        if (x21 == 0) goto B30;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B30;
        UnityEngine.Transform.SetParent(/* … */);
        Mysekai.RoadView.UpdateViewForPreview(/* … */);
        // cmp w22, w8
        if (ArmCondition.HS) goto B19;
        if (x0 == 0) goto B30;
        _ = Mysekai.FixtureController.ViewObject;
        if (x0 != 0) goto B22;

    B30:
        UnresolvedCall();

    B18:
        return;

    B19:
        UnresolvedCall();
    }

    private void SetupWallAppearancePreview()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B4;
        TailCall(Sekai.AssetManager.LoadAssetBundleAsync);

    B4:
        UnresolvedCall();
    }

    private void SetupWindowPreview(string previewModelName)
    {
        // Generated implementations: 2, 132 bytes total.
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
        if (x20 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        System.String.Concat(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        AssetManager.LoadAssetBundle(/* … */);
        if (x0 == 0) goto B9;
        UnresolvedCall();
        CallIndirect(x8);
        CP.GameObjectUtility.Instantiate(/* … */);
        UnresolvedCall();
        Mysekai.MysekaiBlueprint3DPreview.CalcPreviewScale(/* … */);
        if (x21 == 0) goto B9;
        Mysekai.Object3DPreview.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x19 == 0) goto B9;
        Mysekai.Object3DPreview.SetExDisposeCallback(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B9;
        TailCall(Sekai.AssetManager.LoadAssetBundleAsync);

    B9:
        UnresolvedCall();
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B11;
        _ = Mysekai.Object3DPreview.CameraForward;
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B11;
        _ = UnityEngine.Transform.forward;
        // fcmp s0, #0.0
        if (ArmCondition.PL) goto B12;
        if (x0 != 0) goto B13;

    B11:
        UnresolvedCall();

    B12:
        if (x0 == 0) goto B11;

    B13:
        TailCall(Sekai.Mysekai.FixtureView.SetDither);
    }

    private IEnumerator WaitEndOfFrame()
    {
        // Generated implementations: 6, 288 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiBlueprint3DPreview.<WaitEndOfFrame>d__79>(/* … */);
        return Result();
    }

    private UniTask<bool> WaitLoading(MysekaiBlueprint3DPreview.LoadTarget loadTarget)
    {
        // Async MoveNext: 952 bytes, 58 blocks, 23 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiBlueprint3DPreview.WaitLoadingStatus x1
        // Async call: Sekai.Mysekai.MysekaiBlueprint3DPreview.LoadTarget.Equals x2
        // Generated implementations: 2, 1044 bytes total.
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
        return Result();
    }

    private UniTask WaitLoadingStatus()
    {
        // Async MoveNext: 696 bytes, 37 blocks, 14 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: UnityEngine.Time.get_deltaTime x1
        // Generated implementations: 2, 708 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public FixtureController get_FixtureController()
    {
        return Result();
    }

    public float get_PreviewScale()
    {
        return Result();
    }

    // Generated implementations without a unique parent method: 8.
}
