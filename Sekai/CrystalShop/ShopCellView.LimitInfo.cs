// Sekai.CrystalShop.ShopCellView.LimitInfo
namespace Sekai.CrystalShop;

class ShopCellView.LimitInfo
{
    public LimitInfo()
    {
        TailCall(System.Object..ctor);
    }

    public void Hide()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void SetText(string text)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B2:
        UnresolvedCall();
    }

    public void Show()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

}
