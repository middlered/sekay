// Sekai.Mysekai.SecretShopListItemView
namespace Sekai.Mysekai;

class SecretShopListItemView
{
    static SecretShopListItemView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Threading.SemaphoreSlim>(/* … */);
        TailCall(Unresolved);
    }

    public SecretShopListItemView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void DestroyGeneratedPreviewTexture()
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
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        if (x8 == 0) goto B17;
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B14;

    B10:
        if (w8 != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnityEngine.Object.Destroy(/* … */);
        TailCall(Unresolved);

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B10;

    B14:
        if (x0 == 0) goto B17;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (w8 != 0) goto B12;
        goto B11;

    B17:
        UnresolvedCall();
    }

    public void Dispose()
    {
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        Mysekai.SecretShopListItemView.DestroyGeneratedPreviewTexture(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        AssetManager.Dispose(/* … */);
        UnresolvedCall();

    B3:
        if (x0 == 0) goto B12;
        TailCall(Sekai.Mysekai.MysekaiBlueprint3DPreview.Dispose);

    B12:
        UnresolvedCall();
    }

    private void LoadThumbnailTexture(string assetBundleName, string assetName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.SecretShopListItemView.DestroyGeneratedPreviewTexture(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        AssetManager.Dispose(/* … */);
        UnresolvedCall();

    B7:
        UnresolvedCall();
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B12;
        UnityEngine.Behaviour.set_enabled(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B12;
        TailCall(Sekai.AssetManager.LoadAssetBundleAndDownload);

    B12:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        TailCall(Sekai.Mysekai.SecretShopListItemView.Dispose);
    }

    private void OnLoadedThumbnailTexture(AssetManager.BundleElement bundleElement)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        if (x20 == 0) goto B11;
        // cmp w8, #8
        if (ArmCondition.NE) goto B9;
        if (x0 == 0) goto B11;
        if (x8 == 0) goto B10;
        // cmp x10, x9
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B11;

    B8:
        TailCall(UnityEngine.Behaviour.set_enabled);

    B9:
        return;

    B10:
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 != 0) goto B8;

    B11:
        UnresolvedCall();
    }

    public void Setup(SecretShopListItemViewModel secretShopListItemViewModel)
    {
        if (x1 == 0) goto B12;
        if (x0 == 0) goto B12;
        UI.CustomTextMesh.SetText(/* … */);
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B12;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B12;
        UIPartsBlueprintIcon.Setup(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B48;
        Mysekai.SecretShopListItemView.SetupResourceItem(/* … */);
        return;

    B48:
        Mysekai.SecretShopListItemView.SetupBlueprintItem(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    private void SetupBaseVisual(string baseBgColorCode)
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

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x21 == 0) goto B20;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B20;
        UnityEngine.UI.Image.set_type(/* … */);
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x21 == 0) goto B20;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B20;
        UnityEngine.UI.Image.set_type(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        ColorUtility.ColorCodeToColor(/* … */);
        if (x21 == 0) goto B20;
        CallIndirect(x9);
        if (x0 == 0) goto B20;
        UI.CustomImage.set_Alpha(/* … */);
        if (x0 == 0) goto B20;
        CallIndirect(x9);
        if (x20 == 0) goto B20;
        CallIndirect(x9);
        if (x0 == 0) goto B20;
        UI.CustomImage.set_Alpha(/* … */);
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x20 == 0) goto B20;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x20 == 0) goto B20;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x20 == 0) goto B20;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B20;
        TailCall(UnityEngine.UI.Image.set_type);

    B20:
        UnresolvedCall();
    }

    private void SetupBlueprintItem(SecretShopListItemViewModel viewModel)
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

    B2:
        if (x19 == 0) goto B22;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x0 == 0) goto B22;
        UIPartsBlueprintIcon.Show(/* … */);
        if (x0 == 0) goto B22;
        // cmp w8, #0
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B22;
        // cmp w8, #0
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B22;
        // cmp w8, #0
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        // cmp w23, #0
        Mysekai.SecretShopListItemView.SetupSelectedButton(/* … */);
        if (x0 == 0) goto B22;
        UI.CustomTextMesh.SetActive(/* … */);
        if (x0 == 0) goto B22;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        goto B16;

    B14:
        goto B16;

    B15:

    B16:
        Mysekai.SecretShopListItemView.SetupBaseVisual(/* … */);
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B22;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w8, #0
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x20 == 0) goto B22;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        return;

    B22:
        UnresolvedCall();
    }

    private UniTask SetupPreviewAsync(MasterMysekaiBlueprint masterMysekaiBlueprint)
    {
        // Async MoveNext: 2104 bytes, 135 blocks, 50 conditional branches.
        // Async call: CP.GameObjectUtility.IsNull<object> x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate x1
        // Async call: Sekai.Mysekai.MysekaiBlueprint3DPreview.CreateTextureAsync x1
        // Async call: Sekai.Mysekai.MysekaiBlueprint3DPreview.Dispose x1
        // Async call: Sekai.Mysekai.SecretShopListItemView.DestroyGeneratedPreviewTexture x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: System.Threading.SemaphoreSlim.Release x1
        // Async call: System.Threading.SemaphoreSlim.WaitAsync x1
        // Async call: UnityEngine.Behaviour.set_enabled x2
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Async call: UnityEngine.Object.Destroy x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Async call: UnityEngine.UI.RawImage.set_texture x1
        // Generated implementations: 2, 2116 bytes total.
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

    private void SetupResourceItem(SecretShopListItemViewModel viewModel)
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
        if (x20 == 0) goto B38;
        Mysekai.SecretShopListItemView.SetupResourceThumbnail(/* … */);
        if (x0 == 0) goto B38;
        UIPartsBlueprintIcon.Hide(/* … */);
        if (x0 == 0) goto B38;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B38;
        // cmp w8, #0
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;

    B8:

    B9:
        if (x0 == 0) goto B38;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Mysekai.SecretShopListItemView.SetupSelectedButton(/* … */);
        if (x8 == 0) goto B38;
        if (x0 == 0) goto B38;
        // cmp w21, #0x2b
        UI.CustomTextMesh.SetActive(/* … */);
        // cmp w21, #0x2b
        if (ArmCondition.EQ) goto B22;
        UnresolvedCall();
        if (x8 == 0) goto B38;
        UnresolvedCall();
        if (x22 == 0) goto B38;
        if (x0 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B40;

    B17:
        if (w8 == 0) goto B39;
        UnresolvedCall();
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        WordingManager.GetFormat(/* … */);
        if (x21 == 0) goto B38;
        UI.CustomTextMesh.SetText(/* … */);

    B22:
        if (x0 == 0) goto B38;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B38;
        if (x0 == 0) goto B26;
        UnresolvedCall();
        if (x0 == 0) goto B40;

    B26:
        if (w8 == 0) goto B39;
        UnresolvedCall();
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        WordingManager.GetFormat(/* … */);
        if (x21 == 0) goto B38;
        UI.CustomTextMesh.SetText(/* … */);
        // cmp w8, #0
        Mysekai.SecretShopListItemView.SetupBaseVisual(/* … */);
        if (x0 == 0) goto B38;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B38;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B37;
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x19 == 0) goto B38;
        UnityEngine.UI.RawImage.set_texture(/* … */);

    B37:
        return;

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();

    B40:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupResourceThumbnail(ResourceBoxDetail detail)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B12;
        // cmp w8, #0x2b
        if (ArmCondition.NE) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMysekaiBlueprint(/* … */);
        if (x0 == 0) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B9:
        return;

    B10:
        Mysekai.MysekaiSecretShopUtility.TryGetResourceThumbnailAsset(/* … */);
        if (w0 == 0) goto B9;
        Mysekai.SecretShopListItemView.LoadThumbnailTexture(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    private void SetupSelectedButton(bool isSelectable, Action onSelected)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B8;
        UnresolvedCall();
        if (w20 == 0) goto B6;
        if (x0 == 0) goto B8;
        UnityEngine.Behaviour.set_enabled(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B6:
        if (x0 == 0) goto B8;
        UnityEngine.Behaviour.set_enabled(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllListeners);

    B8:
        UnresolvedCall();
    }

    private void UnloadThumbnailTexture()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        AssetManager.Dispose(/* … */);
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

}
