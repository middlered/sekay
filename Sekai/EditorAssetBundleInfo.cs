// Sekai.EditorAssetBundleInfo
namespace Sekai;

class EditorAssetBundleInfo
{
    public EditorAssetBundleInfo()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    public string get_version()
    {
        return Result();
    }

    public void set_version(string value)
    {
        TailCall(Unresolved);
    }

}
