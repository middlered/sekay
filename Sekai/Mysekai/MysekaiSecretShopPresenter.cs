// Sekai.Mysekai.MysekaiSecretShopPresenter
namespace Sekai.Mysekai;

class MysekaiSecretShopPresenter
{
    public MysekaiSecretShopPresenter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void ChangeToItemDetailView(MysekaiBlueprintShopItemModel shopItemModel)
    {
        // Generated implementations: 1, 4 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<Mysekai.SecretShopItemDetailViewModel>(/* … */);
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        Mysekai.SecretShopItemDetailView.Refresh(/* … */);
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B13;
        Mysekai.MysekaiSecretShopView.HideListView(/* … */);
        if (x0 == 0) goto B13;
        TailCall(Sekai.Mysekai.MysekaiSecretShopView.ShowItemDetailView);

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        goto B24;

    B15:
        UnresolvedCall();
        goto B24;
        goto B18;
        goto B18;

    B18:
        // cmp w1, #1
        if (ArmCondition.NE) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        TailCall(CP.LogUtility.LogException);

    B23:
        UnresolvedCall();
        UnresolvedCall();

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void ChangeToListView()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        UnresolvedCall();
        if (x0 == 0) goto B12;
        Mysekai.MysekaiSecretShopView.HideItemDetailView(/* … */);
        if (x8 == 0) goto B12;
        if (x20 == 0) goto B12;
        if (x0 == 0) goto B12;
        Mysekai.MysekaiBlueprintPreview.Dispose(/* … */);
        if (x0 == 0) goto B12;
        UI.UITextureLoader.Unload(/* … */);
        if (x0 == 0) goto B12;
        TailCall(Sekai.Mysekai.MysekaiSecretShopView.ShowListView);

    B12:
        UnresolvedCall();
    }

