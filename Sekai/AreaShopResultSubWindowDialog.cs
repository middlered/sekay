// Sekai.AreaShopResultSubWindowDialog
namespace Sekai;

class AreaShopResultSubWindowDialog
{
    public AreaShopResultSubWindowDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    private void OnClick()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        System.String.Replace(/* … */);
        if (x19 == 0) goto B7;
        TailCall(Sekai.UI.UIPartsCommonBalloon.Setup);

    B7:
        UnresolvedCall();
    }

    public void SetupAreaItem(AreaShopResultSubWindowDialog.ViewType viewType, AreaShopCell.ViewData viewData, Texture image)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B23;
        UI.UIPartsCommonBalloon.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B23;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        // cmp w21, #1
        if (ArmCondition.EQ) goto B10;
        if (w21 != 0) goto B24;
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x20 == 0) goto B23;
        _ = AreaShopCell.ViewData.IsUnlockableAreaItem;
        // cmp w0, #0
        if (w9 != 0) goto B29;
        UnresolvedCall();

    B29:
        WordingManager.Get(/* … */);
        if (x21 == 0) goto B23;
        goto B33;

    B10:
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x20 == 0) goto B23;
        if (x8 == 0) goto B23;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        WordingManager.Get(/* … */);
        System.Int32.ToString(/* … */);
        System.String.Format(/* … */);
        if (x20 == 0) goto B23;
        CallIndirect(x9);
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B23;
        CallIndirect(x9);
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B23;

    B33:
        CallIndirect(x9);

    B24:
        if ((w8 & (1UL << 0)) != 0) goto B22;
        DialogBase.Open(/* … */);

    B22:
        return;

    B23:
        UnresolvedCall();
    }

}
