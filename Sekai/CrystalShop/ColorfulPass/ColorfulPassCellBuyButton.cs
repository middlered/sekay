// Sekai.CrystalShop.ColorfulPass.ColorfulPassCellBuyButton
namespace Sekai.CrystalShop.ColorfulPass;

class ColorfulPassCellBuyButton
{
    public ColorfulPassCellBuyButton()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void HideCover()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomButton.HideCover);

    B5:
        UnresolvedCall();
    }

    public void SetActiveBalloon(bool active)
    {
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.UIPartsBalloon.set_Enable);

    B4:
        UnresolvedCall();
    }

    public void SetActivePurchasedLabel(bool active)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public void SetBalloonText(string balloonText)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsBalloon.set_MessageText);

    B5:
        UnresolvedCall();
    }

    public void SetEnableBuyButton(bool enable)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
    }

    public void SetOnClickCallback(Action onClick)
    {
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);
    }

    public void SetPriceText(int price)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        WordingManager.Get(/* … */);
        PaletteUtility.GetColorCode(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x0 == 0) goto B6;
        UI.CustomTextMesh.SetText(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    public void ShowCover()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomButton.ShowCover);

    B5:
        UnresolvedCall();
    }

}
