// Sekai.MVCacheSettingData
namespace Sekai;

class MVCacheSettingData
{
    public MVCacheSettingData()
    {
        TailCall(System.Object..ctor);
    }

    public void AddCache2DMVEntry(int musicId, int variantId)
    {
        // Generated implementations: 1, 60 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        if (x19 == 0) goto B15;
        if (w22 != 0) goto B6;
        if (x0 == 0) goto B6;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();

    B8:
        if (x21 != 0) goto B10;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Exists(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B15;
        UnresolvedCall();

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    public void AddCache3DMVId(int id)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        if (x0 == 0) goto B7;
        UnresolvedCall();

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public void AddCacheOriginalMVId(int id)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        if (x0 == 0) goto B7;
        UnresolvedCall();

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public List<int> GetCacheMVIdsByCategory(MusicCategory category)
    {
        if (w1 == 0) goto B12;
        // cmp w1, #4
        if (ArmCondition.EQ) goto B11;
        // cmp w1, #1
        if (ArmCondition.NE) goto B13;
        return Result();

    B11:
        return Result();

    B12:
        return Result();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public int GetMVCacheSettingToggleIndexByCategory(MusicCategory category)
    {
        if (w1 == 0) goto B12;
        // cmp w1, #4
        if (ArmCondition.EQ) goto B11;
        // cmp w1, #1
        if (ArmCondition.NE) goto B13;
        return Result();

    B11:
        return Result();

    B12:
        return Result();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public List<MVCacheEntry> GetOrCreateCache2DMVEntries()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (x0 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 != 0) goto B2;

    B4:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public void SetCache2DMVEntries(List<MVCacheEntry> entries)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (x20 == 0) goto B5;

    B2:
        if (x19 == 0) goto B6;

    B3:
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B2;

    B5:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public void SetCacheMVIds(MusicCategory category, List<int> ids)
    {
        if (w1 == 0) goto B11;
        // cmp w1, #4
        if (ArmCondition.EQ) goto B10;
        // cmp w1, #1
        if (ArmCondition.NE) goto B6;
        TailCall(Unresolved);

    B10:
        TailCall(Unresolved);

    B11:
        TailCall(Unresolved);

    B6:
        return;
    }

    public List<MVCacheEntry> get_Cache2DMVEntries()
    {
        return Result();
    }

    public List<int> get_Cache2DMVIds()
    {
        return Result();
    }

    public List<int> get_Cache3DMVIds()
    {
        return Result();
    }

    public List<int> get_CacheOriginalMVIds()
    {
        return Result();
    }

    public int get_MVCacheSettingToggleIndexBy2D()
    {
        return Result();
    }

    public int get_MVCacheSettingToggleIndexBy3D()
    {
        return Result();
    }

    public int get_MVCacheSettingToggleIndexByOriginal()
    {
        return Result();
    }

    public void set_Cache2DMVEntries(List<MVCacheEntry> value)
    {
        TailCall(Unresolved);
    }

    public void set_Cache2DMVIds(List<int> value)
    {
        TailCall(Unresolved);
    }

    public void set_Cache3DMVIds(List<int> value)
    {
        TailCall(Unresolved);
    }

    public void set_CacheOriginalMVIds(List<int> value)
    {
        TailCall(Unresolved);
    }

    public void set_MVCacheSettingToggleIndexBy2D(int value)
    {
        return;
    }

    public void set_MVCacheSettingToggleIndexBy3D(int value)
    {
        return;
    }

    public void set_MVCacheSettingToggleIndexByOriginal(int value)
    {
        return;
    }

}
