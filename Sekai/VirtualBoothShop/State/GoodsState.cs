// Sekai.VirtualBoothShop.State.GoodsState
namespace Sekai.VirtualBoothShop.State;

class GoodsState
{
    public GoodsState(VirtualBoothShopPageBase targetPage, Action onChangeUserAvatar)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B6;
        // cmp w11, w9
        if (ArmCondition.HS) goto B7;
        // cmp w11, w9
        if (ArmCondition.LO) goto B8;

    B5:
        // cmp x9, x8
        goto B9;

    B6:
        goto B9;

    B7:
        // cmp x10, x8
        // cmp w11, w9
        if (ArmCondition.HS) goto B5;

    B8:

    B9:
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private List<VirtualShopItemCell.ViewData> CreateViewData()
    {
        // Generated implementations: 2, 168 bytes total.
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
        VirtualShopUtility.GetBoothShopsInCurrentVirtualLive(/* … */);
        if (x0 == 0) goto B16;
        if (w8 == 0) goto B16;
        if (w8 == 0) goto B7;
        if (x20 != 0) goto B11;
        goto B8;

    B7:
        UnresolvedCall();
        if (x20 != 0) goto B11;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B16;
        VirtualShopUtility.GetVirtualShopItemsOf(/* … */);
        if (w8 == 0) goto B18;
        if (x20 == 0) goto B19;

    B14:
        if (x19 != 0) goto B22;
        goto B40;

    B16:

    B17:
        return Result();

    B18:
        UnresolvedCall();
        if (x20 != 0) goto B14;

    B19:
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B40;

    B22:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;
        goto B25;

    B24:
        // cmp w21, w8
        if (ArmCondition.GE) goto B17;

    B25:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B40;
        VirtualShopUtility.TryGetUserVirtualShop(/* … */);
        if (w0 == 0) goto B24;
        if (x8 == 0) goto B40;
        goto B30;

    B29:
        if (x8 == 0) goto B40;

    B30:
        if (x8 == 0) goto B40;
        // cmp w28, w9
        if (ArmCondition.GE) goto B24;
        if (x8 == 0) goto B40;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B40;
        // cmp w22, w8
        if (ArmCondition.NE) goto B29;
        if (x8 == 0) goto B40;
        if (x8 == 0) goto B40;
        // cmp w28, w9
        if (ArmCondition.HS) goto B41;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<VirtualShop.VirtualShopItemCell.ViewData>(/* … */);
        if (x20 == 0) goto B40;
        UnresolvedCall();
        goto B29;

    B40:
        UnresolvedCall();

    B41:
        UnresolvedCall();
    }

    public override void OnEnter()
    {
        // Generated implementations: 1, 216 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B12;
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        VirtualBoothShop.State.GoodsState.CreateViewData(/* … */);
        if (x0 == 0) goto B11;
        if (x19 == 0) goto B12;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        if (x0 == 0) goto B12;
        TailCall(Sekai.FixedSizeReuseScroller.Refresh);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public override void OnExit()
    {
        if (x20 == 0) goto B4;
        CallIndirect(x9);
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    private void OnSelectedItem(VirtualShopItemCell.ViewData viewData, int dataIndex)
    {
        // Async MoveNext: 2020 bytes, 131 blocks, 45 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.FixedSizeReuseScroller.Refresh x1
        // Async call: Sekai.VirtualBoothShop.State.GoodsState.CreateViewData x1
        // Async call: Sekai.VirtualLiveShopCell.AccessoryViewData..ctor x1
        // Async call: Sekai.VirtualLiveShopCell.BoostItemViewData..ctor x1
        // Async call: Sekai.VirtualLiveShopCell.CoordinateViewData..ctor x1
        // Async call: Sekai.VirtualLiveShopCell.CostumeViewData..ctor x1
        // Async call: Sekai.VirtualLiveShopCell.PenlightViewData..ctor x1
        // Async call: Sekai.VirtualShopUtility.CanExecuteBoothShopAction x1
        // Async call: Sekai.VirtualShopUtility.OpenTimeOverDialog x1
        // Async call: Sekai.VirtualShopUtility.ShowExchangeConfirmDialogAsync x1
        // Async call: System.Action..ctor x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x1
        // Async call: System.String.op_Equality x5
        // Generated implementations: 3, 2160 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public override void OnUpdate()
    {
        return;
    }

}
