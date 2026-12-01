// Sekai.UIPartsDiscountableBuyButton
namespace Sekai;

class UIPartsDiscountableBuyButton
{
    public UIPartsDiscountableBuyButton()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Initialize(Action onClickButton, int beforePrice, int afterPrice, string label)
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        WordingManager.Get(/* … */);
        PaletteUtility.GetColorCode(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x23 == 0) goto B8;
        CallIndirect(x9);
        WordingManager.Get(/* … */);
        PaletteUtility.GetColorCode(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x22 == 0) goto B8;
        CallIndirect(x9);
        if (x0 == 0) goto B8;
        CallIndirect(x9);
        return;

    B8:
        UnresolvedCall();
    }

    public void SetActive(bool isActive)
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void SetEnable(bool enable)
    {
        if (w1 == 0) goto B3;
        if (x0 == 0) goto B7;
        UI.CustomButton.HideCover(/* … */);
        goto B5;

    B3:
        if (x0 == 0) goto B7;
        UI.CustomButton.ShowCover(/* … */);

    B5:
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B7:
        UnresolvedCall();
    }

}
