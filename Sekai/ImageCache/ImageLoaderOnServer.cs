// Sekai.ImageCache.ImageLoaderOnServer
namespace Sekai.ImageCache;

class ImageLoaderOnServer
{
    static ImageLoaderOnServer()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();

    B3:
        TailCall(Unresolved);
    }

    public ImageLoaderOnServer(string assetName, IRegisterHandler register)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private string BuildAccessUrl()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if (w0 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B10;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        MasterDataManager.GetMasterConfigToString(/* … */);
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = EnvironmentConfig.SekaiWebDomain;
        if (x20 == 0) goto B22;
        if (w8 == 0) goto B21;
        UnresolvedCall();
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B21;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B21;
        UnresolvedCall();
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B21;
        UnresolvedCall();
        // cmp w8, #4
        if (ArmCondition.LS) goto B21;
        UnresolvedCall();
        TailCall(System.String.Concat);

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
    }

    private IEnumerator DownloadCoroutine(ImageDownloadRequestParameter request)
    {
        // Generated implementations: 6, 1332 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void DownloadImageAsTexture2D(ImageDownloadRequestParameter request)
    {
        if ((w8 & (1UL << 0)) == 0) goto B28;
        if ((w8 & (1UL << 0)) == 0) goto B29;

    B24:
        if (w8 == 0) goto B30;

    B25:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B26:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B16;
        TailJumpIndirect(x3);

    B28:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B29:
        UnresolvedCall();
        if (w8 != 0) goto B25;

    B30:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B26;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = ScreenManager.Instance;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B16;
        TailCall(Sekai.ScreenManager.StartCoroutineInExternal);

    B16:
        UnresolvedCall();
    }

    private void OnError(ImageDownloadRequestParameter request, UnityWebRequestClient client)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B20;
        if (x8 == 0) goto B20;
        // cmp w8, #0xa
        if (ArmCondition.HI) goto B38;
        // tst w8, w9
        if (ArmCondition.EQ) goto B8;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B20;
        goto B40;

    B8:
        // tst w8, w9

    B38:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B20;

    B40:
        UnresolvedCall();
        UnresolvedCall();
        ImageCache.ImageLoaderOnServer.BuildAccessUrl(/* … */);
        System.String.Concat(/* … */);
        if (x8 == 0) goto B21;
        if ((w8 & (1UL << 0)) == 0) goto B22;

    B13:
        if (w8 == 0) goto B23;

    B14:
        if ((w8 & (1UL << 0)) == 0) goto B18;
        if (w8 == 0) goto B43;

    B41:
        CP.LogUtility.LogError(/* … */);
        if (x8 == 0) goto B20;

    B42:
        TailJumpIndirect(x3);

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B41;

    B43:
        UnresolvedCall();
        CP.LogUtility.LogError(/* … */);
        if (x8 != 0) goto B42;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B23:
        UnresolvedCall();
        goto B14;
    }

    private void OnSuccess(ImageDownloadRequestParameter request, UnityWebRequestClient client)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B13;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 != 0) goto B16;
        goto B13;

    B9:
        CallIndirect(x8);
        if (x21 == 0) goto B13;

    B16:
        _ = CP.UnityWebRequestClient.ResponseTexture;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B13;
        TailJumpIndirect(x3);

    B13:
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
