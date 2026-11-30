// Sekai.VirtualBoothShop.VirtualBoothShopPageBase
namespace Sekai.VirtualBoothShop;

class VirtualBoothShopPageBase
{
    protected VirtualBoothShopPageBase()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void HidePage()
    {
        CallIndirect(x9);
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    protected virtual void OnDisablePage()
    {
        return;
    }

    protected virtual void OnEnablePage()
    {
        return;
    }

    public void ShowPage()
    {
        if (x0 == 0) goto B2;
        UnityEngine.GameObject.SetActive(/* … */);
        TailJumpIndirect(x2);

    B2:
        UnresolvedCall();
    }

}
