// Sekai.Mysekai.SecretShopItemDetailView
namespace Sekai.Mysekai;

class SecretShopItemDetailView
{
    public SecretShopItemDetailView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        if (x0 == 0) goto B7;
        Mysekai.MysekaiBlueprintPreview.Dispose(/* … */);
        if (x0 == 0) goto B7;
        UI.UITextureLoader.Unload(/* … */);
        if (x20 == 0) goto B7;
        if (x0 == 0) goto B7;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B7;
        TailCall(Sekai.Mysekai.MysekaiCharacterReactionCountView.Dispose);

    B7:
        UnresolvedCall();
    }

    public void DisposePreview()
    {
        if (x0 == 0) goto B9;
        Mysekai.MysekaiBlueprintPreview.Dispose(/* … */);
        if (x0 == 0) goto B9;
        TailCall(Sekai.UI.UITextureLoader.Unload);

    B9:
        UnresolvedCall();
    }

    public void Hide()
    {
        if (x0 == 0) goto B4;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.CanvasGroup.set_interactable);

    B4:
        UnresolvedCall();
    }

    public UniTask HideFadeAsync(CancellationToken cancellationToken)
    {
        // Async MoveNext: 920 bytes, 47 blocks, 18 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToUniTask x1
        // Async call: UnityEngine.CanvasGroup.set_alpha x1
        // Async call: UnityEngine.CanvasGroup.set_blocksRaycasts x1
        // Async call: UnityEngine.CanvasGroup.set_interactable x1
        // Generated implementations: 2, 932 bytes total.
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

    private void HideResourceItemPreview()
    {
        if (x0 == 0) goto B4;
        UI.UITextureLoader.Unload(/* … */);
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        UnresolvedCall();
    }

    public void Refresh(SecretShopItemDetailViewModel viewModel)
    {
        if (x1 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.NE) goto B36;
        TailCall(Sekai.Mysekai.SecretShopItemDetailView.RefreshResourceItem);

    B9:
        if (x0 == 0) goto B23;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B23;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        if (x0 == 0) goto B23;
        TailCall(UnityEngine.CanvasGroup.set_interactable);

    B36:
        TailCall(Sekai.Mysekai.SecretShopItemDetailView.RefreshBlueprintItem);

    B23:
        UnresolvedCall();
    }

    private void RefreshBlueprintItem(SecretShopItemDetailViewModel viewModel)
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
        if (x20 == 0) goto B38;
        if (x0 == 0) goto B38;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B38;
        _ = TMPro.TMP_Text.transform;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x0 == 0) goto B9;
        // cmp x9, x8

    B9:
        UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(/* … */);
        if (x0 == 0) goto B38;
        UI.UIPartsMarquee.Init(/* … */);
        if (x0 == 0) goto B38;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B38;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B38;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B38;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B38;
        _ = TMPro.TMP_Text.transform;
        if (x0 == 0) goto B38;
        _ = UnityEngine.Transform.parent;
        if (x0 == 0) goto B38;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B38;
        CallIndirect(x9);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B38;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        Mysekai.MysekaiFixtureUtility.GetLayoutCostText(/* … */);
        if (x21 == 0) goto B38;
        CallIndirect(x9);
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B38;
        UI.CustomTextMesh.SetText(/* … */);
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        WordingManager.Get(/* … */);
        if (x21 == 0) goto B38;
        CallIndirect(x9);
        if (x0 == 0) goto B38;
        UI.UITextureLoader.Unload(/* … */);
        if (x0 == 0) goto B38;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B38;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B38;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B38;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B38;
        Mysekai.MysekaiBlueprintPreview.SetupAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x0 == 0) goto B38;
        Mysekai.Inventory.DescriptionView.Setup(/* … */);
        if (x0 == 0) goto B38;
        UIPartsBalloon.set_Enable(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B38;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B38;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B38;
        Mysekai.MysekaiCharacterReactionCountView.Setup(/* … */);
        return;

    B38:
        UnresolvedCall();
    }

    private void RefreshResourceItem(SecretShopItemDetailViewModel viewModel)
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
        if (x20 == 0) goto B28;
        if (x0 == 0) goto B28;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B28;
        _ = TMPro.TMP_Text.transform;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x0 == 0) goto B9;
        // cmp x9, x8

    B9:
        UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(/* … */);
        if (x0 == 0) goto B28;
        UI.UIPartsMarquee.Init(/* … */);
        if (x0 == 0) goto B28;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B28;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B28;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B28;
        UI.CustomTextMesh.SetText(/* … */);
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B28;
        UI.CustomTextMesh.SetText(/* … */);
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B28;
        UI.CustomTextMesh.SetText(/* … */);
        // cmp w8, #0
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        WordingManager.Get(/* … */);
        if (x21 == 0) goto B28;
        CallIndirect(x9);
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B28;
        if (x0 == 0) goto B22;
        UnresolvedCall();
        if (x0 == 0) goto B30;

    B22:
        if (w8 == 0) goto B29;
        UnresolvedCall();
        WordingManager.GetFormat(/* … */);
        if (x21 == 0) goto B28;
        UI.CustomTextMesh.SetText(/* … */);
        Mysekai.SecretShopItemDetailView.SetupResourcePreview(/* … */);
        if (x0 == 0) goto B28;
        UIPartsBalloon.set_Enable(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B28;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B28;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Setup()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.SecretShopHeaderView.Setup);

    B5:
        UnresolvedCall();
    }

    private void SetupResourcePreview(ResourceBoxDetail detail)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B27;
        // cmp w8, #0x2b
        if (ArmCondition.NE) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        MasterDataManager.GetMysekaiBlueprint(/* … */);
        if (x20 == 0) goto B21;
        if (x0 == 0) goto B27;
        UI.UITextureLoader.Unload(/* … */);
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B27;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B27;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B27;
        Mysekai.MysekaiBlueprintPreview.SetupAsync(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B13:
        Mysekai.MysekaiSecretShopUtility.TryGetResourceThumbnailAsset(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        Mysekai.SecretShopItemDetailView.ShowResourceItemPreview(/* … */);
        return;

    B15:
        if (x0 == 0) goto B27;
        UI.UITextureLoader.Unload(/* … */);
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B27;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B27;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B21:
        if (x0 == 0) goto B27;
        UI.UITextureLoader.Unload(/* … */);
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B27;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B27;
        TailCall(UnityEngine.GameObject.SetActive);

    B27:
        UnresolvedCall();
    }

    public void Show()
    {
        if (x0 == 0) goto B4;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.CanvasGroup.set_interactable);

    B4:
        UnresolvedCall();
    }

    public UniTask ShowFadeAsync(CancellationToken cancellationToken)
    {
        // Async MoveNext: 920 bytes, 47 blocks, 18 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToUniTask x1
        // Async call: UnityEngine.CanvasGroup.set_alpha x1
        // Async call: UnityEngine.CanvasGroup.set_blocksRaycasts x1
        // Async call: UnityEngine.CanvasGroup.set_interactable x1
        // Generated implementations: 2, 932 bytes total.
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

    private void ShowResourceItemPreview(string assetBundleName, string assetName)
    {
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        UI.UITextureLoader.Unload(/* … */);
        if (x0 == 0) goto B7;
        TailCall(Sekai.UI.UITextureLoader.Load);

    B7:
        UnresolvedCall();
    }

    private void SwitchContentRoot(bool isResourceItem)
    {
        if (x0 == 0) goto B3;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

}
