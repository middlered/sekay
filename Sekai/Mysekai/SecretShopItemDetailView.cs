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
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.MysekaiBlueprintPreview.Dispose);

    B2:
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

    public void Refresh(SecretShopItemDetailViewModel viewModel)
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
        if (x20 == 0) goto B9;
        if (x0 == 0) goto B31;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B31;
        _ = TMPro.TMP_Text.transform;
        if (w8 == 0) goto B13;
        if (x21 == 0) goto B14;

    B7:
        // cmp x9, x8
        UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(/* … */);
        if (x0 != 0) goto B15;
        goto B31;

    B9:
        if (x0 == 0) goto B31;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B31;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        if (x0 == 0) goto B31;
        TailCall(UnityEngine.CanvasGroup.set_interactable);

    B13:
        UnresolvedCall();
        if (x21 != 0) goto B7;

    B14:
        UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(/* … */);
        if (x0 == 0) goto B31;

    B15:
        UI.UIPartsMarquee.Init(/* … */);
        if (x0 == 0) goto B31;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B31;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B31;
        _ = TMPro.TMP_Text.transform;
        if (x0 == 0) goto B31;
        _ = UnityEngine.Transform.parent;
        if (x0 == 0) goto B31;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B31;
        CallIndirect(x9);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B31;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        Mysekai.MysekaiFixtureUtility.GetLayoutCostText(/* … */);
        if (x21 == 0) goto B31;
        CallIndirect(x9);
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B31;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B31;
        Mysekai.MysekaiBlueprintPreview.SetupAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x0 == 0) goto B31;
        Mysekai.Inventory.DescriptionView.Setup(/* … */);
        if (x0 == 0) goto B31;
        UIPartsBalloon.set_Enable(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B31;
        Mysekai.MysekaiCharacterReactionCountView.Setup(/* … */);
        return;

    B31:
        UnresolvedCall();
    }

    public void Setup()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.SecretShopHeaderView.Setup);

    B2:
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

}