    private void ChangeToResourceItemDetailView(MysekaiSecretShopResourceItemModel shopItemModel)
    {
        // Generated implementations: 1, 4 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<Mysekai.SecretShopItemDetailViewModel>(/* … */);
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        Mysekai.SecretShopItemDetailView.Refresh(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B13;
        Mysekai.MysekaiSecretShopView.HideListView(/* … */);
        if (x0 == 0) goto B13;
        TailCall(Sekai.Mysekai.MysekaiSecretShopView.ShowItemDetailView);

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        goto B24;

    B15:
        UnresolvedCall();
        goto B24;
        goto B18;
        goto B18;

    B18:
        // cmp w1, #1
        if (ArmCondition.NE) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        TailCall(CP.LogUtility.LogException);

    B23:
        UnresolvedCall();
        UnresolvedCall();

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool CheckColorfulPassOrShowExpiredDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        Mysekai.MysekaiUtility.HasMysekaiColorfulPass(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        Mysekai.MysekaiUtility.HasMysekaiColorfulPass(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Mysekai.MysekaiSecretShopUtility.ShowNotPurchaseExpiredPassDialog(/* … */);
        return Result();
    }

    public void Dispose()
    {
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        AssetManager.Dispose(/* … */);
        if (x0 == 0) goto B8;
        Mysekai.MysekaiSecretShopView.Dispose(/* … */);
        if (x8 == 0) goto B8;
        if (x19 == 0) goto B7;
        Mysekai.SecretShopListViewModel.DisposeListItemViewModelsIfNeeded(/* … */);
        TailCall(Sekai.Mysekai.SecretShopListViewModel.DisposeResourceListItemViewModelsIfNeeded);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void DisposeAssetBundle()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.AssetManager.Dispose);

    B4:
        UnresolvedCall();
    }

    private void ExitScreen()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;
        TailCall(Sekai.ScreenManager.BackUIScreen);

    B8:
        UnresolvedCall();
    }

    private void LoadAssetBundle()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        AssetManager.LoadAssetBundle(/* … */);
        if (x0 == 0) goto B6;
        return;

    B5:
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentNullException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnClosedGetResourceDialog()
    {
        if (x20 == 0) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        Extensions.AnimatorExtensions.Skip(/* … */);
        Mysekai.MysekaiSecretShopPresenter.RefreshItemListView(/* … */);
        TailCall(Sekai.Mysekai.MysekaiSecretShopPresenter.ChangeToListView);

    B6:
        UnresolvedCall();
    }

    private void OnPurchase(MysekaiBlueprintShopItemModel shopItemModel)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        Mysekai.MysekaiUtility.HasMysekaiColorfulPass(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;

    B3:
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        Mysekai.MysekaiUtility.HasMysekaiColorfulPass(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B11:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Mysekai.MysekaiSecretShopUtility.ShowNotPurchaseExpiredPassDialog);
    }

    private void OnPurchaseResourceItem(MysekaiSecretShopResourceItemModel shopItemModel, int count)
    {
        Mysekai.MysekaiSecretShopPresenter.CheckColorfulPassOrShowExpiredDialog(/* … */);
        if (w0 == 0) goto B4;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B4:
        return;
    }

    private void OnSelectedResourceShopItem(MysekaiSecretShopResourceItemModel shopItemModel)
    {
        TailCall(Sekai.Mysekai.MysekaiSecretShopPresenter.ChangeToResourceItemDetailView);
    }

    private void OnSelectedShopItem(MysekaiBlueprintShopItemModel shopItemModel)
    {
        TailCall(Sekai.Mysekai.MysekaiSecretShopPresenter.ChangeToItemDetailView);
    }

    public UniTask PlayCloseAnimationAsync(Action callBack)
    {
        // Async MoveNext: 1112 bytes, 64 blocks, 27 conditional branches.
        // Generated implementations: 2, 1124 bytes total.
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

    private UniTask PlayConnectingAnimationAsync()
    {
        // Async MoveNext: 1088 bytes, 62 blocks, 26 conditional branches.
        // Generated implementations: 2, 1100 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask PlayResultAnimationAsync()
    {
        // Async MoveNext: 1128 bytes, 66 blocks, 27 conditional branches.
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 2, 1140 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask PlayStartUpAnimationAsync()
    {
        // Async MoveNext: 1088 bytes, 62 blocks, 26 conditional branches.
        // Generated implementations: 2, 1100 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void PurchaseConfirmProcess(MysekaiBlueprintShopItemModel shopItemModel)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        Mysekai.MysekaiUtility.HasMysekaiColorfulPass(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B3:
        if (x20 == 0) goto B10;
        Mysekai.MysekaiSecretShopUtility.HasBlueprint(/* … */);
        if (w0 == 0) goto B9;
        TailCall(Sekai.Mysekai.MysekaiSecretShopPresenter.ShowHasBlueprintConfirmDialog);

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        Mysekai.MysekaiUtility.HasMysekaiColorfulPass(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B8:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Mysekai.MysekaiSecretShopUtility.ShowNotPurchaseExpiredPassDialog);

    B9:
        TailCall(Sekai.Mysekai.MysekaiSecretShopPresenter.ShowPurchaseConfirmDialog);

    B10:
        UnresolvedCall();
    }

    private UniTask PurchaseProcessAsync(MysekaiBlueprintShopItemModel shopItemModel)
    {
        // Async MoveNext: 4816 bytes, 296 blocks, 146 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose x1
        // Async call: Sekai.Mysekai.MysekaiBlueprintPreview.Dispose x1
        // Async call: Sekai.Mysekai.MysekaiGetResourceSubWindowDialog.Setup x1
        // Async call: Sekai.Mysekai.MysekaiSecretShopView.RefreshResultViewAsync x1
        // Async call: Sekai.Mysekai.SecretShopResultViewModel.GetPickupTitle x1
        // Async call: Sekai.Mysekai.Service.MysekaiBlueprintShopBlueprintAPIService..ctor x1
        // Async call: Sekai.Mysekai.Service.MysekaiBlueprintShopBlueprintAPIService.ExecuteAsync x1
        // Async call: Sekai.ScreenManager.ShowSubWindowDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.UI.UITextureLoader.Unload x1
        // Async call: System.Action..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: UnityEngine.Object.op_Inequality x2
        // Generated implementations: 2, 4828 bytes total.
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

    private UniTask PurchaseResourceProcessAsync(MysekaiSecretShopResourceItemModel shopItemModel, int count)
    {
        // Async MoveNext: 3976 bytes, 241 blocks, 95 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.ChainDialogPlayer.ChainSubWindowDialog<object> x1
        // Async call: Sekai.ChainDialogPlayer.Play x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose x1
        // Async call: Sekai.Mysekai.MysekaiBlueprintPreview.Dispose x1
        // Async call: Sekai.Mysekai.MysekaiGetResourceSubWindowDialog.Setup x1
        // Async call: Sekai.Mysekai.MysekaiSecretShopPresenter.OnClosedGetResourceDialog x1
        // Async call: Sekai.Mysekai.MysekaiSecretShopView.RefreshResultViewAsync x1
        // Async call: Sekai.Mysekai.SecretShopResultViewModel..ctor x1
        // Async call: Sekai.Mysekai.Service.MysekaiShopExchangeAPIService..ctor x1
        // Async call: Sekai.Mysekai.Service.MysekaiShopExchangeAPIService.ExecuteAsync x1
        // Async call: Sekai.ScreenManager.CreateChainDialogPlayer x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.UI.UITextureLoader.Unload x1
        // Async call: System.Action..ctor x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x2
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 2, 3988 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void RefreshItemListView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x22 == 0) goto B14;
        Mysekai.SecretShopListViewModel.DisposeListItemViewModelsIfNeeded(/* … */);
        Mysekai.SecretShopListViewModel.DisposeResourceListItemViewModelsIfNeeded(/* … */);

    B14:
        UnresolvedCall();
        CallConstructor<Mysekai.SecretShopListViewModel>(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B6;
        TailCall(Sekai.Mysekai.MysekaiSecretShopView.RefreshListView);

    B6:
        UnresolvedCall();
    }

    private void ResourcePurchaseConfirmProcess(MysekaiSecretShopResourceItemModel shopItemModel)
    {
        Mysekai.MysekaiSecretShopPresenter.CheckColorfulPassOrShowExpiredDialog(/* … */);
        if (w0 == 0) goto B2;
        TailCall(Sekai.Mysekai.MysekaiSecretShopPresenter.ShowResourcePurchaseConfirmDialog);

    B2:
        return;
    }

    public void Setup()
    {
        Mysekai.MysekaiSecretShopPresenter.LoadAssetBundle(/* … */);
        if (x0 == 0) goto B4;
        Mysekai.MysekaiSecretShopView.Setup(/* … */);
        if (x0 == 0) goto B4;
        Mysekai.MysekaiSecretShopView.ShowListView(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.MysekaiSecretShopView.HideItemDetailView);

    B4:
        UnresolvedCall();
    }

    private void ShowHasBlueprintConfirmDialog(MysekaiBlueprintShopItemModel shopItemModel)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B12;
        if (x9 == 0) goto B12;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        Mysekai.MysekaiResourceUtility.GetMysekaiBlueprintName(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B12;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B12;
        TailCall(Sekai.Mysekai.MysekaiSecretShopHasBlueprintConfirmDialog.Setup);

    B12:
        UnresolvedCall();
    }

    private void ShowNotHavePermissionToLogInDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B14;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B7;
        Mysekai.MysekaiSecretShopNotHavePermissionToLogInDialog.Setup(/* … */);
        return;

    B7:
        UnresolvedCall();
        goto B16;
        // cmp w1, #1
        if (ArmCondition.NE) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        CP.LogUtility.LogException(/* … */);
        if (x19 == 0) goto B14;
        CallIndirect(x9);
        TailCall(Sekai.Mysekai.MysekaiSecretShopPresenter.ExitScreen);

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void ShowPurchaseConfirmDialog(MysekaiBlueprintShopItemModel shopItemModel)
    {
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (w8 == 0) goto B12;

    B2:
        Mysekai.MysekaiUtility.HasMysekaiColorfulPass(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;

    B3:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B14;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<Mysekai.SecretShopPurchaseConfirmViewModel>(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B16;
        Mysekai.MysekaiSecretShopPurchaseConfirmDialog.Setup(/* … */);
        return;

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B12:
        UnresolvedCall();
        Mysekai.MysekaiUtility.HasMysekaiColorfulPass(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B13:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Mysekai.MysekaiSecretShopUtility.ShowNotPurchaseExpiredPassDialog);

    B14:
        UnresolvedCall();
        goto B28;

    B15:
        UnresolvedCall();
        goto B28;

    B16:
        UnresolvedCall();
        goto B28;
        goto B22;
        goto B22;
        goto B22;
        goto B22;
        goto B22;

    B22:
        // cmp w1, #1
        if (ArmCondition.NE) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        TailCall(CP.LogUtility.LogException);

    B27:
        UnresolvedCall();
        UnresolvedCall();

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void ShowResourcePurchaseConfirmDialog(MysekaiSecretShopResourceItemModel shopItemModel)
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
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B10;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<Mysekai.SecretShopPurchaseConfirmViewModel>(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B12;
        Mysekai.MysekaiSecretShopResourcePurchaseConfirmDialog.Setup(/* … */);
        return;

    B10:
        UnresolvedCall();
        goto B24;

    B11:
        UnresolvedCall();
        goto B24;

    B12:
        UnresolvedCall();
        goto B24;
        goto B18;
        goto B18;
        goto B18;
        goto B18;
        goto B18;

    B18:
        // cmp w1, #1
        if (ArmCondition.NE) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        TailCall(CP.LogUtility.LogException);

    B23:
        UnresolvedCall();
        UnresolvedCall();

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SkipConnectingAnimation()
    {
        if (x19 == 0) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.Extensions.AnimatorExtensions.Skip);

    B6:
        UnresolvedCall();
    }

    public UniTask StartupProcessAsync()
    {
        // Async MoveNext: 1836 bytes, 108 blocks, 45 conditional branches.
        // Async call: Sekai.HeaderUtility.HideHeader x1
        // Async call: Sekai.HeaderUtility.ShowHeader x1
        // Async call: Sekai.Mysekai.MysekaiSecretShopPresenter.ShowNotHavePermissionToLogInDialog x1
        // Async call: Sekai.Mysekai.MysekaiUtility.HasMysekaiColorfulPass x1
        // Generated implementations: 2, 1848 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void ToCrystalShop()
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
        if (x19 == 0) goto B7;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B7;
        ScreenManager.PushUIScreen(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    private void ToCrystalShopMysekaiColorfulPass()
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
        if (x19 == 0) goto B7;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B7;
        ScreenManager.PushUIScreen(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

}
