// Sekai.VirtualLiveStampSelector
namespace Sekai;

class VirtualLiveStampSelector
{
    public VirtualLiveStampSelector()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<StampListDataService>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    protected virtual void ButtonViewUpdate()
    {
        // cmp w8, #1
        if (ArmCondition.EQ) goto B16;
        if (w8 != 0) goto B17;
        if (x0 == 0) goto B13;
        UIPartsFilterButton.Show(/* … */);
        goto B6;

    B16:
        if (x0 == 0) goto B13;
        UIPartsFilterButton.Hide(/* … */);

    B6:
        if (x0 == 0) goto B13;
        UIPartsSortOrder.Show(/* … */);
        if (x0 == 0) goto B13;
        TailCall(Sekai.StampSettingSortDropdown.Show);

    B17:
        if (x0 == 0) goto B13;
        UIPartsFilterButton.Hide(/* … */);
        if (x0 == 0) goto B13;
        UIPartsSortOrder.Hide(/* … */);
        if (x0 == 0) goto B13;
        TailCall(Sekai.StampSettingSortDropdown.Hide);

    B13:
        UnresolvedCall();
    }

    public override void Close()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        VirtualLiveSelectorBase.Close(/* … */);
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy(/* … */);
        if (x0 == 0) goto B8;
        CallIndirect(x9);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B5:
        UnresolvedCall();
        VirtualLiveSelectorBase.Close(/* … */);
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    protected override void CreateCellList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B105;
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

