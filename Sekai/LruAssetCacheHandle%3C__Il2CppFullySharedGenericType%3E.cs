// Sekai.LruAssetCacheHandle<__Il2CppFullySharedGenericType>
namespace Sekai;

class LruAssetCacheHandle<__Il2CppFullySharedGenericType>
{
    public LruAssetCacheHandle(ILruAssetCacheElement<TAsset> element)
    {
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if ((w8 & (1UL << 0)) == 0) goto B10;

    B2:
        if (w8 == 0) goto B11;

    B3:
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B4:
        UnresolvedCall();

    B5:
        LruAssetCacheHandle.InternalHandle<__Il2CppFullySharedGenericType>.GetNewInternalHandle(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        return Result();

    B9:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B10:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B11:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B4;
        goto B5;

    B13:
        UnresolvedCall();
    }

    private void AssertValid()
    {
        if ((w9 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        LruAssetCacheHandle<__Il2CppFullySharedGenericType>.IsValid(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ObjectDisposedException>(/* … */);
        UnresolvedCall();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        LruAssetCacheHandle<__Il2CppFullySharedGenericType>.IsValid(/* … */);
        if (w0 == 0) goto B7;
        if (x20 == 0) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        TailCall(Sekai.LruAssetCacheHandle.InternalHandle<__Il2CppFullySharedGenericType>.Dispose);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public UniTask<LruAssetCacheHandle<TAsset>.Result> GetResultAsync()
    {
        if ((w9 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        goto B3;

    B2:

    B3:
        if ((w9 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        LruAssetCacheHandle<__Il2CppFullySharedGenericType>.AssertValid(/* … */);
        if (x22 == 0) goto B10;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        LruAssetCacheHandle.InternalHandle<__Il2CppFullySharedGenericType>.GetResultAsync(/* … */);
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.NE) goto B11;
        return Result();

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
    }

    public bool IsValid()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B6:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B25;
        if ((w9 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B25:
        if ((w9 & (1UL << 0)) == 0) goto B19;

    B26:
        if ((w9 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B11:
        if ((w8 & (1UL << 0)) == 0) goto B6;
        goto B24;

    B28:
        if ((w9 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B26;

    B19:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        // cmp w19, w21
        return Result();
    }

    public LruAssetCacheLoadingState get_State()
    {
        if (x19 == 0) goto B4;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        TailCall(Sekai.LruAssetCacheHandle.InternalHandle<__Il2CppFullySharedGenericType>.get_State);

    B4:
        return Result();
    }

}
