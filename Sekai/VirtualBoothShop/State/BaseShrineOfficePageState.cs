// Sekai.VirtualBoothShop.State.BaseShrineOfficePageState
namespace Sekai.VirtualBoothShop.State;

class BaseShrineOfficePageState
{
    protected BaseShrineOfficePageState(VirtualBoothShopPageBase page)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public virtual void OnEnter()
    {
        if (x19 == 0) goto B3;
        if (x0 == 0) goto B3;
        UnityEngine.GameObject.SetActive(/* … */);
        TailJumpIndirect(x2);

    B3:
        UnresolvedCall();
    }

    public virtual void OnExit()
    {
        if (x19 == 0) goto B3;
        CallIndirect(x9);
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

}
