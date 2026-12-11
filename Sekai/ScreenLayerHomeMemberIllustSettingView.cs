// Sekai.ScreenLayerHomeMemberIllustSettingView
namespace Sekai;

class ScreenLayerHomeMemberIllustSettingView
{
    public ScreenLayerHomeMemberIllustSettingView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void ApplyHomeMemberDisplayToggleState(UIPartsToggleBase.State state)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        CallIndirect(x9);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B5:
        if (x0 == 0) goto B9;
        // cmp w19, #0
        TailCall(UnityEngine.GameObject.SetActive);

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void BackupCardListScrollPosition()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        TailCall(Sekai.CardList.BackupScrollPosition);

    B8:
        UnresolvedCall();
    }

    private static UIPartsToggleBase.State GetHomeMemberDisplayToggleState(ScreenLayerHomeMemberIllustSettingModel model)
    {
        if (x0 == 0) goto B6;
        _ = ScreenLayerHomeMemberIllustSettingModel.HasAnyMember;
        if (w0 == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B4:
        return Result();

    B5:
        // cmp w8, #0
        return Result();

    B6:
        UnresolvedCall();
    }

    private void RefreshHomeMemberDisplayToggle(ScreenLayerHomeMemberIllustSettingModel model)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x20 == 0) goto B11;
        _ = ScreenLayerHomeMemberIllustSettingModel.HasAnyMember;
        if (w0 == 0) goto B9;
        if ((w8 & (1UL << 0)) == 0) goto B10;

    B9:
        TailCall(Sekai.ScreenLayerHomeMemberIllustSettingView.ApplyHomeMemberDisplayToggleState);

    B10:
        // cmp w8, #0
        TailCall(Sekai.ScreenLayerHomeMemberIllustSettingView.ApplyHomeMemberDisplayToggleState);

    B11:
        UnresolvedCall();
    }

    public void ResetCardListScrollBackup()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        TailCall(Sekai.CardList.ResetBackupScrollPosition);

    B8:
        UnresolvedCall();
    }

    private static void SetButtonEnabled(CustomButton button, bool isEnabled)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x19 == 0) goto B10;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        if (w20 == 0) goto B9;
        TailCall(Sekai.UI.CustomButton.HideCover);

    B9:
        TailCall(Sekai.UI.CustomButton.ShowCover);

    B10:
        UnresolvedCall();
    }

    public void Setup(ScreenLayerHomeMemberIllustSettingModel model, Action<int> onClickSlot, Action<bool> onClickHomeMemberDisplayToggle, Action<bool> onClickReorderToggle, Action onClickReset, Action onClickDecide, Action<CardThumbnailViewDataBase> onClickCardCell, Action<CardListFilterSortSettingData> onFilterOK, Action<SortOrderBy> onChangeSortOrderBy, Func<CardThumbnailViewDataBase, bool> isCardInSlot, Func<CardThumbnailViewDataBase, bool> isNewIllust, SortFilterSettingData sortFilterSetting, bool restoresScrollPosition, Func<CardThumbnailViewDataBase, bool> isCardGrayedOut)
    {
        // Generated implementations: 3, 196 bytes total.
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
        if (x23 == 0) goto B68;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B17;
        goto B7;

    B5:
        UnityEngine.Object.Destroy(/* … */);

    B6:
        if (x8 == 0) goto B68;

    B7:
        // cmp x21, x9
        if (ArmCondition.GE) goto B17;
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;
        goto B12;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;

    B12:
        if (x8 == 0) goto B68;
        // cmp x21, x9
        if (ArmCondition.HS) goto B69;
        if (x0 == 0) goto B68;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B5;
        UnresolvedCall();
        goto B5;

    B17:
        UnresolvedCall();
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x27 == 0) goto B68;
        UnresolvedCall();
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B68;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B68;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        HomeMemberIllustSlotView.SetOnClick(/* … */);
        if (x22 == 0) goto B68;
        UnresolvedCall();
        if (x0 == 0) goto B70;
        // cmp x21, x8
        if (ArmCondition.HS) goto B69;
        UnresolvedCall();
        // cmp x25, #0x50
        if (ArmCondition.NE) goto B18;
        if (x0 == 0) goto B68;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B68;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 == 0) goto B52;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B53;

    B31:
        if (x0 == 0) goto B68;
        UnresolvedCall();
        if (x0 == 0) goto B68;
        UnresolvedCall();
        if (x0 == 0) goto B68;
        UnresolvedCall();
        if (x0 == 0) goto B68;
        UnresolvedCall();
        if (x8 == 0) goto B68;
        UnresolvedCall();
        if (x8 == 0) goto B68;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B40;
        if (x0 == 0) goto B68;
        CardList.ResetBackupScrollPosition(/* … */);

    B40:
        if (x20 == 0) goto B68;
        if (x0 == 0) goto B68;
        HomeMemberIllustCardList.SetFilterIllustVariants(/* … */);
        if (x22 == 0) goto B68;
        _ = SortFilterSettingData.SortOrderBy;
        if (x24 == 0) goto B68;
        CardList.Initialize(/* … */);
        if (w8 != 0) goto B54;

    B45:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B55;

    B46:
        if (w8 == 0) goto B58;

    B47:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B63;
        if (x22 == 0) goto B68;
        _ = ScreenLayerHomeMemberIllustSettingModel.HasAnyMember;
        if (w0 == 0) goto B51;
        if ((w8 & (1UL << 0)) == 0) goto B59;

    B51:
        goto B60;

    B52:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B31;

    B53:
        if (w8 == 0) goto B45;

    B54:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B46;

    B55:
        if (x0 == 0) goto B68;
        UIPartsCheckBox.set_CheckDefaultValue(/* … */);
        if (x0 == 0) goto B68;
        UnresolvedCall();
        if (w8 != 0) goto B47;

    B58:
        UnresolvedCall();
        goto B47;

    B59:
        // cmp w8, #0

    B60:
        ScreenLayerHomeMemberIllustSettingView.ApplyHomeMemberDisplayToggleState(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x19 == 0) goto B68;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x19 == 0) goto B68;
        UnresolvedCall();

    B63:
        if (x0 == 0) goto B65;
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);

    B65:
        if (x0 == 0) goto B67;
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B67:
        return;

    B68:
        UnresolvedCall();

    B69:
        UnresolvedCall();

    B70:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void UpdateAllViews(ScreenLayerHomeMemberIllustSettingModel model)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        if (x20 == 0) goto B27;
        if (x9 == 0) goto B13;
        goto B7;

    B6:
        if (x8 == 0) goto B27;

    B7:
        // cmp x9, x10
        if (ArmCondition.GE) goto B13;
        if (x10 == 0) goto B27;
        // cmp x9, x11
        if (ArmCondition.GE) goto B13;
        if (x0 == 0) goto B6;
        // cmp x9, x8
        HomeMemberIllustSlotView.Refresh(/* … */);
        goto B6;

    B12:
        if (x20 == 0) goto B27;

    B13:
        _ = ScreenLayerHomeMemberIllustSettingModel.HasAnyMember;
        if (w0 == 0) goto B15;
        goto B16;

    B15:

    B16:
        ScreenLayerHomeMemberIllustSettingView.SetButtonEnabled(/* … */);
        ScreenLayerHomeMemberIllustSettingView.SetButtonEnabled(/* … */);
        ScreenLayerHomeMemberIllustSettingView.RefreshHomeMemberDisplayToggle(/* … */);
        if (w9 == 0) goto B20;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B21;

    B18:
        if (x0 == 0) goto B26;

    B19:
        TailCall(Sekai.CardList.UpdateListView);

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B18;

    B21:
        if (x8 == 0) goto B24;
        if (w8 == 0) goto B24;

    B24:
        if (x0 == 0) goto B27;
        CardList.SetSortFilterEnabled(/* … */);
        if (x0 != 0) goto B19;

    B26:
        return;

    B27:
        UnresolvedCall();
    }

    public void UpdateCardListFilter(CardListFilterSortSettingData settingData)
    {
        if (x0 == 0) goto B3;
        if (x1 == 0) goto B4;
        CardList.UpdateDialogSetting(/* … */);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public void UpdateCardListView()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.CardList.UpdateListView);

    B2:
        return;
    }

    public int get_SlotCount()
    {
        return Result();
    }

}
