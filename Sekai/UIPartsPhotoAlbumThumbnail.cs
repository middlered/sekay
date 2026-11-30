// Sekai.UIPartsPhotoAlbumThumbnail
namespace Sekai;

class UIPartsPhotoAlbumThumbnail
{
    public UIPartsPhotoAlbumThumbnail()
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
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B3:
        TailCall(Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnityEngine.Object.Destroy(/* … */);
        TailCall(Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose);
    }

    private void OnSelected()
    {
        if (x8 == 0) goto B3;
        if (x9 == 0) goto B3;
        CallIndirect(x8);

    B3:
        return;
    }

    public UniTask PlayAddAnimation(CancellationToken ct)
    {
        // Async MoveNext: 948 bytes, 49 blocks, 17 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Sekai.Extensions.AnimatorExtensions.PlayFromStartAsync x1
        // Async call: System.Enum.ToString x1
        // Async call: UnityEngine.Behaviour.set_enabled x2
        // Generated implementations: 2, 960 bytes total.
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

    public void RefreshSelected()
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

    private void ReleasePhotoTextureIfNeeded()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (w8 == 0) goto B8;
        TailCall(UnityEngine.Object.Destroy);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);
    }

    public void Setup(UIPartsPhotoAlbumThumbnail.ViewData viewData)
    {
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;

    B3:
        if (x20 != 0) goto B10;
        goto B23;

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Object.Destroy(/* … */);
        if (x20 == 0) goto B23;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        UIPartsPhotoAlbumThumbnail.SetupFrame(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B23;
        // cmp w8, #0
        goto B18;

    B17:
        if (x0 == 0) goto B23;

    B18:
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B23;
        // cmp w8, #0
        goto B22;

    B21:
        if (x0 == 0) goto B23;

    B22:
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        return;

    B23:
        UnresolvedCall();
    }

    private void SetupFrame(string frameAssetBundleName, string frameAssetBundleFileName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B11;
        if (x8 == 0) goto B23;
        if ((w8 & (1UL << 0)) == 0) goto B24;

    B5:
        if (w8 == 0) goto B25;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B7:
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        goto B20;

    B11:
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B21;
        if (x8 == 0) goto B27;
        if ((w8 & (1UL << 0)) == 0) goto B28;

    B14:
        if (w8 == 0) goto B29;

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:

    B20:
        TailCall(CP.LogUtility.LogError);

    B21:
        if (x0 == 0) goto B31;
        TailCall(Sekai.UI.UITextureLoader.Load);

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B24:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B7;
        goto B8;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B28:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B31:
        UnresolvedCall();
    }

    private UniTask SetupPhotoAsync(string photoThumbnailImagePath)
    {
        // Async MoveNext: 1592 bytes, 92 blocks, 34 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.LogUtility.LogException x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose x1
        // Async call: Sekai.Mysekai.MysekaiPhotoAlbumUtility.GetCacheOrDownloadPhotoThumbnailTexture x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: UnityEngine.Behaviour.set_enabled x2
        // Async call: UnityEngine.Object.op_Equality x1
        // Async call: UnityEngine.UI.RawImage.set_texture x2
        // Generated implementations: 2, 1604 bytes total.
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

    private void SetupSelectedButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);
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

    public UniTask SkipAddAnimationAsync(CancellationToken ct)
    {
        // Async MoveNext: 960 bytes, 49 blocks, 17 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.Extensions.AnimatorExtensions.Skip x1
        // Async call: System.Enum.ToString x1
        // Async call: UnityEngine.Behaviour.set_enabled x2
        // Generated implementations: 2, 972 bytes total.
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
