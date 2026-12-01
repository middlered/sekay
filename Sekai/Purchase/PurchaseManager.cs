// Sekai.Purchase.PurchaseManager
namespace Sekai.Purchase;

class PurchaseManager
{
    public PurchaseManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(CP.SingletonMonoBehaviour<object>..ctor);
    }

    public UniTask<Purchaser.BuyProductResult> BuyProduct(ShopBaseItemData.Setting setting)
    {
        // Async MoveNext: 3528 bytes, 204 blocks, 77 conditional branches.
        // Async call: AdjustManager.TrackPurchase x1
        // Async call: CP.LogUtility.WriteLog x6
        // Async call: CP.Purchase.Purchaser.BuyProduct x1
        // Async call: CP.Purchase.Purchaser.FinishPurchase x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Purchase.PurchaseManager.DefferedReceipt x1
        // Async call: Sekai.Purchase.PurchaseManager.PurchaseReceipt x1
        // Async call: Sekai.Service.BillingDataService.AfterBilling x1
        // Async call: Sekai.Service.ServiceException..ctor x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove x1
        // Async call: System.Int32.ToString x1
        // Async call: System.String.Concat x4
        // Generated implementations: 2, 3620 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void CreatePenaltyDialog(string message, BillingPenaltyCode code, bool isAction)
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B8;
        UnresolvedCall();
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B8;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.Common1ButtonDialog.SetMessageBodyText);

    B8:
        UnresolvedCall();
    }

    private UniTask<string> DefferedReceipt(string iapReceipt, ShopBaseItemData.Setting setting)
    {
        // Async MoveNext: 260 bytes, 8 blocks, 3 conditional branches.
        // Async call: CP.Purchase.ReceiptParser.ParseAppleReceipt x1
        // Generated implementations: 2, 352 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private IEnumerator DelayInitialize()
    {
        // Generated implementations: 6, 236 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<Purchase.PurchaseManager.<DelayInitialize>d__36>(/* … */);
        return Result();
    }

    private void ExecutePenalty(BillingPenaltyCode code, bool isAction)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w21, #2
        if (ArmCondition.LO) goto B10;
        // cmp w8, #2
        if (ArmCondition.NE) goto B11;
        if (w20 == 0) goto B10;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = ScreenManager.Instance;
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;
        ScreenManager.GetPrevUIScreenType(/* … */);
        if (x20 == 0) goto B12;
        ScreenManager.PushUIScreen(/* … */);

    B10:

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public bool ExistsPendingReceipt(string productId)
    {
        return Result();
    }

    public bool ExistsReReflectReceipt()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B6;

    B5:
        if (x8 != 0) goto B9;

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();

    B9:
        if (x8 == 0) goto B16;
        if (x0 != 0) goto B17;

    B16:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B14;

    B17:
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        // cmp w0, #0
        return Result();

    B13:
        return Result();

    B14:
        UnresolvedCall();
    }

    private UniTask GetReReflectReceiptFromItemId(string iapReceipt)
    {
        // Async MoveNext: 852 bytes, 42 blocks, 15 conditional branches.
        // Async call: CP.Purchase.ReceiptParser.ParseAppleReceipt x1
        // Async call: Sekai.Service.BillingDataService.InfoBilling x1
        // Generated implementations: 2, 864 bytes total.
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

    public int GetReceiptPendingStatus()
    {
        return Result();
    }

    public UniTask Initialize()
    {
        // Async MoveNext: 2032 bytes, 119 blocks, 49 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: CP.Purchase.Purchaser..ctor x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.MasterDataManager.GetMasterBillingProductList x1
        // Async call: Sekai.Purchase.PurchaseManager.InitializeIos x1
        // Async call: System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 2636 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void InitializeIos(List<string> productIds)
    {
        // Generated implementations: 1, 76 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        CP.Purchase.Purchaser.InitializeIos(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B5;
        TailCall(System.Threading.Tasks.Task.ContinueWith);

    B5:
        UnresolvedCall();
    }

    public bool IsGooglePendingReceipt(int purchaseState)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterConfigToInt(/* … */);
        // cmn w0, #1
        if (ArmCondition.EQ) goto B6;
        // cmp w0, w19
        if (ArmCondition.NE) goto B8;
        return Result();

    B6:
        // cmp w19, #4
        if (ArmCondition.NE) goto B8;
        return Result();

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    private void LoadFromStorage()
    {
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        TailCall(Unresolved);
    }

    private UniTask OnAgeRegistCallBack()
    {
        // Async MoveNext: 1308 bytes, 86 blocks, 34 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Sekai.Service.UserDataService.UpdateAge x1
        // Generated implementations: 2, 1320 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask OnFinalConfirmCallBack()
    {
        // Async MoveNext: 1296 bytes, 65 blocks, 22 conditional branches.
        // Async call: Sekai.CrystalShop.ShopAgeConfirmDialog.get_Setting x1
        // Async call: Sekai.CrystalShop.ShopAgeFinalConfirmDialog.Setup x1
        // Async call: Sekai.ScreenManager.Show2ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.Service.UserDataService.CheckAge x1
        // Async call: System.Action..ctor x2
        // Generated implementations: 4, 1492 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override void OnInitialize()
    {
        // Async MoveNext: 408 bytes, 15 blocks, 4 conditional branches.
        // Async call: Sekai.Purchase.PurchaseManager.DelayInitialize x1
        // Async call: Sekai.Service.ServiceBase..ctor x1
        // Async call: Sekai.Service.UserDataService..ctor x1
        // Async call: UnityEngine.MonoBehaviour.StartCoroutine x1
        // Generated implementations: 2, 420 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void OnTitleDialogCallBack()
    {
        // Generated implementations: 1, 88 bytes total.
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (w8 == 0) goto B15;
        if (x23 == 0) goto B16;

    B6:
        if (x19 == 0) goto B19;

    B7:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x8 == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B9:
        if (w8 == 0) goto B22;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        TailCall(CP.LogUtility.LogError);

    B15:
        UnresolvedCall();
        if (x23 != 0) goto B6;

    B16:
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B7;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B22:
        UnresolvedCall();
        goto B10;
    }

    public void PenaltyDialog(int penaltyCount, bool isAction)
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
        // cmp w21, #2
        if (ArmCondition.EQ) goto B36;
        // cmp w21, #1
        if (ArmCondition.EQ) goto B6;
        if (w21 != 0) goto B19;
        return;

    B6:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        WordingManager.Get(/* … */);
        if (x8 == 0) goto B27;
        if ((w8 & (1UL << 0)) == 0) goto B28;

    B15:
        if (w8 == 0) goto B29;

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        System.String.Format(/* … */);
        TailCall(Sekai.Purchase.PurchaseManager.CreatePenaltyDialog);

    B36:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        WordingManager.Get(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B35;
        if (x8 == 0) goto B35;
        Extensions.DateTimeExtenstions.ToDisplayString(/* … */);
        System.String.Format(/* … */);
        TailCall(Sekai.Purchase.PurchaseManager.CreatePenaltyDialog);

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        WordingManager.Get(/* … */);
        if (x8 == 0) goto B31;
        if ((w8 & (1UL << 0)) == 0) goto B32;

    B23:
        if (w8 == 0) goto B33;

    B24:
        if ((w8 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        System.String.Format(/* … */);
        TailCall(Sekai.Purchase.PurchaseManager.CreatePenaltyDialog);

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B28:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B32:
        UnresolvedCall();
        if (w8 != 0) goto B24;

    B33:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B35:
        UnresolvedCall();
    }

    private UniTask<string> PurchaseReceipt(string iapReceipt, ShopBaseItemData.Setting setting)
    {
        // Async MoveNext: 1252 bytes, 58 blocks, 21 conditional branches.
        // Async call: CP.LogUtility.WriteLogFile x2
        // Async call: CP.Purchase.ReceiptParser.ParseAppleReceipt x1
        // Async call: Sekai.Service.BillingDataService.Billing x1
        // Async call: System.String.Concat x2
        // Generated implementations: 2, 1344 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void PushCrystalShop(Action<bool> onFinish, CrystalShopContent.PageType pageType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        if (x21 == 0) goto B9;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;
        ScreenManager.PushUIScreen(/* … */);
        if (x19 == 0) goto B8;
        CallIndirect(x8);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public UniTask ReReflectProduct()
    {
        // Async MoveNext: 3568 bytes, 202 blocks, 79 conditional branches.
        // Async call: CP.LogUtility.LogError x2
        // Async call: Sekai.CrystalShop.Data.ReReflectItemData..ctor x1
        // Async call: Sekai.Purchase.PurchaseManager.GetReReflectReceiptFromItemId x1
        // Async call: Sekai.Purchase.PurchaseManager.PurchaseReceipt x1
        // Async call: Sekai.Purchase.PurchaseManager.ReReflectProductFinish x2
        // Async call: Sekai.Purchase.PurchaseManager.get_NotPurchaseReceipts x1
        // Async call: Sekai.Service.ServiceException..ctor x1
        // Async call: System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Values x1
        // Async call: System.Enum.ToString x3
        // Async call: System.Int32.ToString x1
        // Async call: System.String.Concat x3
        // Generated implementations: 2, 3580 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask ReReflectProductFinish(string receipt, ShopBaseItemData.Setting setting)
    {
        // Async MoveNext: 2280 bytes, 142 blocks, 48 conditional branches.
        // Async call: AdjustManager.TrackPurchase x1
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.Purchase.Purchaser.FinishPurchase x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Sekai.MasterDataManager.GetMasterBillingProduct x1
        // Async call: Sekai.MasterDataManager.GetMasterBillingShopItem x1
        // Async call: Sekai.Purchase.PurchaseManager.SetEnableColorfulPassExpiredCheck x1
        // Async call: Sekai.Purchase.PurchaseManager.SetEnableMysekaiColorfulPassExpiredCheck x1
        // Async call: Sekai.Purchase.PurchaseManager.get_NotPurchaseReceipts x1
        // Async call: Sekai.Service.BillingDataService.AfterBilling x1
        // Async call: Sekai.Service.UserDataService.LoadColorfulPass x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove x1
        // Generated implementations: 2, 2292 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask Refund()
    {
        // Async MoveNext: 1512 bytes, 78 blocks, 27 conditional branches.
        // Async call: Sekai.Common1ButtonDialog.SetMessageBodyText x1
        // Async call: Sekai.Purchase.PurchaseManager.PenaltyDialog x1
        // Async call: Sekai.ScreenManager.Show1ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.Service.BillingDataService.Refund x1
        // Async call: Sekai.WordingManager.Get x2
        // Async call: System.String.Format x2
        // Generated implementations: 2, 1524 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void SetEnableCancelBillingLockFlag(bool isEnable)
    {
        return;
    }

    public void SetEnableColorfulPassExpiredCheck(bool enable = false)
    {
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B2;
        TailCall(Sekai.ApplicationLocalSettings.SaveToStorage);

    B2:
        UnresolvedCall();
    }

    public void SetEnableMysekaiColorfulPassExpiredCheck(bool enable)
    {
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B2;
        TailCall(Sekai.ApplicationLocalSettings.SaveToStorage);

    B2:
        UnresolvedCall();
    }

    public bool ShouldCheckColorfulPassExpired()
    {
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public bool ShouldCheckMysekaiColorfulPassExpired()
    {
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public void ShowCancelDialog()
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
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public void ShowColorfulPassAlertDialog(Action<bool> onFinish, Action onCancel)
    {
        // Generated implementations: 2, 248 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B7;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    public void ShowDeferredDialog()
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
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public void ShowDialog(Action<bool> onCheck)
    {
        // Generated implementations: 2, 232 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        UnresolvedCall();
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B7;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B7;
        TailCall(Sekai.CrystalShop.ShopAgeConfirmDialog.Setup);

    B7:
        UnresolvedCall();
    }

    public void ShowErrorDialog(Action onFinish, string messageBodyKey = "MSG_SHOP_PURCHASE_ERROR", bool isGoToTitle = false)
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        if (x23 == 0) goto B13;
        UnresolvedCall();
        if (w21 == 0) goto B8;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B13;
        goto B12;

    B8:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B13;

    B12:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return;

    B13:
        UnresolvedCall();
    }

    public void ShowMysekaiColorfulPassAlertDialog(Action<bool> onFinish)
    {
        // Generated implementations: 2, 224 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B7;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    public void ShowPaymentPendingDialog(Action onFinished)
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
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public void ShowProductUpdateDialog()
    {
        // Generated implementations: 1, 88 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (w8 == 0) goto B8;
        if (x23 == 0) goto B9;

    B6:
        if (x19 == 0) goto B12;

    B7:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return;

    B8:
        UnresolvedCall();
        if (x23 != 0) goto B6;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B7;

    B12:
        UnresolvedCall();
    }

    public void ShowPurchaseLimitOverDialog(Action onFinish)
    {
        // Generated implementations: 1, 28 bytes total.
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
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B11;
        UnresolvedCall();
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B11;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (x19 == 0) goto B11;
        TailCall(Sekai.CrystalShop.ShopPurchaseLimitOverDialog.Setup);

    B11:
        UnresolvedCall();
    }

    public void ShowReReflectDialog(Action onReReflectAction)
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

    public void ShowReReflectSuccessDialog()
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
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public void ShowSuccessDialog(ShopBaseItemData.Setting setting, Action onClickOk)
    {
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

    B2:
        if (x20 == 0) goto B48;
        // cmp w8, #5
        if (ArmCondition.GT) goto B62;
        // cmp w8, #3
        if (ArmCondition.LO) goto B5;
        // cmp w8, #4
        if (ArmCondition.EQ) goto B22;
        // cmp w8, #5
        if (ArmCondition.NE) goto B12;
        if (x8 == 0) goto B48;
        if (x8 == 0) goto B48;
        if (w8 != 0) goto B36;
        goto B35;

    B62:
        // cmp w8, #7
        if (ArmCondition.LE) goto B66;
        // cmp w8, #8
        if (ArmCondition.EQ) goto B30;
        // cmp w8, #9
        if (ArmCondition.EQ) goto B22;
        // cmp w8, #0xa
        if (ArmCondition.NE) goto B12;

    B5:
        if (w8 != 0) goto B50;
        UnresolvedCall();

    B50:
        WordingManager.Get(/* … */);
        System.String.Format(/* … */);

    B51:
        if (w8 != 0) goto B38;
        goto B37;

    B66:
        // cmp w8, #6
        if (ArmCondition.EQ) goto B26;
        // cmp w8, #7
        if (ArmCondition.NE) goto B12;

    B22:
        if (x8 == 0) goto B48;
        if (x8 == 0) goto B48;
        if (w8 != 0) goto B36;
        goto B35;

    B26:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B48;
        _ = UserDataManager.UserColorfulPassV2;
        if (x0 == 0) goto B48;
        if (w8 != 0) goto B36;
        goto B35;

    B30:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B48;
        UserDataManager.GetUserMysekaiColorfulPass(/* … */);
        if (x0 == 0) goto B46;
        if (w8 != 0) goto B34;

    B33:
        UnresolvedCall();

    B34:
        TimeUtility.TimestampToDateTime(/* … */);
        if (w8 != 0) goto B36;

    B35:
        UnresolvedCall();

    B36:
        WordingManager.Get(/* … */);
        System.String.Format(/* … */);
        if (w8 != 0) goto B38;

    B37:
        UnresolvedCall();

    B38:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B48;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        if (x0 == 0) goto B48;
        ItemPurchasedSubWindowDialog.Setup(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B48;
        SoundManager.PlaySEOneShot(/* … */);
        return;

    B12:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B42;
        if ((w8 & (1UL << 0)) == 0) goto B43;

    B14:
        if (w8 == 0) goto B44;

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B68:
        UnresolvedCall();

    B17:
        if (w8 != 0) goto B53;
        UnresolvedCall();

    B53:
        CP.LogUtility.LogError(/* … */);
        goto B51;

    B42:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B43:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B44:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B68;
        goto B17;

    B46:
        if (w8 != 0) goto B34;
        goto B33;

    B48:
        UnresolvedCall();
    }

    public void ShowWaitPaymentDialog()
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
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private void SyncDefferedReceipt()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x8 != 0) goto B76;
        goto B77;

    B4:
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
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B77;

    B76:
        if (x0 != 0) goto B78;

    B77:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B63;

    B78:
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        if (w0 == 0) goto B57;

    B79:
        UnresolvedCall();
        CallConstructor<UserDeferredSyncAPIRequest>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x27 == 0) goto B63;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();

    B12:
        if (x8 == 0) goto B81;
        if (x0 != 0) goto B82;

    B81:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B63;

    B82:
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        // cmp w0, #1
        if (ArmCondition.LT) goto B54;
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();

    B18:
        if (x8 == 0) goto B84;
        if (x0 != 0) goto B85;

    B84:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B63;

    B85:
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B63;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B23:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B52;
        if ((w9 & (1UL << 0)) != 0) goto B86;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B28;
        goto B29;

    B86:
        if ((w9 & (1UL << 0)) != 0) goto B29;

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
        CP.Purchase.ReceiptParser.ParseGoogleReceipt(/* … */);
        UnityEngine.JsonUtility.FromJson<__Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();
        UnresolvedCall();

    B31:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B39;
        MasterDataManager.GetMasterConfigToInt(/* … */);
        // cmn w0, #1
        if (ArmCondition.EQ) goto B35;
        // cmp w0, w24
        if (ArmCondition.NE) goto B23;
        goto B36;

    B35:
        // cmp w24, #4
        if (ArmCondition.NE) goto B23;

    B36:
        UnresolvedCall();
        CallConstructor<UserDeferredBillingAPIRequest>(/* … */);
        if (x24 == 0) goto B40;
        UnresolvedCall();
        UnresolvedCall();
        if (x28 == 0) goto B41;
        UnresolvedCall();
        goto B23;

    B39:
        UnresolvedCall();
        goto B66;

    B40:
        UnresolvedCall();
        goto B66;

    B41:
        UnresolvedCall();
        goto B66;
        goto B47;
        goto B47;
        goto B47;
        goto B47;
        goto B47;

    B47:
        // cmp w1, #1
        if (ArmCondition.NE) goto B71;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B65;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B51;
        UnresolvedCall();

    B51:
        CP.LogUtility.LogException(/* … */);
        goto B23;

    B52:

    B53:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 != 0) goto B64;

    B54:
        if (x0 == 0) goto B63;
        Service.BillingDataService.SyncNotReflectedReceipt(/* … */);

    B56:
        return;

    B57:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B63;
        if (x8 == 0) goto B56;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B63;
        if (x8 == 0) goto B63;
        if (x8 != 0) goto B79;
        goto B56;

    B63:
        UnresolvedCall();

    B64:
        UnresolvedCall();

    B65:
        UnresolvedCall();
        UnresolvedCall();

    B66:
        goto B69;
        goto B71;

    B69:
        UnresolvedCall();
        goto B72;
        goto B71;
        goto B71;

    B71:

    B72:
        // cmp w22, #1
        if (ArmCondition.NE) goto B75;
        UnresolvedCall();
        UnresolvedCall();
        goto B53;

    B75:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool get_CanMakePayments()
    {
        if (x0 == 0) goto B5;
        TailCall(CP.Purchase.Purchaser.get_CanMakePayments);

    B5:
        UnresolvedCall();
    }

    public PurchaseManager.InitializeStates get_InitializeState()
    {
        return Result();
    }

    public bool get_IsInitializeTimeOut()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public bool get_IsInitialized()
    {
        // cmp w8, #2
        return Result();
    }

    public bool get_IsPenaltyFinish()
    {
        return Result();
    }

    public bool get_IsRestoredReceiptExists()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public bool get_IsStoreProductExists()
    {
        if (x0 == 0) goto B5;
        TailCall(CP.Purchase.Purchaser.get_IsStoreProductExists);

    B5:
        UnresolvedCall();
    }

    public Dictionary<string, string> get_NotPurchaseReceipts()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (x19 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();
    }

    public bool get_ShouldCancelBillingLock()
    {
        return Result();
    }

    private void set_InitializeState(PurchaseManager.InitializeStates value)
    {
        return;
    }

    // Generated implementations without a unique parent method: 4.
}
