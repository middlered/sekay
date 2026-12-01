// Sekai.ImageCache.ImageDownloaderManager
namespace Sekai.ImageCache;

class ImageDownloaderManager
{
    public ImageDownloaderManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<ImageCache.ImageCacheMetaInfos>(/* … */);
        UnresolvedCall();
        TailCall(CP.SingletonMonoBehaviour<object>..ctor);
    }

    private IImageDownloadHandler CreateDownloadHandler(ImageDownloadRequestParameter request)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B15;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B30;
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        goto B39;

    B30:
        goto B38;

    B10:
        if (x0 == 0) goto B15;
        ImageCache.ImageCacheMetaInfos.HasCached(/* … */);
        if (w0 == 0) goto B38;
        goto B39;

    B38:

    B39:
        UnresolvedCall();
        CallConstructor<ImageCache.BaseImageLoader>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B15:
        UnresolvedCall();
    }

    public void DeleteExpiredCache(Func<ImageCacheMeta, bool> predict)
    {
        if ((w8 & (1UL << 0)) != 0) goto B108;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B108:
        UnresolvedCall();
        CallConstructor<ImageCache.ImageCacheMetaInfos>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x25 == 0) goto B72;
        UnresolvedCall();
        if (x8 == 0) goto B72;
        if (x0 == 0) goto B72;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B8:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B58;
        if ((w9 & (1UL << 0)) != 0) goto B96;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B96:
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B97;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B18;
        goto B110;

    B97:
        if ((w9 & (1UL << 0)) != 0) goto B110;

    B18:
        UnresolvedCall();

    B110:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B114;
        CallIndirect(x8);
        if ((w8 & (1UL << 0)) == 0) goto B117;
        UnresolvedCall();
        CallConstructor<ImageCache.ImageCache>(/* … */);
        if (x23 == 0) goto B67;
        if (x24 == 0) goto B66;
        UnresolvedCall();
        UnresolvedCall();
        ImageCache.ImageCache.Delete(/* … */);
        goto B8;

    B114:
        if (x23 == 0) goto B65;
        ImageCache.ImageCacheMeta.HasExpired(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B118;
        UnresolvedCall();
        CallConstructor<ImageCache.ImageCache>(/* … */);
        if (x24 == 0) goto B69;
        UnresolvedCall();
        UnresolvedCall();
        ImageCache.ImageCache.Delete(/* … */);
        goto B8;

    B117:
        if ((w9 & (1UL << 0)) != 0) goto B99;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B41;
        goto B42;

    B118:
        if ((w9 & (1UL << 0)) != 0) goto B102;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B50;
        goto B51;

    B99:
        if ((w9 & (1UL << 0)) != 0) goto B42;

    B41:
        UnresolvedCall();

    B42:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B100;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B46;
        goto B119;

    B100:
        if ((w9 & (1UL << 0)) != 0) goto B119;

    B46:
        UnresolvedCall();

    B119:
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B68;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B8;

    B102:
        if ((w9 & (1UL << 0)) != 0) goto B51;

    B50:
        UnresolvedCall();

    B51:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B103;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B55;
        goto B121;

    B103:
        if ((w9 & (1UL << 0)) != 0) goto B121;

    B55:
        UnresolvedCall();

    B121:
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B70;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B8;

    B58:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B123:
        UnresolvedCall();
        if (x0 == 0) goto B72;
        ImageCache.ImageCacheMetaInfos.Save(/* … */);
        return;

    B65:
        UnresolvedCall();
        goto B71;

    B66:
        UnresolvedCall();
        goto B71;

    B67:
        UnresolvedCall();
        goto B71;

    B68:
        UnresolvedCall();
        goto B71;

    B69:
        UnresolvedCall();
        goto B71;

    B70:
        UnresolvedCall();

    B71:

    B72:
        UnresolvedCall();
        goto B105;
        goto B105;
        goto B105;
        goto B105;
        goto B105;
        goto B105;
        goto B105;
        goto B105;
        goto B105;
        goto B105;
        goto B105;
        goto B105;
        goto B105;
        goto B105;
        goto B105;
        goto B105;
        goto B105;
        goto B105;
        goto B105;
        goto B105;

    B105:
        // cmp w1, #1
        if (ArmCondition.NE) goto B107;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B123;
        UnresolvedCall();

    B107:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void InitializeConfig()
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B7:
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B9:
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private void LoadCacheMeta()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.ImageCache.ImageCacheMetaInfos.Load);

    B5:
        UnresolvedCall();
    }

    protected override void OnInitialize()
    {
        if (x0 == 0) goto B6;
        ImageCache.ImageCacheMetaInfos.Load(/* … */);
        ImageCache.ImageDownloaderManager.DeleteExpiredCache(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B10;
        if (w8 == 0) goto B11;

    B9:
        TailCall(Unresolved);

    B10:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B11:
        UnresolvedCall();
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    public void RegisterHandler(string assetName, IImageDownloadHandler handler)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item);

    B4:
        UnresolvedCall();
    }

    public void RequestDownload(ImageDownloadRequestParameter request)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x19 != 0) goto B6;
        goto B22;

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x19 == 0) goto B22;

    B6:
        if (x0 == 0) goto B22;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B14;
        if (x20 == 0) goto B22;
        if (x9 == 0) goto B19;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B11;
        goto B19;

    B14:
        ImageCache.ImageDownloaderManager.CreateDownloadHandler(/* … */);
        if (x0 == 0) goto B22;
        if (x9 == 0) goto B19;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B17;

    B19:
        UnresolvedCall();
        goto B21;

    B20:

    B21:
        CallIndirect(x8);
        return;

    B22:
        UnresolvedCall();
    }

    public void SaveCache()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B50;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B7:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B38;
        if ((w9 & (1UL << 0)) != 0) goto B71;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B79;

    B71:
        if ((w9 & (1UL << 0)) != 0) goto B79;

    B12:
        UnresolvedCall();

    B79:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B72;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B17;
        goto B80;

    B72:
        if ((w9 & (1UL << 0)) != 0) goto B80;

    B17:
        UnresolvedCall();

    B80:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B46;
        UnresolvedCall();
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        _ = System.DateTime.Today;
        System.DateTime.AddDays(/* … */);
        if (x0 == 0) goto B47;
        ImageCache.ImageCacheMetaInfos.AddCacheMeta(/* … */);
        UnresolvedCall();
        CallConstructor<ImageCache.ImageCache>(/* … */);
        if (x20 == 0) goto B45;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B73;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B27;
        goto B84;

    B73:
        if ((w9 & (1UL << 0)) != 0) goto B84;

    B27:
        UnresolvedCall();

    B84:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B48;
        if (x9 == 0) goto B33;

    B31:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B35;
        if (ArmCondition.NE) goto B31;

    B33:
        UnresolvedCall();
        goto B85;

    B35:

    B85:
        CallIndirect(x8);
        UnityEngine.ImageConversion.EncodeToPNG(/* … */);
        UnresolvedCall();
        ImageCache.ImageCache.Save(/* … */);
        goto B7;

    B38:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B86:
        if (x0 == 0) goto B50;
        ImageCache.ImageCacheMetaInfos.Save(/* … */);
        return;

    B45:
        UnresolvedCall();
        goto B49;

    B46:
        UnresolvedCall();
        goto B49;

    B47:
        UnresolvedCall();
        goto B49;

    B48:
        UnresolvedCall();

    B49:

    B50:
        UnresolvedCall();
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;

    B74:
        // cmp w1, #1
        if (ArmCondition.NE) goto B77;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B86;
        UnresolvedCall();

    B77:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public UniTask SaveCacheAsync(CancellationToken token)
    {
        // Async MoveNext: 2296 bytes, 130 blocks, 48 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x2
        // Async call: Sekai.ImageCache.ImageCache..ctor x1
        // Async call: Sekai.ImageCache.ImageCache.Save x1
        // Async call: Sekai.ImageCache.ImageCacheMetaInfos.AddCacheMeta x1
        // Async call: Sekai.ImageCache.ImageCacheMetaInfos.Save x1
        // Async call: System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator x1
        // Async call: System.DateTime.AddDays x1
        // Async call: System.DateTime.get_Today x1
        // Async call: System.Object..ctor x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x2
        // Async call: UnityEngine.ImageConversion.EncodeToPNG x1
        // Generated implementations: 2, 2308 bytes total.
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

    private bool TryGetDownloadHandler(ImageDownloadRequestParameter request, out IImageDownloadHandler handler)
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x19 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue);

    B5:
        UnresolvedCall();
    }

}
