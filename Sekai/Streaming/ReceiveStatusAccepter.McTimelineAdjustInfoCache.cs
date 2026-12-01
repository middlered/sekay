// Sekai.Streaming.ReceiveStatusAccepter.McTimelineAdjustInfoCache
namespace Sekai.Streaming;

class ReceiveStatusAccepter.McTimelineAdjustInfoCache
{
    static McTimelineAdjustInfoCache()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<CP.ExpandableCache<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    public McTimelineAdjustInfoCache()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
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

    public static ReceiveStatusAccepter.McTimelineAdjustInfoCache GetCache()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B8;

    B6:
        CP.ExpandableCache<__Il2CppFullySharedGenericType>.GetCache(/* … */);
        if (x0 == 0) goto B8;
        return Result();

    B8:
        UnresolvedCall();
    }

    public static ReceiveStatusAccepter.McTimelineAdjustInfoCache GetCache(ReceiveStatusAccepter.McTimelineAdjustInfo src)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x0 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B10;

    B6:
        CP.ExpandableCache<__Il2CppFullySharedGenericType>.GetCache(/* … */);
        if (x0 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x19 == 0) goto B10;
        return Result();

    B10:
        UnresolvedCall();
    }

    public static ReceiveStatusAccepter.McTimelineAdjustInfoCache GetCache(StatusData status)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x0 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B10;

    B6:
        CP.ExpandableCache<__Il2CppFullySharedGenericType>.GetCache(/* … */);
        if (x0 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x19 == 0) goto B10;
        return Result();

    B10:
        UnresolvedCall();
    }

    public static void RestoreCache(ReceiveStatusAccepter.McTimelineAdjustInfoCache cache)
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
        TailCall(Sekai.Streaming.ReceiveStatusAccepter.McTimelineAdjustInfoCache.RestoreCache);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.Streaming.ReceiveStatusAccepter.McTimelineAdjustInfoCache.RestoreCache);
    }

    public ReceiveStatusAccepter.McTimelineAdjustInfo get_Data()
    {
        return Result();
    }

    public bool get_InUseCache()
    {
        return Result();
    }

    public static ReceiveStatusAccepter.McTimelineAdjustInfo op_Implicit(ReceiveStatusAccepter.McTimelineAdjustInfoCache cache)
    {
        if (x0 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    private void set_Data(ReceiveStatusAccepter.McTimelineAdjustInfo value)
    {
        TailCall(Unresolved);
    }

    private void set_InUseCache(bool value)
    {
        return;
    }

}
