// Sekai.Dialog.AdRewardConfirmDialog
namespace Sekai.Dialog;

class AdRewardConfirmDialog
{
    public AdRewardConfirmDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    private WebviewPageType ConvertAdRewardPlayTypeToWebviewPageType(string adRewardPlayType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return Result();

    B4:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        return Result();

    B6:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        return Result();

    B8:
        System.String.op_Equality(/* … */);
        // cmp w0, #0
        return Result();
    }

    public void Setup(string adRewardPlayType)
    {
        // Generated implementations: 1, 196 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        Dialog.AdRewardConfirmDialog.ConvertAdRewardPlayTypeToWebviewPageType(/* … */);
        if (x21 == 0) goto B10;
        // cmp w0, #0x15
        if (ArmCondition.NE) goto B9;
        if (x0 == 0) goto B10;
        _ = UI.CustomTextMesh.RectTransform;
        if (x0 == 0) goto B10;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.GameObject.SetActive);

    B9:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B10:
        UnresolvedCall();
    }

}
