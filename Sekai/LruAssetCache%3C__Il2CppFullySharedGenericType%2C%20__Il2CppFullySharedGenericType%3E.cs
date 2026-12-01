// Sekai.LruAssetCache<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>
namespace Sekai;

class LruAssetCache<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>
{
    protected LruAssetCache(int maxCachedAssetCount, string logName)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    public void Clear()
    {
        if (x0 == 0) goto B15;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B3:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        if ((w9 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B8;
        goto B9;

    B21:
        if ((w9 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B14;
        LruAssetCache.Element<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Unload(/* … */);
        goto B3;

    B11:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 != 0) goto B24;

    B12:
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        return;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        goto B22;
        goto B22;

    B22:
        // cmp w1, #1
        if (ArmCondition.NE) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B12;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Dispose()
    {
        return;
    }

    public LruAssetCacheHandle<TAsset> GetHandle(TKey key)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #0
        UnresolvedCall();
        if (x27 == 0) goto B27;
        if ((w9 & (1UL << 31)) != 0) goto B5;

    B5:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if (x0 == 0) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B11;
        if (x26 == 0) goto B12;

    B9:
        // cmp x9, x8
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B13;
        goto B24;

    B11:
        UnresolvedCall();
        if (x26 != 0) goto B9;

    B12:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B24;

    B13:
        if (x0 == 0) goto B27;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.NE) goto B24;

    B15:
        // cmp w8, #0
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        if ((w9 & (1UL << 31)) != 0) goto B19;
        goto B20;

    B19:
        UnresolvedCall();

    B20:
        CallConstructor<LruAssetCache.Element<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        // cmp w8, #0
        UnresolvedCall();
        if (x22 == 0) goto B27;
        if ((w9 & (1UL << 31)) != 0) goto B23;

    B23:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B24:
        if (x0 == 0) goto B27;
        LruAssetCache.Element<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.IncrementReference(/* … */);
        CallConstructor<LruAssetCacheHandle<__Il2CppFullySharedGenericType>>(/* … */);
        // cmp x9, x8
        if (ArmCondition.NE) goto B28;
        return Result();

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
    }

    private void UnloadExceededCache()
    {
        // cmp w8, w9
        // cmp w8, #0
        // cmp w21, #1
        // ccmp x0, #0, #4, ge
        if (ArmCondition.EQ) goto B4;

    B2:
        LruAssetCache.Element<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Unload(/* … */);
        // cmp w22, w21
        if (ArmCondition.GE) goto B4;
        if (x0 != 0) goto B2;

    B4:
        return;
    }

    protected bool get_IsDisposed()
    {
        return Result();
    }

    public string get_LogName()
    {
        return Result();
    }

    public int get_MaxCachedAssetCount()
    {
        return Result();
    }

    private LruAssetCache<TKey, TAsset>.Element get_NewestPendingUnload()
    {
        return Result();
    }

    private LruAssetCache<TKey, TAsset>.Element get_OldestPendingUnload()
    {
        return Result();
    }

    private void set_IsDisposed(bool value)
    {
        return;
    }

    public void set_MaxCachedAssetCount(int value)
    {
        // cmp w8, w1
        if (ArmCondition.EQ) goto B9;
        // cmp w8, w9
        // cmp w8, #0
        // cmp w20, #1
        // ccmp x0, #0, #4, ge
        if (ArmCondition.EQ) goto B8;

    B3:
        LruAssetCache.Element<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Unload(/* … */);
        // cmp w22, w20
        if (ArmCondition.GE) goto B8;
        if (x0 != 0) goto B3;

    B8:

    B9:
        return;
    }

    private void set_NewestPendingUnload(LruAssetCache<TKey, TAsset>.Element value)
    {
        TailCall(Unresolved);
    }

    private void set_OldestPendingUnload(LruAssetCache<TKey, TAsset>.Element value)
    {
        TailCall(Unresolved);
    }

}
