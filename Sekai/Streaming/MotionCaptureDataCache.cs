// Sekai.Streaming.MotionCaptureDataCache
namespace Sekai.Streaming;

class MotionCaptureDataCache
{
    static MotionCaptureDataCache()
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

    public MotionCaptureDataCache()
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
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

    public static MotionCaptureDataCache GetCache()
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

    public static MotionCaptureDataCache GetCache(MotionCaptureData data)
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
        if (x20 == 0) goto B9;
        if (x0 == 0) goto B9;
        Streaming.MotionCaptureData.Copy(/* … */);
        return Result();

    B9:
        UnresolvedCall();
    }

    public static CacheHolder<MotionCaptureDataCache> GetCacheHolder()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Streaming.MotionCaptureDataCache.GetCache(/* … */);
        CallConstructor<CP.CacheHolder<__Il2CppFullySharedGenericType>>(/* … */);
        return Result();
    }

    public static void RestoreCache(MotionCaptureDataCache cache)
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
        TailCall(Sekai.Streaming.MotionCaptureDataCache.RestoreCache);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.Streaming.MotionCaptureDataCache.RestoreCache);
    }

    public MotionCaptureData get_Data()
    {
        return Result();
    }

    public bool get_InUseCache()
    {
        return Result();
    }

    public static MotionCaptureData op_Implicit(MotionCaptureDataCache cache)
    {
        if (x0 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    private void set_Data(MotionCaptureData value)
    {
        TailCall(Unresolved);
    }

    private void set_InUseCache(bool value)
    {
        return;
    }

}
