// Sekai.Mysekai.MysekaiConvertFurnitureShortenDialog
namespace Sekai.Mysekai;

class MysekaiConvertFurnitureShortenDialog
{
    public MysekaiConvertFurnitureShortenDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    private void Refresh()
    {
        if (x0 == 0) goto B2;
        Mysekai.MysekaiConvertFurnitureSlotModel.UpdateSlot(/* … */);
        TailCall(Sekai.Mysekai.MysekaiConvertFurnitureShortenDialog.RefreshView);

    B2:
        UnresolvedCall();
    }

    private void RefreshView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        WordingManager.Get(/* … */);
        if (x8 == 0) goto B40;
        System.Int32.ToString(/* … */);
        if (x8 == 0) goto B40;
        if (x22 == 0) goto B40;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        goto B13;

    B12:

    B13:
        CallIndirect(x8);
        System.String.Format(/* … */);
        if (x0 == 0) goto B40;
        UI.CustomTextMesh.SetText(/* … */);
        if (x8 == 0) goto B40;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        Extensions.TimeSpanExtensions.ToTimeString(/* … */);
        if (x20 == 0) goto B40;
        UI.CustomTextMesh.SetText(/* … */);
        if (x8 == 0) goto B40;
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B40;
        UI.CustomTextMesh.SetText(/* … */);
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B40;
        _ = UserDataManager.CurrentTotalJewel;
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B40;
        UI.CustomTextMesh.SetText(/* … */);
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B40;
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B40;
        UI.CustomTextMesh.SetText(/* … */);
        // cmp w21, w22
        if (ArmCondition.GT) goto B32;
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        goto B35;

    B32:
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:

    B35:
        if (x20 == 0) goto B40;
        CallIndirect(x9);
        if (x0 == 0) goto B40;
        // cmp w21, w22
        UI.CustomTextMesh.SetActive(/* … */);
        if (x0 == 0) goto B40;
        // cmp w21, w22
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B40;
        UI.CustomButton.SetActive(/* … */);
        return;

    B40:
        UnresolvedCall();
    }

    public void Setup(MysekaiConvertFurnitureSlotModel slotModel)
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
        Mysekai.MysekaiConvertFurnitureShortenDialog.RefreshView(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B6:
        UnresolvedCall();
    }

    protected override void Update()
    {
        DialogBase.Update(/* … */);
        if (x0 == 0) goto B2;
        Mysekai.MysekaiConvertFurnitureSlotModel.UpdateSlot(/* … */);
        TailCall(Sekai.Mysekai.MysekaiConvertFurnitureShortenDialog.RefreshView);

    B2:
        UnresolvedCall();
    }

}
