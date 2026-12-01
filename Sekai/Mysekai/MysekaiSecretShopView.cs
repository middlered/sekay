// Sekai.Mysekai.MysekaiSecretShopView
namespace Sekai.Mysekai;

class MysekaiSecretShopView
{
    static MysekaiSecretShopView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public MysekaiSecretShopView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void DisableSkipAnimationButton()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomButton.SetActive);

    B5:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if (x0 == 0) goto B7;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B7;
        Mysekai.SecretShopStartUpView.Dispose(/* … */);
        if (x0 == 0) goto B7;
        Mysekai.SecretShopSiteView.Dispose(/* … */);
        if (x0 == 0) goto B7;
        Mysekai.SecretShopListView.Dispose(/* … */);
        if (x0 == 0) goto B7;
        Mysekai.SecretShopItemDetailView.Dispose(/* … */);
        if (x0 == 0) goto B7;
        Mysekai.SecretShopResultView.Dispose(/* … */);
        TailCall(Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose);

    B7:
        UnresolvedCall();
    }

    public void DisposePreviewInDetailView()
    {
        if (x19 == 0) goto B3;
        if (x0 == 0) goto B3;
        Mysekai.MysekaiBlueprintPreview.Dispose(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.UI.UITextureLoader.Unload);

    B3:
        UnresolvedCall();
    }

    private void EnableSkipAnimationButton()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomButton.SetActive);

    B5:
        UnresolvedCall();
    }

    public void HideItemDetailView()
    {
        if (x19 == 0) goto B5;
        if (x0 == 0) goto B5;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B5;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.CanvasGroup.set_interactable);

    B5:
        UnresolvedCall();
    }

    public UniTask HideItemDetailViewAsync(CancellationToken cancellationToken)
    {
        // Async MoveNext: 1096 bytes, 62 blocks, 26 conditional branches.
        // Generated implementations: 2, 1108 bytes total.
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

    public void HideListView()
    {
        if (x19 == 0) goto B5;
        if (x0 == 0) goto B5;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B5;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.CanvasGroup.set_interactable);

    B5:
        UnresolvedCall();
    }

    public UniTask HideListViewAsync(CancellationToken cancellationToken)
    {
        // Async MoveNext: 1096 bytes, 62 blocks, 26 conditional branches.
        // Generated implementations: 2, 1108 bytes total.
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

    private void OnSkipAnimation()
    {
        TailCall(Sekai.Extensions.CancellationTokenSourceExtensions.SafeCancel);
    }

    public UniTask PlayCloseAnimationAsync(CancellationToken cancellationToken)
    {
        // Async MoveNext: 1196 bytes, 76 blocks, 30 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Sekai.Extensions.AnimatorExtensions.PlayAsync x1
        // Async call: Sekai.Mysekai.MysekaiUtility.HasMysekaiColorfulPass x1
        // Async call: Sekai.SoundManager.PlaySE x1
        // Async call: Sekai.SoundManager.StopSE x1
        // Generated implementations: 2, 1208 bytes total.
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

    public UniTask PlayConnectingAnimationAsync(CancellationToken cancellationToken)
    {
        // Async MoveNext: 1512 bytes, 101 blocks, 37 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Sekai.Extensions.AnimatorExtensions.PlayAsync x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose x1
        // Async call: Sekai.ScreenManager.DisableTapScreen x1
        // Async call: Sekai.ScreenManager.EnableTapScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: Sekai.SoundManager.PlaySE x1
        // Async call: Sekai.SoundManager.StopSE x1
        // Async call: Sekai.UI.CustomButton.SetActive x2
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x2
        // Generated implementations: 2, 1524 bytes total.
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

    public UniTask PlayResultAnimationAsync(CancellationToken cancellationToken)
    {
        // Async MoveNext: 1560 bytes, 101 blocks, 38 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Extensions.AnimatorExtensions.PlayAsync x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose x1
        // Async call: Sekai.ScreenManager.DisableTapScreen x1
        // Async call: Sekai.ScreenManager.EnableTapScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: Sekai.SoundManager.StopSE x1
        // Async call: Sekai.UI.CustomButton.SetActive x2
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x2
        // Generated implementations: 3, 1700 bytes total.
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

    private void PlayResultSe()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        SoundManager.PlaySE(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    public UniTask PlayStartUpAnimationAsync(CancellationToken cancellationToken)
    {
        // Async MoveNext: 1512 bytes, 101 blocks, 37 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Sekai.Extensions.AnimatorExtensions.PlayAsync x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose x1
        // Async call: Sekai.ScreenManager.DisableTapScreen x1
        // Async call: Sekai.ScreenManager.EnableTapScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: Sekai.SoundManager.PlaySE x1
        // Async call: Sekai.SoundManager.StopSE x1
        // Async call: Sekai.UI.CustomButton.SetActive x2
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x2
        // Generated implementations: 2, 1524 bytes total.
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

    public void RefreshItemDetailView(SecretShopItemDetailViewModel viewModel)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.SecretShopItemDetailView.Refresh);

    B5:
        UnresolvedCall();
    }

    public void RefreshListView(SecretShopListViewModel listViewModel)
    {
        if (x19 == 0) goto B8;
        UnresolvedCall();
        Mysekai.SecretShopListView.ClearAllListContents(/* … */);
        Mysekai.SecretShopListView.SetupTabList(/* … */);
        // cmp w8, #0
        Mysekai.SecretShopListView.SetActiveContentListView(/* … */);
        // cmp w8, #1
        Mysekai.SecretShopListView.SetActiveContentListView(/* … */);
        // cmp w8, #2
        Mysekai.SecretShopListView.SetActiveContentListView(/* … */);
        TailCall(Sekai.Mysekai.SecretShopListView.BuildTabIfNeeded);

    B8:
        UnresolvedCall();
    }

    public UniTask RefreshResultViewAsync(SecretShopResultViewModel viewModel, CancellationToken cancellationToken)
    {
        // Async MoveNext: 956 bytes, 60 blocks, 25 conditional branches.
        // Async call: Sekai.Mysekai.SecretShopResultView.RefreshAsync x1
        // Generated implementations: 2, 968 bytes total.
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

    public void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x20 == 0) goto B13;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B13;
        UnityEngine.UI.Image.set_type(/* … */);
        if (x0 == 0) goto B13;
        Mysekai.SecretShopStartUpView.Setup(/* … */);
        if (x0 == 0) goto B13;
        Mysekai.SecretShopSiteView.Setup(/* … */);
        if (x0 == 0) goto B13;
        Mysekai.SecretShopListView.Setup(/* … */);
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        Mysekai.SecretShopHeaderView.Setup(/* … */);
        if (x0 == 0) goto B13;
        Mysekai.SecretShopResultView.Setup(/* … */);
        TailCall(Sekai.Mysekai.MysekaiSecretShopView.SetupSkipAnimationButton);

    B13:
        UnresolvedCall();
    }

    private void SetupSkipAnimationButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.UI.CustomButton.SetActive);

    B4:
        UnresolvedCall();
    }

    public void ShowItemDetailView()
    {
        if (x19 == 0) goto B5;
        if (x0 == 0) goto B5;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B5;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.CanvasGroup.set_interactable);

    B5:
        UnresolvedCall();
    }

    public UniTask ShowItemDetailViewAsync(CancellationToken cancellationToken)
    {
        // Async MoveNext: 1096 bytes, 62 blocks, 26 conditional branches.
        // Generated implementations: 2, 1108 bytes total.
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

    public void ShowListView()
    {
        if (x19 == 0) goto B5;
        if (x0 == 0) goto B5;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B5;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.CanvasGroup.set_interactable);

    B5:
        UnresolvedCall();
    }

    public UniTask ShowListViewAsync(CancellationToken cancellationToken)
    {
        // Async MoveNext: 1096 bytes, 62 blocks, 26 conditional branches.
        // Generated implementations: 2, 1108 bytes total.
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

    public void SkipConnectingAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(Sekai.Extensions.AnimatorExtensions.Skip);
    }

    private void StopResultSe()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.SoundManager.StopSE);

    B4:
        UnresolvedCall();
    }

}
