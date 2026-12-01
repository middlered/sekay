// Sekai.MysekaiMusicRecordSelectLastConfig
namespace Sekai;

class MysekaiMusicRecordSelectLastConfig
{
    public MysekaiMusicRecordSelectLastConfig()
    {
        CallConstructor<System.Object>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.MysekaiMusicRecordSelectLastConfig.Load);
    }

    public void Load()
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B6;
        if (x1 == 0) goto B5;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    public void Save()
    {
        if (x8 == 0) goto B15;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        PersistentDataUtility.Save<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);

    B15:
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

    public MysekaiMusicRecordSelectLastSettingData get_SettingDataConfig()
    {
        return Result();
    }

    public void set_SettingDataConfig(MysekaiMusicRecordSelectLastSettingData value)
    {
        TailCall(Unresolved);
    }

}
