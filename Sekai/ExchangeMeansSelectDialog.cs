// Sekai.ExchangeMeansSelectDialog
namespace Sekai;

class ExchangeMeansSelectDialog
{
    public ExchangeMeansSelectDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    private UIPartsThumbnail CreateTargetResourceThumbnail(IExchangeMeansSelectDialogViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B32;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if (w9 == 0) goto B14;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B12;

    B14:
        UnresolvedCall();
        goto B22;

    B15:
        if (w9 == 0) goto B19;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B28;
        if (ArmCondition.NE) goto B17;

    B19:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B29;
        goto B32;

    B21:

    B22:
        CallIndirect(x8);
        if (x9 == 0) goto B26;

    B24:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B30;
        if (ArmCondition.NE) goto B24;

    B26:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B31;
        goto B32;

    B28:
        CallIndirect(x8);
        if (x0 == 0) goto B32;

    B29:
        _ = UnityEngine.GameObject.transform;
        TailCall(Sekai.Utility.ResourceBoxUtility.CreateThumbnail);

    B30:
        CallIndirect(x8);
        if (x0 == 0) goto B32;

    B31:
        _ = UnityEngine.GameObject.transform;
        TailCall(Sekai.Utility.ResourceBoxUtility.CreateThumbnail);

    B32:
        UnresolvedCall();
    }

    private void OnSelectedExchangeMeansCell(int selectedIndex)
    {
        TailCall(Sekai.ExchangeMeansSelectDialog.UpdateEnabledOKButton);
    }

    public void Setup(IExchangeMeansSelectDialogViewData viewData, int selectedIndex, Action<int> onDecideMeans)
    {
        // Generated implementations: 1, 92 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B49;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B49:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B47;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B47;
        UI.CustomIndexToggleGroup.set_SelectedIndex(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B47;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B47;
        _ = UI.CustomIndexToggleGroup.SelectedIndex;
        ExchangeMeansSelectDialog.UpdateEnabledOKButton(/* … */);
        ExchangeMeansSelectDialog.CreateTargetResourceThumbnail(/* … */);
        if (x0 == 0) goto B47;
        UIPartsThumbnail.Stretch(/* … */);
        if (x20 == 0) goto B47;
        if (x9 == 0) goto B53;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B54;
        if (ArmCondition.NE) goto B10;

    B53:
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 != 0) goto B15;
        goto B47;

    B54:
        CallIndirect(x8);
        if (x21 == 0) goto B47;

    B15:
        CallIndirect(x9);
        if (x8 == 0) goto B47;
        goto B57;

    B55:
        UIPartsShopExchangeConfirmCell.SetIconLoader(/* … */);

    B56:
        UIPartsShopExchangeConfirmCell.Show(/* … */);
        if (x8 == 0) goto B47;

    B57:
        // cmp x23, x9
        if (ArmCondition.GE) goto B46;
        if (x21 == 0) goto B47;
        if (x9 == 0) goto B25;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B27;
        if (ArmCondition.NE) goto B23;

    B25:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B59;
        goto B47;

    B27:
        CallIndirect(x8);
        if (x0 == 0) goto B47;

    B59:
        // cmp x23, x8
        if (ArmCondition.GE) goto B61;
        if (x21 == 0) goto B47;
        if (x9 == 0) goto B34;

    B32:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B40;
        if (ArmCondition.NE) goto B32;

    B34:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B63;
        goto B47;

    B61:
        if (x20 == 0) goto B47;
        UIPartsShopExchangeConfirmCell.Hide(/* … */);
        if (x8 != 0) goto B57;
        goto B47;

    B40:
        CallIndirect(x8);
        if (x0 == 0) goto B47;

    B63:
        // cmp x23, x8
        if (ArmCondition.HS) goto B48;
        if (x21 == 0) goto B47;
        if (x20 == 0) goto B47;
        UIPartsShopExchangeConfirmCell.SetUp(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B55;
        UIPartsShopExchangeConfirmCell.SetIconAtlasLoader(/* … */);
        goto B56;

    B46:
        return;

    B47:
        UnresolvedCall();

    B48:
        UnresolvedCall();
    }

    private void SetupCell(UIPartsShopExchangeConfirmCell cell, ExchangeMeansSelectDialogCellViewData cellViewData)
    {
        if (x2 == 0) goto B5;
        if (x1 == 0) goto B5;
        UIPartsShopExchangeConfirmCell.SetUp(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        TailCall(Sekai.UIPartsShopExchangeConfirmCell.SetIconAtlasLoader);

    B4:
        TailCall(Sekai.UIPartsShopExchangeConfirmCell.SetIconLoader);

    B5:
        UnresolvedCall();
    }

    private void UpdateEnabledOKButton(int selectedIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w19 & (1UL << 31)) != 0) goto B19;
        if (x21 == 0) goto B35;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B11;
        goto B35;

    B10:
        CallIndirect(x8);
        if (x0 == 0) goto B35;

    B11:
        // cmp w8, w19
        if (ArmCondition.LE) goto B19;
        if (x21 == 0) goto B35;
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B30;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B31;
        goto B35;

    B19:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B27;
        if ((w8 & (1UL << 0)) == 0) goto B28;

    B21:
        if (w8 == 0) goto B29;

    B22:
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        CP.LogUtility.LogError(/* … */);
        return;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B28:
        UnresolvedCall();
        if (w8 != 0) goto B22;

    B29:
        UnresolvedCall();
        goto B22;

    B30:
        CallIndirect(x8);
        if (x0 == 0) goto B35;

    B31:
        // cmp w8, w19
        if (ArmCondition.LS) goto B36;
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B35;
        // cmp w9, w8
        TailCall(UnityEngine.Behaviour.set_enabled);

    B35:
        UnresolvedCall();

    B36:
        UnresolvedCall();
    }

}
