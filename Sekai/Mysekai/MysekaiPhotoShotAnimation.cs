// Sekai.Mysekai.MysekaiPhotoShotAnimation
namespace Sekai.Mysekai;

class MysekaiPhotoShotAnimation
{
    public MysekaiPhotoShotAnimation()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        TailCall(Sekai.Extensions.TransformExtensions.DestroyAllChildren);
    }

    private void HidePhotoFrame()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B3:
        if (w8 == 0) goto B11;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B5:
        if (x0 == 0) goto B13;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B9:
        if (x0 == 0) goto B13;
        UIPartsPhotoFramePreview.HideFrame(/* … */);
        if (w8 != 0) goto B4;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public UniTask PlayAnimationAsync(Texture2D photoTexture, int frameId, CancellationToken ct)
    {
        // Async MoveNext: 1304 bytes, 84 blocks, 34 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Sekai.Extensions.AnimatorExtensions.PlayFromStartAsync x1
        // Async call: Sekai.Mysekai.MysekaiPhotoShotAnimation.HidePhotoFrame x1
        // Async call: Sekai.SoundManager.PlaySE x1
        // Async call: Sekai.SoundManager.StopSE x1
        // Async call: Sekai.UIPartsPhotoFramePreview.Setup x1
        // Async call: UnityEngine.Object.op_Inequality x2
        // Generated implementations: 2, 1316 bytes total.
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

    public void RefreshFrame(int frameId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(Sekai.UIPartsPhotoFramePreview.RefreshFrame);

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
    }

    public UniTask SetupAsync(AssetBundleLoader assetBundleLoader)
    {
        // Async MoveNext: 2836 bytes, 153 blocks, 50 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.ContinueWith<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x4
        // Async call: Sekai.AssetBundleLoader.LoadResourceAsync<object> x4
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x4
        // Async call: System.Object..ctor x1
        // Async call: UnityEngine.Object.Instantiate<object> x1
        // Async call: UnityEngine.Object.op_Equality x5
        // Async call: UnityEngine.UI.RawImage.set_texture x3
        // Generated implementations: 7, 3036 bytes total.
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

    public void ShowPhotoFrame()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B5;
        TailCall(Sekai.Mysekai.MysekaiPhotoShotAnimation.HidePhotoFrame);

    B5:
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;

    B7:
        if (w8 == 0) goto B14;

    B8:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B15;

    B9:
        if (x0 == 0) goto B16;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B12:
        if (x0 == 0) goto B16;
        UIPartsPhotoFramePreview.ShowFrame(/* … */);
        if (w8 != 0) goto B8;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B15:
        return;

    B16:
        UnresolvedCall();
    }

}
