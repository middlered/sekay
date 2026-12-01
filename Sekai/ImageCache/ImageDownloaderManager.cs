// Sekai.ImageCache.ImageDownloaderManager
namespace Sekai.ImageCache;

class ImageDownloaderManager
{
    public ImageDownloaderManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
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
        if (ArmCondition.EQ) goto B6;
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        goto B31;

    B6:
        goto B32;

    B7:
        if (x22 == 0) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B32;

    B31:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B32:
        UnresolvedCall();
        CallConstructor<ImageCache.ImageLoaderOnServer>(/* … */);
        return Result();

    B15:
        UnresolvedCall();
    }

    public void DeleteExpiredCache(Func<ImageCacheMeta, bool> predict)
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
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x25 == 0) goto B72;
        UnresolvedCall();
        if (x8 == 0) goto B72;
        if (x0 == 0) goto B72;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B8;

    B6:
        if (w8 == 0) goto B101;

    B7:
        PersistentDataUtility.DeleteSpecifiedFile<__Il2CppFullySharedGenericType>(/* … */);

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
        goto B19;

    B97:
        if ((w9 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B25;
        CallIndirect(x8);
        if ((w8 & (1UL << 0)) == 0) goto B33;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x26 == 0) goto B66;
        if (x27 == 0) goto B67;
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        goto B6;

    B25:
        if (x26 == 0) goto B65;
        ImageCache.ImageCacheMeta.HasExpired(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B36;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x27 == 0) goto B70;
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B30:
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        PersistentDataUtility.DeleteSpecifiedFile<__Il2CppFullySharedGenericType>(/* … */);
        goto B8;

    B33:
        if ((w9 & (1UL << 0)) != 0) goto B99;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B41;
        goto B42;

    B36:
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
        goto B47;

    B100:
        if ((w9 & (1UL << 0)) != 0) goto B47;

    B46:
        UnresolvedCall();

    B47:
        UnresolvedCall();
        UnresolvedCall();
        if (x26 == 0) goto B68;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B8;

    B101:
        UnresolvedCall();
        goto B7;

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
        goto B56;

    B103:
        if ((w9 & (1UL << 0)) != 0) goto B56;

    B55:
        UnresolvedCall();

    B56:
        UnresolvedCall();
        UnresolvedCall();
        if (x26 == 0) goto B69;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B8;

    B58:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B104:
        UnresolvedCall();
        if (x19 == 0) goto B72;
        if ((w8 & (1UL << 0)) != 0) goto B62;
        UnresolvedCall();
        UnresolvedCall();

    B62:
        if (w8 != 0) goto B64;
        UnresolvedCall();

    B64:
        PersistentDataUtility.Save<__Il2CppFullySharedGenericType>(/* … */);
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
        if (x22 == 0) goto B104;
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
        goto B7;

    B4:

    B5:
        if (w8 == 0) goto B34;

    B6:
        PersistentDataUtility.SaveIntoNewDirectory<__Il2CppFullySharedGenericType>(/* … */);

    B7:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B38;
        if ((w9 & (1UL << 0)) != 0) goto B71;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B71:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B72;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B72:
        if ((w9 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B46;
        UnresolvedCall();
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        _ = System.DateTime.Today;
        System.DateTime.AddDays(/* … */);
        if (x0 == 0) goto B47;
        ImageCache.ImageCacheMetaInfos.AddCacheMeta(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B45;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B73;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B27;
        goto B28;

    B73:
        if ((w9 & (1UL << 0)) != 0) goto B28;

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
        if (x25 == 0) goto B48;
        if (x9 == 0) goto B33;

    B31:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B35;
        if (ArmCondition.NE) goto B31;

    B33:
        UnresolvedCall();
        goto B36;

    B34:
        UnresolvedCall();
        goto B6;

    B35:

    B36:
        CallIndirect(x8);
        UnityEngine.ImageConversion.EncodeToPNG(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        goto B4;

    B38:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B39:
        if (x19 == 0) goto B50;
        if ((w8 & (1UL << 0)) != 0) goto B42;
        UnresolvedCall();
        UnresolvedCall();

    B42:
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        PersistentDataUtility.Save<__Il2CppFullySharedGenericType>(/* … */);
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
        if (x21 == 0) goto B39;
        UnresolvedCall();

    B77:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public UniTask SaveCacheAsync(CancellationToken token)
    {
        // Async MoveNext: 2484 bytes, 138 blocks, 52 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x2
        // Async call: Sekai.ImageCache.ImageCacheMetaInfos.AddCacheMeta x1
        // Async call: Sekai.PersistentDataUtility.Save<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.PersistentDataUtility.SaveIntoNewDirectory<__Il2CppFullySharedGenericType> x1
        // Async call: System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator x1
        // Async call: System.DateTime.AddDays x1
        // Async call: System.DateTime.get_Today x1
        // Async call: System.Object..ctor x2
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x2
        // Async call: UnityEngine.ImageConversion.EncodeToPNG x1
        // Generated implementations: 2, 2496 bytes total.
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
