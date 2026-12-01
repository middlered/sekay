// Sekai.MyListLastSelectConfig
namespace Sekai;

class MyListLastSelectConfig
{
    public MyListLastSelectConfig()
    {
        CallConstructor<System.Object>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.MyListLastSelectConfig.Load);
    }

    public void Load()
    {
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B7;
        UnresolvedCall();
        if (x8 == 0) goto B3;
        return;

    B3:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B7;
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
    }

    public void Save()
    {
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B6;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        PersistentDataUtility.Save<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    protected void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public MyListMusicSelectLastSettingData get_SettingDataConfig()
    {
        return Result();
    }

    public void set_SettingDataConfig(MyListMusicSelectLastSettingData value)
    {
        TailCall(Unresolved);
    }

}
