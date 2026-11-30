// Sekai.MusicSelectLastConfigBase
namespace Sekai;

class MusicSelectLastConfigBase
{
    protected MusicSelectLastConfigBase()
    {
        TailCall(System.Object..ctor);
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

    public MusicSelectLastSettingData get_SettingDataConfig()
    {
        return Result();
    }

    public void set_SettingDataConfig(MusicSelectLastSettingData value)
    {
        TailCall(Unresolved);
    }

}
