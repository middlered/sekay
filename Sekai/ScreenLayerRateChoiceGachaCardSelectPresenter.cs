// Sekai.ScreenLayerRateChoiceGachaCardSelectPresenter
namespace Sekai;

class ScreenLayerRateChoiceGachaCardSelectPresenter
{
    public ScreenLayerRateChoiceGachaCardSelectPresenter()
    {
        TailCall(System.Object..ctor);
    }

    private void ClearSwapSourceSelection()
    {
        TailCall(Unresolved);
    }

    public void ConfirmScreenExiting(Action onExit, Action onCancel)
    {
        ScreenLayerRateChoiceGachaCardSelectPresenter.IsSelectedCards(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B3;
        if (x19 == 0) goto B4;
        TailJumpIndirect(x2);

    B3:
        TailCall(Sekai.ScreenLayerRateChoiceGachaCardSelectPresenter.ShowUndecidedConfirmDialog);

    B4:
        return;
    }

    public void Dispose()
    {
        if (x0 == 0) goto B3;
        ScreenLayerRateChoiceGachaCardSelectView.Dispose(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.ScreenLayerRateChoiceGachaCardSelectModel.Dispose);

    B3:
        UnresolvedCall();
    }

    private UniTask ExecutePutUserRateChoiceGachaWishAsync()
    {
        // Async MoveNext: 1204 bytes, 76 blocks, 30 conditional branches.
        // Async call: Sekai.ScreenLayerRateChoiceGachaCardSelectModel.CreateUserRateChoiceGachaWishRequest x1
        // Async call: Sekai.ScreenManager.BackUIScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.Service.PutUserRateChoiceGachaWishDataService..ctor x1
        // Async call: Sekai.Service.PutUserRateChoiceGachaWishDataService.ExecuteAsync x1
        // Async call: Sekai.Service.PutUserRateChoiceGachaWishDataService.get_IsSuccess x1
        // Generated implementations: 2, 1216 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private bool IsSelectedCards()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        _ = MasterGachaModel.Id;
        if (x19 == 0) goto B8;
        UserDataManager.GetUserRateChoiceGachaWishes(/* … */);
        if (x0 == 0) goto B7;
        // cmp w8, #0

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    private void OnApplyFilterSetting(CardSelectGachaFilterData filterData)
    {
        if (x0 == 0) goto B7;
        ScreenLayerRateChoiceGachaCardSelectModel.UpdateFilterData(/* … */);
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        ScreenLayerRateChoiceGachaCardSelectView.UpdateCandidateList(/* … */);
        if (x0 == 0) goto B7;
        _ = ScreenLayerRateChoiceGachaCardSelectModel.IsFiltered;
        if (x20 == 0) goto B7;
        if (x0 == 0) goto B7;
        UIPartsFilterButton.set_Filter(/* … */);
        TailCall(Sekai.ScreenLayerRateChoiceGachaCardSelectPresenter.RefreshCandidateCellsState);

    B7:
        UnresolvedCall();
    }

    private void OnChangeOperationMode(bool isOn)
    {
        if (x8 == 0) goto B7;
        ScreenLayerRateChoiceGachaCardSelectPresenter.RefreshCandidateCellsState(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B7;
        ScreenLayerRateChoiceGachaCardSelectView.HideSelectedFrameForSelectedCardCells(/* … */);
        if (w20 == 0) goto B5;
        if (x0 == 0) goto B7;
        ScreenLayerRateChoiceGachaCardSelectView.DisableButtons(/* … */);
        TailCall(Sekai.ScreenLayerRateChoiceGachaCardSelectPresenter.UpdateDecideButtonEnabled);

    B5:
        if (x0 == 0) goto B7;
        ScreenLayerRateChoiceGachaCardSelectView.EnableButtons(/* … */);
        TailCall(Sekai.ScreenLayerRateChoiceGachaCardSelectPresenter.UpdateDecideButtonEnabled);

    B7:
        UnresolvedCall();
    }

    private void OnClickCandidateCardCell(MasterGachaDetail detail)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B35;
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;

    B4:
        return;

    B5:
        if (x20 == 0) goto B35;
        ScreenLayerRateChoiceGachaCardSelectModel.IsAlreadySelected(/* … */);
        if (w8 == 0) goto B12;
        if (x0 == 0) goto B35;
        ScreenLayerRateChoiceGachaCardSelectModel.TryRemoveSelectedCard(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if (x0 == 0) goto B35;
        ScreenLayerRateChoiceGachaCardSelectView.SetCandidateCellSelectableInternal(/* … */);
        ScreenLayerRateChoiceGachaCardSelectPresenter.UpdateSelectedCardLists(/* … */);
        ScreenLayerRateChoiceGachaCardSelectPresenter.UpdateDecideButtonEnabled(/* … */);
        if (x0 == 0) goto B35;
        TailCall(Sekai.ScreenLayerRateChoiceGachaCardSelectView.SetCandidateCellsDisplayMode);

    B12:
        if (x0 == 0) goto B35;
        ScreenLayerRateChoiceGachaCardSelectModel.CanAddCard(/* … */);
        if (w0 == 0) goto B4;
        if (x0 == 0) goto B35;
        ScreenLayerRateChoiceGachaCardSelectModel.AddSelectedCard(/* … */);
        if (x0 == 0) goto B35;
        ScreenLayerRateChoiceGachaCardSelectView.SetCandidateCellSelectableInternal(/* … */);
        ScreenLayerRateChoiceGachaCardSelectPresenter.UpdateSelectedCardLists(/* … */);
        if (x20 == 0) goto B35;
        ScreenLayerRateChoiceGachaCardSelectModel.GetSelectableCardCount(/* … */);
        ScreenLayerRateChoiceGachaCardSelectModel.GetSelectedCardCount(/* … */);
        // cmp w21, w8
        if (ArmCondition.NE) goto B28;
        if (x0 == 0) goto B35;
        goto B30;

    B20:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B31;
        if ((w8 & (1UL << 0)) == 0) goto B32;

    B22:
        if (w8 == 0) goto B33;

    B23:
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        CP.LogUtility.LogError(/* … */);
        return;

    B28:
        if (x0 == 0) goto B35;

    B30:
        ScreenLayerRateChoiceGachaCardSelectView.SetCandidateCellsDisplayMode(/* … */);
        TailCall(Sekai.ScreenLayerRateChoiceGachaCardSelectPresenter.UpdateDecideButtonEnabled);

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B32:
        UnresolvedCall();
        if (w8 != 0) goto B23;

    B33:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B35:
        UnresolvedCall();
    }

    private void OnClickDecideButton()
    {
        if (x20 == 0) goto B15;
        ScreenLayerRateChoiceGachaCardSelectModel.GetSelectableCardCount(/* … */);
        ScreenLayerRateChoiceGachaCardSelectModel.GetSelectedCardCount(/* … */);
        // cmp w21, w0
        if (ArmCondition.NE) goto B12;
        if (x20 == 0) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x20 == 0) goto B15;
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #1
        if (ArmCondition.LT) goto B14;

    B11:
        TailCall(Sekai.ScreenLayerRateChoiceGachaCardSelectPresenter.ShowMemberDuplicateDialog);

    B12:
        return;

    B13:
        CallIndirect(x8);
        // cmp w0, #1
        if (ArmCondition.GE) goto B11;

    B14:
        TailCall(Sekai.ScreenLayerRateChoiceGachaCardSelectPresenter.ShowRegisterConfirmDialog);

    B15:
        UnresolvedCall();
    }

    private void OnClickFilterButton()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B16;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;

    B6:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x21 == 0) goto B16;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x0 == 0) goto B16;
        _ = MasterGachaModel.Id;
        if (x21 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B16;
        CardSelectGachaFilterData.Copy(/* … */);
        if (x8 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B16;
        CardSelectGachaCandidateListFilterDialog.Setup(/* … */);
        if (x8 == 0) goto B16;
        CardSelectGachaCandidateListFilterDialog.DisableCharacterCheckboxes(/* … */);
        return;

    B16:
        UnresolvedCall();
    }

    private void OnClickRandomPickButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B19;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B17;
        ScreenLayerRateChoiceGachaCardSelectModel.RandomPickSelectedCards(/* … */);
        ScreenLayerRateChoiceGachaCardSelectPresenter.UpdateSelectedCardLists(/* … */);
        if (x0 == 0) goto B19;
        ScreenLayerRateChoiceGachaCardSelectModel.GetSelectedGachaDetailIdSet(/* … */);
        if (x0 == 0) goto B19;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B7:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if ((w9 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B11:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B18;
        ScreenLayerRateChoiceGachaCardSelectView.SetCandidateCellSelectableInternal(/* … */);
        goto B7;

    B15:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B16:
        ScreenLayerRateChoiceGachaCardSelectPresenter.RefreshCandidateCellsState(/* … */);
        ScreenLayerRateChoiceGachaCardSelectPresenter.UpdateDecideButtonEnabled(/* … */);

    B17:
        return;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        goto B22;
        goto B22;
        goto B22;

    B22:
        // cmp w1, #1
        if (ArmCondition.NE) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B16;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnClickResetButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B18;
        ScreenLayerRateChoiceGachaCardSelectModel.GetSelectedGachaDetailIdSet(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B18;
        ScreenLayerRateChoiceGachaCardSelectView.HideSelectedFrameForSelectedCardCells(/* … */);
        if (x0 == 0) goto B18;
        ScreenLayerRateChoiceGachaCardSelectModel.ResetSelectedCards(/* … */);
        ScreenLayerRateChoiceGachaCardSelectPresenter.UpdateSelectedCardLists(/* … */);
        if (x20 == 0) goto B18;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B7:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if ((w9 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B11:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B17;
        ScreenLayerRateChoiceGachaCardSelectView.SetCandidateCellSelectableInternal(/* … */);
        goto B7;

    B15:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B16:
        ScreenLayerRateChoiceGachaCardSelectPresenter.RefreshCandidateCellsState(/* … */);
        ScreenLayerRateChoiceGachaCardSelectPresenter.UpdateDecideButtonEnabled(/* … */);
        return;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        goto B21;
        goto B21;
        goto B21;

    B21:
        // cmp w1, #1
        if (ArmCondition.NE) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B16;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnClickSelectedCardCell(MasterRateChoiceGachaWishModel gachaWish, int cellIndex, MasterGachaDetail detail)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B19;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B6;
        if (w8 != 0) goto B7;
        TailCall(Sekai.ScreenLayerRateChoiceGachaCardSelectPresenter.OnClickSelectedCardCellInSelectMode);

    B6:
        TailCall(Sekai.ScreenLayerRateChoiceGachaCardSelectPresenter.OnClickSelectedCardCellInSwitchMode);

    B7:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B9:
        if (w8 == 0) goto B17;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        CP.LogUtility.LogError(/* … */);
        return;

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B19:
        UnresolvedCall();
    }

    private void OnClickSelectedCardCellInSelectMode(MasterRateChoiceGachaWishModel gachaWish, MasterGachaDetail detail)
    {
        if (x2 == 0) goto B6;
        if (x0 == 0) goto B7;
        ScreenLayerRateChoiceGachaCardSelectModel.RemoveSelectedCard(/* … */);
        if (x0 == 0) goto B7;
        ScreenLayerRateChoiceGachaCardSelectView.SetCandidateCellSelectableInternal(/* … */);
        if (x0 == 0) goto B7;
        ScreenLayerRateChoiceGachaCardSelectView.HideSelectedFrameForSelectedCardCells(/* … */);
        ScreenLayerRateChoiceGachaCardSelectPresenter.UpdateSelectedCardLists(/* … */);
        if (x0 == 0) goto B7;
        ScreenLayerRateChoiceGachaCardSelectView.SetCandidateCellsDisplayMode(/* … */);
        TailCall(Sekai.ScreenLayerRateChoiceGachaCardSelectPresenter.UpdateDecideButtonEnabled);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private void OnClickSelectedCardCellInSwitchMode(MasterRateChoiceGachaWishModel gachaWish, int cellIndex, MasterGachaDetail detail)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x25 == 0) goto B11;
        if (x0 == 0) goto B16;
        _ = MasterRateChoiceGachaWishModel.Id;
        if (x22 == 0) goto B16;
        _ = MasterRateChoiceGachaWishModel.Id;
        // cmp w24, w0
        if (ArmCondition.NE) goto B7;
        // cmp w8, w20
        if (ArmCondition.EQ) goto B9;

    B7:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B16;
        ScreenLayerRateChoiceGachaCardSelectModel.SwapSelectedCards(/* … */);
        ScreenLayerRateChoiceGachaCardSelectPresenter.UpdateSelectedCardLists(/* … */);

    B9:
        UnresolvedCall();
        if (x0 == 0) goto B16;
        TailCall(Sekai.ScreenLayerRateChoiceGachaCardSelectView.HideSelectedFrameForSelectedCardCells);

    B11:
        if (x23 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B16;
        _ = MasterRateChoiceGachaWishModel.Id;
        if (x19 == 0) goto B16;
        TailCall(Sekai.ScreenLayerRateChoiceGachaCardSelectView.ShowSelectedFrameForSelectedCardCell);

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    private void OnLongPressCandidateCardCell(MasterGachaDetail detail)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B9;
        GachaMemberDetailDialog.Setup(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void OnLongPressSelectedCardCell(MasterRateChoiceGachaWishModel gachaWish, int cellIndex, MasterGachaDetail detail)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B9;
        GachaMemberDetailDialog.Setup(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void RefreshCandidateCellsState()
    {
        if (x20 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        if (x0 == 0) goto B9;
        TailCall(Sekai.ScreenLayerRateChoiceGachaCardSelectView.SetCandidateCellsDisplayMode);

    B4:
        ScreenLayerRateChoiceGachaCardSelectModel.GetSelectableCardCount(/* … */);
        ScreenLayerRateChoiceGachaCardSelectModel.GetSelectedCardCount(/* … */);
        // cmp w21, w8
        if (ArmCondition.NE) goto B7;
        if (x0 == 0) goto B9;
        TailCall(Sekai.ScreenLayerRateChoiceGachaCardSelectView.SetCandidateCellsDisplayMode);

    B7:
        if (x0 == 0) goto B9;
        TailCall(Sekai.ScreenLayerRateChoiceGachaCardSelectView.SetCandidateCellsDisplayMode);

    B9:
        UnresolvedCall();
    }

    public void Setup(ScreenLayerRateChoiceGachaCardSelectView view, MasterGachaModel gachaModel)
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
        UnresolvedCall();

    B2:
        if (x0 != 0) goto B6;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();

    B5:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B19;

    B6:
        ScreenLayerRateChoiceGachaCardSelectModel.Setup(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B19;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();

    B9:
        if (x0 == 0) goto B19;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B19;
        _ = ScreenLayerRateChoiceGachaCardSelectModel.IsFiltered;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x0 == 0) goto B19;
        ScreenLayerRateChoiceGachaCardSelectView.Setup(/* … */);
        if (x8 == 0) goto B19;
        ScreenLayerRateChoiceGachaCardSelectPresenter.RefreshCandidateCellsState(/* … */);
        if (w20 == 0) goto B16;
        if (x0 == 0) goto B19;
        ScreenLayerRateChoiceGachaCardSelectView.DisableButtons(/* … */);
        goto B18;

    B16:
        if (x0 == 0) goto B19;
        ScreenLayerRateChoiceGachaCardSelectView.EnableButtons(/* … */);

    B18:
        TailCall(Sekai.ScreenLayerRateChoiceGachaCardSelectPresenter.UpdateDecideButtonEnabled);

    B19:
        UnresolvedCall();
    }

    private void ShowMemberDuplicateDialog()
    {
        // Generated implementations: 1, 4 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 == 0) goto B8;
        if (x22 == 0) goto B9;

    B6:
        if (x20 != 0) goto B12;
        goto B15;

    B8:
        UnresolvedCall();
        if (x22 != 0) goto B6;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B15;

    B12:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x8 == 0) goto B15;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B15;
        TailCall(Sekai.ColorfulSelectMemberConfirmDialog.Setup);

    B15:
        UnresolvedCall();
    }

    private void ShowRegisterConfirmDialog()
    {
        // Generated implementations: 2, 352 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B18;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();

    B5:
        if (x0 == 0) goto B18;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B18;
        ScreenLayerRateChoiceGachaCardSelectModel.GetSelectableCardCount(/* … */);
        // cmp w8, #5
        if (ArmCondition.GT) goto B13;
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B18;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B18;
        TailCall(Sekai.RateChoiceGachaRegisterConfirmSingleLineDialog.Setup);

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B18;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B18;
        TailCall(Sekai.RateChoiceGachaRegisterConfirmMultipleLineDialog.Setup);

    B18:
        UnresolvedCall();
    }

    private void ShowUndecidedConfirmDialog(Action onClickOk, Action onClickCancel)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B12;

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
        if (x0 == 0) goto B12;

    B6:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        WordingManager.Get(/* … */);
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        _ = MasterGachaModel.Name;
        System.String.Format(/* … */);
        if (x20 == 0) goto B12;
        TailCall(Sekai.RateChoiceGachaUndecidedConfirmDialog.Setup);

    B12:
        UnresolvedCall();
    }

    private void UpdateCandidateCellsGrayOut()
    {
        if (x20 == 0) goto B6;
        ScreenLayerRateChoiceGachaCardSelectModel.GetSelectableCardCount(/* … */);
        ScreenLayerRateChoiceGachaCardSelectModel.GetSelectedCardCount(/* … */);
        // cmp w21, w8
        if (ArmCondition.NE) goto B4;
        if (x0 == 0) goto B6;
        TailCall(Sekai.ScreenLayerRateChoiceGachaCardSelectView.SetCandidateCellsDisplayMode);

    B4:
        if (x0 == 0) goto B6;
        TailCall(Sekai.ScreenLayerRateChoiceGachaCardSelectView.SetCandidateCellsDisplayMode);

    B6:
        UnresolvedCall();
    }

    private void UpdateDecideButtonEnabled()
    {
        if (x20 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        if (x8 != 0) goto B9;
        goto B11;

    B4:
        ScreenLayerRateChoiceGachaCardSelectModel.GetSelectableCardCount(/* … */);
        ScreenLayerRateChoiceGachaCardSelectModel.GetSelectedCardCount(/* … */);
        // cmp w21, w0
        if (ArmCondition.NE) goto B8;
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B8:
        if (x8 == 0) goto B11;

    B9:
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B11:
        UnresolvedCall();
    }

    private void UpdateSelectedCardLists()
    {
        if (x20 == 0) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();

    B3:
        if (x0 == 0) goto B13;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;
        goto B8;

    B7:
        // cmp w22, w8
        if (ArmCondition.GE) goto B12;

    B8:
        if (x21 == 0) goto B13;
        // cmp w9, #1
        if (ArmCondition.NE) goto B7;
        if (x0 == 0) goto B13;
        ScreenLayerRateChoiceGachaCardSelectView.UpdateSelectedCardList(/* … */);
        goto B7;

    B12:
        return;

    B13:
        UnresolvedCall();
    }

}
