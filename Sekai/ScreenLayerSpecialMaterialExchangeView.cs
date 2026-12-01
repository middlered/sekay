// Sekai.ScreenLayerSpecialMaterialExchangeView
namespace Sekai;

class ScreenLayerSpecialMaterialExchangeView
{
    public ScreenLayerSpecialMaterialExchangeView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void OnSetupCell(ListViewItem item, int index)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.HS) goto B5;
        goto B6;

    B5:
        // cmp x9, x8

    B6:
        if (x0 == 0) goto B9;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B9;
        ExchangeShopCell.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        return;

    B9:
        UnresolvedCall();
    }

    public void Setup(ScreenLayerSpecialMaterialExchangeModel model, Action<ExchangeShopCell.ViewData> onClickShopCell, Action<UIPartsLeftTabListCellBase.ViewData> onSelectTabCell)
    {
        // Generated implementations: 1, 36 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B15;
        UnresolvedCall();
        if (x20 == 0) goto B15;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x23 != 0) goto B10;
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (x21 == 0) goto B15;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B15;
        UnresolvedCall();
        TailCall(Sekai.ScreenLayerSpecialMaterialExchangeView.UpdateShopView);

    B15:
        UnresolvedCall();
    }

    public void UpdateShopView(SpecialMaterialExchangeShopData shopData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B31;
        UnresolvedCall();
        if (x8 == 0) goto B31;
        if (x0 == 0) goto B31;
        UI.ListView.CreateViewItem(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x21 == 0) goto B31;
        UI.ListView.SetContentPosition(/* … */);
        if (x8 == 0) goto B31;
        if (w9 != 0) goto B37;
        UnresolvedCall();

    B37:
        TimeUtility.TimestampToDateTime(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = System.DateTime.Year;
        UnresolvedCall();
        if (x20 == 0) goto B31;
        if (x0 == 0) goto B16;
        UnresolvedCall();
        if (x0 == 0) goto B33;

    B16:
        if (w8 == 0) goto B32;
        UnresolvedCall();
        _ = System.DateTime.Month;
        UnresolvedCall();
        if (x0 == 0) goto B19;
        UnresolvedCall();
        if (x0 == 0) goto B33;

    B19:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B32;
        UnresolvedCall();
        _ = System.DateTime.Day;
        UnresolvedCall();
        if (x0 == 0) goto B22;
        UnresolvedCall();
        if (x0 == 0) goto B33;

    B22:
        // cmp w8, #2
        if (ArmCondition.LS) goto B32;
        UnresolvedCall();
        _ = System.DateTime.Hour;
        UnresolvedCall();
        if (x0 == 0) goto B25;
        UnresolvedCall();
        if (x0 == 0) goto B33;

    B25:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B32;
        UnresolvedCall();
        _ = System.DateTime.Minute;
        UnresolvedCall();
        if (x0 == 0) goto B28;
        UnresolvedCall();
        if (x0 == 0) goto B33;

    B28:
        // cmp w8, #4
        if (ArmCondition.LS) goto B32;
        UnresolvedCall();
        if (x19 == 0) goto B31;
        UI.CustomTextMesh.SetWordingText(/* … */);
        return;

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
    }

}
