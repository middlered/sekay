// Sekai.MultiCostExchangeConfirmDialog
namespace Sekai;

class MultiCostExchangeConfirmDialog
{
    public MultiCostExchangeConfirmDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    protected virtual void OnCreateCell(ListViewItem item, int listIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B4;
        // cmp w12, w11
        if (ArmCondition.HS) goto B12;

    B4:
        if (w8 == 0) goto B13;

    B5:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B14;

    B6:
        if (x19 == 0) goto B26;
        System.Object.GetType(/* … */);
        System.String.Format(/* … */);
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B21;

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B12:
        // cmp x10, x9
        if (w8 != 0) goto B5;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B14:
        if (x8 == 0) goto B26;
        if (x21 == 0) goto B26;
        if (x9 == 0) goto B26;
        // cmp w10, w11
        if (ArmCondition.HS) goto B27;
        TailCall(Sekai.CommonRewardCellData.Setup);

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B20:
        if (w8 == 0) goto B10;

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        TailCall(CP.LogUtility.LogError);

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
    }

    private void OnSliderValueChange(int value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B19:
        if (w8 == 0) goto B7;

    B3:
        if (x8 != 0) goto B8;
        goto B16;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B7:
        UnresolvedCall();
        if (x8 == 0) goto B16;

    B8:

    B9:
        if (x8 == 0) goto B16;
        // cmp w20, w9
        if (ArmCondition.GE) goto B17;
        if (x22 == 0) goto B16;
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B16;
        UserResourcePriceCell.Setup(/* … */);
        if (x8 != 0) goto B9;

    B16:
        UnresolvedCall();

    B17:
        return;
    }

    private void SetCellData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        TailCall(Sekai.UI.ListView.CreateViewItem);

    B7:
        UnresolvedCall();
    }

    public void Setup(MultiCostExchangeConfirmData viewData, bool isSetContent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B22;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B22;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w21 == 0) goto B9;
        MultiCostExchangeConfirmDialog.SetCellData(/* … */);
        if (x20 == 0) goto B22;
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        CallIndirect(x9);
        goto B23;

    B9:
        if (x20 == 0) goto B22;
        MultiCostExchangeConfirmDialog.SetupExchangeItemThumbnail(/* … */);

    B23:
        MultiCostExchangeConfirmDialog.SetupCostCells(/* … */);
        _ = MultiCostExchangeConfirmData.MaxExchangeCount;
        // cmp w25, #1
        if (ArmCondition.NE) goto B13;
        // cmp w21, w8

    B13:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsSelectCost.ViewData>(/* … */);
        if (x0 == 0) goto B22;
        UI.UIPartsSelectCost.Setup(/* … */);
        if (x0 == 0) goto B22;
        UI.UIPartsSelectCost.SetSliderPositionOneValueMax(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        MultiCostExchangeConfirmDialog.OnSliderValueChange(/* … */);
        if (x0 == 0) goto B22;
        _ = MultiCostExchangeConfirmData.CanExchange;
        if (x19 == 0) goto B22;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B22:
        UnresolvedCall();
    }

    private void SetupCostCells(MultiCostExchangeConfirmData.CostData[] costResources)
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B15;

    B13:
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x26 == 0) goto B10;
        if (x0 == 0) goto B10;
        UserResourcePriceCell.Setup(/* … */);
        if (x0 == 0) goto B10;
        UnresolvedCall();
        // cmp w22, w8
        if (ArmCondition.LT) goto B13;

    B15:
        return;

    B10:
        UnresolvedCall();
    }

    private void SetupExchangeItemThumbnail(MasterResourceBox box)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B49;
        MasterResourceBox.IsExistDetails(/* … */);
        if (w0 == 0) goto B48;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B30;
        if (x23 == 0) goto B49;
        // cmp w8, #1
        if (ArmCondition.LT) goto B60;

    B8:
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x0 == 0) goto B49;
        _ = UnityEngine.GameObject.transform;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (x0 == 0) goto B55;
        // cmp w11, w9
        if (ArmCondition.HS) goto B16;
        // cmp w11, w9
        if (ArmCondition.LO) goto B56;

    B54:
        // cmp x9, x8
        UnresolvedCall();
        if (x20 != 0) goto B18;
        goto B49;

    B55:
        UnresolvedCall();
        if (x20 != 0) goto B18;
        goto B49;

    B16:
        // cmp x10, x8
        // cmp w11, w9
        if (ArmCondition.HS) goto B54;

    B56:
        UnresolvedCall();
        if (x20 == 0) goto B49;

    B18:
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B57;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B49;
        MasterDataManager.GetMasterMaterial(/* … */);
        if (x0 == 0) goto B49;
        if (x0 == 0) goto B49;
        goto B58;

    B57:
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        if (x22 == 0) goto B49;

    B58:
        CallIndirect(x9);
        Utility.UserDataUtility.GetHaveQuantity(/* … */);
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B49;
        CallIndirect(x9);
        // cmp w24, w8
        if (ArmCondition.LT) goto B8;

    B60:
        if (w9 == 0) goto B63;

    B61:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B45;
        goto B48;

    B30:
        if (x0 == 0) goto B49;
        _ = UnityEngine.GameObject.transform;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (x0 == 0) goto B35;
        // cmp w11, w10
        if (ArmCondition.HS) goto B36;
        // cmp w12, w10
        if (ArmCondition.LO) goto B37;

    B34:
        // cmp x10, x9
        goto B38;

    B35:
        goto B38;

    B36:
        // cmp x8, x9
        // cmp w12, w10
        if (ArmCondition.HS) goto B34;

    B37:

    B38:
        UnresolvedCall();
        if (x0 == 0) goto B49;
        CallIndirect(x9);
        if (x8 == 0) goto B49;
        if (w9 == 0) goto B50;
        if (x8 == 0) goto B49;
        Utility.UserDataUtility.GetHaveQuantity(/* … */);
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B49;
        CallIndirect(x9);
        if (w9 != 0) goto B61;

    B63:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B48;

    B45:
        if (x0 == 0) goto B49;
        UIPartsThumbnail.Stretch(/* … */);
        if (x0 == 0) goto B49;
        UIPartsItemThumbnail.set_Interactable(/* … */);

    B48:
        return;

    B49:
        UnresolvedCall();

    B50:
        UnresolvedCall();
    }

    public int get_ItemCount()
    {
        return Result();
    }

    private void set_ItemCount(int value)
    {
        return;
    }

}
