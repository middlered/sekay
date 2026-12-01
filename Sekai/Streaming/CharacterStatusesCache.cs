// Sekai.Streaming.CharacterStatusesCache
namespace Sekai.Streaming;

class CharacterStatusesCache
{
    static CharacterStatusesCache()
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

    public CharacterStatusesCache()
    {
        // Generated implementations: 1, 88 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x21 != 0) goto B8;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B8:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B10;
        UnresolvedCall();
        TailCall(System.Object..ctor);

    B10:
        UnresolvedCall();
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

    public static CharacterStatusesCache GetCache()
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
        if (x8 == 0) goto B8;
        return Result();

    B8:
        UnresolvedCall();
    }

    public static CharacterStatusesCache GetCache(CharacterStatus[] src)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x0 != 0) goto B6;
        goto B17;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B17;

    B6:
        CP.ExpandableCache<__Il2CppFullySharedGenericType>.GetCache(/* … */);
        if (x20 == 0) goto B17;
        if (x19 == 0) goto B17;
        if (x9 == 0) goto B17;
        // cmp w8, w9
        // cmp w10, #1
        if (ArmCondition.LT) goto B16;
        // cmp x9, x8

    B11:
        if (x8 == 0) goto B17;
        // cmp w21, w9
        if (ArmCondition.HS) goto B18;
        // cmp w21, w9
        if (ArmCondition.HS) goto B18;
        if (x0 == 0) goto B17;
        Streaming.CharacterStatus.Copy(/* … */);
        // cmp w23, w21
        if (ArmCondition.NE) goto B11;

    B16:
        return Result();

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
    }

    public static CacheHolder<CharacterStatusesCache> GetCacheHolder()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Streaming.CharacterStatusesCache.GetCache(/* … */);
        CallConstructor<CP.CacheHolder<__Il2CppFullySharedGenericType>>(/* … */);
        return Result();
    }

    public static void RestoreCache(CharacterStatusesCache cache)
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
        TailCall(Sekai.Streaming.CharacterStatusesCache.RestoreCache);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.Streaming.CharacterStatusesCache.RestoreCache);
    }

    public CharacterStatus[] get_Data()
    {
        return Result();
    }

    public bool get_InUseCache()
    {
        return Result();
    }

    public int get_ValidCount()
    {
        return Result();
    }

    public static CharacterStatus[] op_Implicit(CharacterStatusesCache cache)
    {
        if (x0 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    private void set_Data(CharacterStatus[] value)
    {
        TailCall(Unresolved);
    }

    private void set_InUseCache(bool value)
    {
        return;
    }

    private void set_ValidCount(int value)
    {
        return;
    }

}
