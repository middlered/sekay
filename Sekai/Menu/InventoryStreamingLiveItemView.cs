// Sekai.Menu.InventoryStreamingLiveItemView
namespace Sekai.Menu;

class InventoryStreamingLiveItemView
{
    public InventoryStreamingLiveItemView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Service.MaterialExchangeDataService>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void CreateData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<Menu.Data.InventoryStreamingLiveItemData>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B4;
        CallIndirect(x9);
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    private void ExecuteInitialBehaviour(ScreenLayerInventory.BootArg.InitialBehaviour initialBehaviour)
    {
        // Generated implementations: 1, 32 bytes total.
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
        if (w19 == 0) goto B25;
        // cmp w19, #1
        if (ArmCondition.NE) goto B7;
        if (w8 == 0) goto B15;
        if (x20 != 0) goto B19;
        goto B16;

    B7:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B39;
        if ((w8 & (1UL << 0)) == 0) goto B40;

    B9:
        if (w8 == 0) goto B41;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        goto B38;

    B15:
        UnresolvedCall();
        if (x20 != 0) goto B19;

    B16:
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B19:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B30;
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B43;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B43;
        InventoryItemDetailDialog.StreamingLiveItemSetup(/* … */);

    B25:
        return;

    B30:
        if (x8 == 0) goto B44;
        if ((w8 & (1UL << 0)) == 0) goto B45;

    B32:
        if (w8 == 0) goto B46;

    B33:
        if ((w8 & (1UL << 0)) != 0) goto B35;

    B34:
        UnresolvedCall();

    B35:
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:

    B38:
        CP.LogUtility.LogError(/* … */);
        return;

    B39:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B40:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B41:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B44:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B32;

    B45:
        UnresolvedCall();
        if (w8 != 0) goto B33;

    B46:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B34;
        goto B35;

    B43:
        UnresolvedCall();
    }

    public override void InitializeDisplay(ScreenLayerInventory.BootArg.InitialBehaviour initialBehaviour)
    {
        TailCall(Sekai.Menu.InventoryStreamingLiveItemView.ExecuteInitialBehaviour);
    }

    private void OnClickItemDetailCallback(InventoryItemDataBase.Setting data)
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
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.InventoryItemDetailDialog.StreamingLiveItemSetup);

    B8:
        UnresolvedCall();
    }

    private void OnCreateCell(ListViewItem item, int listIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B9;
        // cmp w10, w9
        if (ArmCondition.LO) goto B10;
        // cmp x8, x1
        if (ArmCondition.NE) goto B10;
        Menu.InventoryCell.Setup(/* … */);
        if (x21 == 0) goto B9;
        if (x0 == 0) goto B9;
        // cmp w8, #0x1e
        UI.CustomImage.SetActive(/* … */);
        return;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
    }

    private void OnInstantiate(ListViewItem item)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        // cmp w10, w9
        if (ArmCondition.LO) goto B6;
        // cmp x8, x1
        if (ArmCondition.NE) goto B6;
        return;

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
    }

    private void SetupCellData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B10;
        UnresolvedCall();
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        UI.ListView.CreateViewItem(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x19 == 0) goto B10;
        TailCall(Sekai.UI.ListView.SetContentPosition);

    B10:
        UnresolvedCall();
    }

    public override void Show()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Menu.InventoryStreamingLiveItemView.CreateData(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        Menu.InventoryStreamingLiveItemView.SetupCellData(/* … */);
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

}
