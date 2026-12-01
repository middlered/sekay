// Sekai.CharacterArchive.State.TrainingCategoryVoicePageController
namespace Sekai.CharacterArchive.State;

class TrainingCategoryVoicePageController
{
    public TrainingCategoryVoicePageController(TrainingCategoryVoicePageView view, IReadOnlyList<MasterCharacterArchiveVoiceModel> voiceModels, int pageCharacterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CharacterArchive.State.TrainingCategoryVoicePageModel>(/* … */);
        TailCall(Unresolved);
    }

    private void OnClickCell(int pageIndex, int dataIndex)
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

    B2:
        if (x0 == 0) goto B16;
        CharacterArchive.State.TrainingCategoryVoicePageModel.GetViewData(/* … */);
        if (x0 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        SoundManager.PlaySE(/* … */);
        UnresolvedCall();
        CallConstructor<CharacterArchive.Voice.CharacterArchiveVoicePlayDialogVoiceConfiguration>(/* … */);
        UnresolvedCall();
        CallConstructor<CharacterArchive.Voice.CharacterArchiveVoicePlayDialogViewData>(/* … */);
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B14;

    B7:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B16;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B16;
        TailCall(Sekai.CharacterArchiveVoicePlayDialog.Initialize);

    B12:
        return;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B7;

    B14:
        if (x0 == 0) goto B16;
        TailCall(Sekai.CharacterArchiveVoicePlayDialog.UpdateVoice);

    B16:
        UnresolvedCall();
    }

    private void Sekai.CharacterArchive.Voice.IVoicePageController.Hide()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.CharacterArchive.CharacterArchivePageBase.Hide);

    B5:
        UnresolvedCall();
    }

    private void Sekai.CharacterArchive.Voice.IVoicePageController.OnChangeSortDropdown(int selectedIndex)
    {
        return;
    }

    private void Sekai.CharacterArchive.Voice.IVoicePageController.OnSwitchSortOrder(SortOrderBy orderBy)
    {
        if (x0 == 0) goto B3;
        CharacterArchive.State.TrainingCategoryVoicePageModel.SetSortOrder(/* … */);
        if (x8 == 0) goto B3;
        TailCall(Sekai.CharacterArchive.Voice.Training.TrainingCategoryAllCharacterSortData.SaveToStorage);

    B3:
        UnresolvedCall();
    }

    private void Sekai.CharacterArchive.Voice.IVoicePageController.OpenFilerDialog(Action onDecideFilter)
    {
        return;
    }

    private void Sekai.CharacterArchive.Voice.IVoicePageController.SetFilterUnit(UnitType unitType)
    {
        if (x0 == 0) goto B3;
        CharacterArchive.State.TrainingCategoryVoicePageModel.SetFilterUnitType(/* … */);
        if (x8 == 0) goto B3;
        TailCall(Sekai.CharacterArchive.Voice.Training.TrainingCategoryAllCharacterSortData.SaveToStorage);

    B3:
        UnresolvedCall();
    }

    private void Sekai.CharacterArchive.Voice.IVoicePageController.Show()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.CharacterArchive.CharacterArchivePageBase.Show);

    B5:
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
        CharacterArchive.State.TrainingCategoryVoicePageModel.GetViewDataList(/* … */);
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    private UnitType Sekai.CharacterArchive.Voice.IVoicePageController.get_CurrentFilterUnitType()
    {
        if (x19 == 0) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B7;
        return Result();

    B7:
        UnresolvedCall();
    }

    private bool Sekai.CharacterArchive.Voice.IVoicePageController.get_IsEnabledUnitFilter()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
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
