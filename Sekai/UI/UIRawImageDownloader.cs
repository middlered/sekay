// Sekai.UI.UIRawImageDownloader
namespace Sekai.UI;

class UIRawImageDownloader
{
    public UIRawImageDownloader()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void DefaultErrorHandling(ImageDownloadResult result)
    {
        if (x1 == 0) goto B7;
        if (w8 == 0) goto B6;
        if (x8 == 0) goto B7;
        if ((w9 & (1UL << 31)) != 0) goto B6;
        if (x8 == 0) goto B7;
        TailCall(Sekai.UI.UIRawImageDownloader.Load);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public void Load(string fileName, int tryCount = 2, Action<ImageDownloadResult, ImageDownloadRequestParameter> callback)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B14;
        System.String.Equals(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B6:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;
        goto B12;

    B8:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<ImageCache.ImageDownloadRequestParameter>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B10:
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);

    B12:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        TailCall(Sekai.ImageCache.ImageDownloaderManager.RequestDownload);

    B14:
        UnresolvedCall();
    }

    private void OnDidLoad(ImageDownloadResult result)
    {
        if (x1 == 0) goto B11;
        if (w8 != 0) goto B3;
        UI.UIRawImageDownloader.OnSuccess(/* … */);

    B3:
        UnresolvedCall();
        if (x8 == 0) goto B5;
        TailJumpIndirect(x4);

    B5:
        if (w8 == 0) goto B10;
        if (x8 == 0) goto B11;
        if ((w9 & (1UL << 31)) != 0) goto B10;
        if (x8 == 0) goto B11;
        TailCall(Sekai.UI.UIRawImageDownloader.Load);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private void OnSuccess(ImageDownloadResult result)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B3:
        if (w8 == 0) goto B12;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B5:
        if (x0 == 0) goto B14;
        TailCall(UnityEngine.GameObject.SetActive);

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B9:
        if (x20 == 0) goto B14;
        if (x0 == 0) goto B14;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (w8 != 0) goto B4;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    public void SetTargetGraphicEnable(bool enable)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

}
