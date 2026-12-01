// Sekai.ScreenLayerSpecialMaterialExchangePresenter
namespace Sekai;

class ScreenLayerSpecialMaterialExchangePresenter
{
    public ScreenLayerSpecialMaterialExchangePresenter()
    {
        TailCall(System.Object..ctor);
    }

    public void Dispose()
    {
        return;
    }

    private void OnClickListItem(ExchangeShopCell.ViewData cellData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x19 == 0) goto B12;
        if (x3 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (x1 == 0) goto B12;
        if (x9 == 0) goto B12;
        // cmp w9, #2
        if (ArmCondition.LT) goto B9;
        // cmp w8, #1
        TailCall(Sekai.ScreenLayerSpecialMaterialExchangePresenter.ShowMultiCostExchangeConfirmDialog);

    B9:
        // cmp w8, #2
        if (ArmCondition.LT) goto B18;
        TailCall(Sekai.ScreenLayerSpecialMaterialExchangePresenter.ShowMultipleExchangeCommonDialog);

    B18:
        TailCall(Sekai.ScreenLayerSpecialMaterialExchangePresenter.ShowMultipleExchangeDialog);

    B12:
        UnresolvedCall();
    }

    private void OnExecutedMaterialExchangeAPICallBackResponse(int resourceBoxId, int itemCount, APICore<EmptyRequest, UserExchangeResponse> param)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B15;
        if (x8 == 0) goto B15;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B14;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        UIUtility.ShowRewardDialog(/* … */);
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        SpecialMaterialExchangeShop.Data.SpecialMaterialExchangeShopData.RefreshItemListData(/* … */);
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        ScreenLayerSpecialMaterialExchangeView.UpdateShopView(/* … */);
        if (x8 == 0) goto B14;
        if (x9 == 0) goto B15;
        TailJumpIndirect(x3);

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    public void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B21;
        if (x8 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B21;
        ScreenLayerSpecialMaterialExchangeView.Setup(/* … */);
        if (x8 == 0) goto B16;
        if (x9 == 0) goto B21;
        TailJumpIndirect(x3);

    B8:
        if (x8 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B10:
        if (w8 == 0) goto B19;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        TailCall(CP.LogUtility.LogError);

    B16:
        return;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B21:
        UnresolvedCall();
    }

    private void OnSelectTabCell(UIPartsLeftTabListCellBase.ViewData tabData)
    {
        if (x0 == 0) goto B7;
        ScreenLayerSpecialMaterialExchangeModel.ChangeSelectTab(/* … */);
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        ScreenLayerSpecialMaterialExchangeView.UpdateShopView(/* … */);
        if (x8 == 0) goto B6;
        if (x9 == 0) goto B7;
        TailJumpIndirect(x3);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public void Setup(ScreenLayerSpecialMaterialExchangeView view, Action<SpecialMaterialExchangeShopData> onChangeHeader)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<ScreenLayerSpecialMaterialExchangeModel>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private void ShowMultiCostExchangeConfirmDialog(MasterMaterialExchange masterMaterialExchange, UserMaterialExchange userMaterialExchange, MasterResourceBox resourceBox, bool isSetContent)
    {
        // Generated implementations: 3, 412 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x24 == 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x26 == 0) goto B21;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B8:
        if (x8 == 0) goto B21;
        if (w8 == 0) goto B24;
        if (x1 != 0) goto B26;
        goto B15;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B13:
        return;

    B24:
        UnresolvedCall();
        if (x1 != 0) goto B26;

    B15:
        if (w9 != 0) goto B25;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B26:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B21;
        UnresolvedCall();
        CallConstructor<MultiCostExchangeConfirmData>(/* … */);
        if (x0 == 0) goto B21;
        TailCall(Sekai.MultiCostExchangeConfirmDialog.Setup);

    B21:
        UnresolvedCall();
    }

    private void ShowMultipleExchangeCommonDialog(ExchangeShopCell.ViewData cellData)
    {
        // Generated implementations: 2, 320 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B31;
        if (x8 == 0) goto B31;
        // cmp w9, #1
        if (ArmCondition.NE) goto B19;
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B31;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x8 == 0) goto B31;
        if (x8 == 0) goto B31;
        if (w9 == 0) goto B32;
        if (x8 == 0) goto B31;
        if (x8 == 0) goto B31;
        if (w9 == 0) goto B32;
        if (x8 == 0) goto B31;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B31;
        UnresolvedCall();
        CallConstructor<CommonTicketExchangeConfirmDialog.ViewData>(/* … */);
        if (x20 == 0) goto B31;
        CommonTicketExchangeConfirmDialog.Setup(/* … */);
        return;

    B19:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B27;
        if ((w8 & (1UL << 0)) == 0) goto B28;

    B21:
        if (w8 == 0) goto B29;

    B22:
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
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
        if ((w8 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
    }

    private void ShowMultipleExchangeDialog(MasterMaterialExchange masterMaterialExchange, UserMaterialExchange userMaterialExchange, MasterResourceBox resourceBox)
    {
        // Generated implementations: 2, 308 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x25 == 0) goto B22;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;
        goto B21;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B21;

    B10:
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x26 == 0) goto B22;
        if (x0 == 0) goto B22;
        MasterDataManager.GetMasterMaterial(/* … */);
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        Utility.UserDataUtility.GetHaveQuantity(/* … */);
        if (x8 == 0) goto B22;
        if (x20 == 0) goto B22;
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        AssetBundleNames.GetMaterialExchangeThumbnailName(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x23 == 0) goto B22;
        UnresolvedCall();
        // cmp w27, #0
        CallConstructor<MultipleExchangeDialog.InjectData>(/* … */);
        if (x0 == 0) goto B22;
        MultipleExchangeDialog.Setup(/* … */);

    B21:
        return;

    B22:
        UnresolvedCall();
    }

}
