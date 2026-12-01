// Sekai.MVCacheSettingData
namespace Sekai;

class MVCacheSettingData
{
    public MVCacheSettingData()
    {
        TailCall(System.Object..ctor);
    }

    public void AddCacheMVId(MusicCategory category, int id)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w21, #4
        if (ArmCondition.EQ) goto B13;
        // cmp w21, #1
        if (ArmCondition.EQ) goto B9;
        if (w21 != 0) goto B17;
        if (x0 == 0) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        if (x0 != 0) goto B16;
        goto B18;

    B9:
        if (x0 == 0) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        if (x0 != 0) goto B16;
        goto B18;

    B13:
        if (x0 == 0) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        if (x0 == 0) goto B18;

    B16:
        UnresolvedCall();

    B17:
        return;

    B18:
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
