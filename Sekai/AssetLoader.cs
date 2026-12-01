// Sekai.AssetLoader
namespace Sekai;

class AssetLoader
{
    public AssetLoader()
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public virtual T GetAsyncLoadedResource<T>()
    {
        return Result();
    }

    public virtual T LoadResource<T>(string name)
    {
        return Result();
    }

    public virtual int LoadResourceAsync<T>(string name, MonoBehaviour mb, Action<T> onFinish)
    {
        return Result();
    }

    public virtual void OnDestroyUnload()
    {
        return;
    }

    public virtual void Unload()
    {
        return;
    }

    public virtual void Unload(bool unloadLoadedAssets = false)
    {
        return;
    }

    public virtual void UnloadImmediate(bool unloadLoadedAssets = false)
    {
        return;
    }

    public virtual IEnumerator WaitForLoadedResource()
    {
        // Generated implementations: 6, 236 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public virtual string get_AssetName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public virtual AssetLoader.LoadState get_ResourceLoadState()
    {
        return Result();
    }

}
