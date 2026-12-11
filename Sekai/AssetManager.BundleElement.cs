// Sekai.AssetManager.BundleElement
namespace Sekai;

class AssetManager.BundleElement
{
    public BundleElement(AssetManager.BundleElementLoadMode mode, string bundleName, string fileName, bool doCache, bool showDLIndicator, Action<AssetManager.BundleElement> onLoadFinished)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public T GetLoadedResource<T>()
    {
        if (x8 == 0) goto B5;
        if ((w8 & (1UL << 0)) == 0) goto B6;

    B2:
        if (x19 == 0) goto B7;

    B3:
        UnresolvedCall();
        if (x0 == 0) goto B8;
        return Result();

    B5:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x19 != 0) goto B3;

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public void UnloadBundle(bool unloadLoadedAssetBundle)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.AssetManager.Dispose);

    B4:
        UnresolvedCall();
    }

    public string get_BundleName()
    {
        return Result();
    }

    public bool get_DoCache()
    {
        return Result();
    }

    public string get_FileName()
    {
        return Result();
    }

    public bool get_IsAbortRequested()
    {
        return Result();
    }

    public AssetManager.BundleElementLoadStatus get_LoadStatus()
    {
        return Result();
    }

    public Object get_LoadedResource()
    {
        return Result();
    }

    public AssetManager.BundleElementLoadMode get_Mode()
    {
        return Result();
    }

    public Action<AssetManager.BundleElement> get_OnLoadFinished()
    {
        return Result();
    }

    public bool get_ShowDLIndicator()
    {
        return Result();
    }

    public void set_BundleName(string value)
    {
        TailCall(Unresolved);
    }

    public void set_DoCache(bool value)
    {
        return;
    }

    public void set_FileName(string value)
    {
        TailCall(Unresolved);
    }

    public void set_IsAbortRequested(bool value)
    {
        return;
    }

    public void set_LoadStatus(AssetManager.BundleElementLoadStatus value)
    {
        return;
    }

    public void set_LoadedResource(Object value)
    {
        TailCall(Unresolved);
    }

    public void set_Mode(AssetManager.BundleElementLoadMode value)
    {
        return;
    }

    public void set_OnLoadFinished(Action<AssetManager.BundleElement> value)
    {
        TailCall(Unresolved);
    }

    public void set_ShowDLIndicator(bool value)
    {
        return;
    }

}
