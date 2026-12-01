// Sekai.UIPartsPhotoThumbnail
namespace Sekai;

class UIPartsPhotoThumbnail
{
    public UIPartsPhotoThumbnail()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Hide()
    {
        if (x0 == 0) goto B4;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.CanvasGroup.set_blocksRaycasts);

    B4:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        TailCall(Sekai.UIPartsPhotoThumbnail.ReleasePhotoTextureIfNeeded);
    }

    public void RefreshSetting()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B5;
        // cmp w8, #0
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B3:
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B5:
        UnresolvedCall();
    }

    public void ReleasePhotoTextureIfNeeded()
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

    public UniTask ReloadPhotoAsync()
    {
        // Async MoveNext: 1328 bytes, 77 blocks, 33 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.UIPartsPhotoThumbnail.ReleasePhotoTextureIfNeeded x1
        // Generated implementations: 2, 1340 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void SetSeName(string seName)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomButton.ChangeOtherSE);

    B5:
        UnresolvedCall();
    }

    public UniTask SetupAsync(UIPartsPhotoThumbnail.ViewData viewData, Action<UIPartsPhotoThumbnail.ViewData> onClick)
    {
        // Async MoveNext: 1676 bytes, 91 blocks, 34 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener x1
        // Async call: Sekai.UIPartsPhotoThumbnail.ReleasePhotoTextureIfNeeded x1
        // Async call: Sekai.UIPartsPhotoThumbnail.SetupFrameAsync x1
        // Async call: System.Action..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 3, 1740 bytes total.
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

    private UniTask SetupFrameAsync(string frameAssetBundleName, string frameAssetBundleFileName)
    {
        // Async MoveNext: 1748 bytes, 107 blocks, 42 conditional branches.
        // Async call: CP.Extensions.StringExtensions.IsNullOrEmpty x2
        // Async call: CP.LogUtility.LogError x2
        // Async call: CP.LogUtility.LogException x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose x1
        // Async call: Sekai.UI.UITextureLoader.LoadAsync x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 2, 1760 bytes total.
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

    private UniTask SetupPhotoAsync(string photoThumbnailImagePath)
    {
        // Async MoveNext: 1736 bytes, 102 blocks, 37 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.LogUtility.LogException x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate x1
        // Async call: Sekai.Mysekai.MysekaiPhotoAlbumUtility.GetCacheOrDownloadPhotoThumbnailTexture x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: UnityEngine.Behaviour.set_enabled x2
        // Async call: UnityEngine.Object.op_Equality x1
        // Async call: UnityEngine.RectTransform.get_rect x2
        // Async call: UnityEngine.UI.Graphic.get_rectTransform x2
        // Async call: UnityEngine.UI.RawImage.set_texture x2
        // Generated implementations: 2, 1748 bytes total.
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

    public void Show()
    {
        if (x0 == 0) goto B4;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.CanvasGroup.set_blocksRaycasts);

    B4:
        UnresolvedCall();
    }

}
