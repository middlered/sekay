// Sekai.CrystalShop.MysekaiMissionPassView
namespace Sekai.CrystalShop;

class MysekaiMissionPassView
{
    public MysekaiMissionPassView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public override UniTask Cache()
    {
        // Async MoveNext: 472 bytes, 23 blocks, 10 conditional branches.
        // Async call: Sekai.Service.UserDataService..ctor x1
        // Generated implementations: 2, 484 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public override void CheckReadHistory()
    {
        Utility.CrystalShopUtility.HasNewLiveMissionItem(/* … */);
        return;
    }

    public void CreateData(UserShopItemResponse response)
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    private void OnClickBuy(ShopBaseItemData.Setting data, bool shouldShowDiscountAnnotation, WebviewPageType pageType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B22;
        // cmp w8, #1
        if (ArmCondition.LE) goto B27;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B6;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B17;
        // cmp w8, #4
        if (ArmCondition.NE) goto B8;
        TailCall(Sekai.CrystalShop.MysekaiMissionPassView.ShowAnotherMissionPassPaymentReflectionAwaitingDialog);

    B27:
        if (w8 == 0) goto B5;
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        TailCall(Sekai.CrystalShop.ShopBaseView.ShowWebPaymentPurchaseLockDialog);

    B6:
        TailCall(Sekai.CrystalShop.MysekaiMissionPassView.ShowAnotherMissionPassPaymentPurchaseLockDialog);

    B17:
        TailCall(Sekai.CrystalShop.ShopBaseView.ShowWebPaymentReflectionAwaitingDialog);

    B5:
        TailCall(Sekai.CrystalShop.MysekaiMissionPassView.ShowPurchaseConfirmDialog);

    B8:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B10:
        if (w8 == 0) goto B20;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        CP.LogUtility.LogError(/* … */);
        return;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B22:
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
        UnresolvedCall();
        CallConstructor<LiveMissionPassItemDataSettings>(/* … */);
        if (x19 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B6;

    B5:
        return;

    B6:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        CrystalShop.MysekaiMissionPassCell.Setup(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);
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
        // Async MoveNext: 1700 bytes, 100 blocks, 41 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.MasterDataManager.GetMasterLiveMissionPeriodNow x1
        // Async call: Sekai.MasterDataManager.GetMasterMysekaiMissionPass x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1744 bytes total.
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
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        CrystalShop.MysekaiMissionPassView.CreateData(/* … */);
        CrystalShop.MysekaiMissionPassView.SetCellData(/* … */);
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        if (x8 == 0) goto B7;
        TailCall(Sekai.UI.ListView.Show);

    B7:
        UnresolvedCall();
    }

    private void ShowAnotherMissionPassPaymentPurchaseLockDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private void ShowAnotherMissionPassPaymentReflectionAwaitingDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private void ShowPurchaseConfirmDialog(ShopBaseItemData.Setting data, bool shouldShowDiscountAnnotation, WebviewPageType pageType)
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
        if (x24 == 0) goto B7;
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
        CallIndirect(x9);
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
    }

}
