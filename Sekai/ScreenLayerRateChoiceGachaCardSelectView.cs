// Sekai.ScreenLayerRateChoiceGachaCardSelectView
namespace Sekai;

class ScreenLayerRateChoiceGachaCardSelectView
{
    public ScreenLayerRateChoiceGachaCardSelectView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private Dictionary<int, RateChoiceGachaSelectedCardList> CreateSelectedCardLists(RateChoiceWishModel[] rateChoiceWishes, Action<MasterRateChoiceGachaWishModel, int, MasterGachaDetail> onClickSelectedCardCell, Action<MasterRateChoiceGachaWishModel, int, MasterGachaDetail> onLongPressSelectedCardCell)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B21;
        // cmp w8, #1
        if (x23 == 0) goto B14;
        if (ArmCondition.LT) goto B15;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x28 == 0) goto B21;
        if (x0 == 0) goto B21;
        RateChoiceGachaSelectedCardList.Setup(/* … */);
        if (x0 == 0) goto B21;
        _ = MasterRateChoiceGachaWishModel.Id;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B21;
        RateChoiceCardList.UpdateCards(/* … */);
        // cmp w26, w8
        if (ArmCondition.LT) goto B6;
        goto B15;

    B14:
        if (ArmCondition.GE) goto B16;

    B15:
        return Result();

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x23 == 0) goto B21;
        if (x0 == 0) goto B21;
        RateChoiceGachaSelectedCardList.Setup(/* … */);
        if (x0 != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        _ = MasterRateChoiceGachaWishModel.Id;
        UnresolvedCall();
    }

    private string CreateSelectionCardNumberText(int selectionCardCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        return Result();
    }

    public void DeselectCandidateCell(int gachaDetailId)
    {
        TailCall(Sekai.ScreenLayerRateChoiceGachaCardSelectView.SetCandidateCellSelectableInternal);
    }

    public void DisableButtons()
    {
        if (x0 == 0) goto B5;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B5;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B5;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsFilterButton.SetEnabled);

    B5:
        UnresolvedCall();
    }

    public void DisableDecideButton()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B2:
        UnresolvedCall();
    }

    public void Dispose()
    {
        // Generated implementations: 1, 148 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B14;
        UIPartsFilterButton.Dispose(/* … */);
        Extensions.ButtonExtensions.RemoveAllListeners(/* … */);
        Extensions.ButtonExtensions.RemoveAllListeners(/* … */);
        Extensions.ButtonExtensions.RemoveAllListeners(/* … */);
        if (x0 == 0) goto B9;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (w8 == 0) goto B10;
        if (x21 == 0) goto B11;

    B7:
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B14;

    B8:
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear);

    B9:
        return;

    B10:
        UnresolvedCall();
        if (x21 != 0) goto B7;

    B11:
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B8;

    B14:
        UnresolvedCall();
    }

    public void EnableButtons()
    {
        if (x0 == 0) goto B5;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B5;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B5;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsFilterButton.SetEnabled);

    B5:
        UnresolvedCall();
    }

    public void EnableDecideButton()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B2:
        UnresolvedCall();
    }

    public void HideSelectedFrameForSelectedCardCells()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B17;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B17;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B9:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        RateChoiceCardList.RefreshSelectedFrame(/* … */);
        goto B5;

    B14:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        return;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        goto B19;
        goto B19;

    B19:
        // cmp w1, #1
        if (ArmCondition.NE) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B15;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnClickSelectionCandidateCellInternal(GachaColorfulWishListCell cell)
    {
        if (x8 == 0) goto B3;
        if (x1 == 0) goto B4;
        TailJumpIndirect(x3);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    private void OnCreateCandidateCell(ListViewItem item, int index)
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

    B2:
        if (x19 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B17;

    B5:
        if (x8 == 0) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B7:
        if (w8 == 0) goto B15;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        TailCall(CP.LogUtility.LogError);

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B17:
        if ((w21 & (1UL << 31)) != 0) goto B31;
        if (x22 == 0) goto B66;
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B30;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, w21
        if (ArmCondition.LE) goto B31;

    B24:
        if (x22 == 0) goto B66;
        if (x9 == 0) goto B29;

    B27:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B49;
        if (ArmCondition.NE) goto B27;

    B29:
        UnresolvedCall();
        goto B50;

    B30:
        CallIndirect(x8);
        // cmp w0, w21
        if (ArmCondition.GT) goto B24;

    B31:
        UnresolvedCall();
        if (x20 == 0) goto B66;
        if (x9 == 0) goto B36;

    B34:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B37;
        if (ArmCondition.NE) goto B34;

    B36:
        UnresolvedCall();
        goto B38;

    B37:

    B38:
        CallIndirect(x8);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B44;
        if ((w8 & (1UL << 0)) == 0) goto B45;

    B40:
        if (w8 == 0) goto B46;

    B41:
        if ((w8 & (1UL << 0)) == 0) goto B47;

    B42:
        if (w8 == 0) goto B48;

    B43:
        CP.LogUtility.LogError(/* … */);
        return;

    B44:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B40;

    B45:
        UnresolvedCall();
        if (w8 != 0) goto B41;

    B46:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B42;

    B47:
        UnresolvedCall();
        if (w8 != 0) goto B43;

    B48:
        UnresolvedCall();
        goto B43;

    B49:

    B50:
        CallIndirect(x8);
        GachaColorfulWishListCell.Setup(/* … */);
        // cmp w8, #0
        if (w8 == 0) goto B52;
        goto B61;

    B52:
        if (x23 == 0) goto B66;
        if (x9 == 0) goto B57;

    B55:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B58;
        if (ArmCondition.NE) goto B55;

    B57:
        UnresolvedCall();
        goto B59;

    B58:

    B59:
        CallIndirect(x8);
        if (x0 == 0) goto B66;

    B61:
        if (x22 == 0) goto B66;
        GachaColorfulWishListCell.set_CanSelect(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B64;
        GachaColorfulWishListCell.DisableButton(/* … */);
        goto B65;

    B64:
        GachaColorfulWishListCell.EnableButton(/* … */);

    B65:
        TailCall(Sekai.GachaColorfulWishListCell.DisableThumbnailButton);

    B66:
        UnresolvedCall();
    }

    private void OnInstantiateCandidateCell(ListViewItem item)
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
        if (x19 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B16;

    B5:
        if (x8 == 0) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B7:
        if (w8 == 0) goto B15;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        TailCall(CP.LogUtility.LogError);

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B15:
        UnresolvedCall();
        goto B8;

    B16:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    private void OnLongPressCandidateCellInternal(GachaColorfulWishListCell cell)
    {
        if (x8 == 0) goto B3;
        if (x1 == 0) goto B4;
        TailJumpIndirect(x3);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public void SelectCandidateCell(int gachaDetailId)
    {
        TailCall(Sekai.ScreenLayerRateChoiceGachaCardSelectView.SetCandidateCellSelectableInternal);
    }

    private void SetCandidateCellSelectableInternal(int gachaDetailId, bool isSelected)
    {
        // Generated implementations: 1, 208 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<ScreenLayerRateChoiceGachaCardSelectView.<>c__DisplayClass36_0>(/* … */);
        if (x20 == 0) goto B9;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B5:
        return;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B7:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B9;
        TailCall(Sekai.UI.ListView.OnExcuteAllCell);

    B9:
        UnresolvedCall();
    }

    public void SetCandidateCellsDisplayMode(ScreenLayerRateChoiceGachaCardSelectView.CandidateCellsDisplayMode mode)
    {
        // Generated implementations: 1, 224 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<ScreenLayerRateChoiceGachaCardSelectView.<>c__DisplayClass33_0>(/* … */);
        if (x20 == 0) goto B9;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B5:
        return;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B7:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B9;
        TailCall(Sekai.UI.ListView.OnExcuteAllCell);

    B9:
        UnresolvedCall();
    }

    public void Setup(RateChoiceWishModel[] rateChoiceWishes, IReadOnlyList<GachaColorfulWishListViewData> selectionCandidates, ScreenLayerRateChoiceGachaCardSelectModel.OperationMode operationMode, bool isFiltered, Action<MasterRateChoiceGachaWishModel, int, MasterGachaDetail> onClickSelectedCardCell, Action<MasterRateChoiceGachaWishModel, int, MasterGachaDetail> onLongPressSelectedCardCell, Action<MasterGachaDetail> onClickCandidateCardCell, Action<MasterGachaDetail> onLongPressCandidateCardCell, Action<bool> onChangeOperationMode, Action onClickFilterButton, Action onClickConfirmButton, Action onClickResetButton, Action onClickRandomPickButton)
    {
        // Generated implementations: 3, 84 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<ScreenLayerRateChoiceGachaCardSelectView.<>c__DisplayClass16_0>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        ScreenLayerRateChoiceGachaCardSelectView.CreateSelectedCardLists(/* … */);
        UnresolvedCall();
        ScreenLayerRateChoiceGachaCardSelectView.SetupSelectionCardNumberText(/* … */);
        ScreenLayerRateChoiceGachaCardSelectView.SetupSelectionCandidateList(/* … */);
        ScreenLayerRateChoiceGachaCardSelectView.SetupCardSwitchCheckbox(/* … */);
        if (x0 == 0) goto B5;
        UIPartsFilterButton.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B5:
        UnresolvedCall();
    }

    private void SetupCardSwitchCheckbox(ScreenLayerRateChoiceGachaCardSelectModel.OperationMode operationMode, Action<bool> onChangeOperationMode)
    {
        // Generated implementations: 1, 56 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<ScreenLayerRateChoiceGachaCardSelectView.<>c__DisplayClass24_0>(/* … */);
        if (x22 == 0) goto B6;
        UnresolvedCall();
        if (x0 == 0) goto B6;
        // cmp w20, #1
        UIPartsCheckBox.set_CheckDefaultValue(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B6;
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    private void SetupSelectionCandidateList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        TailCall(Sekai.ScreenLayerRateChoiceGachaCardSelectView.UpdateCandidateList);

    B5:
        UnresolvedCall();
    }

    private void SetupSelectionCardNumberText(RateChoiceWishModel[] rateChoiceWishes)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x21 != 0) goto B9;
        goto B6;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x21 != 0) goto B9;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType>(/* … */);
        ScreenLayerRateChoiceGachaCardSelectView.CreateSelectionCardNumberText(/* … */);
        if (x0 == 0) goto B11;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B11:
        UnresolvedCall();
    }

    public void ShowSelectedFrameForSelectedCardCell(int wishId, int cellIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B19;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        RateChoiceCardList.RefreshSelectedFrame(/* … */);
        return;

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

    public void UpdateCandidateList(IReadOnlyList<GachaColorfulWishListViewData> selectionCandidates)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.gameObject;
        if (x21 == 0) goto B22;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 != 0) goto B11;
        goto B22;

    B10:
        CallIndirect(x8);
        if (x20 == 0) goto B22;

    B11:
        // cmp w0, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x20 == 0) goto B22;
        UI.ListView.SetContentPosition(/* … */);
        if (x20 == 0) goto B22;
        if (x9 == 0) goto B19;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B17;

    B19:
        UnresolvedCall();
        CallIndirect(x8);
        if (x19 == 0) goto B22;

    B20:
        TailCall(Sekai.UI.ListView.CreateViewItem);

    B21:
        CallIndirect(x8);
        if (x19 != 0) goto B20;

    B22:
        UnresolvedCall();
    }

    public void UpdateFilterButton(bool isFilter)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UIPartsFilterButton.set_Filter);

    B2:
        UnresolvedCall();
    }

    public void UpdateSelectedCardList(RateChoiceWishModel rateChoiceWish)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B22;
        if (x0 == 0) goto B22;
        _ = MasterRateChoiceGachaWishModel.Id;
        if (x0 == 0) goto B22;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        if (x0 == 0) goto B22;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        RateChoiceCardList.UpdateCards(/* … */);
        return;

    B10:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B12:
        if (w8 == 0) goto B20;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        CP.LogUtility.LogError(/* … */);
        return;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B22:
        UnresolvedCall();
    }

}
