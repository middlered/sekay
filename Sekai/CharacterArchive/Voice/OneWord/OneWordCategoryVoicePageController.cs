// Sekai.CharacterArchive.Voice.OneWord.OneWordCategoryVoicePageController
namespace Sekai.CharacterArchive.Voice.OneWord;

class OneWordCategoryVoicePageController
{
    public OneWordCategoryVoicePageController(OneWordCategoryVoicePageView view, UIPartsCommonButton oneWordPlayTypeButton, IReadOnlyList<MasterCharacterArchiveVoiceModel> voiceModels, int pageCharacterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        CallIndirect(x9);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CharacterArchive.Voice.OneWord.OneWordCategoryVoicePageModel>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B9;
        UI.UIPartsCommonButton.RemoveAllAndAddListener(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();

    B6:
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        // cmp w8, #0
        TailCall(Sekai.UI.UIPartsCommonButton.SetWordingKey);

    B9:
        UnresolvedCall();
    }

    private CharacterArchiveVoicePlayDialogViewData CreateVoicePlayDialogViewData(VoicePageOneWordCellViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        if (x0 == 0) goto B6;
        System.String.Replace(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B6:
        UnresolvedCall();
    }

    private void DownloadVoiceAssetBundle(VoicePageOneWordCellViewData viewData)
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
        if (x20 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B17;
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        AssetBundleManager.CheckNeedsDownload(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B17;
        if (x8 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B17;
        TailCall(Sekai.AssetManager.DownloadAssetBundle);

    B18:
        if (x20 == 0) goto B17;
        _ = CharacterArchive.Voice.OneWord.VoicePageOneWordCellViewData.IsLive2DTalk;
        if (w0 == 0) goto B20;
        if (x8 == 0) goto B17;
        if (w8 == 0) goto B21;

    B20:
        TailCall(Sekai.CharacterArchive.Voice.OneWord.OneWordCategoryVoicePageController.PlayTextOnlyVoice);

    B21:
        TailCall(Sekai.CharacterArchive.Voice.OneWord.OneWordCategoryVoicePageController.PlayLive2DTalk);

    B17:
        UnresolvedCall();
    }

    private void OnClickCell(int pageIndex, int dataIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        CharacterArchive.Voice.OneWord.OneWordCategoryVoicePageModel.GetViewData(/* … */);
        if (x0 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        SoundManager.PlaySE(/* … */);
        TailCall(Sekai.CharacterArchive.Voice.OneWord.OneWordCategoryVoicePageController.DownloadVoiceAssetBundle);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private void OnClickOneWordPlayTypeButton()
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

    private void OnDecideFilter(OneWordCategorySortFilterData.VoiceType voiceType)
    {
        if (x0 == 0) goto B7;
        CharacterArchive.Voice.OneWord.OneWordCategoryVoicePageModel.SetFilterData(/* … */);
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

    private void OnFinishDownload(AssetManager.BundleElement bundleElement, VoicePageOneWordCellViewData viewData)
    {
        if (x1 == 0) goto B9;
        // cmp w8, #9
        if (ArmCondition.NE) goto B12;
        TailCall(Sekai.CharacterArchive.Voice.OneWord.OneWordCategoryVoicePageController.ShowDownloadErrorDialog);

    B12:
        if (x2 == 0) goto B9;
        _ = CharacterArchive.Voice.OneWord.VoicePageOneWordCellViewData.IsLive2DTalk;
        if (w8 == 0) goto B14;
        if (x8 == 0) goto B9;
        if (w8 == 0) goto B15;

    B14:
        TailCall(Sekai.CharacterArchive.Voice.OneWord.OneWordCategoryVoicePageController.PlayTextOnlyVoice);

    B15:
        TailCall(Sekai.CharacterArchive.Voice.OneWord.OneWordCategoryVoicePageController.PlayLive2DTalk);

    B9:
        UnresolvedCall();
    }

    private void PlayLive2DTalk(VoicePageOneWordCellViewData viewData)
    {
        // Generated implementations: 1, 4 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B15;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;

    B6:
        ScreenManager.AddScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x21 == 0) goto B15;
        if (x0 == 0) goto B15;
        _ = Live2DViewData.UnitType;
        if (x0 == 0) goto B15;
        _ = MasterCharacterArchiveVoiceModel.IsNextGrade;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;
        ScreenManager.FadeOutLayer(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;
        ScreenManager.DisableTapScreen(/* … */);
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B15;
        TailCall(Sekai.TalkWindow.Init);

    B15:
        UnresolvedCall();
    }

    private void PlayTextOnlyVoice(VoicePageOneWordCellViewData viewData)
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
        CharacterArchive.Voice.OneWord.OneWordCategoryVoicePageController.CreateVoicePlayDialogViewData(/* … */);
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

    private void PlayVoice(VoicePageOneWordCellViewData viewData)
    {
        if (x1 == 0) goto B6;
        _ = CharacterArchive.Voice.OneWord.VoicePageOneWordCellViewData.IsLive2DTalk;
        if (w0 == 0) goto B9;
        if (x8 == 0) goto B6;
        if (w8 == 0) goto B10;

    B9:
        TailCall(Sekai.CharacterArchive.Voice.OneWord.OneWordCategoryVoicePageController.PlayTextOnlyVoice);

    B10:
        TailCall(Sekai.CharacterArchive.Voice.OneWord.OneWordCategoryVoicePageController.PlayLive2DTalk);

    B6:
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
        if (x0 == 0) goto B7;
        CharacterArchive.Voice.OneWord.OneWordCategoryVoicePageModel.SetSortType(/* … */);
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

    private void Sekai.CharacterArchive.Voice.IVoicePageController.OnSwitchSortOrder(SortOrderBy orderBy)
    {
        if (x0 == 0) goto B7;
        CharacterArchive.Voice.OneWord.OneWordCategoryVoicePageModel.SetSortOrder(/* … */);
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
        CharacterArchive.CharacterArchiveVoiceOneWordCategoryFilterDialog.Setup(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    private void Sekai.CharacterArchive.Voice.IVoicePageController.SetFilterUnit(UnitType unitType)
    {
        if (x0 == 0) goto B7;
        CharacterArchive.Voice.OneWord.OneWordCategoryVoicePageModel.SetFilterUnitType(/* … */);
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
        CharacterArchive.Voice.OneWord.OneWordCategoryVoicePageModel.GetViewDataList(/* … */);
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

    private void ShowDownloadErrorDialog()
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

    private void onFinishLive2DVoice()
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B12;
        CharacterArchive.ScreenLayerCharacterArchiveLive2DVoicePlayer.Dispose(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;
        ScreenManager.EnableTapScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;
        ScreenManager.RemoveScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;
        ScreenManager.FadeInLayer(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;
        TailCall(Unresolved);

    B12:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 6.
}
