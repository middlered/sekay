// Sekai.CrystalShop.MysekaiColorfulPassView
namespace Sekai.CrystalShop;

class MysekaiColorfulPassView
{
    public MysekaiColorfulPassView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public override UniTask Cache()
    {
        // Async MoveNext: 908 bytes, 43 blocks, 16 conditional branches.
        // Async call: Sekai.Service.UserDataService..ctor x1
        // Async call: Sekai.Service.UserDataService.LoadMysekaiColorfulPass x1
        // Generated implementations: 2, 920 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void CreateData(UserShopItemResponse response, UserMysekaiColorfulPass userMysekaiColorfulPass)
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B4;
        CallIndirect(x9);
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    private void OnClickBuy(ShopBaseItemData.Setting data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B21;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B8;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B7;
        if (w8 != 0) goto B9;
        TailCall(Sekai.CrystalShop.MysekaiColorfulPassView.ShowPurchaseConfirmDialog);

    B7:
        TailCall(Sekai.CrystalShop.ShopBaseView.ShowWebPaymentPurchaseLockDialog);

    B8:
        TailCall(Sekai.CrystalShop.ShopBaseView.ShowWebPaymentReflectionAwaitingDialog);

    B9:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B11:
        if (w8 == 0) goto B19;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        CP.LogUtility.LogError(/* … */);
        return;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B21:
        UnresolvedCall();
    }

    private void OnClickDetail()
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

    private void OnCreateCell(ListViewItem item, int listIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B6;

    B5:
        return;

    B6:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        CrystalShop.MysekaiColorfulPassCell.Setup(/* … */);
        return;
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
        if (x19 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x10, x9
        if (ArmCondition.EQ) goto B6;

    B5:
        return;

    B6:
        TailJumpIndirect(x2);
    }

    public override UniTask PreLoad(UserShopItemResponse response)
    {
        // Async MoveNext: 1656 bytes, 94 blocks, 39 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.MasterDataManager.GetMasterBillingShopItem x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1700 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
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
        if (x20 == 0) goto B11;
        UnresolvedCall();
        if (x21 != 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B5:
        if (x20 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B11;
        UI.ListView.CreateViewItem(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x19 == 0) goto B11;
        TailCall(Sekai.UI.ListView.SetContentPosition);

    B11:
        UnresolvedCall();
    }

    public override void Show(UserShopItemResponse response, bool isForce = false)
    {
        // Async MoveNext: 496 bytes, 30 blocks, 9 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.CrystalShop.MysekaiColorfulPassView.CreateData x1
        // Async call: Sekai.CrystalShop.MysekaiColorfulPassView.SetCellData x1
        // Async call: Sekai.Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.UI.ListView.Show x1
        // Async call: Sekai.UserDataManager.GetUserMysekaiColorfulPass x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Generated implementations: 2, 508 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void ShowPurchaseConfirmDialog(ShopBaseItemData.Setting data)
    {
        // Generated implementations: 1, 104 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        WordingManager.Get(/* … */);
        CrystalShop.PassShopBuyConfirmDialog.Show(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B7;
        TailJumpIndirect(x3);

    B7:
        UnresolvedCall();
    }

}
