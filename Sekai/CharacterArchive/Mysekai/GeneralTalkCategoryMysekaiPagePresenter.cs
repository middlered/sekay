// Sekai.CharacterArchive.Mysekai.GeneralTalkCategoryMysekaiPagePresenter
namespace Sekai.CharacterArchive.Mysekai;

class GeneralTalkCategoryMysekaiPagePresenter
{
    public GeneralTalkCategoryMysekaiPagePresenter(GeneralTalkCategoryMysekaiPageView view, int pageCharacterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CharacterArchive.Mysekai.GeneralTalkCategoryMysekaiPageModel>(/* … */);
        TailCall(Unresolved);
    }

    public void Dispose()
    {
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        if (x0 == 0) goto B5;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear);

    B5:
        UnresolvedCall();
    }

    public void OnChangeSortDropdown(int selectedIndex)
    {
        return;
    }

    private void OnClickCell(int pageIndex, int dataIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B24;
        CharacterArchive.Mysekai.GeneralTalkCategoryMysekaiPageModel.GetCellData(/* … */);
        if (x0 == 0) goto B30;
        if (x8 == 0) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        SoundManager.PlaySE(/* … */);
        _ = CharacterArchive.Mysekai.GeneralTalkCategoryMysekaiPageCellData.IsAlreadyRead;
        if ((w0 & (1UL << 0)) == 0) goto B32;
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B30:
        return;

    B11:
        if (x8 == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B13:
        if (w8 == 0) goto B22;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        TailCall(CP.LogUtility.LogError);

    B32:
        UnresolvedCall();
        CallConstructor<CharacterArchiveMysekaiGeneralTalkReleaseConditionDialog.ViewData>(/* … */);
        TailCall(Sekai.CharacterArchive.Mysekai.GeneralTalkCategoryMysekaiPagePresenter.ShowReleaseConditionDialog);

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B24:
        UnresolvedCall();
    }

    private void OnFiltered(CharacterArchiveMysekaiSortFilterData filterData, Action onDecideFilter)
    {
        if (x1 == 0) goto B10;
        if (x0 == 0) goto B10;
        CharacterArchive.Mysekai.GeneralTalkCategoryMysekaiPageModel.SetFilterData(/* … */);
        if (x8 == 0) goto B10;
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B5:
        PersistentDataUtility.Save<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B9;

    B6:
        TailJumpIndirect(x2);

    B7:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B8:
        UnresolvedCall();
        PersistentDataUtility.Save<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 != 0) goto B6;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void OnSwitchSortOrder(SortOrderBy orderBy)
    {
        if (x0 == 0) goto B7;
        CharacterArchive.Mysekai.GeneralTalkCategoryMysekaiPageModel.SetSortOrder(/* … */);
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

    public void OpenFilerDialog(Action onDecideFilter)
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
        if (x20 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x22 == 0) goto B14;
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
        CharacterArchive.CharacterArchiveMysekaiTalkFilterDialog.Setup(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    private UniTask PlayTalk(GeneralTalkCategoryMysekaiPageCellData cellData)
    {
        // Async MoveNext: 1012 bytes, 67 blocks, 28 conditional branches.
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiTalk.PlayAsyncInOutGame x1
        // Generated implementations: 2, 1024 bytes total.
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

    public void RegisterTalkPlayCallback(Action onStartTalk, Action onFinishTalk)
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public void SetFilterUnit(UnitType unitType)
    {
        if (x0 == 0) goto B7;
        CharacterArchive.Mysekai.GeneralTalkCategoryMysekaiPageModel.SetUnitType(/* … */);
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

    public void SetTalkData(IReadOnlyList<CharacterArchiveMysekaiCharacterTalkData> characterTalks, IReadOnlyDictionary<int, Character2DModel> character2Ds)
    {
        if (x19 == 0) goto B2;
        CharacterArchive.Mysekai.GeneralTalkCategoryMysekaiPageModel.CreateCellDataArray(/* … */);
        UnresolvedCall();
        CharacterArchive.Mysekai.GeneralTalkCategoryMysekaiPageModel.CreateFilteredViewDataList(/* … */);
        CharacterArchive.Mysekai.GeneralTalkCategoryMysekaiPageModel.CreateSortedViewDataList(/* … */);
        UnresolvedCall();
        CharacterArchive.Mysekai.GeneralTalkCategoryMysekaiPageModel.GetPageCount(/* … */);
        CharacterArchive.Mysekai.GeneralTalkCategoryMysekaiPageModel.GetCellDataList(/* … */);
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    public void ShowLoading(CharacterArchivePageBase pageView)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B4;
        // cmp w12, w11
        if (ArmCondition.HS) goto B12;

    B4:
        if (w8 == 0) goto B13;

    B5:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B14;

    B6:
        if (x19 == 0) goto B24;
        System.Object.GetType(/* … */);
        System.String.Format(/* … */);
        if (x8 == 0) goto B17;
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B19;

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B12:
        // cmp x10, x9
        if (w8 != 0) goto B5;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B14:
        if (x20 == 0) goto B24;
        if (x0 == 0) goto B24;
        UIPartsLoadingCircle.Show(/* … */);
        TailCall(Sekai.CharacterArchive.Mysekai.GeneralTalkCategoryMysekaiPageView.HideCells);

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B18:
        if (w8 == 0) goto B10;

    B19:
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        if (w8 == 0) goto B23;
        TailCall(CP.LogUtility.LogError);

    B23:
        UnresolvedCall();
        TailCall(CP.LogUtility.LogError);

    B24:
        UnresolvedCall();
    }

    private void ShowReleaseConditionDialog(CharacterArchiveMysekaiGeneralTalkReleaseConditionDialog.ViewData viewData)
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.CharacterArchiveMysekaiGeneralTalkReleaseConditionDialog.Setup);

    B8:
        UnresolvedCall();
    }

    public IEnumerator UpdateCells(CharacterArchivePageBase page, int pageIndex)
    {
        // Generated implementations: 6, 1024 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void UpdateEnableCellContentButtons(CharacterArchivePageBase pageView, int pageIndex)
    {
        return;
    }

    public void UpdatePageIndex(int pageIndex)
    {
        if (x19 == 0) goto B2;
        CharacterArchive.Mysekai.GeneralTalkCategoryMysekaiPageModel.GetCellDataList(/* … */);
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    public UnitType get_CurrentFilterUnitType()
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

    public bool get_IsEnabledUnitFilter()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        _ = MasterGameCharacter.SupportUnitType;
        // cmp w0, #1
        return Result();

    B3:
        UnresolvedCall();
    }

    public int get_PageCount()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public CharacterArchivePageBase get_PageView()
    {
        return Result();
    }

    public SortFilterDisplayStatus get_SortFilterDisplayStatus()
    {
        if (x9 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

}
