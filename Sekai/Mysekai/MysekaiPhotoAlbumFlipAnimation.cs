// Sekai.Mysekai.MysekaiPhotoAlbumFlipAnimation
namespace Sekai.Mysekai;

class MysekaiPhotoAlbumFlipAnimation
{
    static MysekaiPhotoAlbumFlipAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public MysekaiPhotoAlbumFlipAnimation()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Hide()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B2:
        UnresolvedCall();
    }

    public UniTask PlayNextAnimationAsync()
    {
        // Async MoveNext: 1104 bytes, 68 blocks, 31 conditional branches.
        // Async call: Sekai.Extensions.AnimatorExtensions.CrossFadeInFixedTimeAsync x1
        // Async call: UnityEngine.CanvasGroup.set_alpha x2
        // Generated implementations: 2, 1116 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask PlayPrevAnimationAsync()
    {
        // Async MoveNext: 1104 bytes, 68 blocks, 31 conditional branches.
        // Async call: Sekai.Extensions.AnimatorExtensions.CrossFadeInFixedTimeAsync x1
        // Async call: UnityEngine.CanvasGroup.set_alpha x2
        // Generated implementations: 2, 1116 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask SetupAsync(AssetBundleLoader assetBundleLoader, CancellationToken ct)
    {
        // Async MoveNext: 1004 bytes, 61 blocks, 28 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiPhotoAlbumFlipAnimation.SetupImageAsync x1
        // Async call: UnityEngine.CanvasGroup.set_alpha x1
        // Generated implementations: 2, 1016 bytes total.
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
        // Async MoveNext: 2892 bytes, 147 blocks, 52 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.ContinueWith<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x2
        // Async call: Sekai.AssetBundleLoader.LoadResourceAsync<object> x2
        // Async call: System.ArgumentNullException..ctor x3
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Object..ctor x1
        // Async call: System.String.Concat x2
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: UnityEngine.Object.op_Equality x2
        // Async call: UnityEngine.UI.Image.set_sprite x2
        // Generated implementations: 4, 2984 bytes total.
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

    private void Show()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B2:
        UnresolvedCall();
    }

}
