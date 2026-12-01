// Sekai.StampViewLocalSetting
namespace Sekai;

class StampViewLocalSetting
{
    public StampViewLocalSetting()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        StampUtility.GetAllFilteringIds(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        StampUtility.GetAllFilteringIds(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        StampUtility.GetAllFilteringIds(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        StampUtility.GetAllFilteringIds(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public static void Delete()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        PersistentDataUtility.Delete<__Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        TailCall(Unresolved);
    }

    public static void DeleteCache()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        TailCall(Unresolved);
    }

    public static StampViewLocalSetting LoadFromStorage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        return Result();

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        PersistentDataUtility.Load<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 != 0) goto B10;
        UnresolvedCall();
        CallConstructor<StampViewLocalSetting>(/* … */);
        if (x19 == 0) goto B9;

    B10:
        StampViewLocalSetting.SetDefaultValueIfNeeded(/* … */);
        UnresolvedCall();
        return Result();

    B9:
        UnresolvedCall();
    }

    public static void SaveToStorage(StampViewLocalSetting data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        PersistentDataUtility.Save<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);
    }

    private void SetDefaultValueIfNeeded()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (x8 == 0) goto B7;

    B2:
        if (x8 == 0) goto B12;

    B3:
        if (x8 == 0) goto B17;

    B4:
        if (x8 == 0) goto B22;

    B5:
        return;

    B6:
        UnresolvedCall();
        if (x8 != 0) goto B2;

    B7:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        StampUtility.GetAllFilteringIds(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        StampUtility.GetAllFilteringIds(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B4;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        StampUtility.GetAllFilteringIds(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B5;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        StampUtility.GetAllFilteringIds(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public StampLocalSetting get_CustomProfileStampSetting()
    {
        return Result();
    }

    public StampLocalSetting get_MultiLiveStampSetting()
    {
        return Result();
    }

    public StampLocalSetting get_ScreenStampSetting()
    {
        return Result();
    }

    public StampLocalSetting get_VirtualLiveStampSetting()
    {
        return Result();
    }

    public void set_CustomProfileStampSetting(StampLocalSetting value)
    {
        TailCall(Unresolved);
    }

    public void set_MultiLiveStampSetting(StampLocalSetting value)
    {
        TailCall(Unresolved);
    }

    public void set_ScreenStampSetting(StampLocalSetting value)
    {
        TailCall(Unresolved);
    }

    public void set_VirtualLiveStampSetting(StampLocalSetting value)
    {
        TailCall(Unresolved);
    }

}
