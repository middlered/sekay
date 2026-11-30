// Sekai.GachaAssetMeta
namespace Sekai;

class GachaAssetMeta
{
    public GachaAssetMeta()
    {
        TailCall(UnityEngine.ScriptableObject..ctor);
    }

    public string get_BackName()
    {
        return Result();
    }

    public string[] get_MovieBundleNames()
    {
        return Result();
    }

    public string[] get_ScreenNames()
    {
        return Result();
    }

    public void set_MovieBundleNames(string[] value)
    {
        TailCall(Unresolved);
    }

    public void set_ScreenNames(string[] value)
    {
        TailCall(Unresolved);
    }

}
