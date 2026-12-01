// Sekai.CharacterArchive.Voice.Live.LiveCategoryVoicePageController
namespace Sekai.CharacterArchive.Voice.Live;

class LiveCategoryVoicePageController
{
    public LiveCategoryVoicePageController(LiveCategoryVoicePageView view, IReadOnlyList<MasterCharacterArchiveVoiceModel> voiceModels, int ownerCharacterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CharacterArchive.Voice.Live.LiveCategoryVoicePageModel>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private CharacterArchiveVoicePlayDialogViewData CreateVoicePlayDialogViewData(VoicePageLiveCellViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();

    B17:
        if (x20 == 0) goto B9;
        _ = CharacterArchive.Voice.Live.VoicePageLiveCellViewData.IsPairVoice;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w21 & (1UL << 0)) == 0) goto B19;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B9;
        UnresolvedCall();
        goto B23;

    B19:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B9;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        return Result();

    B9:
        UnresolvedCall();
    }

    private void OnClickCell(int pageIndex, int dataIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        CharacterArchive.Voice.Live.LiveCategoryVoicePageModel.GetViewData(/* … */);
        if (x0 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        SoundManager.PlaySE(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B8;
        TailCall(Sekai.CharacterArchive.Voice.Live.LiveCategoryVoicePageController.PlayVoice);

    B7:
        return;

    B8:
        TailCall(Sekai.CharacterArchive.Voice.Live.LiveCategoryVoicePageController.ShowReleaseConditionDialog);

    B9:
        UnresolvedCall();
    }

    private void OnDecideFilter(LiveCategorySortFilterData.ReadStatus readStatus, LiveCategorySortFilterData.VoiceType voiceType, int[] unCheckedCharacterIds)
    {
        if (x0 == 0) goto B7;
        CharacterArchive.Voice.Live.LiveCategoryVoicePageModel.SetFilterData(/* … */);
        if (x8 == 0) goto B7;
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B4:
        TailCall(Sekai.PersistentDataUtility.Save<__Il2CppFullySharedGenericType>);

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B6:
        UnresolvedCall();
        TailCall(Sekai.PersistentDataUtility.Save<__Il2CppFullySharedGenericType>);

    B7:
        UnresolvedCall();
    }

    private void PlayVoice(VoicePageLiveCellViewData viewData)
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
        CharacterArchive.Voice.Live.LiveCategoryVoicePageController.CreateVoicePlayDialogViewData(/* … */);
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
        if (x0 == 0) goto B7;
        CharacterArchive.Voice.Live.LiveCategoryVoicePageModel.SetSortOrder(/* … */);
        if (x8 == 0) goto B7;
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B4:
        TailCall(Sekai.PersistentDataUtility.Save<__Il2CppFullySharedGenericType>);

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B6:
        UnresolvedCall();
        TailCall(Sekai.PersistentDataUtility.Save<__Il2CppFullySharedGenericType>);

    B7:
        UnresolvedCall();
    }

    private void Sekai.CharacterArchive.Voice.IVoicePageController.OpenFilerDialog(Action onDecideFilter)
    {
        // Generated implementations: 1, 76 bytes total.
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
        if (x20 == 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B26;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x23 == 0) goto B26;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B26;
        if (x25 == 0) goto B26;
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B26;
        if (x26 == 0) goto B26;
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B26;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        CharacterArchive.CharacterArchiveVoiceLiveCategoryFilterDialog.InitializeComponent(/* … */);
        return;

    B26:
        UnresolvedCall();
    }

    private void Sekai.CharacterArchive.Voice.IVoicePageController.SetFilterUnit(UnitType unitType)
    {
        if (x0 == 0) goto B7;
        CharacterArchive.Voice.Live.LiveCategoryVoicePageModel.SetFilterUnitType(/* … */);
        if (x8 == 0) goto B7;
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B4:
        TailCall(Sekai.PersistentDataUtility.Save<__Il2CppFullySharedGenericType>);

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B6:
        UnresolvedCall();
        TailCall(Sekai.PersistentDataUtility.Save<__Il2CppFullySharedGenericType>);

    B7:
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
        CharacterArchive.Voice.Live.LiveCategoryVoicePageModel.GetViewDataList(/* … */);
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

    private void ShowReleaseConditionDialog(VoicePageLiveCellViewData viewData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;

    B6:
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        if (x19 == 0) goto B9;
        if (x0 == 0) goto B9;
        TailCall(Sekai.CharacterArchiveLiveCategoryReleaseConditionDialog.Initialize);

    B9:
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
