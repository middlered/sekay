// Sekai.Mysekai.SecretShopListView
namespace Sekai.Mysekai;

class SecretShopListView
{
    public SecretShopListView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void BuildTabIfNeeded(SecretShopListView.SecretShopTabType tabType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B19;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B18;
        if (x0 == 0) goto B19;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp w20, #2
        if (ArmCondition.EQ) goto B14;
        // cmp w20, #1
        if (ArmCondition.EQ) goto B11;
        if (w20 != 0) goto B18;
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        goto B17;

    B11:
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        goto B17;

    B14:
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;

    B17:
        Mysekai.SecretShopContentListView.BuildListContent(/* … */);

    B18:
        return;

    B19:
        UnresolvedCall();
    }

    private void ClearAllListContents()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        Extensions.TransformExtensions.DestroyAllChildren(/* … */);
        if (x8 == 0) goto B7;
        Extensions.TransformExtensions.DestroyAllChildren(/* … */);
        if (x8 == 0) goto B7;
        Extensions.TransformExtensions.DestroyAllChildren(/* … */);
        if (x0 == 0) goto B7;
        TailCall(System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear);

    B7:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x0 == 0) goto B6;
        Mysekai.SecretShopContentListView.Dispose(/* … */);
        if (x0 == 0) goto B6;
        Mysekai.SecretShopContentListView.Dispose(/* … */);
        if (x0 == 0) goto B6;
        Mysekai.SecretShopContentListView.Dispose(/* … */);
        if (x0 == 0) goto B6;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B6;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B6;
        TailCall(System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear);

    B6:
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

    private void OnSelectTab(UIPartsTabListCellBase.ViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.LO) goto B6;
        // cmp x9, x8
        if (ArmCondition.NE) goto B6;
        // cmp w8, #0
        Mysekai.SecretShopListView.SetActiveContentListView(/* … */);
        // cmp w8, #1
        Mysekai.SecretShopListView.SetActiveContentListView(/* … */);
        // cmp w8, #2
        Mysekai.SecretShopListView.SetActiveContentListView(/* … */);
        TailCall(Sekai.Mysekai.SecretShopListView.BuildTabIfNeeded);

    B6:
        UnresolvedCall();
    }

    public void Refresh(SecretShopListViewModel listViewModel)
    {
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
    }

    private void SetActiveContentListView(SecretShopContentListView contentListView, bool isActive)
    {
        if (w2 == 0) goto B4;
        if (x1 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        if (x1 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.GameObject.SetActive);

    B7:
        UnresolvedCall();
    }

    public void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        Mysekai.SecretShopContentListView.Setup(/* … */);
        if (x0 == 0) goto B7;
        Mysekai.SecretShopContentListView.Setup(/* … */);
        if (x0 == 0) goto B7;
        Mysekai.SecretShopContentListView.Setup(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.UI.RawImage.set_texture);

    B7:
        UnresolvedCall();
    }

    private void SetupTabList()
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
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        CallConstructor<UIPartsTabListCellBase.ViewData>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B16;
        if (w8 == 0) goto B15;
        UnresolvedCall();
        WordingManager.Get(/* … */);
        UnresolvedCall();
        CallConstructor<UIPartsTabListCellBase.ViewData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B16;
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B15;
        UnresolvedCall();
        WordingManager.Get(/* … */);
        UnresolvedCall();
        CallConstructor<UIPartsTabListCellBase.ViewData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B16;
        // cmp w8, #2
        if (ArmCondition.LS) goto B15;
        UnresolvedCall();
        // cmp w8, w9
        if (ArmCondition.HS) goto B15;
        if (x0 == 0) goto B17;
        UIPartsTabList.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B17;
        TailCall(Unresolved);

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();

    B17:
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

    private void ShowSelectedTab()
    {
        // cmp w8, #0
        Mysekai.SecretShopListView.SetActiveContentListView(/* … */);
        // cmp w8, #1
        Mysekai.SecretShopListView.SetActiveContentListView(/* … */);
        // cmp w8, #2
        Mysekai.SecretShopListView.SetActiveContentListView(/* … */);
        TailCall(Sekai.Mysekai.SecretShopListView.BuildTabIfNeeded);
    }

}
