// Sekai.CommonTicketExchangeConfirmDialog
namespace Sekai;

class CommonTicketExchangeConfirmDialog
{
    public CommonTicketExchangeConfirmDialog()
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
        if (x19 == 0) goto B27;
        System.Object.GetType(/* … */);
        System.String.Format(/* … */);
        if (x8 == 0) goto B20;
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B22;

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B12:
        // cmp x10, x9
        if (w8 != 0) goto B5;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B14:
        if (x8 == 0) goto B27;
        if (x21 == 0) goto B27;
        if (x9 == 0) goto B27;
        // cmp w10, w11
        if (ArmCondition.HS) goto B28;
        if (x8 == 0) goto B27;
        TailCall(Sekai.CommonRewardCellData.Setup);

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B21:
        if (w8 == 0) goto B10;

    B22:
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        TailCall(CP.LogUtility.LogError);

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
    }

    private void OnInstantiate(ListViewItem item)
    {
        return;
    }

    private void SetCellData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B10;
        UnresolvedCall();
        if (x21 != 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B5:
        if (x20 == 0) goto B10;
        UnresolvedCall();
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        TailCall(Sekai.UI.ListView.CreateViewItem);

    B10:
        UnresolvedCall();
    }

    public void Setup(CommonTicketExchangeConfirmDialog.ViewData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x19 == 0) goto B24;
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        CallIndirect(x9);
        CommonTicketExchangeConfirmDialog.SetCellData(/* … */);
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B24;
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        Utility.UserDataUtility.GetHaveQuantity(/* … */);
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B24;
        System.Int32.ToString(/* … */);
        if (x22 == 0) goto B24;
        CallIndirect(x9);
        System.Int32.ToString(/* … */);
        if (x22 == 0) goto B24;
        CallIndirect(x9);
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        // cmp w21, w23
        ColorUtility.GetExchangeTextColor(/* … */);
        if (x22 == 0) goto B24;
        CallIndirect(x9);
        if (x0 == 0) goto B24;
        // cmp w21, w23
        UnityEngine.Behaviour.set_enabled(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B23;
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        AssetBundleNames.GetMaterialExchangeThumbnailName(/* … */);
        if (x0 == 0) goto B24;
        UI.UITextureLoader.Load(/* … */);
        if (x0 == 0) goto B24;
        UI.UITextureLoader.Load(/* … */);

    B23:
        return;

    B24:
        UnresolvedCall();
    }

}
