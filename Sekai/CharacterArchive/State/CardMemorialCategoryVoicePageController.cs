// Sekai.CharacterArchive.State.CardMemorialCategoryVoicePageController
namespace Sekai.CharacterArchive.State;

class CardMemorialCategoryVoicePageController
{
    public CardMemorialCategoryVoicePageController(CardMemorialCategoryVoicePageView view, UIPartsCommonButton playTypeSwitchButton, IReadOnlyList<MasterCharacterArchiveVoiceModel> voiceModels, int pageCharacterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CharacterArchive.State.CardMemorialCategoryVoicePageModel>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B8;
        UI.UIPartsCommonButton.RemoveAllAndAddListener(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();

    B5:
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        // cmp w8, #0
        TailCall(Sekai.UI.UIPartsCommonButton.SetWordingKey);

    B8:
        UnresolvedCall();
    }

    private void OnClickCell(int pageIndex, int dataIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        CharacterArchive.State.CardMemorialCategoryVoicePageModel.GetViewData(/* … */);
        if (x0 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        SoundManager.PlaySE(/* … */);
        _ = CharacterArchive.Voice.CardMemorial.CardMemorialVoicePageCellViewData.IsLocked;
        if (w0 == 0) goto B8;
        TailCall(Sekai.CharacterArchive.State.CardMemorialCategoryVoicePageController.ShowReleaseConditionDialog);

    B7:
        return;

    B8:
        if (x8 == 0) goto B12;
        if (w8 == 0) goto B11;
        TailCall(Sekai.CharacterArchive.State.CardMemorialCategoryVoicePageController.PlayCardMemorialVoice);

    B11:
        CardMemorialUtility.PlayCardMemorialAnimationAsync(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B12:
        UnresolvedCall();
    }

    private void OnClickPlayTypeButton()
    {
        if (x8 == 0) goto B7;
        // cmp w9, #0
        if (x0 == 0) goto B7;
        Extensions.ApplicationLocalSettingsExtensions.SaveToStorage(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        // cmp w8, #0
        TailCall(Sekai.UI.UIPartsCommonButton.SetWordingKey);

    B7:
        UnresolvedCall();
    }

    private void OnDecideFilter(CardMemorialCategorySortFilterData.ViewStatus viewStatus)
    {
        if (x0 == 0) goto B3;
        CharacterArchive.State.CardMemorialCategoryVoicePageModel.SetFilterData(/* … */);
        if (x8 == 0) goto B3;
        TailCall(Sekai.CharacterArchive.Voice.CardMemorial.CardMemorialCategoryAllCharacterSortFilterData.SaveToStorage);

    B3:
        UnresolvedCall();
    }

    private void PlayCardMemorialVoice(CardMemorialVoicePageCellViewData viewData)
    {
        // Generated implementations: 1, 12 bytes total.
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
        if (x20 == 0) goto B27;
        if (x8 == 0) goto B11;
        _ = CharacterArchive.Voice.CardMemorial.CardMemorialVoicePageCellViewData.DisplayPhrase;
        UnresolvedCall();
        CallConstructor<CharacterArchive.Voice.CharacterArchiveVoicePlayDialogVoiceConfiguration>(/* … */);
        UnresolvedCall();
        CallConstructor<CharacterArchive.Voice.CharacterArchiveVoicePlayDialogViewData>(/* … */);
        if (w8 == 0) goto B20;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B21;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B27;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B27;
        TailCall(Sekai.CharacterArchiveVoicePlayDialog.Initialize);

    B11:
        if (x8 == 0) goto B27;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B23;
        if ((w8 & (1UL << 0)) == 0) goto B24;

    B14:
        if (w8 == 0) goto B25;

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        CP.LogUtility.LogError(/* … */);
        return;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B21:
        if (x0 == 0) goto B27;
        TailCall(Sekai.CharacterArchiveVoicePlayDialog.UpdateVoice);

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B24:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B27:
        UnresolvedCall();
    }

    private void Sekai.CharacterArchive.Voice.IVoicePageController.Hide()
    {
        if (x0 == 0) goto B3;
        CharacterArchive.CharacterArchivePageBase.Hide(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.UI.UIPartsCommonButton.Hide);

    B3:
        UnresolvedCall();
    }

    private void Sekai.CharacterArchive.Voice.IVoicePageController.OnChangeSortDropdown(int selectedIndex)
    {
        return;
    }

    private void Sekai.CharacterArchive.Voice.IVoicePageController.OnSwitchSortOrder(SortOrderBy orderBy)
    {
        if (x0 == 0) goto B3;
        CharacterArchive.State.CardMemorialCategoryVoicePageModel.SetSortOrder(/* … */);
        if (x8 == 0) goto B3;
        TailCall(Sekai.CharacterArchive.Voice.CardMemorial.CardMemorialCategoryAllCharacterSortFilterData.SaveToStorage);

    B3:
        UnresolvedCall();
    }

    private void Sekai.CharacterArchive.Voice.IVoicePageController.OpenFilerDialog(Action onDecideFilter)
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
        if (x19 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x20 == 0) goto B14;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B14;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B14;
        CharacterArchive.CharacterArchiveVoiceCardMemorialCategoryFilterDialog.Setup(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    private void Sekai.CharacterArchive.Voice.IVoicePageController.SetFilterUnit(UnitType unitType)
    {
        return;
    }

    private void Sekai.CharacterArchive.Voice.IVoicePageController.Show()
    {
        if (x0 == 0) goto B3;
        CharacterArchive.CharacterArchivePageBase.Show(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.UI.UIPartsCommonButton.Show);

    B3:
        UnresolvedCall();
    }

    private IEnumerator Sekai.CharacterArchive.Voice.IVoicePageController.UpdateCells(CharacterArchivePageBase page, int pageIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void Sekai.CharacterArchive.Voice.IVoicePageController.UpdatePageIndex(int pageIndex)
    {
        if (x19 == 0) goto B2;
        CharacterArchive.State.CardMemorialCategoryVoicePageModel.GetViewDataList(/* … */);
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    private UnitType Sekai.CharacterArchive.Voice.IVoicePageController.get_CurrentFilterUnitType()
    {
        return Result();
    }

    private bool Sekai.CharacterArchive.Voice.IVoicePageController.get_IsEnabledUnitFilter()
    {
        return Result();
    }

    private int Sekai.CharacterArchive.Voice.IVoicePageController.get_PageCount()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    private CharacterArchivePageBase Sekai.CharacterArchive.Voice.IVoicePageController.get_PageView()
    {
        return Result();
    }

    private SortFilterDisplayStatus Sekai.CharacterArchive.Voice.IVoicePageController.get_SortFilterDisplayStatus()
    {
        if (x9 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    private void ShowReleaseConditionDialog(CardMemorialVoicePageCellViewData viewData)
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
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.CharacterArchiveCardMemorialCategoryReleaseConditionDialog.Initialize);

    B8:
        UnresolvedCall();
    }

    private void UpdateVoicePlayButtonDisplay()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        // cmp w8, #0
        TailCall(Sekai.UI.UIPartsCommonButton.SetWordingKey);

    B5:
        UnresolvedCall();
    }

    public bool get_ExistsViewData()
    {
        if (x19 == 0) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x19 == 0) goto B11;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        goto B10;

    B9:

    B10:
        CallIndirect(x8);
        // cmp w0, #0
        return Result();

    B11:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 6.
}
