// Sekai.AssetBundleLoader.LoadSnippet
namespace Sekai;

class AssetBundleLoader.LoadSnippet
{
    public LoadSnippet()
    {
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    public AssetBundleRequest get_AssetBundleRequest()
    {
        return Result();
    }

    public int get_Id()
    {
        return Result();
    }

    public AssetLoader.LoadState get_LoadStatus()
    {
        return Result();
    }

    public void set_AssetBundleRequest(AssetBundleRequest value)
    {
        TailCall(Unresolved);
    }

    public void set_Id(int value)
    {
        return;
    }

    public void set_LoadStatus(AssetLoader.LoadState value)
    {
        return;
    }

}
