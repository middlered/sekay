// Sekai.LruAssetCache.Element<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>
namespace Sekai;

class LruAssetCache.Element<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>
{
    public Element(LruAssetCache<TKey, TAsset> cache, TKey key)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #0
        UnresolvedCall();
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.NE) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public void DecrementReference()
    {
        UnresolvedCall();
        // cmp w8, #0
        if (ArmCondition.LE) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B3;
        return;

    B3:
        UnresolvedCall();
        if (x8 == 0) goto B7;
        LruAssetCache.Element<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.SetAsNewestPendingUnload(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B7;
        TailCall(Sekai.LruAssetCache<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.UnloadExceededCache);

    B6:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.InvalidOperationException>(/* … */);
        UnresolvedCall();

    B7:
        UnresolvedCall();
    }

    public void IncrementReference()
    {
        UnresolvedCall();
        if (w8 != 0) goto B3;
        LruAssetCache.Element<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.RemoveFromPendingUnloadList(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        LruAssetCache.Element<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.UpdateLoad(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return;

    B4:
        UnresolvedCall();
    }

    private void Load()
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        LruAssetCache.Element<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.UpdateLoad(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);
        return;
    }

    private void RemoveFromPendingUnloadList()
    {
        UnresolvedCall();
        if (x8 == 0) goto B21;
        UnresolvedCall();
        if (x8 == 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        // cmp x21, x20
        // ccmp x24, x20, #0, eq
        // cmp x22, #0
        // ccmp x23, #0, #0, eq
        if (ArmCondition.NE) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        // cmp x21, x20
        // ccmp x24, x20, #4, ne
        if (ArmCondition.EQ) goto B22;
        return;

    B6:
        // cmp x21, x20
        if (ArmCondition.EQ) goto B11;
        // cmp x24, x20
        if (ArmCondition.EQ) goto B13;

    B8:
        if (x22 != 0) goto B15;

    B9:
        if (x23 != 0) goto B17;
        goto B19;

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B21;
        UnresolvedCall();
        // cmp x24, x20
        if (ArmCondition.NE) goto B8;

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B21;
        UnresolvedCall();
        if (x22 == 0) goto B9;

    B15:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B19;

    B17:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B21;
        return;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.InvalidOperationException>(/* … */);
        UnresolvedCall();
    }

    private void SetAsNewestPendingUnload()
    {
        LruAssetCache.Element<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.RemoveFromPendingUnloadList(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B11;
        UnresolvedCall();
        if (x21 == 0) goto B6;
        if (x0 == 0) goto B11;
        if (x21 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        goto B8;

    B6:
        if (x0 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B11;
        return;

    B11:
        UnresolvedCall();
    }

    public void Unload()
    {
        LruAssetCache.Element<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.RemoveFromPendingUnloadList(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        LruAssetCache.Element<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.UpdateLoad(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);
        return;
    }

    private UniTaskVoid UpdateLoad()
    {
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
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.NE) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public void add_LoadingStateChanged(Action<LruAssetCacheLoadingState, TAsset> value)
    {
        UnresolvedCall();
        goto B3;

    B1:

    B2:
        UnresolvedCall();
        UnresolvedCall();
        // cmp x0, x22
        if (ArmCondition.EQ) goto B8;

    B3:
        System.Delegate.Combine(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x23 == 0) goto B1;
        UnresolvedCall();
        if (x0 != 0) goto B2;
        UnresolvedCall();

    B8:
        return;
    }

    private LruAssetCache<TKey, TAsset> get_Cache()
    {
        UnresolvedCall();
        return Result();
    }

    private TKey get_Key()
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public TAsset get_LoadedAsset()
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public LruAssetCacheLoadingState get_LoadingState()
    {
        UnresolvedCall();
        return Result();
    }

    public LruAssetCache<TKey, TAsset>.Element get_NewerPendingUnload()
    {
        UnresolvedCall();
        return Result();
    }

    public LruAssetCache<TKey, TAsset>.Element get_OlderPendingUnload()
    {
        UnresolvedCall();
        return Result();
    }

    public void remove_LoadingStateChanged(Action<LruAssetCacheLoadingState, TAsset> value)
    {
        UnresolvedCall();
        goto B3;

    B1:

    B2:
        UnresolvedCall();
        UnresolvedCall();
        // cmp x0, x22
        if (ArmCondition.EQ) goto B8;

    B3:
        System.Delegate.Remove(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x23 == 0) goto B1;
        UnresolvedCall();
        if (x0 != 0) goto B2;
        UnresolvedCall();

    B8:
        return;
    }

    private void set_LoadedAsset(TAsset value)
    {
        // cmp w8, #0
        UnresolvedCall();
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.NE) goto B2;
        return;

    B2:
        UnresolvedCall();
    }

    private void set_LoadingState(LruAssetCacheLoadingState value)
    {
        UnresolvedCall();
        // cmp w8, w22
        if (ArmCondition.EQ) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 31)) != 0) goto B4;

    B4:
        CallIndirect(x8);

    B5:
        // cmp x9, x8
        if (ArmCondition.NE) goto B7;
        return;

    B7:
        UnresolvedCall();
    }

    private void set_NewerPendingUnload(LruAssetCache<TKey, TAsset>.Element value)
    {
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private void set_OlderPendingUnload(LruAssetCache<TKey, TAsset>.Element value)
    {
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

}
