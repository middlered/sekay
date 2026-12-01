// Sekai.Streaming.MotionDataCache
namespace Sekai.Streaming;

class MotionDataCache
{
    static MotionDataCache()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<CP.ExpandableCache<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public MotionDataCache()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<Streaming.MotionData>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public static void ClearCache()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x0 == 0) goto B6;

    B3:
        TailCall(CP.ExpandableCache<__Il2CppFullySharedGenericType>.Clear);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static MotionDataCache GetCache()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x0 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B9;

    B6:
        CP.ExpandableCache<__Il2CppFullySharedGenericType>.GetCache(/* … */);
        if (x19 == 0) goto B9;
        if (x0 == 0) goto B9;
        CallIndirect(x9);
        return Result();

    B9:
        UnresolvedCall();
    }

    public static CacheHolder<MotionDataCache> GetCacheHolder()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Streaming.MotionDataCache.GetCache(/* … */);
        CallConstructor<CP.CacheHolder<__Il2CppFullySharedGenericType>>(/* … */);
        return Result();
    }

    public static void RestoreCache(MotionDataCache cache)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x0 == 0) goto B9;
        TailCall(CP.ExpandableCache<__Il2CppFullySharedGenericType>.RestoreCache);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void RestoreCache()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.Streaming.MotionDataCache.RestoreCache);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.Streaming.MotionDataCache.RestoreCache);
    }

    public MotionData get_Data()
    {
        return Result();
    }

    public bool get_InUseCache()
    {
        return Result();
    }

    public static MotionData op_Implicit(MotionDataCache cache)
    {
        if (x0 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    private void set_Data(MotionData value)
    {
        TailCall(Unresolved);
    }

    private void set_InUseCache(bool value)
    {
        return;
    }

}
