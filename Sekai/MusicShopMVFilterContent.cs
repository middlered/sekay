// Sekai.MusicShopMVFilterContent
namespace Sekai;

class MusicShopMVFilterContent
{
    public MusicShopMVFilterContent()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void SetFilter(int index)
    {
        return;
    }

    public void Setup(MusicVideoFilterKey filterKey)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomIndexToggleGroup.set_SelectedIndex);

    B5:
        UnresolvedCall();
    }

    public MusicVideoFilterKey get_SelectedFilterKey()
    {
        return Result();
    }

    private void set_SelectedFilterKey(MusicVideoFilterKey value)
    {
        return;
    }

}
