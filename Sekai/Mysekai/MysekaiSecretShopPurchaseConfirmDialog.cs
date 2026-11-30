// Sekai.Mysekai.MysekaiSecretShopPurchaseConfirmDialog
namespace Sekai.Mysekai;

class MysekaiSecretShopPurchaseConfirmDialog
{
    public MysekaiSecretShopPurchaseConfirmDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    public override void Close()
    {
        if (x0 == 0) goto B2;
        Mysekai.SecretShopPurchaseConfirmViewModel.Dispose(/* … */);

    B2:
        TailCall(Sekai.DialogBase.Close);
    }

    protected override void OnClickOK()
    {
        if (x0 == 0) goto B2;
        Mysekai.SecretShopPurchaseConfirmViewModel.InvokeOnPurchase(/* … */);
        TailCall(Sekai.Common2ButtonDialog.OnClickOK);

    B2:
        UnresolvedCall();
    }

    private void RefreshView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        UI.CustomTextMesh.SetText(/* … */);
        if (x8 == 0) goto B26;
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B26;
        UI.CustomTextMesh.SetText(/* … */);
        if (x8 == 0) goto B26;
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B26;
        UI.CustomTextMesh.SetText(/* … */);
        if (x8 == 0) goto B26;
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B26;
        UI.CustomTextMesh.SetText(/* … */);
        if (x8 == 0) goto B26;
        if (w9 == 0) goto B16;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x20 != 0) goto B19;
        goto B26;

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x20 == 0) goto B26;

    B19:
        CallIndirect(x9);
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        // cmp w8, #0
        UI.CustomTextMesh.SetActive(/* … */);
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        UI.CustomButton.SetActive(/* … */);
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        // cmp w8, #0
        UI.CustomButton.SetActive(/* … */);
        return;

    B26:
        UnresolvedCall();
    }

    public void Setup(SecretShopPurchaseConfirmViewModel viewModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        TailCall(Sekai.Mysekai.MysekaiSecretShopPurchaseConfirmDialog.RefreshView);
    }

    private void ShowSpecifiedCommercialTransactionLawArticleDialog()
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
        return;

    B8:
        UnresolvedCall();
    }

    private void ToJewelShop()
    {
        if (x0 == 0) goto B2;
        Mysekai.SecretShopPurchaseConfirmViewModel.InvokeToCrystalShop(/* … */);
        TailJumpIndirect(x2);

    B2:
        UnresolvedCall();
    }

}
