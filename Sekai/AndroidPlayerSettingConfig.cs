// Sekai.AndroidPlayerSettingConfig
namespace Sekai;

class AndroidPlayerSettingConfig
{
    public AndroidPlayerSettingConfig()
    {
        TailCall(Sekai.PlayerSettingConfig..ctor);
    }

    public int get_BundleVersionCode()
    {
        return Result();
    }

    public void set_BundleVersionCode(int value)
    {
        return;
    }

}
