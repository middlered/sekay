// Sekai.Mysekai.MysekaiPhotoAlbumPageView
namespace Sekai.Mysekai;

class MysekaiPhotoAlbumPageView
{
    static MysekaiPhotoAlbumPageView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public MysekaiPhotoAlbumPageView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        return;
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

    public void HidePhotoAlbumThumbnail(int index)
    {
        if (x8 == 0) goto B6;
        // cmp w9, w1
        if (ArmCondition.LE) goto B5;
        if (ArmCondition.LS) goto B7;
        if (x0 == 0) goto B6;
        TailCall(Sekai.UIPartsPhotoAlbumThumbnail.Hide);

    B5:
        return;

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
    }

    public UniTask PlayAddPhotoAnimationAsync(int thumbnailIndex, CancellationToken ct)
    {
        // Async MoveNext: 1080 bytes, 70 blocks, 31 conditional branches.
        // Async call: Sekai.UIPartsPhotoAlbumThumbnail.PlayAddAnimation x1
        // Async call: Sekai.UIPartsPhotoAlbumThumbnail.Show x1
        // Generated implementations: 2, 1092 bytes total.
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

    public UniTask PlayAnimationAsync(CancellationToken ct)
    {
        // Async MoveNext: 1068 bytes, 62 blocks, 23 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Sekai.UIPartsPhotoAlbumThumbnail.SkipAddAnimationAsync x2
        // Generated implementations: 2, 1080 bytes total.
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

    public void Refresh(UIPartsPhotoAlbumThumbnail.ViewData[] thumbnailViewDataList)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B4;
        UnityEngine.Behaviour.set_enabled(/* … */);
        TailCall(Sekai.Mysekai.MysekaiPhotoAlbumPageView.RefreshPhotoAlbumThumbnailList);

    B4:
        UnresolvedCall();
    }

    private void RefreshPhotoAlbumThumbnailList(UIPartsPhotoAlbumThumbnail.ViewData[] thumbnailViewDataList)
    {
        if (x21 == 0) goto B15;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B3:
        if (x0 == 0) goto B15;
        UIPartsPhotoAlbumThumbnail.Hide(/* … */);
        // cmp w22, w8
        if (ArmCondition.LT) goto B3;
        if (x21 == 0) goto B15;

    B6:
        if (x19 == 0) goto B13;

    B8:
        // cmp w8, w9
        if (ArmCondition.GE) goto B14;
        // cmp w8, w9
        if (ArmCondition.GE) goto B14;
        if (x21 == 0) goto B15;
        UIPartsPhotoAlbumThumbnail.Setup(/* … */);
        UIPartsPhotoAlbumThumbnail.Show(/* … */);
        if (x21 != 0) goto B8;
        goto B15;

    B13:
        // cmp w8, #0
        if (ArmCondition.GT) goto B15;

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    public void RefreshSelectedPhoto()
    {
        if (x19 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x0 == 0) goto B6;
        UIPartsPhotoAlbumThumbnail.RefreshSelected(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B3;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void RefreshSettingPhoto()
    {
        if (x19 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x0 == 0) goto B6;
        UIPartsPhotoAlbumThumbnail.RefreshSetting(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B3;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public UniTask SetupAsync(AssetBundleLoader assetBundleLoader, CancellationToken ct)
    {
        // Async MoveNext: 980 bytes, 60 blocks, 27 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiPhotoAlbumPageView.SetupImageAsync x1
        // Generated implementations: 2, 992 bytes total.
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

    private UniTask SetupImageAsync(AssetBundleLoader assetBundleLoader, CancellationToken ct)
    {
        // Async MoveNext: 4980 bytes, 262 blocks, 88 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.ContinueWith<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x5
        // Async call: Sekai.AssetBundleLoader.LoadResourceAsync<object> x5
        // Async call: System.ArgumentNullException..ctor x6
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x5
        // Async call: System.Object..ctor x1
        // Async call: System.String.Concat x5
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: UnityEngine.Object.op_Equality x5
        // Async call: UnityEngine.UI.Image.set_sprite x3
        // Async call: UnityEngine.UI.Image.set_type x1
        // Async call: UnityEngine.UI.RawImage.set_texture x2
        // Generated implementations: 7, 5192 bytes total.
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
