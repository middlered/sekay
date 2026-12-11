// Sekai.CharaTicketExchangeConfirmDialog
namespace Sekai;

class CharaTicketExchangeConfirmDialog
{
    public CharaTicketExchangeConfirmDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    public override void Close()
    {
        if (x0 == 0) goto B2;
        CharaTicketExchangeBonusDetailPage.OnClose(/* … */);
        TailCall(Sekai.DialogBase.Close);

    B2:
        UnresolvedCall();
    }

    protected override void OnClickOK()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    private void OnLoadFailedCostIcon(string iconName)
    {
        if (x0 == 0) goto B3;
        AtlasImage.set_SpriteName(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.UI.CustomImage.SetActive);

    B3:
        UnresolvedCall();
    }

    private void OnLoadFailedUserMaterialIcon(string iconName)
    {
        if (x0 == 0) goto B3;
        AtlasImage.set_SpriteName(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.UI.CustomImage.SetActive);

    B3:
        UnresolvedCall();
    }

    private void OnTabSelected(int index)
    {
        if (x8 == 0) goto B7;
        // cmp w9, w10
        if (ArmCondition.HS) goto B8;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B7;
        // cmp w9, w19
        if (ArmCondition.LS) goto B8;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
    }

    private void ResizeWindowByNumOfPages(TicketExchangeCell.ViewData data)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B17;

    B16:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B8;

    B6:
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();

    B8:
        if (x0 == 0) goto B15;
        _ = UnityEngine.RectTransform.sizeDelta;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        if (x20 == 0) goto B15;
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;

    B12:
        if (x0 == 0) goto B15;

    B13:
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        return;

    B14:
        if (x0 != 0) goto B13;

    B15:
        UnresolvedCall();
    }

    public UniTask Setup(TicketExchangeCell.ViewData data, string iconName)
    {
        // Async MoveNext: 1924 bytes, 150 blocks, 53 conditional branches.
        // Async call: Sekai.CharaTicketExchangeBonusDetailPage.Setup x1
        // Async call: Sekai.CharaTicketExchangeBonusDetailPage.SetupConfirmTextSize x1
        // Async call: Sekai.CharaTicketExchangeConfirmDialog.ResizeWindowByNumOfPages x1
        // Async call: Sekai.CharaTicketExchangeConfirmDialog.SetupIcons x1
        // Async call: Sekai.CharaTicketExchangeConfirmDialog.SetupToggleGroup x1
        // Async call: Sekai.CharaTicketExchangeMemberDetailPage.Setup x1
        // Async call: Sekai.ColorUtility.GetExchangeTextColor x1
        // Async call: Sekai.MaterialExchangeUtility.GetHasUserCostFrom x1
        // Async call: Sekai.TicketExchangeCell.ViewData.get_HasFreebie x2
        // Async call: Sekai.UI.CustomButton.HideCover x1
        // Async call: Sekai.UI.CustomButton.ShowCover x1
        // Async call: Sekai.UI.CustomTextMesh.SetActive x1
        // Async call: Sekai.UI.CustomTextMesh.SetWordingText x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x1
        // Async call: System.Int32.ToString x2
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Async call: UnityEngine.UI.Selectable.set_interactable x1
        // Generated implementations: 2, 1936 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void SetupIcons(string iconName)
    {
        // Generated implementations: 4, 264 bytes total.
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
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B12;
        UI.CustomImage.SetActive(/* … */);
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B12;
        UI.CustomImage.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B12;
        UI.UIAtlasImageLoader.Load(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B12;
        TailCall(Sekai.UI.UIAtlasImageLoader.Load);

    B12:
        UnresolvedCall();
    }

    private void SetupToggleGroup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B10;
        UnresolvedCall();
        CharaTicketExchangeConfirmDialog.OnTabSelected(/* … */);
        if (x0 == 0) goto B10;
        TailJumpIndirect(x2);

    B8:
        if (x0 == 0) goto B10;
        TailJumpIndirect(x2);

    B10:
        UnresolvedCall();
    }

}
