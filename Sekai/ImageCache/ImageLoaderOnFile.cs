// Sekai.ImageCache.ImageLoaderOnFile
namespace Sekai.ImageCache;

class ImageLoaderOnFile
{
    public ImageLoaderOnFile(string assetName, IRegisterHandler register)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public void DownloadImageAsTexture2D(ImageDownloadRequestParameter request)
    {
        if ((w8 & (1UL << 0)) == 0) goto B37;
        if ((w8 & (1UL << 0)) == 0) goto B38;

    B34:
        if (w8 == 0) goto B39;

    B35:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B4:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B23;
        TailJumpIndirect(x3);

    B37:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B34;

    B38:
        UnresolvedCall();
        if (w8 != 0) goto B35;

    B39:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B4;

    B10:
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        PersistentDataUtility.LoadSpecifiedFile<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B16;
        if ((w8 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();

    B43:
        ImageCache.ImageCache.GetSizeOfImage(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Texture2D>(/* … */);
        UnityEngine.ImageConversion.LoadImage(/* … */);
        goto B17;

    B16:

    B17:
        UnresolvedCall();
        if (w8 == 0) goto B20;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B45;

    B44:
        ImageCache.ImageLoaderOnFile.OnError(/* … */);
        goto B46;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B44;

    B45:
        ImageCache.ImageLoaderOnFile.OnSuccess(/* … */);

    B46:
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