    B105:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.GT) goto B111;
        if (w8 == 0) goto B4;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B8;
        // cmp w8, #2
        if (ArmCondition.NE) goto B55;
        if (x0 == 0) goto B62;
        StampListDataService.CollectValidUserFavoriteStamps(/* … */);
        goto B14;

    B111:
        // cmp w8, #3
        if (ArmCondition.EQ) goto B6;
        // cmp w8, #4
        if (ArmCondition.EQ) goto B10;
        // cmp w8, #5
        if (ArmCondition.NE) goto B55;
        goto B15;

    B4:
        if (x0 == 0) goto B63;
        StampListDataService.CollectUserCharacterStamps(/* … */);
        goto B14;

    B6:
        if (x0 == 0) goto B64;
        StampListDataService.CollectValidUserFavoriteStamps(/* … */);
        goto B14;

    B55:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        goto B15;

    B8:
        if (x0 == 0) goto B65;
        StampListDataService.CollectUserTextStamps(/* … */);
        goto B14;

    B10:
        if (x0 == 0) goto B66;
        StampListDataService.CollectValidUserFavoriteStamps(/* … */);

    B14:

    B15:
        if (x20 == 0) goto B60;
        if (x9 == 0) goto B20;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B18;

    B20:
        UnresolvedCall();
        goto B22;

    B21:

    B22:
        CallIndirect(x8);

    B23:
        if (x20 == 0) goto B56;
        if (x9 == 0) goto B28;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B29;
        if (ArmCondition.NE) goto B26;

    B28:
        UnresolvedCall();
        goto B30;

    B29:

    B30:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B44;
        if (x20 == 0) goto B57;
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
        if (x0 == 0) goto B40;
        UnresolvedCall();
        CallConstructor<MasterStampModel>(/* … */);
        goto B41;

    B40:

    B41:
        UnresolvedCall();
        CallConstructor<StampCell.ViewData>(/* … */);
        if (x22 == 0) goto B59;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B58;
        UnresolvedCall();
        goto B23;

    B44:
        if (x20 == 0) goto B52;

    B45:
        if (x9 == 0) goto B49;

    B47:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B50;
        if (ArmCondition.NE) goto B47;

    B49:
        UnresolvedCall();
        goto B51;

    B50:

    B51:
        CallIndirect(x8);

    B52:
        if (x19 != 0) goto B61;

    B53:
        return;

    B56:
        UnresolvedCall();
        goto B103;

    B57:
        UnresolvedCall();
        goto B103;

    B58:
        UnresolvedCall();
        goto B103;

    B59:
        UnresolvedCall();
        goto B103;

    B60:
        UnresolvedCall();
        goto B103;

    B61:
        UnresolvedCall();
        goto B103;

    B62:
        UnresolvedCall();
        goto B103;

    B63:
        UnresolvedCall();
        goto B103;

    B64:
        UnresolvedCall();
        goto B103;

    B65:
        UnresolvedCall();
        goto B103;

    B66:
        UnresolvedCall();
        goto B103;
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;

    B81:
        goto B97;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;

    B92:
        // cmp w19, #1
        if (ArmCondition.NE) goto B96;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B45;
        goto B52;

    B96:
        UnresolvedCall();

    B97:
        // cmp w19, #1
        if (ArmCondition.NE) goto B104;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B102;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B101;
        UnresolvedCall();

    B101:
        CP.LogUtility.LogException(/* … */);
        goto B53;

    B102:
        UnresolvedCall();
        UnresolvedCall();

    B103:
        UnresolvedCall();

    B104:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Finish()
    {
        CallIndirect(x9);
        UsageHistoryData.LoadFromStorage(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B2;
        UnresolvedCall();
        TailCall(Sekai.UsageHistoryData.SaveToStorage);

    B2:
        UnresolvedCall();
    }

    protected override int GetCellNum()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        return Result();

    B4:
        UnresolvedCall();
    }

    protected StampUtility.StampViewPage GetStampViewPage(int index)
    {
        // cmp w8, #5
        return Result();
    }

    private void LoadStampViewSetting()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        StampViewLocalSetting.LoadFromStorage(/* … */);
        if (x0 == 0) goto B7;
        if (x8 == 0) goto B7;
        UnresolvedCall();
        if (x8 == 0) goto B7;
        UsageHistoryData.LoadFromStorage(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B7;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
    }

    protected void OnClickCell(StampCell cell)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B13;
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        _ = MasterStampModel.Id;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        StampUtility.AddUserStampHistory(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        _ = MasterStampModel.Id;
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        UsageHistoryData.LoadFromStorage(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B13;
        UnresolvedCall();
        UsageHistoryData.SaveToStorage(/* … */);
        UnresolvedCall();
        System.Enum.Equals(/* … */);
        if (w0 == 0) goto B12;
        CallIndirect(x9);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    private void OnClickFilterButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B7;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B7;
        TailCall(Sekai.CharacterFilterDialog.Setup);

    B7:
        UnresolvedCall();
    }

    private void OnClickOrder(SortOrderBy order)
    {
        TailJumpIndirect(x2);
    }

    private void OnCloseFilterDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 == 0) goto B10;

    B3:
        if (x0 == 0) goto B14;
        CharacterFilterDialog.GetCheckedIds(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B14;
        CharacterFilterDialog.GetOtherChecked(/* … */);
        CallIndirect(x9);
        VirtualLiveStampSelector.UpdateEmptyText(/* … */);
        if (x8 == 0) goto B14;
        // cmp w8, #0x1a
        if (ArmCondition.NE) goto B11;
        // cmp w8, #0
        goto B12;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 != 0) goto B3;

    B10:
        return;

    B11:

    B12:
        if (x0 == 0) goto B14;
        TailCall(Sekai.UIPartsFilterButton.set_Filter);

    B14:
        UnresolvedCall();
    }

    protected override void OnInstantiateCell(ListViewItem item)
    {
        // Generated implementations: 1, 44 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.LO) goto B6;
        // cmp x9, x8
        if (ArmCondition.NE) goto B6;
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    protected override void OnSetupCell(ListViewItem item, int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x19 == 0) goto B7;
        // cmp w11, w10
        if (ArmCondition.LO) goto B7;
        // cmp x9, x8
        if (ArmCondition.NE) goto B7;
        StampCell.Setup(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    protected virtual void OnTabSelectIndexChanged(int pageNo)
    {
        // cmp w8, #5
        CallIndirect(x9);
        CallIndirect(x9);
        TailCall(Sekai.VirtualLiveStampSelector.UpdateEmptyText);
    }

    public override void Open()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        VirtualLiveSelectorBase.Open(/* … */);
        if (x0 == 0) goto B9;
        UIPartsSelector.UpdateSelector(/* … */);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B5:
        if (x0 == 0) goto B9;
        CallIndirect(x9);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    protected virtual void SaveStampViewSetting()
    {
        StampViewLocalSetting.LoadFromStorage(/* … */);
        if (x0 == 0) goto B3;
        if (x0 == 0) goto B3;
        StampLocalSetting.Set(/* … */);
        TailCall(Sekai.StampViewLocalSetting.SaveToStorage);

    B3:
        UnresolvedCall();
    }

    public override void Setup()
    {
        // Generated implementations: 1, 108 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B8;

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
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B6:
        if (x0 == 0) goto B16;
        CallIndirect(x9);

    B8:
        VirtualLiveStampSelector.LoadStampViewSetting(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        UserDataManager.GetStamps(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x21 != 0) goto B15;
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B15:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        VirtualLiveStampSelector.SetupButtons(/* … */);
        VirtualLiveSelectorBase.Setup(/* … */);
        CallIndirect(x9);
        CallIndirect(x9);
        TailCall(Sekai.VirtualLiveStampSelector.UpdateEmptyText);

    B16:
        UnresolvedCall();
    }

    private void SetupButtons()
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;

    B3:
        if (w8 == 0) goto B16;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B17;

    B35:
        if (w9 == 0) goto B38;

    B36:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B20;
        goto B22;

    B8:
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
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B10:
        if (x8 == 0) goto B34;
        // cmp w8, #0x1a
        if (ArmCondition.NE) goto B13;
        // cmp w8, #0
        goto B14;

    B13:

    B14:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B34;
        UIPartsFilterButton.Setup(/* … */);
        if (w8 != 0) goto B4;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B35;

    B17:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B34;
        StampSettingSortDropdown.Setup(/* … */);
        if (w9 != 0) goto B36;

    B38:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B22;

    B20:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B34;
        UIPartsSortOrder.Setup(/* … */);

    B22:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B34;
        UnresolvedCall();
        if (x0 == 0) goto B34;
        CallIndirect(x10);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B34;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B34;
        UnresolvedCall();
        if (x0 == 0) goto B34;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B34;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B34;
        StampListDataService.SetupFavoriteStampTabsName(/* … */);
        if (w8 == 0) goto B32;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B33;

    B31:
        return;

    B32:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B31;

    B33:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        return;

    B34:
        UnresolvedCall();
    }

    private void SortAllStamps(SortOrderBy currentOrderType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        StampListDataService.SortAllStamps(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        TailCall(Sekai.UI.ListView.CreateViewItem);

    B6:
        UnresolvedCall();
    }

    private void ToggleSortBy(StampUtility.StampSortMode sortKey)
    {
        if (x8 == 0) goto B5;
        TailCall(Sekai.VirtualLiveStampSelector.SortAllStamps);

    B5:
        UnresolvedCall();
    }

    protected void UpdateEmptyText()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmn w9, #4
        if (ArmCondition.HI) goto B10;
        // cmp w8, #5
        if (ArmCondition.NE) goto B17;
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        // cmp w8, #1
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        goto B23;

    B10:
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        // cmp w8, #1
        UnityEngine.GameObject.SetActive(/* … */);
        CallIndirect(x9);
        if (w9 != 0) goto B28;
        UnresolvedCall();

    B28:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B25;
        TailJumpIndirect(x3);

    B17:
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        // cmp w8, #1
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:

    B23:
        WordingManager.Get(/* … */);
        if (x19 == 0) goto B25;
        TailJumpIndirect(x3);

    B25:
        UnresolvedCall();
    }

    private void UpdateSortList(StampUtility.StampSortMode value)
    {
        TailJumpIndirect(x2);
    }

    protected virtual string get_MsgEmptyStampFavorite()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    private bool get__isFiltering()
    {
        if (x8 == 0) goto B8;
        // cmp w8, #0x1a
        if (ArmCondition.NE) goto B7;
        // cmp w8, #0
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

}
