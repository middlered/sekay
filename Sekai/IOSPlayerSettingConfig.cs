// Sekai.IOSPlayerSettingConfig
namespace Sekai;

class IOSPlayerSettingConfig
{
    public IOSPlayerSettingConfig()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.PlayerSettingConfig..ctor);
    }

    public string get_ApplicationDisplayName()
    {
        return Result();
    }

    public string get_BuildNumber()
    {
        return Result();
    }

    public void set_BuildNumber(string value)
    {
        TailCall(Unresolved);
    }

}
