// Sekai.Mysekai.MysekaiHousingCompetition.BackNumber.List.BackNumberListView
namespace Sekai.Mysekai.MysekaiHousingCompetition.BackNumber.List;

class BackNumberListView
{
    public BackNumberListView()
    {
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionViewBase..ctor);
    }

    public override void Dispose()
    {
        Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionViewBase.Dispose(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.ListView.Clear);

    B2:
        UnresolvedCall();
    }

    private void OnCreateBackNumberCell(ListViewItem cell, int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        Mysekai.MysekaiHousingCompetition.BackNumber.List.BackNumberListViewData.GetCellViewDataArrayCurrentPage(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w20 & (1UL << 31)) == 0) goto B7;
        goto B12;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w20 & (1UL << 31)) != 0) goto B12;

    B7:
        if ((w0 & (1UL << 0)) != 0) goto B12;
        if (x22 == 0) goto B14;
        if (x19 == 0) goto B12;
        // cmp w8, w20
        if (ArmCondition.LE) goto B12;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B18;

    B12:
        return;

    B18:
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.BackNumber.List.BackNumberListCell.Setup);

    B14:
        UnresolvedCall();
    }

    private void OnFlick(PointerGestureData gestureData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B13;
        _ = PointerGestureData.IsFlickLeft;
        if (w0 == 0) goto B7;
        if (x8 == 0) goto B13;
        Mysekai.MysekaiHousingCompetition.BackNumber.List.BackNumberListView.TryChangePage(/* … */);
        if (w0 != 0) goto B10;
        goto B12;

    B7:
        _ = PointerGestureData.IsFlickRight;
        if (w0 == 0) goto B12;
        if (x8 == 0) goto B13;
        Mysekai.MysekaiHousingCompetition.BackNumber.List.BackNumberListView.TryChangePage(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public override UniTask PlayListInAnimationAsync()
    {
        // Async MoveNext: 1204 bytes, 65 blocks, 26 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Sekai.UI.ListView.OnExcuteAllCell x1
        // Async call: System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 3, 1560 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public override UniTask PlayListOutAnimationAsync()
    {
        // Async MoveNext: 1204 bytes, 65 blocks, 26 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Sekai.UI.ListView.OnExcuteAllCell x1
        // Async call: System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 3, 1560 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public override void Refresh()
    {
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        Mysekai.MysekaiHousingCompetition.BackNumber.List.BackNumberListView.RefreshPageHeader(/* … */);
        if (x0 == 0) goto B6;
        Mysekai.MysekaiHousingCompetition.BackNumber.List.BackNumberListViewData.GetCellViewDataArrayCurrentPage(/* … */);
        if (x0 == 0) goto B6;
        if (x20 == 0) goto B6;
        UI.ListView.CreateViewItem(/* … */);
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.BackNumber.List.BackNumberListView.RefreshPageChange);

    B6:
        UnresolvedCall();
    }

    public void RefreshListView()
    {
        if (x0 == 0) goto B4;
        Mysekai.MysekaiHousingCompetition.BackNumber.List.BackNumberListViewData.GetCellViewDataArrayCurrentPage(/* … */);
        if (x0 == 0) goto B4;
        if (x19 == 0) goto B4;
        TailCall(Sekai.UI.ListView.CreateViewItem);

    B4:
        UnresolvedCall();
    }

    private void RefreshPageChange()
    {
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();

    B28:
        if (x22 == 0) goto B17;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x0 == 0) goto B17;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        if (x20 == 0) goto B17;
        // cmp w0, #1
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x8 == 0) goto B17;
        if (x20 == 0) goto B17;
        // cmp w9, w8
        UI.CustomButton.SetActive(/* … */);
        if (x23 == 0) goto B17;
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();

    B36:
        if (x0 == 0) goto B17;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        if (x19 == 0) goto B17;
        // cmp w8, w0
        TailCall(Sekai.UI.CustomButton.SetActive);

    B17:
        UnresolvedCall();
    }

    private void RefreshPageHeader()
    {
        if (x0 == 0) goto B15;
        Mysekai.MysekaiHousingCompetition.BackNumber.PageHeaderView.Refresh(/* … */);
        if (x8 == 0) goto B15;
        if (w8 != 0) goto B22;
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B15;

    B22:
        if (x0 == 0) goto B15;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.BackNumber.PageHeaderView.SetPositionX);

    B15:
        UnresolvedCall();
    }

    public void Setup(BackNumberListViewData viewData, Action<long> onProfileButtonClicked, Action<SubmitId> onEntryButtonClicked)
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Mysekai.MysekaiHousingCompetition.BackNumber.List.BackNumberListView.SetupBgImage(/* … */);
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        Mysekai.MysekaiHousingCompetition.BackNumber.PageHeaderView.Setup(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B8;
        UnresolvedCall();
        Mysekai.MysekaiHousingCompetition.BackNumber.List.BackNumberListView.SetupPageChange(/* … */);
        TailJumpIndirect(x2);

    B8:
        UnresolvedCall();
    }

    private void SetupBgImage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        Mysekai.MysekaiHousingCompetition.BackNumber.List.BackNumberListViewData.LoadResource<object>(/* … */);
        if (x20 == 0) goto B6;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B6;
        TailJumpIndirect(x2);

    B6:
        UnresolvedCall();
    }

    private void SetupListView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B4;
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    private void SetupPageChange()
    {
        // Generated implementations: 2, 64 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B7;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B7:
        UnresolvedCall();
    }

    private bool TryChangePage(int pageIndex)
    {
        if (x22 == 0) goto B15;
        if ((w1 & (1UL << 31)) != 0) goto B26;
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x0 == 0) goto B15;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        // cmp w0, w20
        if (ArmCondition.LE) goto B26;
        if (x23 == 0) goto B15;
        // cmp w8, w20
        if (ArmCondition.NE) goto B27;

    B26:
        return Result();

    B27:
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        if (x0 == 0) goto B15;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        // cmp w0, w20
        if (ArmCondition.LE) goto B31;

    B31:
        CallIndirect(x9);
        CallIndirect(x9);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return Result();

    B15:
        UnresolvedCall();
    }

    private bool TryNextPage()
    {
        if (x8 == 0) goto B5;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.BackNumber.List.BackNumberListView.TryChangePage);

    B5:
        UnresolvedCall();
    }

    private bool TryPrevPage()
    {
        if (x8 == 0) goto B5;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.BackNumber.List.BackNumberListView.TryChangePage);

    B5:
        UnresolvedCall();
    }

}
