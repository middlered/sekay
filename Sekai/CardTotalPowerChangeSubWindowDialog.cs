// Sekai.CardTotalPowerChangeSubWindowDialog
namespace Sekai;

class CardTotalPowerChangeSubWindowDialog
{
    public CardTotalPowerChangeSubWindowDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    public void SetEnableThumbnailLongTap(bool enable)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsCardThumbnail.SetEnableLongPress);

    B5:
        UnresolvedCall();
    }

    public void Setup(CardThumbnailViewDataBase viewData, int beforeTotalPower, int afterTotalPower)
    {
        // Generated implementations: 2, 420 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B32:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B28;
        if (x9 == 0) goto B11;
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B28;
        UI.UIPartsCommonBalloon.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B28;
        CallIndirect(x9);
        if (x0 == 0) goto B28;
        UIPartsCardThumbnail.set_Interactable(/* … */);
        if (x0 == 0) goto B28;
        TailCall(Sekai.UIPartsNumberChanger.SetUpChangeAfterColorFormat);

    B11:
        UnresolvedCall();
        if (x8 == 0) goto B28;
        UnresolvedCall();
        if (x19 == 0) goto B28;
        if (x0 == 0) goto B15;
        UnresolvedCall();
        if (x0 == 0) goto B30;

    B15:
        if (w8 == 0) goto B29;
        UnresolvedCall();
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        goto B27;

    B19:
        UnresolvedCall();
        if (x8 == 0) goto B28;
        UnresolvedCall();
        if (x19 == 0) goto B28;
        if (x0 == 0) goto B23;
        UnresolvedCall();
        if (x0 == 0) goto B30;

    B23:
        if (w8 == 0) goto B29;
        UnresolvedCall();
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:

    B27:
        CP.LogUtility.LogError(/* … */);
        return;

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
    }

}
