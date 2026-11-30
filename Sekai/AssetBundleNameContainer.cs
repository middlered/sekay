// Sekai.AssetBundleNameContainer
namespace Sekai;

class AssetBundleNameContainer
{
    public AssetBundleNameContainer()
    {
        TailCall(System.Object..ctor);
    }

    public AssetBundleNameContainer(string bundleName, string fileName)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public string get_BundleName()
    {
        return Result();
    }

    public string get_FileName()
    {
        return Result();
    }

    public void set_BundleName(string value)
    {
        TailCall(Unresolved);
    }

    public void set_FileName(string value)
    {
        TailCall(Unresolved);
    }

}
