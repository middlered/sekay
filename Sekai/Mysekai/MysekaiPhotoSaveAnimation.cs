// Sekai.Mysekai.MysekaiPhotoSaveAnimation
namespace Sekai.Mysekai;

class MysekaiPhotoSaveAnimation
{
    public MysekaiPhotoSaveAnimation()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        if (x8 == 0) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();

    B8:
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        AssetManager.Dispose(/* … */);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private void DisposeAssetBundle()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();

    B7:
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        AssetManager.Dispose(/* … */);

    B5:
        return;

    B6:
        UnresolvedCall();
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

    public UniTask HideAsync(CancellationToken ct)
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

    private void HideLatestPhotoAlbumThumbnail()
    {
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B6;
        // cmp w9, #1
        if (ArmCondition.LT) goto B5;
        if (x0 == 0) goto B6;
        TailCall(Sekai.UIPartsPhotoAlbumThumbnail.Hide);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private UniTask LoadAssetBundleAsync(CancellationToken ct)
    {
        // Async MoveNext: 968 bytes, 41 blocks, 15 conditional branches.
        // Async call: Sekai.AssetBundleUtility.LoadOrDownload_Old x1
        // Async call: System.ArgumentNullException..ctor x1
        // Generated implementations: 2, 980 bytes total.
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

    public UniTask PlayAsync(CancellationToken ct)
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

    private void RefreshPhotoAlbumView()
    {
        if (x19 == 0) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B5;
        UnityEngine.Behaviour.set_enabled(/* … */);
        TailCall(Sekai.Mysekai.MysekaiPhotoAlbumPageView.RefreshPhotoAlbumThumbnailList);

    B5:
        UnresolvedCall();
    }

    public UniTask SetupAsync(CancellationToken ct)
    {
        // Async MoveNext: 2960 bytes, 184 blocks, 78 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Sekai.Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.Mysekai.MysekaiPhotoAlbumPageView.Hide x1
        // Async call: Sekai.Mysekai.MysekaiPhotoAlbumPageView.RefreshPhotoAlbumThumbnailList x1
        // Async call: Sekai.Mysekai.MysekaiPhotoAlbumPageView.SetupAsync x1
        // Async call: Sekai.Mysekai.MysekaiPhotoAlbumUtility.CreateChunkedPhotoAlbumThumbnailViewDataList x1
        // Async call: Sekai.UIPartsPhotoAlbumThumbnail.Hide x1
        // Async call: System.Linq.Enumerable.First<__Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.Behaviour.set_enabled x1
        // Async call: UnityEngine.CanvasGroup.set_alpha x1
        // Async call: UnityEngine.CanvasGroup.set_blocksRaycasts x1
        // Async call: UnityEngine.CanvasGroup.set_interactable x1
        // Generated implementations: 2, 2972 bytes total.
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

    public UniTask ShowAsync(CancellationToken ct)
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

}
