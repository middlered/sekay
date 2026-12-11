// Sekai.Mysekai.MysekaiSecretShopResourcePurchaseConfirmDialog
namespace Sekai.Mysekai;

class MysekaiSecretShopResourcePurchaseConfirmDialog
{
    public MysekaiSecretShopResourcePurchaseConfirmDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    public override void Close()
    {
        if (x8 == 0) goto B2;
        Mysekai.SecretShopPurchaseConfirmViewModel.Dispose(/* … */);

    B2:
        TailCall(Sekai.DialogBase.Close);
    }

    private void CreateThumbnail(ResourceBoxDetail detail)
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B12;
        _ = UnityEngine.GameObject.transform;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (x0 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.HS) goto B8;

    B5:
        if (w8 == 0) goto B9;

    B6:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;

    B7:
        return;

    B8:
        // cmp x9, x8
        if (w8 != 0) goto B6;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B17:
        if (x20 == 0) goto B12;
        UIPartsThumbnail.Stretch(/* … */);
        UIPartsItemThumbnail.set_Interactable(/* … */);
        UIPartsItemThumbnail.SetEnableLongPress(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.UIPartsItemThumbnail.RegisterCallbackOnClickThumbnail);

    B12:
        UnresolvedCall();
    }

    protected override void OnClickOK()
    {
        if (x0 == 0) goto B2;
        Mysekai.SecretShopPurchaseConfirmViewModel.InvokeOnPurchase(/* … */);
        TailCall(Sekai.Common2ButtonDialog.OnClickOK);

    B2:
        UnresolvedCall();
    }

    private void OnCountChanged(int count)
    {
        if (x0 == 0) goto B2;
        Mysekai.SecretShopPurchaseConfirmViewModel.OnCountChanged(/* … */);
        TailCall(Sekai.Mysekai.MysekaiSecretShopResourcePurchaseConfirmDialog.RefreshView);

    B2:
        UnresolvedCall();
    }

    protected override void OnFinishOpenAnimationCallback()
    {
        DialogBase.OnFinishOpenAnimationCallback(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.UIPartsSelectCost.ApplySliderSESetting);

    B2:
        UnresolvedCall();
    }

    private void RefreshView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B23;
        _ = Mysekai.SecretShopPurchaseConfirmViewModel.PurchaseDescription;
        if (x20 == 0) goto B23;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B23;
        _ = Mysekai.SecretShopPurchaseConfirmViewModel.RequiredJewelQuantity;
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B23;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B23;
        _ = Mysekai.SecretShopPurchaseConfirmViewModel.IsEnoughCost;
        if ((w8 & (1UL << 0)) == 0) goto B10;
        if (x0 == 0) goto B23;
        goto B12;

    B10:
        if (x0 == 0) goto B23;
        // cmp w8, #0

    B12:
        _ = Mysekai.SecretShopPurchaseConfirmViewModel.IsEnoughCost;
        // cmp w8, #0
        if (w10 != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x21 == 0) goto B23;
        CallIndirect(x9);
        if (x0 == 0) goto B23;
        UI.CustomTextMesh.SetActive(/* … */);
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        UI.CustomTextMesh.SetActive(/* … */);
        if (x0 == 0) goto B23;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B23;
        _ = Mysekai.SecretShopPurchaseConfirmViewModel.CanPurchase;
        if (x21 == 0) goto B23;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B23;
        UI.CustomButton.SetActive(/* … */);
        return;

    B23:
        UnresolvedCall();
    }

    public void Setup(SecretShopPurchaseConfirmViewModel viewModel)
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
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B10;
        if ((w8 & (1UL << 0)) == 0) goto B10;
        UnresolvedCall();
        Mysekai.MysekaiSecretShopResourcePurchaseConfirmDialog.CreateThumbnail(/* … */);
        if (x0 == 0) goto B26;
        UI.CustomTextMesh.SetText(/* … */);
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B26;
        UI.CustomTextMesh.SetText(/* … */);
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B26;
        UI.CustomTextMesh.SetText(/* … */);
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B26;
        UI.CustomTextMesh.SetText(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B10:
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B12:
        if (w8 == 0) goto B20;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        CP.LogUtility.LogError(/* … */);
        TailJumpIndirect(x2);

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B20:
        UnresolvedCall();
        goto B13;

    B21:
        // cmp w8, #1

    B22:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsSelectCost.ViewData>(/* … */);
        if (x0 == 0) goto B26;
        UI.UIPartsSelectCost.Setup(/* … */);
        if (x0 == 0) goto B26;
        UI.UIPartsSelectCost.SetSliderPositionOneValueMax(/* … */);
        if (x0 == 0) goto B26;
        UI.UIPartsSelectCost.DisableSliderSE(/* … */);
        Mysekai.MysekaiSecretShopResourcePurchaseConfirmDialog.RefreshView(/* … */);
        return;

    B26:
        UnresolvedCall();
    }

    private void ShowItemDetailDialog(UserResource userResource)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Utility.ResourceBoxUtility.GetResourceDescription(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B9;
        TailCall(Sekai.ItemDetailDialog.Setup);

    B9:
        UnresolvedCall();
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
