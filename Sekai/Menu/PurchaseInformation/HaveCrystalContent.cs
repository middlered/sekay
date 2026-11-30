// Sekai.Menu.PurchaseInformation.HaveCrystalContent
namespace Sekai.Menu.PurchaseInformation;

class HaveCrystalContent
{
    public HaveCrystalContent()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void OnClickInfoButton()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.CrystalUnitPriceDialog.Setup);

    B8:
        UnresolvedCall();
    }

    public override void Show()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        // cmp w23, #0
        UnityEngine.Behaviour.set_enabled(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B13;
        CallIndirect(x9);
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B13;
        // cmp x0, #0
        CallIndirect(x9);
        System.Int32.ToString(/* … */);
        if (x19 == 0) goto B13;
        // cmp x0, #0
        CallIndirect(x9);
        return;

    B13:
        UnresolvedCall();
    }

}
