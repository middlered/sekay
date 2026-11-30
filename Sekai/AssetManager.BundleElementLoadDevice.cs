// Sekai.AssetManager.BundleElementLoadDevice
namespace Sekai;

class AssetManager.BundleElementLoadDevice
{
    public BundleElementLoadDevice()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public AssetManager.BundleElement get_CurrentLoadElement()
    {
        return Result();
    }

    public IEnumerator get_LoadCoroutune()
    {
        return Result();
    }

    public List<AssetManager.BundleElement> get_LoadQueue()
    {
        return Result();
    }

    public void set_CurrentLoadElement(AssetManager.BundleElement value)
    {
        TailCall(Unresolved);
    }

    public void set_LoadCoroutune(IEnumerator value)
    {
        TailCall(Unresolved);
    }

    public void set_LoadQueue(List<AssetManager.BundleElement> value)
    {
        TailCall(Unresolved);
    }

}
