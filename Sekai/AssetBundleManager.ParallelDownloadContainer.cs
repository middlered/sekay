// Sekai.AssetBundleManager.ParallelDownloadContainer
namespace Sekai;

class AssetBundleManager.ParallelDownloadContainer
{
    public ParallelDownloadContainer()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public List<string> get_Bundles()
    {
        return Result();
    }

    public int get_Complete()
    {
        return Result();
    }

    public AssetBundleManager.ParallelDownloadContainer.DownloadStatus get_Status()
    {
        return Result();
    }

    public void set_Bundles(List<string> value)
    {
        TailCall(Unresolved);
    }

    public void set_Complete(int value)
    {
        return;
    }

    public void set_Status(AssetBundleManager.ParallelDownloadContainer.DownloadStatus value)
    {
        return;
    }

}
