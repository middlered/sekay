// Sekai.Mysekai.ScreenLayerMysekaiGatePresenter
namespace Sekai.Mysekai;

class ScreenLayerMysekaiGatePresenter
{
    public ScreenLayerMysekaiGatePresenter(MysekaiGateTabListController tabListController, MysekaiGateListViewController listViewController, MysekaiGateDetailInfoViewController detailInfoViewController)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private MysekaiGateUnitListCell.ViewData[] CreateTutorialUnitList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B18;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        Mysekai.MysekaiGateUtility.CreateUnitListCellViewDataArrayForTutorial(/* … */);
        if (x0 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.LT) goto B21;

    B19:
        if (x20 == 0) goto B18;
        // cmp w10, #1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B19;

    B21:
        return Result();

    B22:
        Mysekai.MysekaiGateUtility.CreateMysekaiGateModelArray(/* … */);
        if (x0 == 0) goto B18;
        // cmp w9, #1
        if (ArmCondition.LT) goto B21;

    B13:
        if (x1 == 0) goto B18;
        // cmp w10, w11
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B13;
        goto B21;

    B17:
        UnresolvedCall();
        return Result();

    B18:
        UnresolvedCall();
    }

    private UniTask ExecuteChangeGateProcessAsync(MysekaiGateModel mysekaiGateModel)
    {
        // Async MoveNext: 1576 bytes, 86 blocks, 35 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiGateUtility.ExecuteChangeGateProcessAsync x1
        // Async call: Sekai.Mysekai.MysekaiGateUtility.ExecutePostUserMysekaiGateChangeApi x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x2
        // Generated implementations: 2, 1588 bytes total.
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

    private UniTask ExecuteChangeGateSkinProcessAsync(MysekaiGateSkinModel mysekaiGateSkinModel)
    {
        // Async MoveNext: 2060 bytes, 130 blocks, 56 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiGateUtility.ChangeGateAction x1
        // Async call: Sekai.Mysekai.MysekaiGateUtility.ExecutePutUserMysekaiGateSkinChangeApi x1
        // Async call: Sekai.Mysekai.MysekaiGateUtility.FadeInLayer x1
        // Async call: Sekai.Mysekai.MysekaiGateUtility.FadeOutLayer x1
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Async call: System.Threading.CancellationTokenSource.Dispose x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 2, 2072 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask ExecuteCreateGateSkinProcessAsync(MysekaiGateSkinModel mysekaiGateSkinModel)
    {
        // Async MoveNext: 992 bytes, 64 blocks, 27 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiGateModel.SetupUserData x1
        // Async call: Sekai.Mysekai.MysekaiGateSkinModel.SetupUserData x1
        // Async call: Sekai.Mysekai.MysekaiGateUtility.ExecutePostUserMysekaiGateSkinCreateApi x1
        // Generated implementations: 2, 1004 bytes total.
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

    private UniTask ExecuteLevelUpGateProcessAsync(MysekaiGateModel mysekaiGateModel)
    {
        // Async MoveNext: 800 bytes, 43 blocks, 17 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiGateModel.SetupUserData x1
        // Async call: Sekai.Mysekai.MysekaiGateSkinModel.SetupUserData x1
        // Async call: Sekai.Mysekai.MysekaiGateUtility.ExecutePostUserMysekaiGateLevelUpApi x1
        // Generated implementations: 2, 812 bytes total.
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

    private void OnChangeGateSkin(MysekaiGateSkinModel mysekaiGateSkinModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    private void OnChangedViewType(MysekaiGateViewType viewType)
    {
        if (x0 == 0) goto B4;
        Mysekai.MysekaiGateDetailInfoViewController.Release(/* … */);
        Mysekai.ScreenLayerMysekaiGatePresenter.SetupTabList(/* … */);
        Mysekai.ScreenLayerMysekaiGatePresenter.SetupListView(/* … */);
        Mysekai.ScreenLayerMysekaiGatePresenter.SetupDetailInfoView(/* … */);
        if (x0 == 0) goto B4;
        Mysekai.MysekaiGateListViewController.SwitchListView(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.MysekaiGateDetailInfoViewController.SwitchDetailInfoView);

    B4:
        UnresolvedCall();
    }

    private void OnLevelUpGate(MysekaiGateModel mysekaiGateModel)
    {
        // Generated implementations: 1, 204 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B8;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.Mysekai.MysekaiGateLevelUpConfirmDialog.Setup);

    B8:
        UnresolvedCall();
    }

    private void OnReleaseGateSkin(MysekaiGateSkinModel mysekaiGateSkinModel)
    {
        // Generated implementations: 1, 204 bytes total.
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
        if (x21 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B13;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        if (x20 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B15;

    B10:
        if (w8 == 0) goto B14;
        UnresolvedCall();
        if (x19 == 0) goto B13;
        TailCall(Sekai.Common2ButtonDialog.SetWordingText);

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnSelectedSkinListCell(MysekaiGateSkinModel mysekaiGateSkinModel)
    {
        UnresolvedCall();
        Mysekai.ScreenLayerMysekaiGatePresenter.SetupSkinListView(/* … */);
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiGatePresenter.SetupSkinDetailInfoView);
    }

    private void OnSelectedUnitListCell(int mysekaiGateId)
    {
        Mysekai.MysekaiGateUtility.CreateMysekaiGateModel(/* … */);
        UnresolvedCall();
        Mysekai.ScreenLayerMysekaiGatePresenter.SetupUnitListView(/* … */);
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiGatePresenter.SetupUnitDetailInfoView);
    }

    private void OnSetupGate(MysekaiGateModel mysekaiGateModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiGatePresenter.ShowChangeGateConfirmDialogTutorial);

    B9:
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiGatePresenter.ShowChangeGateConfirmDialog);
    }

    private void OnShowDetailGate(MysekaiGateModel mysekaiGateModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.MysekaiGateUtility.CreateMysekaiGateDetailDialogViewDataModel(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B7;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        Mysekai.MysekaiGateDetailDialog.Setup(/* … */);
        return;

    B7:
        UnresolvedCall();
        goto B18;

    B8:
        UnresolvedCall();
        goto B18;
        goto B12;
        goto B12;
        goto B12;

    B12:
        // cmp w1, #1
        if (ArmCondition.NE) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        TailCall(CP.LogUtility.LogException);

    B17:
        UnresolvedCall();
        UnresolvedCall();

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
    }

    public UniTask PlayLevelUpEffectAsync(CancellationToken cancellationToken)
    {
        // Async MoveNext: 1096 bytes, 62 blocks, 26 conditional branches.
        // Generated implementations: 2, 1108 bytes total.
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

    public UniTask PlaySkinReleaseEffectAsync(int mysekaiGateSkinId, CancellationToken cancellationToken)
    {
        // Async MoveNext: 1100 bytes, 62 blocks, 26 conditional branches.
        // Generated implementations: 2, 1112 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Refresh()
    {
        Mysekai.ScreenLayerMysekaiGatePresenter.SetupTabList(/* … */);
        Mysekai.ScreenLayerMysekaiGatePresenter.SetupListView(/* … */);
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiGatePresenter.SetupDetailInfoView);
    }

    public void Release()
    {
        if (x0 == 0) goto B2;
        Mysekai.MysekaiGateDetailInfoViewController.Release(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    private void ReleaseDetailInfoViewController()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.MysekaiGateDetailInfoViewController.Release);

    B5:
        UnresolvedCall();
    }

    public void Setup(CancellationToken destroyCancellationToken, Action onLevelUpGate, Action<MysekaiGateSkinModel> onSkinReleased)
    {
        UnresolvedCall();
        Mysekai.MysekaiGateUtility.GetGateModelInSetting(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B4;
        UnresolvedCall();
        Mysekai.ScreenLayerMysekaiGatePresenter.SetupTabList(/* … */);
        Mysekai.ScreenLayerMysekaiGatePresenter.SetupListView(/* … */);
        Mysekai.ScreenLayerMysekaiGatePresenter.SetupDetailInfoView(/* … */);
        if (x0 == 0) goto B4;
        Mysekai.MysekaiGateListViewController.SwitchListView(/* … */);
        if (x0 == 0) goto B4;
        Mysekai.MysekaiGateDetailInfoViewController.SwitchDetailInfoView(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    private void SetupDefaultSelectedModel()
    {
        Mysekai.MysekaiGateUtility.GetGateModelInSetting(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    private void SetupDetailInfoView()
    {
        if (w8 != 0) goto B5;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiGatePresenter.SetupUnitDetailInfoView);

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupListView()
    {
        if (w8 != 0) goto B5;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiGatePresenter.SetupUnitListView);

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupSelectedModel(MysekaiGateModel mysekaiGateModel)
    {
        UnresolvedCall();
        if (x20 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    private void SetupSkinDetailInfoView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.MysekaiGateUtility.GetGateModelInSetting(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        Mysekai.MysekaiGateUtility.CreateMysekaiGateSkinDetailInfoViewDataModel(/* … */);
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailJumpIndirect(x3);

    B5:
        UnresolvedCall();
    }

    private void SetupSkinListView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.MysekaiGateUtility.GetGateModelInSetting(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        Mysekai.MysekaiGateUtility.CreateSKinListCellViewDataArray(/* … */);
        if (x19 == 0) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x0 == 0) goto B7;
        TailCall(Sekai.Mysekai.MysekaiGateListViewBase<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Setup);

    B7:
        UnresolvedCall();
    }

    private void SetupTabList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B4;
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiGateTabListController.SetupTab);

    B4:
        UnresolvedCall();
    }

    private void SetupUnitDetailInfoView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        Mysekai.MysekaiGateUtility.CreateMysekaiGateUnitDetailInfoViewDataModel(/* … */);
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailJumpIndirect(x3);

    B5:
        UnresolvedCall();
    }

    private void SetupUnitListView()
    {
        if ((w8 & (1UL << 0)) == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B15:
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;

    B16:
        Mysekai.ScreenLayerMysekaiGatePresenter.CreateTutorialUnitList(/* … */);
        goto B20;

    B17:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B18:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.EQ) goto B16;

    B7:
        if (x8 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        Mysekai.MysekaiGateUtility.CreateUnitListCellViewDataArray(/* … */);

    B20:
        if (x19 == 0) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x0 == 0) goto B13;
        TailCall(Sekai.Mysekai.MysekaiGateListViewBase<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Setup);

    B13:
        UnresolvedCall();
    }

    private void SetupView()
    {
        Mysekai.ScreenLayerMysekaiGatePresenter.SetupTabList(/* … */);
        Mysekai.ScreenLayerMysekaiGatePresenter.SetupListView(/* … */);
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiGatePresenter.SetupDetailInfoView);
    }

    private void ShowChangeGateConfirmDialog(MysekaiGateModel mysekaiGateModel)
    {
        // Generated implementations: 1, 208 bytes total.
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
        if (x21 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B11;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        WordingManager.Get(/* … */);
        if (x8 == 0) goto B11;
        Mysekai.MysekaiGateUtility.GetGateChangeIntervalDay(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x19 == 0) goto B11;
        Common2ButtonDialog.SetMessageBodyText(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    private void ShowChangeGateConfirmDialogTutorial(MysekaiGateModel mysekaiGateModel)
    {
        // Generated implementations: 1, 208 bytes total.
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
        if (x21 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B11;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        WordingManager.Get(/* … */);
        if (x8 == 0) goto B11;
        System.String.Format(/* … */);
        if (x20 == 0) goto B11;
        TailCall(Sekai.Common2ButtonDialog.SetMessageBodyText);

    B11:
        UnresolvedCall();
    }

    private void SwitchView()
    {
        if (x0 == 0) goto B3;
        Mysekai.MysekaiGateListViewController.SwitchListView(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.MysekaiGateDetailInfoViewController.SwitchDetailInfoView);

    B3:
        UnresolvedCall();
    }

    private void UpdateSelectedModel()
    {
        if (x0 == 0) goto B2;
        Mysekai.MysekaiGateModel.SetupUserData(/* … */);

    B2:
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.MysekaiGateSkinModel.SetupUserData);

    B4:
        return;
    }

}
