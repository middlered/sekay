// Sekai.MyListLastSelectConfig
namespace Sekai;

class MyListLastSelectConfig
{
    public MyListLastSelectConfig()
    {
        CallConstructor<System.Object>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B7;
        UnresolvedCall();
        if (x8 == 0) goto B6;
        return Result();

    B6:
        ApplicationLocalSettings.SetupMyListMusicSelectLastSettingData(/* … */);
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
    }

    public void Load()
    {
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B7;
        UnresolvedCall();
        if (x8 == 0) goto B10;
        return;

    B10:
        ApplicationLocalSettings.SetupMyListMusicSelectLastSettingData(/* … */);
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
    }

    public void Save()
    {
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B4;
        UnresolvedCall();
        TailCall(Sekai.ApplicationLocalSettings.SaveToStorage);

    B4:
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
