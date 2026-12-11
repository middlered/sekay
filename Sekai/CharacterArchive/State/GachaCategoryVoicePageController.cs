// Sekai.CharacterArchive.State.GachaCategoryVoicePageController
namespace Sekai.CharacterArchive.State;

class GachaCategoryVoicePageController
{
    public GachaCategoryVoicePageController(GachaCategoryVoicePageView view, UIPartsCommonButton playTypeSwitchButton, IReadOnlyList<MasterCharacterArchiveVoiceModel> voiceModels, int pageCharacterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CharacterArchive.State.GachaCategoryVoicePageModel>(/* … */);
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

    private CharacterArchiveVoicePlayDialogViewData CreateVoicePlayDialogViewData(VoicePageGachaCellViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<CharacterArchive.Voice.CharacterArchiveVoicePlayDialogVoiceConfiguration>(/* … */);
        UnresolvedCall();
        CallConstructor<CharacterArchive.Voice.CharacterArchiveVoicePlayDialogViewData>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    private void OnClickCell(int pageIndex, int dataIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        CharacterArchive.State.GachaCategoryVoicePageModel.GetViewData(/* … */);
        if (x0 == 0) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        SoundManager.PlaySE(/* … */);
        _ = CharacterArchive.State.VoicePageGachaCellViewData.IsAcquiredCard;
        if ((w0 & (1UL << 0)) == 0) goto B9;
        if (x8 == 0) goto B14;
        if (w8 == 0) goto B10;
        TailCall(Sekai.CharacterArchive.State.GachaCategoryVoicePageController.PlayGachaVoice);

    B9:
        TailCall(Sekai.CharacterArchive.State.GachaCategoryVoicePageController.ShowReleaseConditionDialog);

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B13:
        return;

    B14:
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

    private void OnDecideFilter(List<GachaCategorySortFilterData.RarityType> rarityTypes, GachaCategorySortFilterData.AcquisitionStatus acquisitionStatus)
    {
        if (x0 == 0) goto B3;
        CharacterArchive.State.GachaCategoryVoicePageModel.SetFilterData(/* … */);
        if (x8 == 0) goto B3;
        TailCall(Sekai.CharacterArchive.Voice.Gacha.GachaCategoryAllCharacterSortFilterData.SaveToStorage);

    B3:
        UnresolvedCall();
    }

    private UniTask PlayGachaAnimation(VoicePageGachaCellViewData viewData)
    {
        // Async MoveNext: 1068 bytes, 65 blocks, 27 conditional branches.
        // Async call: Sekai.GachaUtility.TransitionSpinAnimationAsync x1
        // Async call: Sekai.ScreenLayerHeader.ShowScreen x1
        // Async call: Sekai.ScreenManager.GetLayerComponent<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Generated implementations: 2, 1080 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void PlayGachaVoice(VoicePageGachaCellViewData viewData)
    {
        // Generated implementations: 1, 12 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B15:
        CharacterArchive.State.GachaCategoryVoicePageController.CreateVoicePlayDialogViewData(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B10;

    B4:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B12;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B12;
        TailCall(Sekai.CharacterArchiveVoicePlayDialog.Initialize);

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B4;

    B10:
        if (x0 == 0) goto B12;
        TailCall(Sekai.CharacterArchiveVoicePlayDialog.UpdateVoice);

    B12:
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
        if (x0 == 0) goto B3;
        CharacterArchive.State.GachaCategoryVoicePageModel.SetSortType(/* … */);
        if (x8 == 0) goto B3;
        TailCall(Sekai.CharacterArchive.Voice.Gacha.GachaCategoryAllCharacterSortFilterData.SaveToStorage);

    B3:
        UnresolvedCall();
    }

    private void Sekai.CharacterArchive.Voice.IVoicePageController.OnSwitchSortOrder(SortOrderBy orderBy)
    {
        if (x0 == 0) goto B3;
        CharacterArchive.State.GachaCategoryVoicePageModel.SetSortOrder(/* … */);
        if (x8 == 0) goto B3;
        TailCall(Sekai.CharacterArchive.Voice.Gacha.GachaCategoryAllCharacterSortFilterData.SaveToStorage);

    B3:
        UnresolvedCall();
    }

    private void Sekai.CharacterArchive.Voice.IVoicePageController.OpenFilerDialog(Action onDecideFilter)
    {
        // Generated implementations: 1, 104 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B26:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B20;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x24 == 0) goto B20;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B20;
        if (x24 == 0) goto B20;
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();

    B35:
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B20;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B20;
        CharacterArchive.CharacterArchiveVoiceGachaCategoryFilterDialog.Setup(/* … */);
        return;

    B20:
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
        if (x19 == 0) goto B8;
        CharacterArchive.State.GachaCategoryVoicePageModel.GetViewDataList(/* … */);
        TailCall(Unresolved);

    B8:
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
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    private CharacterArchivePageBase Sekai.CharacterArchive.Voice.IVoicePageController.get_PageView()
    {
        return Result();
    }

    private SortFilterDisplayStatus Sekai.CharacterArchive.Voice.IVoicePageController.get_SortFilterDisplayStatus()
    {
        if (x9 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    private void ShowReleaseConditionDialog(VoicePageGachaCellViewData viewData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B11;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;

    B6:
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        if (x19 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        _ = MasterGameCharacter.FullName;
        if (x20 == 0) goto B11;
        TailCall(Sekai.CharacterArchiveGachaCategoryReleaseConditionDialog.Initialize);

    B11:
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
        if (x19 == 0) goto B26;
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x19 == 0) goto B26;
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        CallIndirect(x8);
        // cmp w0, #0
        return Result();

    B26:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 6.
}
