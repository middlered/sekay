// Sekai.ImageCache.ImageLoaderOnFile
namespace Sekai.ImageCache;

class ImageLoaderOnFile
{
    public ImageLoaderOnFile(string assetName, IRegisterHandler register)
    {
        CallConstructor<ImageCache.BaseImageLoader>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public void DownloadImageAsTexture2D(ImageDownloadRequestParameter request)
    {
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B26:
        _ = ImageCache.BaseImageLoader.OnMemory;
        if (w0 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B23;
        TailJumpIndirect(x3);

    B10:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        PersistentDataUtility.LoadSpecifiedFile<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B16;
        ImageCache.ImageCache.ConvertToTex2D(/* … */);
        goto B17;

    B16:

    B17:
        UnresolvedCall();
        if (w8 == 0) goto B20;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B31;

    B30:
        ImageCache.ImageLoaderOnFile.OnError(/* … */);
        return;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B30;

    B31:
        ImageCache.ImageLoaderOnFile.OnSuccess(/* … */);
        return;

    B23:
        UnresolvedCall();
    }

    private void OnError(ImageDownloadRequestParameter request)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B5;
        TailJumpIndirect(x3);

    B5:
        UnresolvedCall();
    }

    private void OnSuccess(ImageDownloadRequestParameter request)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B12;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B12;
        TailJumpIndirect(x3);

    B12:
        UnresolvedCall();
    }

    public void UnloadAsset()
    {
        TailCall(Unresolved);
    }

    public Texture2D get_ResultTex2D()
    {
        return Result();
    }

}
