// Sekai.ScreenLayerArchiveEventSelect
namespace Sekai;

class ScreenLayerArchiveEventSelect
{
    public ScreenLayerArchiveEventSelect()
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<EventStoryArchiveFilterData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.MonoBehaviour>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    private void ChangeBackground(string bundleName, string fileName, Action onFinished)
    {
        // Generated implementations: 1, 52 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B7;
        TailCall(Sekai.ScreenManager.ShowBackground);

    B7:
        UnresolvedCall();
    }

    private void ChangeControllEnable(bool isEnable)
    {
        if (x0 == 0) goto B5;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        if (x0 == 0) goto B5;
        UnitLogoTabSubWindowDialog.ChangeControlEnable(/* … */);
        if (x0 == 0) goto B5;
        UIPartsSortOrder.SetIntractable(/* … */);
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.UI.Selectable.set_interactable);

    B5:
        UnresolvedCall();
    }

    private UniTask CheckIfNeedShowCompleteReadRewardDialog(UserResource[] rewards)
    {
        // Async MoveNext: 1256 bytes, 66 blocks, 27 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: ImprovedLinq.Any<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.UIUtility.ShowRewardDialog x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 1292 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void CreateCellDataList(ScreenLayerArchiveEventSelect.SetupFilterMode mode = (ScreenLayerArchiveEventSelect.SetupFilterMode)0)
    {
        // Generated implementations: 1, 180 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayerArchiveEventSelect.CreateEventCellListData(/* … */);
        ScreenLayerArchiveEventSelect.CreateUnitCellListData(/* … */);
        ScreenLayerArchiveEventSelect.CreateFilteredAndSortedCellDataList(/* … */);
        if (x8 == 0) goto B53;
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B5:
        if (x8 == 0) goto B53;
        if (x8 == 0) goto B53;
        UnresolvedCall();
        goto B11;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B9:
        if (x1 == 0) goto B11;
        ScreenLayerArchiveEventSelect.SetLastSelectedCellData(/* … */);

    B11:
        if (w20 == 0) goto B25;
        if (w9 == 0) goto B56;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B16;
        goto B19;

    B56:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B19;

    B16:
        if (x8 == 0) goto B53;
        if (x8 == 0) goto B19;
        CallIndirect(x9);

    B19:
        // cmp w20, #2
        if (ArmCondition.EQ) goto B23;
        // cmp w20, #1
        if (ArmCondition.NE) goto B25;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B25;
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        goto B25;

    B23:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B53;
        UI.ListView.SetContentFirstIndex(/* … */);

    B25:
        if (x8 == 0) goto B53;
        UnresolvedCall();
        if (x8 == 0) goto B53;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B53;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B53;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B53;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B53;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B53;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B53;
        UnresolvedCall();
        if (x8 == 0) goto B53;
        if (x0 == 0) goto B53;
        UI.ListView.CreateViewItem(/* … */);
        if (x1 == 0) goto B37;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);
        UnresolvedCall();

    B37:
        if (w20 == 0) goto B46;
        if (x0 == 0) goto B53;
        ArchiveEventSelectListView.FocusCellByStoryId(/* … */);
        if (w8 == 0) goto B50;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B51;

    B41:
        if (x8 == 0) goto B53;
        UnresolvedCall();
        if (x20 == 0) goto B53;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B45;
        UnresolvedCall();

    B45:
        goto B49;

    B46:
        if ((w8 & (1UL << 0)) != 0) goto B48;
        UnresolvedCall();

    B48:

    B49:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        goto B52;

    B50:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B41;

    B51:
        ScreenLayerArchiveEventSelect.CreateCellDataList(/* … */);

    B52:
        return;

    B53:
        UnresolvedCall();
    }

    private UniTask<ArchiveEventStoryDetailDialog.ViewData> CreateDetailDialogViewData()
    {
        // Async MoveNext: 1400 bytes, 71 blocks, 26 conditional branches.
        // Async call: Sekai.ArchiveEventStoryDetailDialog.ViewData..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType> x1
        // Generated implementations: 3, 1676 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void CreateEventCellListData()
    {
        // Generated implementations: 4, 1096 bytes total.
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
        if (x21 == 0) goto B23;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        MasterDataManager.GetFinishedAndCurrentMasterEvents(/* … */);
        if (w8 == 0) goto B11;
        if (x21 != 0) goto B15;
        goto B12;

    B11:
        UnresolvedCall();
        if (x21 != 0) goto B15;

    B12:
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B15:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x21 != 0) goto B21;
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B21:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B23;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange);

    B23:
        UnresolvedCall();
    }

    private void CreateFilteredAndSortedCellDataList()
    {
        // Generated implementations: 8, 608 bytes total.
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
        ScreenLayerArchiveEventSelect.GetFilteredEventCellDataList(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B45;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        if (x8 == 0) goto B45;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B13;
        if (w8 != 0) goto B16;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B17;
        if (x23 != 0) goto B21;
        goto B18;

    B13:
        if (w8 == 0) goto B25;
        if (x23 != 0) goto B29;
        goto B26;

    B16:
        return;

    B17:
        UnresolvedCall();
        if (x23 != 0) goto B21;

    B18:
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B21:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B45;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if (w8 == 0) goto B33;
        if (x21 != 0) goto B37;
        goto B34;

    B25:
        UnresolvedCall();
        if (x23 != 0) goto B29;

    B26:
        if (w9 != 0) goto B28;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B29:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B45;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B48;
        if (x1 == 0) goto B40;

    B47:
        System.Linq.Enumerable.ThenByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x20 != 0) goto B44;
        goto B45;

    B33:
        UnresolvedCall();
        if (x21 != 0) goto B37;

    B34:
        if (w9 != 0) goto B36;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B37:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B45;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange);

    B48:
        UnresolvedCall();
        if (x1 != 0) goto B47;

    B40:
        if (w9 != 0) goto B49;
        UnresolvedCall();

    B49:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.ThenByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B45;

    B44:
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange);

    B45:
        UnresolvedCall();
    }

    private void CreateUnitCellListData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B9;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        StoryViewUtility.GetUnitStorySelectCellDataList(/* … */);
        if (x19 == 0) goto B9;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange);

    B9:
        UnresolvedCall();
    }

    private List<MasterEvent> GetCharaFilteredMasterEvents()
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x19 == 0) goto B21;

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B22;
        if ((w9 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B39:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B24;
        AbstractStorySelectCellData.IsAppearCharacters(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        UnresolvedCall();
        goto B5;

    B14:
        if ((w9 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B40:
        if ((w9 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B24;
        AbstractStorySelectCellData.IsAppearCharacters(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B25;

    B21:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B14;

    B22:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B23:
        return Result();

    B24:
        UnresolvedCall();
        goto B26;

    B25:
        UnresolvedCall();

    B26:

    B27:
        UnresolvedCall();
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;

    B41:
        // cmp w1, #1
        if (ArmCondition.NE) goto B44;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B23;
        UnresolvedCall();

    B44:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private List<EventStorySelectCellData> GetFilteredEventCellDataList()
    {
        // Generated implementations: 1, 136 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B1;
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

    B1:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B11;
        if (x8 == 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B4:
        if (w8 == 0) goto B14;

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        CP.LogUtility.LogError(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B11:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B14:
        UnresolvedCall();
        goto B5;
    }

    private void Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayerArchiveEventSelect.InitializeUnitLogoTabView(/* … */);
        if (x0 == 0) goto B6;
        StorySelectInfoView.Initialize(/* … */);
        if (x8 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B6;
        UIPartsSortOrder.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B6:
        UnresolvedCall();
    }

    private void InitializeUnitLogoTabView()
    {
        // Generated implementations: 4, 696 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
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

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x8 == 0) goto B10;
        if (w8 == 0) goto B43;

    B8:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B55;
        goto B51;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (w8 == 0) goto B15;
        if (x21 != 0) goto B19;
        goto B16;

    B15:
        UnresolvedCall();
        if (x21 != 0) goto B19;

    B16:
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B19:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B22;
        if (x21 != 0) goto B26;
        goto B23;

    B22:
        UnresolvedCall();
        if (x21 != 0) goto B26;

    B23:
        if (w9 != 0) goto B25;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B26:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B54;
        if (x21 != 0) goto B33;
        goto B30;

    B54:
        UnresolvedCall();
        if (x21 != 0) goto B33;

    B30:
        if (w9 != 0) goto B32;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B33:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B36;
        if (x21 != 0) goto B40;
        goto B37;

    B36:
        UnresolvedCall();
        if (x21 != 0) goto B40;

    B37:
        if (w9 != 0) goto B39;
        UnresolvedCall();

    B39:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B40:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Cast<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B51;
        if (w9 == 0) goto B52;
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B43:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B51;

    B55:
        ScreenManager.InstantiateDialog<object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B51;
        _ = UnityEngine.Component.transform;
        if (x20 == 0) goto B51;
        if (x0 == 0) goto B48;
        // cmp x9, x8
        goto B49;

    B48:

    B49:
        UnitLogoTabSubWindowDialog.Setup(/* … */);
        if (x0 == 0) goto B51;
        TailJumpIndirect(x2);

    B51:
        UnresolvedCall();

    B52:
        UnresolvedCall();
    }

    private bool IsActivateFilterType(IStorySelectCellData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B14;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B11;
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;
        if (x19 == 0) goto B14;
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        TailJumpIndirect(x2);

    B11:
        TailCall(Sekai.ScreenLayerArchiveEventSelect.IsBookmarkedStory);

    B12:
        return Result();

    B13:
        TailJumpIndirect(x2);

    B14:
        UnresolvedCall();
    }

    private bool IsActivateStoryReadStatusFilterType(IStorySelectCellData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B55;
        // cmp w8, #1
        if (ArmCondition.NE) goto B31;
        if (x19 == 0) goto B55;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        goto B11;

    B10:

    B11:
        CallIndirect(x8);
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B17;

    B16:

    B17:
        CallIndirect(x8);
        if (x9 == 0) goto B21;

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B19;

    B21:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B58;
        goto B55;

    B23:
        CallIndirect(x8);
        if (x0 == 0) goto B55;

    B58:
        if (x9 == 0) goto B59;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B29;
        if (ArmCondition.NE) goto B26;

    B59:
        UnresolvedCall();
        goto B60;

    B29:

    B60:
        CallIndirect(x9);
        ScreenLayerArchiveEventSelect.IsUnReadStory(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B32;

    B31:
        return Result();

    B32:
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
        if (x9 == 0) goto B42;

    B40:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B43;
        if (ArmCondition.NE) goto B40;

    B42:
        UnresolvedCall();
        goto B44;

    B43:

    B44:
        CallIndirect(x8);
        if (x9 == 0) goto B48;

    B46:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B54;
        if (ArmCondition.NE) goto B46;

    B48:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B55;

    B61:
        if (x9 == 0) goto B62;

    B51:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B56;
        if (ArmCondition.NE) goto B51;

    B62:
        UnresolvedCall();
        goto B63;

    B54:
        CallIndirect(x8);
        if (x0 != 0) goto B61;

    B55:
        UnresolvedCall();

    B56:

    B63:
        CallIndirect(x9);
        TailCall(Sekai.ScreenLayerArchiveEventSelect.IsSkipOrFastStory);
    }

    private bool IsActivateVirtualLiveJoinedFilter(IStorySelectCellData viewData, StoryType storyType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        if (x20 == 0) goto B13;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        goto B12;

    B10:
        return Result();

    B11:

    B12:
        CallIndirect(x8);
        ScreenLayerArchiveEventSelect.IsAlreadyJoinedVirtualLive(/* … */);
        return Result();

    B13:
        UnresolvedCall();
    }

    private bool IsAlreadyJoinedVirtualLive(int storyId, StoryType storyType)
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
        if (w20 == 0) goto B33;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        MasterDataManager.GetMasterEventStory(/* … */);
        if (x0 == 0) goto B36;
        if (w20 == 0) goto B36;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        MasterDataManager.GetMasterEvent(/* … */);
        if (x0 == 0) goto B17;
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B33;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x20 == 0) goto B27;
        UserDataManager.GetVirtualLiveReward(/* … */);
        if (x0 == 0) goto B36;
        return Result();

    B33:
        return Result();

    B17:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B22;
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B24;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B23:
        if (w8 == 0) goto B20;

    B24:
        if ((w8 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        CP.LogUtility.LogError(/* … */);

    B36:
        return Result();

    B27:
        UnresolvedCall();
    }

    private bool IsAppliedFilter()
    {
        if (x8 == 0) goto B9;
        if (w9 == 0) goto B3;
        return Result();

    B3:
        if (w9 == 0) goto B5;
        return Result();

    B5:
        if (w8 == 0) goto B7;
        return Result();

    B7:
        if (x8 == 0) goto B9;
        // cmp w8, #0
        return Result();

    B9:
        UnresolvedCall();
    }

    private bool IsBookmarkedStory(IStorySelectCellData viewData)
    {
        // Generated implementations: 1, 660 bytes total.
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
        if (x19 == 0) goto B40;
        UnresolvedCall();
        if (x21 == 0) goto B40;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 != 0) goto B11;
        goto B40;

    B10:
        CallIndirect(x8);
        if (x21 == 0) goto B40;

    B11:
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B42;
        goto B40;

    B17:
        CallIndirect(x8);
        if (x0 == 0) goto B40;

    B42:
        if (x9 == 0) goto B43;

    B20:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B44;
        if (ArmCondition.NE) goto B20;

    B43:
        UnresolvedCall();
        CallIndirect(x9);
        if (w0 == 0) goto B26;

    B23:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B39;
        goto B40;

    B44:
        CallIndirect(x9);
        if (w0 != 0) goto B23;

    B26:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B40;
        if (x9 == 0) goto B31;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        goto B33;

    B32:

    B33:
        CallIndirect(x8);
        System.Enum.ToString(/* … */);
        if (x21 == 0) goto B40;
        MasterDataManager.GetMasterUnitStory(/* … */);
        if (x0 == 0) goto B40;
        if (x8 == 0) goto B40;
        if (w9 == 0) goto B41;
        if (x8 == 0) goto B40;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B40;

    B39:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B40:
        UnresolvedCall();

    B41:
        UnresolvedCall();
    }

    private bool IsFilterChanged()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B24;
        if (x0 == 0) goto B24;
        CharacterFilterDialog.GetCheckedIds(/* … */);
        if (x0 == 0) goto B24;
        // cmp w8, w9
        if (ArmCondition.NE) goto B22;
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        CharacterFilterEventStoryArchiveDialog.GetCurrentSelectFilterType(/* … */);
        // cmp w20, w0
        if (ArmCondition.NE) goto B22;
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        CharacterFilterEventStoryArchiveDialog.GetCurrentSelectEventStoryReadStatusFilterType(/* … */);
        // cmp w20, w0
        if (ArmCondition.NE) goto B22;
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        CharacterFilterEventStoryArchiveDialog.GetCurrentSelectVirtualLiveJoinStatusFilterType(/* … */);
        // cmp w20, w0
        if (ArmCondition.NE) goto B22;
        if (x0 == 0) goto B24;
        CharacterFilterDialog.GetCheckedIds(/* … */);
        if (x0 == 0) goto B24;
        // cmp w8, #1
        if (ArmCondition.LT) goto B23;

    B19:
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        // cmp x21, x8
        if (ArmCondition.LT) goto B19;

    B21:
        return Result();

    B22:
        return Result();

    B23:
        return Result();

    B24:
        UnresolvedCall();
    }

    private bool IsSkipOrFastStory(int storyId, IMasterStory masterStory, StoryType storyType)
    {
        // Generated implementations: 8, 904 bytes total.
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
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B51;
        // cmp w19, #4
        if (ArmCondition.EQ) goto B56;
        if (w19 != 0) goto B20;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B51;
        // cmp w11, w10
        if (ArmCondition.LO) goto B51;
        // cmp x9, x8
        if (ArmCondition.NE) goto B51;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B51;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B51;
        if (x0 == 0) goto B51;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B23;
        if (x20 != 0) goto B58;
        goto B24;

    B56:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B51;
        if (x20 == 0) goto B21;
        // cmp w11, w9
        if (ArmCondition.HS) goto B28;
        // cmp w11, w9
        if (ArmCondition.LO) goto B29;

    B18:
        // cmp x9, x8
        UnresolvedCall();
        if (x8 != 0) goto B30;
        goto B51;

    B20:
        return Result();

    B21:
        UnresolvedCall();
        if (x8 != 0) goto B30;
        goto B51;

    B23:
        UnresolvedCall();
        if (x20 != 0) goto B58;

    B24:
        if (w9 != 0) goto B26;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B58:
        TailCall(System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>);

    B28:
        // cmp x10, x8
        // cmp w11, w9
        if (ArmCondition.HS) goto B18;

    B29:
        UnresolvedCall();
        if (x8 == 0) goto B51;

    B30:
        if (x8 == 0) goto B51;
        if (w9 == 0) goto B52;
        if (x0 == 0) goto B51;
        _ = EventStoryEpisode.StoryType;
        // cmp w0, #5
        if (ArmCondition.NE) goto B43;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B51;
        UserDataManager.GetArchiveEventEpisodeStatuses(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B59;
        UnresolvedCall();

    B59:
        if (x21 != 0) goto B60;
        if (w9 != 0) goto B40;
        UnresolvedCall();

    B40:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B60:
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B65;
        return Result();

    B43:
        if (x8 == 0) goto B51;
        if (w8 != 0) goto B62;
        UnresolvedCall();

    B62:
        if (x21 != 0) goto B63;
        if (w9 != 0) goto B49;
        UnresolvedCall();

    B49:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B63:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B65;
        return Result();

    B65:
        if (x8 == 0) goto B51;
        TailCall(Sekai.StoryViewUtility.HasSkippedPairEpisode);

    B51:
        UnresolvedCall();

    B52:
        UnresolvedCall();
    }

    private bool IsUnReadStory(int storyId, IMasterStory masterStory, StoryType storyType)
    {
        // Generated implementations: 5, 372 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B41;
        if (x19 == 0) goto B41;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        CallIndirect(x8);
        if (w0 == 0) goto B24;

    B9:
        // cmp w20, #4
        if (ArmCondition.NE) goto B32;
        // cmp w11, w10
        if (ArmCondition.LO) goto B41;
        // cmp x9, x8
        if (ArmCondition.NE) goto B41;
        if (x8 == 0) goto B41;
        if (w9 == 0) goto B42;
        if (x0 == 0) goto B41;
        _ = EventStoryEpisode.StoryType;
        // cmp w0, #5
        if (ArmCondition.NE) goto B33;
        if (w8 == 0) goto B57;
        if (x1 == 0) goto B19;

    B55:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B59;

    B56:
        goto B40;

    B23:
        CallIndirect(x8);
        if (w0 != 0) goto B9;

    B24:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        // cmp w11, w10
        if (ArmCondition.LO) goto B41;
        // cmp x9, x8
        if (ArmCondition.NE) goto B41;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        System.Enum.ToString(/* … */);
        if (x20 == 0) goto B41;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B41;
        if (x0 == 0) goto B41;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w9 == 0) goto B48;
        if (x1 != 0) goto B52;
        goto B49;

    B32:
        goto B40;

    B33:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B41;
        MasterDataManager.GetMasterEvent(/* … */);
        TailCall(Sekai.EventUtility.HasUnreadEpisode);

    B48:
        UnresolvedCall();
        if (x1 != 0) goto B52;

    B49:
        if (w10 != 0) goto B51;
        UnresolvedCall();

    B51:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B52:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);

    B40:
        return Result();

    B57:
        UnresolvedCall();
        if (x1 != 0) goto B55;

    B19:
        if (w9 != 0) goto B58;
        UnresolvedCall();

    B58:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B56;

    B59:
        TailCall(Sekai.StoryViewUtility.HasUnreadPairEpisode);

    B41:
        UnresolvedCall();

    B42:
        UnresolvedCall();
    }

    private void LoadCheckedEventStoryIds()
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        if (x8 != 0) goto B4;
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B8;

    B4:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B8;
        TailCall(Unresolved);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void LoadCheckedUnitStoryIds()
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        if (x8 != 0) goto B4;
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B8;

    B4:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B8;
        TailCall(Unresolved);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private UniTask ObtainCompleteReadReward()
    {
        // Async MoveNext: 2892 bytes, 173 blocks, 69 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.CompleteReadExpRewardDialog.ShowCompleteReadExpRewardDialog x1
        // Async call: Sekai.PutUserStoryMissionAPI..ctor x1
        // Async call: Sekai.ScreenLayerArchiveEventSelect.UpdateCompleteReadView x1
        // Async call: Sekai.UserDataManager.GetObtainedStoryMissionCount x2
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 5, 3132 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnBeginDrag()
    {
        TailCall(Sekai.ScreenLayerArchiveEventSelect.ChangeControllEnable);
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        // Async MoveNext: 472 bytes, 21 blocks, 9 conditional branches.
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 2, 484 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void OnChangedCenterCell()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        if ((w8 & (1UL << 0)) == 0) goto B5;
        return;

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B7:
        UnresolvedCall();
    }

    private void OnClickCell(ArchiveEventStoryCell cell)
    {
        TailCall(Sekai.ScreenLayerArchiveEventSelect.SetupBySelectedEventStoryCell);
    }

    private void OnClickDateTimeSortOrderButton(SortOrderBy orderType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        _ = ArchiveEventSelectListView.IsBusy;
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return;

    B5:
        if (x21 == 0) goto B9;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        PersistentDataUtility.Save<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Sekai.ScreenLayerArchiveEventSelect.CreateCellDataList);

    B9:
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
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B14;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        CharacterFilterDialog.Setup(/* … */);
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        CharacterFilterEventStoryArchiveDialog.SetCurrentSelectFilterType(/* … */);
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        CharacterFilterEventStoryArchiveDialog.SetCurrentSelectStoryReadStatusFilterType(/* … */);
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        TailCall(Sekai.CharacterFilterEventStoryArchiveDialog.SetCurrentSelectVirtualLiveJoinedStatusFilterType);

    B14:
        UnresolvedCall();
    }

    private void OnClickFilterDialogOk()
    {
        if (x0 == 0) goto B18;
        CharacterFilterDialog.GetCheckedIds(/* … */);
        ScreenLayerArchiveEventSelect.IsFilterChanged(/* … */);
        if (x0 == 0) goto B18;
        CharacterFilterEventStoryArchiveDialog.GetCurrentSelectFilterType(/* … */);
        if (x22 == 0) goto B18;
        if (x0 == 0) goto B18;
        CharacterFilterEventStoryArchiveDialog.GetCurrentSelectEventStoryReadStatusFilterType(/* … */);
        if (x22 == 0) goto B18;
        if (x0 == 0) goto B18;
        CharacterFilterEventStoryArchiveDialog.GetCurrentSelectVirtualLiveJoinStatusFilterType(/* … */);
        if (x22 == 0) goto B18;
        UnresolvedCall();
        if (x22 == 0) goto B18;
        UnresolvedCall();
        if (x8 == 0) goto B18;
        if (w9 != 0) goto B12;
        if (w9 != 0) goto B12;
        if (w8 == 0) goto B16;

    B12:
        if (x0 == 0) goto B18;

    B13:
        UIPartsFilterButton.set_Filter(/* … */);
        if (w20 == 0) goto B22;
        EventStoryArchiveFilterData.SaveToStorage(/* … */);
        TailCall(Sekai.ScreenLayerArchiveEventSelect.CreateCellDataList);

    B22:
        return;

    B16:
        if (x8 == 0) goto B18;
        // cmp w8, #0
        if (x0 != 0) goto B13;

    B18:
        UnresolvedCall();
    }

    private void OnClickHideUnitTabButton()
    {
        if (x0 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        TailJumpIndirect(x2);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void OnClickInfoButton()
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
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.CompleteReadRewardDetailDialog.Setup);

    B8:
        UnresolvedCall();
    }

    private void OnClickReadButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B9;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B18;

    B8:
        TailCall(Sekai.ArchiveEventSelectListView.SetScrollEnable);

    B9:
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B11:
        if (w8 == 0) goto B21;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        TailCall(CP.LogUtility.LogError);

    B17:
        CallIndirect(x8);
        if (x0 != 0) goto B8;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;
        goto B14;
    }

    private void OnClickStoryDetailButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        _ = ArchiveEventSelectListView.IsBusy;
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return;

    B5:
        if (w8 == 0) goto B19;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B9;
        goto B13;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B13;

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        UnresolvedCall();

    B13:
        if (x0 == 0) goto B15;
        TailCall(Sekai.ArchiveEventStoryDetailDialog.Setup);

    B15:
        UnresolvedCall();
    }

    private void OnCreateCell(ListViewItem item, int index)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B5;
        // cmp w12, w11
        if (ArmCondition.HS) goto B15;

    B5:
        if (w8 == 0) goto B16;

    B6:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B17;

    B7:
        if (x8 == 0) goto B26;
        if ((w8 & (1UL << 0)) == 0) goto B27;

    B9:
        if (w8 == 0) goto B74;

    B72:
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B73;
        UnresolvedCall();

    B73:
        TailCall(CP.LogUtility.LogError);

    B15:
        // cmp x10, x9
        if (w8 != 0) goto B6;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B7;

    B17:
        if (x0 == 0) goto B71;
        // cmp w8, w21
        if (ArmCondition.LE) goto B70;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B71;
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B29;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B76;
        goto B71;

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B27:
        UnresolvedCall();
        if (w8 != 0) goto B72;

    B74:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B29:
        CallIndirect(x8);
        if (x0 == 0) goto B71;

    B76:
        if (x9 == 0) goto B77;

    B32:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B78;
        if (ArmCondition.NE) goto B32;

    B77:
        UnresolvedCall();
        CallIndirect(x9);
        if (w0 == 0) goto B42;

    B35:
        if (x9 == 0) goto B39;

    B37:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B48;
        if (ArmCondition.NE) goto B37;

    B39:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B79;
        goto B71;

    B78:
        CallIndirect(x9);
        if (w0 != 0) goto B35;

    B42:
        if (x8 == 0) goto B71;
        if (x9 == 0) goto B59;

    B45:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B61;
        if (ArmCondition.NE) goto B45;
        goto B59;

    B48:
        CallIndirect(x8);
        if (x0 == 0) goto B71;

    B79:
        if (x9 == 0) goto B80;

    B51:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B81;
        if (ArmCondition.NE) goto B51;

    B80:
        UnresolvedCall();
        CallIndirect(x9);
        // cmp w0, #4
        if (ArmCondition.NE) goto B65;

    B54:
        if (x8 == 0) goto B71;
        if (x9 == 0) goto B59;

    B57:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B61;
        if (ArmCondition.NE) goto B57;

    B59:
        UnresolvedCall();
        CallIndirect(x8);
        if (x22 != 0) goto B62;
        goto B71;

    B61:
        CallIndirect(x8);
        if (x22 == 0) goto B71;

    B62:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (x20 != 0) goto B66;
        goto B71;

    B81:
        CallIndirect(x9);
        // cmp w0, #4
        if (ArmCondition.EQ) goto B54;

    B65:
        if (x20 == 0) goto B71;

    B66:
        ArchiveEventStoryCell.Setup(/* … */);
        if (x0 == 0) goto B71;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B70;
        if (x0 == 0) goto B71;
        UnresolvedCall();

    B70:
        return;

    B71:
        UnresolvedCall();
    }

    private void OnEventDecideCallback(int eventId)
    {
        TailCall(Sekai.EventUtility.CheckEventDownloadAndChangeScreen);
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
    {
        TailCall(Sekai.ScreenLayerArchiveEventSelect.ResisterCheckedArchiveStoryList);
    }

    protected override void OnExited()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B13;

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
        if (x0 == 0) goto B13;

    B6:
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #0x65
        if (ArmCondition.EQ) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        if (x8 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B13;
        UIPartsSortOrder.Setup(/* … */);
        if (x8 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B13;
        TailCall(UnityEngine.Events.UnityEvent.RemoveListener);

    B13:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    private void OnFocusEnd()
    {
        TailCall(Sekai.ScreenLayerArchiveEventSelect.ChangeControllEnable);
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        EventStoryArchiveFilterData.LoadFromStorage(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B24;
        UnresolvedCall();
        ScreenLayerArchiveEventSelect.SetupFilterSettings(/* … */);
        if (x8 == 0) goto B24;
        if (w9 != 0) goto B7;
        if (w9 != 0) goto B7;
        if (w8 == 0) goto B22;

    B7:

    B8:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B24;
        UIPartsFilterButton.Setup(/* … */);
        ScreenLayerArchiveEventSelect.LoadCheckedEventStoryIds(/* … */);
        ScreenLayerArchiveEventSelect.LoadCheckedUnitStoryIds(/* … */);
        if (x1 == 0) goto B12;
        ScreenLayerArchiveEventSelect.SetLastSelectedCellData(/* … */);
        if (x8 == 0) goto B24;
        UnresolvedCall();

    B12:
        ScreenLayerArchiveEventSelect.Initialize(/* … */);
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) != 0) goto B28;

    B14:
        if (x8 != 0) goto B30;

    B28:
        UnresolvedCall();
        if (x0 == 0) goto B17;
        System.Threading.CancellationTokenSource.Cancel(/* … */);

    B17:
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B24;
        _ = System.Threading.CancellationTokenSource.Token;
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
        ScreenLayerArchiveEventSelect.UpdateCompleteReadView(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        return;

    B22:
        if (x8 == 0) goto B24;
        // cmp w8, #0
        goto B8;

    B24:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        return;
    }

    private void OnSelectTab(UnitLogoTabSubWindowDialog.TabCellData tab)
    {
        if (x0 == 0) goto B4;
        _ = ArchiveEventSelectListView.IsBusy;
        if ((w0 & (1UL << 0)) == 0) goto B3;
        return;

    B3:
        UnresolvedCall();
        // cmp x21, x20
        TailCall(Sekai.ScreenLayerArchiveEventSelect.CreateCellDataList);

    B4:
        UnresolvedCall();
    }

    private void OnSnapEnd()
    {
        TailCall(Sekai.ScreenLayerArchiveEventSelect.SetupBySelectedEventStoryCell);
    }

    public override void OnWillExit()
    {
        if (x0 == 0) goto B5;
        ArchiveEventSelectListView.Finalize(/* … */);
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B5:
        UnresolvedCall();
    }

    private IEnumerator OnWillExitCoroutine()
    {
        // Generated implementations: 6, 244 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public void ResetFilteringParameters()
    {
        UnresolvedCall();
        return;
    }

    private void ResisterCheckedArchiveStoryList()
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
        if (x0 == 0) goto B101;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B153;
        if ((w9 & (1UL << 0)) != 0) goto B140;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B140:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B93;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B141;

    B16:

    B141:
        CallIndirect(x8);
        if (x0 == 0) goto B94;
        if (x9 == 0) goto B142;

    B20:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B20;

    B142:
        UnresolvedCall();
        goto B143;

    B23:

    B143:
        CallIndirect(x9);
        // cmp w0, #4
        if (ArmCondition.NE) goto B31;
        if (x8 == 0) goto B95;
        if (x9 == 0) goto B30;

    B28:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B43;
        if (ArmCondition.NE) goto B28;

    B30:
        UnresolvedCall();
        goto B146;

    B31:
        if (x9 == 0) goto B35;

    B33:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B36;
        if (ArmCondition.NE) goto B33;

    B35:
        UnresolvedCall();
        goto B144;

    B36:

    B144:
        CallIndirect(x8);
        if (x0 == 0) goto B96;
        if (x9 == 0) goto B145;

    B40:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B50;
        if (ArmCondition.NE) goto B40;

    B145:
        UnresolvedCall();
        goto B148;

    B43:

    B146:
        CallIndirect(x8);
        if (x0 == 0) goto B97;
        if (x9 == 0) goto B147;

    B47:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B58;
        if (ArmCondition.NE) goto B47;

    B147:
        UnresolvedCall();
        goto B149;

    B50:

    B148:
        CallIndirect(x9);
        if (w0 != 0) goto B4;
        if (x8 == 0) goto B99;
        if (x9 == 0) goto B57;

    B55:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B67;
        if (ArmCondition.NE) goto B55;

    B57:
        UnresolvedCall();
        goto B68;

    B58:

    B149:
        CallIndirect(x9);
        if (x21 == 0) goto B98;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        if (x8 == 0) goto B102;
        if (x9 == 0) goto B66;

    B64:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B76;
        if (ArmCondition.NE) goto B64;

    B66:
        UnresolvedCall();
        goto B150;

    B67:

    B68:
        CallIndirect(x8);
        if (x21 == 0) goto B100;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        if (x8 == 0) goto B106;
        if (x9 == 0) goto B75;

    B73:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B86;
        if (ArmCondition.NE) goto B73;

    B75:
        UnresolvedCall();
        goto B87;

    B76:

    B150:
        CallIndirect(x8);
        if (x0 == 0) goto B103;
        if (x9 == 0) goto B151;

    B80:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B83;
        if (ArmCondition.NE) goto B80;

    B151:
        UnresolvedCall();
        goto B152;

    B83:

    B152:
        CallIndirect(x9);
        if (x21 == 0) goto B104;
        UnresolvedCall();
        goto B89;

    B86:

    B87:
        CallIndirect(x8);
        if (x21 == 0) goto B105;
        UnresolvedCall();

    B89:
        goto B4;

    B153:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if ((w23 & (1UL << 0)) == 0) goto B92;

    B91:
        ApplicationLocalSettings.SaveToStorage(/* … */);

    B92:
        return;

    B93:
        UnresolvedCall();
        goto B114;

    B94:
        UnresolvedCall();
        goto B114;

    B95:
        UnresolvedCall();
        goto B114;

    B96:
        UnresolvedCall();
        goto B114;

    B97:
        UnresolvedCall();
        goto B114;

    B98:
        UnresolvedCall();
        goto B114;

    B99:
        UnresolvedCall();
        goto B114;

    B100:
        UnresolvedCall();
        goto B114;

    B101:
        UnresolvedCall();

    B102:
        UnresolvedCall();
        goto B114;

    B103:
        UnresolvedCall();
        goto B114;

    B104:
        UnresolvedCall();
        goto B114;

    B105:
        UnresolvedCall();
        goto B114;

    B106:
        UnresolvedCall();

    B114:
        goto B134;
        goto B134;
        goto B134;
        goto B134;
        goto B134;
        goto B134;
        goto B134;
        goto B134;
        goto B134;
        goto B134;
        goto B134;
        goto B134;
        goto B134;
        goto B134;
        goto B134;
        goto B134;
        goto B134;
        goto B134;
        goto B134;
        goto B134;
        goto B134;
        goto B134;
        goto B134;
        goto B134;
        goto B134;
        goto B134;

    B134:
        // cmp w1, #1
        if (ArmCondition.NE) goto B163;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 != 0) goto B162;
        if ((w23 & (1UL << 0)) != 0) goto B91;
        goto B92;

    B162:
        UnresolvedCall();

    B163:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SaveApplicationLocalSettings()
    {
        TailCall(Sekai.ApplicationLocalSettings.SaveToStorage);
    }

    private void SetActiveObtainableContent(bool isActive)
    {
        // cmp w1, #0
        TailCall(DG.Tweening.ShortcutExtensions46.DOFade);
    }

    private void SetLastSelectedCellData(ScreenLayerArchiveEventSelect.BootData bootData)
    {
        // Generated implementations: 2, 136 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        if (x21 == 0) goto B10;
        UnresolvedCall();
        if (x8 == 0) goto B9;
        // cmp w9, #1
        if (ArmCondition.LT) goto B6;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B8;

    B6:
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B8:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void SetupBySelectedEventStoryCell()
    {
        // Generated implementations: 4, 856 bytes total.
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
        if (x20 == 0) goto B160;
        UnresolvedCall();
        ScreenLayerArchiveEventSelect.GetCharaFilteredMasterEvents(/* … */);
        if (x21 == 0) goto B160;
        UnitLogoTabSubWindowDialog.SetUnreadBadge(/* … */);
        _ = ScreenLayerArchiveEventSelect.isNoContent;
        if (w0 == 0) goto B15;
        if (x0 == 0) goto B160;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B160;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        if (x0 == 0) goto B160;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B160;
        ScreenManager.ShowBackground(/* … */);
        if (x0 == 0) goto B160;
        _ = UI.UITextureLoader.RawImage;
        if (x0 == 0) goto B160;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B160;
        TailCall(UnityEngine.GameObject.SetActive);

    B15:
        if (x8 == 0) goto B160;
        if (x8 == 0) goto B160;
        UnresolvedCall();
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B160;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B160;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        if (x0 == 0) goto B160;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x23 == 0) goto B160;
        if (x9 == 0) goto B26;

    B24:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B38;
        if (ArmCondition.NE) goto B24;

    B26:
        UnresolvedCall();
        CallIndirect(x8);
        if (x24 != 0) goto B39;
        goto B160;

    B28:
        if (x0 == 0) goto B160;
        _ = UI.UITextureLoader.RawImage;
        if (x0 == 0) goto B160;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B90;
        if ((w8 & (1UL << 0)) == 0) goto B91;

    B32:
        if (w8 == 0) goto B92;

    B33:
        if ((w8 & (1UL << 0)) != 0) goto B35;

    B34:
        UnresolvedCall();

    B35:
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        TailCall(CP.LogUtility.LogError);

    B38:
        CallIndirect(x8);
        if (x24 == 0) goto B160;

    B39:
        if (x9 == 0) goto B43;

    B41:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B44;
        if (ArmCondition.NE) goto B41;

    B43:
        UnresolvedCall();
        goto B45;

    B44:

    B45:
        CallIndirect(x8);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B160;
        UI.UITextureLoader.LoadSync(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B48;
        UnresolvedCall();

    B48:
        if (x23 == 0) goto B160;
        if (x9 == 0) goto B53;

    B51:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B55;
        if (ArmCondition.NE) goto B51;

    B53:
        UnresolvedCall();
        CallIndirect(x8);
        if (x24 != 0) goto B56;
        goto B160;

    B55:
        CallIndirect(x8);
        if (x24 == 0) goto B160;

    B56:
        if (x9 == 0) goto B60;

    B58:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B62;
        if (ArmCondition.NE) goto B58;

    B60:
        UnresolvedCall();
        CallIndirect(x8);
        if (x22 != 0) goto B63;
        goto B160;

    B62:
        CallIndirect(x8);
        if (x22 == 0) goto B160;

    B63:
        OutGameController.PlayMenuBGM(/* … */);
        if (x23 == 0) goto B160;
        if (x9 == 0) goto B68;

    B66:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B70;
        if (ArmCondition.NE) goto B66;

    B68:
        UnresolvedCall();
        CallIndirect(x8);
        if (x24 != 0) goto B71;
        goto B160;

    B70:
        CallIndirect(x8);
        if (x24 == 0) goto B160;

    B71:
        if (x9 == 0) goto B75;

    B73:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B76;
        if (ArmCondition.NE) goto B73;

    B75:
        UnresolvedCall();
        goto B77;

    B76:

    B77:
        CallIndirect(x8);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B160;
        UI.UITextureLoader.Load(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B162;
        UnresolvedCall();

    B162:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x22 == 0) goto B159;
        if (x0 == 0) goto B83;
        System.Threading.CancellationTokenSource.Cancel(/* … */);

    B83:
        if (x23 == 0) goto B160;
        if (x9 == 0) goto B88;

    B86:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B94;
        if (ArmCondition.NE) goto B86;

    B88:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B163;
        goto B160;

    B90:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B32;

    B91:
        UnresolvedCall();
        if (w8 != 0) goto B33;

    B92:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B34;
        goto B35;

    B94:
        CallIndirect(x8);
        if (x0 == 0) goto B160;

    B163:
        if (x9 == 0) goto B164;

    B97:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B165;
        if (ArmCondition.NE) goto B97;

    B164:
        UnresolvedCall();
        CallIndirect(x9);
        if (x22 != 0) goto B102;
        goto B160;

    B165:
        CallIndirect(x9);
        if (x22 == 0) goto B160;

    B102:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B110;
        if (x23 == 0) goto B160;
        if (x9 == 0) goto B108;

    B106:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B117;
        if (ArmCondition.NE) goto B106;

    B108:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B166;
        goto B160;

    B110:
        if (x20 == 0) goto B160;
        if (x9 == 0) goto B115;

    B113:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B124;
        if (ArmCondition.NE) goto B113;

    B115:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B168;
        goto B160;

    B117:
        CallIndirect(x8);
        if (x0 == 0) goto B160;

    B166:
        if (x9 == 0) goto B167;

    B120:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B170;
        if (ArmCondition.NE) goto B120;

    B167:
        UnresolvedCall();
        CallIndirect(x9);
        if (x22 != 0) goto B131;
        goto B160;

    B124:
        CallIndirect(x8);
        if (x0 == 0) goto B160;

    B168:
        if (x9 == 0) goto B169;

    B127:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B142;
        if (ArmCondition.NE) goto B127;

    B169:
        UnresolvedCall();
        goto B171;

    B170:
        CallIndirect(x9);
        if (x22 == 0) goto B160;

    B131:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B139;
        if (x21 == 0) goto B160;
        if (x9 == 0) goto B137;

    B135:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B157;
        if (ArmCondition.NE) goto B135;

    B137:
        UnresolvedCall();
        CallIndirect(x8);
        if (x19 != 0) goto B158;
        goto B160;

    B139:
        if (x19 == 0) goto B160;
        if (x0 != 0) goto B152;
        goto B160;

    B142:

    B171:
        CallIndirect(x9);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B153;
        if ((w8 & (1UL << 0)) == 0) goto B154;

    B145:
        if (w8 == 0) goto B155;

    B146:
        if ((w8 & (1UL << 0)) != 0) goto B148;

    B147:
        UnresolvedCall();

    B148:
        if (w8 != 0) goto B173;
        UnresolvedCall();

    B173:
        CP.LogUtility.LogError(/* … */);
        if (x8 == 0) goto B160;
        if (x0 == 0) goto B160;

    B152:
        StoryFavorite.StoryFavoriteCommentStatisticsView.Hide(/* … */);
        goto B159;

    B153:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B145;

    B154:
        UnresolvedCall();
        if (w8 != 0) goto B146;

    B155:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B147;
        goto B148;

    B157:
        CallIndirect(x8);
        if (x19 == 0) goto B160;

    B158:
        StorySelectInfoView.SetupCommentStatisticsView(/* … */);

    B159:
        return;

    B160:
        UnresolvedCall();
    }

    private void SetupFilterSettings()
    {
        if (x8 == 0) goto B7;
        if (x9 == 0) goto B14;
        if (w10 != 0) goto B5;
        if (w10 != 0) goto B5;
        if (w9 == 0) goto B13;

    B5:
        if (x0 == 0) goto B14;

    B6:
        TailCall(Sekai.UIPartsFilterButton.set_Filter);

    B7:
        if (x8 == 0) goto B14;
        if (w9 != 0) goto B11;
        if (w9 != 0) goto B11;
        if (w8 == 0) goto B14;

    B11:
        if (x0 == 0) goto B14;
        TailCall(Sekai.UIPartsFilterButton.set_Filter);

    B13:
        // cmp w8, #0
        if (x0 != 0) goto B6;

    B14:
        UnresolvedCall();
    }

    private UniTask SetupInfoView()
    {
        // Async MoveNext: 1108 bytes, 58 blocks, 22 conditional branches.
        // Async call: Sekai.ScreenLayerArchiveEventSelect.ChangeBackground x1
        // Async call: Sekai.ScreenLayerArchiveEventSelect.CreateDetailDialogViewData x1
        // Generated implementations: 2, 1120 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask ShowFavoriteStatusesViewAsync(CancellationToken ct)
    {
        // Async MoveNext: 2800 bytes, 159 blocks, 57 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.StoryFavorite.StoryFavoriteCommentStatisticsView.Hide x2
        // Async call: Sekai.StoryFavorite.StoryFavoriteService..ctor x1
        // Async call: Sekai.StoryFavorite.StoryFavoriteService.GetFriendStoryFavoriteStatusesAsync x2
        // Async call: Sekai.StorySelectInfoView.SetupCommentStatisticsView x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item x2
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: System.String.Format x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x2
        // Generated implementations: 3, 3012 bytes total.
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

    private void UpdateCompleteReadView()
    {
        // Generated implementations: 1, 172 bytes total.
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
        StoryViewUtility.GetStartedEventStoryCount(/* … */);
        StoryViewUtility.GetUnitStoryCount(/* … */);
        StoryViewUtility.GetCompleteEventStoryCount(/* … */);
        StoryViewUtility.GetCompleteUnitStoryCount(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B14;
        UI.CustomTextMesh.SetText(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        UserDataManager.GetObtainedStoryMissionCount(/* … */);
        if (x0 == 0) goto B14;
        // cmp w22, #0
        UIPartsBalloon.set_Enable(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x21 == 0) goto B14;
        UIPartsBalloon.set_MessageText(/* … */);
        // cmp w22, #0
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        if (x0 == 0) goto B14;
        // cmp w22, #0
        UI.CustomButton.SetActive(/* … */);
        // cmp w22, #1
        if (ArmCondition.LT) goto B12;
        if (x0 == 0) goto B14;
        UI.CustomButton.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);

    B12:
        if (x0 == 0) goto B14;
        CompleteReadExpLayout.Setup(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    private IEnumerator UpdateFocusCellAtNextFrame()
    {
        // Generated implementations: 6, 444 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private void UpdateListViewCellsStatus()
    {
        if (x8 == 0) goto B4;
        if (x0 == 0) goto B4;
        ArchiveEventSelectListView.RestartListViewByLastSelectedCell(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.ArchiveEventSelectListView.SetScrollEnable);

    B4:
        UnresolvedCall();
    }

    private UniTask WaitShowBackground()
    {
        // Async MoveNext: 1084 bytes, 62 blocks, 25 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.ScreenLayerArchiveEventSelect.ChangeControllEnable x1
        // Async call: Sekai.TutorialUtility.IsUnreadRuleSlideTopic x1
        // Async call: Sekai.TutorialUtility.ShowTutorialSlideByType x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1104 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private bool get_isNoContent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return Result();

    B4:
        if (x8 == 0) goto B8;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        TailCall(UnityEngine.Object.op_Equality);

    B8:
        UnresolvedCall();
    }

}
