// Sekai.CrystalShop.CrystalShopView
namespace Sekai.CrystalShop;

class CrystalShopView
{
    public CrystalShopView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public override UniTask Cache()
    {
        // Async MoveNext: 904 bytes, 51 blocks, 23 conditional branches.
        // Generated implementations: 2, 916 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void CreateData(UserShopItemResponse response)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        AdRewardManager.CheckDailyLimit(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        AdRewardManager.GetDailyCount(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterAdReward(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B12;
        // cmp w11, w10
        if (ArmCondition.LO) goto B12;
        // cmp x9, x8
        if (ArmCondition.NE) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B12;
        CallIndirect(x9);
        TailCall(Unresolved);

    B12:
        UnresolvedCall();
    }

    private void OnClickAdRewardCallback(ShopBaseItemData.Setting data)
    {
        // Generated implementations: 1, 240 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B4;
        TailCall(Sekai.AdRewardManager.DisplayAd);

    B4:
        UnresolvedCall();
    }

    private void OnClickShopDetailCallback(ShopBaseItemData.Setting data)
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
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x25 == 0) goto B11;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B11;
        // cmp w11, w10
        if (ArmCondition.LO) goto B11;
        // cmp x9, x8
        if (ArmCondition.NE) goto B11;
        UnresolvedCall();
        TailCall(Unresolved);

    B11:
        UnresolvedCall();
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
        if (x19 == 0) goto B12;
        // cmp w10, w9
        if (ArmCondition.LO) goto B13;
        // cmp x8, x1
        if (ArmCondition.NE) goto B13;
        if (x0 == 0) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B10;
        if (x0 == 0) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        CrystalShop.ShopCell.SetupAdReward(/* … */);
        return;

    B10:
        if (x0 == 0) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        CrystalShop.ShopCell.Setup(/* … */);
        return;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
    }

    private void OnFinishedCompletedReward()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        AdRewardManager.CheckDailyLimit(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        AdRewardManager.GetDailyCount(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterAdReward(/* … */);
        if (x20 == 0) goto B11;
        // cmp w11, w10
        if (ArmCondition.LO) goto B11;
        // cmp x9, x8
        if (ArmCondition.NE) goto B11;
        UnresolvedCall();
        if (x8 == 0) goto B10;
        TailJumpIndirect(x2);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public override void OnHide()
    {
        return;
    }

    private void OnInstantiate(ListViewItem item)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        // cmp w10, w9
        if (ArmCondition.LO) goto B6;
        // cmp x9, x1
        if (ArmCondition.NE) goto B6;
        TailJumpIndirect(x2);

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
    }

    public override UniTask PreLoad(UserShopItemResponse response)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    private void SetCellData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        if (x21 != 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B5:
        if (x20 == 0) goto B12;
        UnresolvedCall();
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        UI.ListView.CreateViewItem(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x19 == 0) goto B12;
        TailCall(Sekai.UI.ListView.SetContentPosition);

    B12:
        UnresolvedCall();
    }

    public override void Show(UserShopItemResponse response, bool isForce = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        CrystalShop.CrystalShopView.CreateData(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        CrystalShop.CrystalShopView.SetCellData(/* … */);
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B6;
        TailCall(Sekai.UI.ListView.Show);

    B6:
        UnresolvedCall();
    }

}
