// Sekai.CrystalShop.ShopCellView
namespace Sekai.CrystalShop;

class ShopCellView
{
    public ShopCellView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void SetActiveAdPlayArrow(bool active)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void SetActiveAdRewardEndCover(bool active)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void SetActiveBalloon(bool enable)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UIPartsBalloon.set_Enable);

    B2:
        UnresolvedCall();
    }

    public void SetActiveJewelIcon(bool active)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void SetActiveLimitInfo(bool active)
    {
        if (w1 == 0) goto B4;
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.GameObject.SetActive);

    B7:
        UnresolvedCall();
    }

    public void SetActivePaidJewelLabel(bool active)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void SetActiveSaleDate(bool active)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.CustomTextMesh.SetActive);

    B2:
        UnresolvedCall();
    }

    public void SetIcon(Sprite sprite)
    {
        if (x0 == 0) goto B3;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B3;
        TailJumpIndirect(x2);

    B3:
        UnresolvedCall();
    }

    public void SetItemName(string text)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B2:
        UnresolvedCall();
    }

    public void SetPrice(string text)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B2:
        UnresolvedCall();
    }

    public void SetTextBalloon(string text)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UIPartsBalloon.set_MessageText);

    B2:
        UnresolvedCall();
    }

    public void SetTextLimitInfo(string text)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B3:
        UnresolvedCall();
    }

    public void SetTextSaleDate(string text)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B2:
        UnresolvedCall();
    }

}
