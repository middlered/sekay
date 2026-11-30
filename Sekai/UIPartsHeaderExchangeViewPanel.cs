// Sekai.UIPartsHeaderExchangeViewPanel
namespace Sekai;

class UIPartsHeaderExchangeViewPanel
{
    public UIPartsHeaderExchangeViewPanel()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void SetActive(bool active)
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void UpdateView(string title, int num, string iconName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<MaterialExchangeHeaderCeilItem.ViewData>(/* … */);
        if (x22 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B6;
        TailCall(Sekai.MaterialExchangeHeaderCeilItem.Setup);

    B6:
        UnresolvedCall();
    }

}
