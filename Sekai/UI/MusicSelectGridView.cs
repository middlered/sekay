// Sekai.UI.MusicSelectGridView
namespace Sekai.UI;

class MusicSelectGridView
{
    public MusicSelectGridView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void AddMargin()
    {
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B5;
        _ = UnityEngine.Transform.localPosition;
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Transform.set_localPosition);

    B5:
        UnresolvedCall();
    }

    private List<MusicSelectCellBase.ViewData> CreateCellDataList(IReadOnlyList<MusicViewDataBase> musicDataList)
    {
        // Generated implementations: 1, 64 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B84;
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

    B84:
        if (x21 == 0) goto B9;
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        goto B12;

    B9:

    B10:
        return Result();

    B11:

    B12:
        CallIndirect(x8);

    B13:
        if (x21 == 0) goto B59;
        if (x9 == 0) goto B18;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        goto B20;

    B19:

    B20:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B92;
        if (x21 == 0) goto B60;
        if (x9 == 0) goto B26;

    B24:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B27;
        if (ArmCondition.NE) goto B24;

    B26:
        UnresolvedCall();
        goto B85;

    B27:

    B85:
        CallIndirect(x8);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B98;
        UnresolvedCall();
        if (x23 == 0) goto B91;
        if (x22 == 0) goto B91;
        _ = MusicViewDataBase.MusicId;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B30;
        if (x8 == 0) goto B63;
        UnresolvedCall();
        goto B30;

    B91:
        if (x22 == 0) goto B62;

    B30:
        // cmp w8, w9
        if (x19 == 0) goto B61;
        UnresolvedCall();
        goto B13;

    B92:
        if (x22 == 0) goto B40;

    B33:
        if (x9 == 0) goto B37;

    B35:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B38;
        if (ArmCondition.NE) goto B35;

    B37:
        UnresolvedCall();
        goto B39;

    B38:

    B39:
        CallIndirect(x8);

    B40:
        if (x21 != 0) goto B65;
        // cmp w23, #9
        if (ArmCondition.EQ) goto B95;
        if (w23 != 0) goto B10;

    B95:
        if ((w26 & (1UL << 0)) != 0) goto B47;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B99;
        UnresolvedCall();
        if (x8 == 0) goto B47;
        if (x8 == 0) goto B99;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B99;

    B47:
        if (x19 == 0) goto B99;
        if (ArmCondition.EQ) goto B53;

    B96:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B99;
        UnresolvedCall();
        UnresolvedCall();
        if (ArmCondition.LO) goto B96;

    B53:
        // cmp w8, #0x11
        if (ArmCondition.GT) goto B10;

    B97:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B99;
        UnresolvedCall();
        UnresolvedCall();
        if (ArmCondition.LO) goto B97;
        goto B10;

    B59:
        UnresolvedCall();
        goto B64;

    B60:
        UnresolvedCall();
        goto B64;

    B61:
        UnresolvedCall();
        goto B64;

    B98:
        UnresolvedCall();
        goto B64;

    B99:
        UnresolvedCall();

    B62:
        UnresolvedCall();
        goto B64;

    B63:
        UnresolvedCall();

    B64:

    B65:
        UnresolvedCall();
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;

    B104:
        // cmp w1, #1
        if (ArmCondition.NE) goto B105;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B33;
        goto B40;

    B105:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public UniTask ExecuteShuffleAsync(int targetMusicId, float power = 100000, CancellationToken ct)
    {
        // Async MoveNext: 3304 bytes, 204 blocks, 82 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.ClientConfig.SoloLive.get_ShuffleTimeout x1
        // Async call: Sekai.UI.MusicSelectGridView.GetSelectedItemIndex x1
        // Async call: Sekai.UI.MusicSelectGridView.SelectCell x1
        // Async call: Sekai.UI.UIPartsCommonBalloon.Hide x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x2
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x2
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x2
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Async call: UnityEngine.Time.get_deltaTime x2
        // Async call: UnityEngine.UI.LoopScrollRectBase.ScrollToCell x1
        // Generated implementations: 4, 3436 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private int GetRowFirstIndex()
    {
        UI.MusicSelectGridView.GetSelectedItemIndex(/* … */);
        return Result();
    }

    private int GetSelectedItemIndex()
    {
        // Generated implementations: 1, 52 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return Result();

    B4:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B6;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        // cmn w0, #1
        return Result();

    B6:
        UnresolvedCall();
    }

    private int GetSelectedRow()
    {
        UI.MusicSelectGridView.GetSelectedItemIndex(/* … */);
        return Result();
    }

    private void OnClickListCell(MusicSelectGridCell cell)
    {
        TailCall(Sekai.UI.MusicSelectGridView.SelectCell);
    }

    private void RefillCell()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.UI.LoopScrollRectBase.RefillCells);

    B5:
        UnresolvedCall();
    }

    private void RefreshCell()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.UI.LoopScrollRectBase.RefreshCells);

    B5:
        UnresolvedCall();
    }

    public void RefreshJackets()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.Linq.Enumerable.Distinct<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B41;
        if (x9 == 0) goto B53;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B53:
        UnresolvedCall();
        goto B54;

    B8:

    B54:
        CallIndirect(x9);

    B10:
        if (x20 == 0) goto B37;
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
        if ((w0 & (1UL << 0)) == 0) goto B27;
        if (x20 == 0) goto B38;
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
        if (x0 == 0) goto B39;
        UI.MusicSelectGridCell.LoadJacket(/* … */);
        goto B10;

    B27:
        if (x20 == 0) goto B35;

    B28:
        if (x9 == 0) goto B32;

    B30:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B30;

    B32:
        UnresolvedCall();
        goto B34;

    B33:

    B34:
        CallIndirect(x8);

    B35:
        if (x19 != 0) goto B42;
        return;

    B37:
        UnresolvedCall();
        goto B40;

    B38:
        UnresolvedCall();
        goto B40;

    B39:
        UnresolvedCall();

    B40:

    B41:
        UnresolvedCall();

    B42:
        UnresolvedCall();
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;

    B56:
        // cmp w1, #1
        if (ArmCondition.NE) goto B58;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B28;
        goto B35;

    B58:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void ResetScrollVelocity()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B4;
        return;

    B4:
        UnresolvedCall();
    }

    private void ScrollToTargetRow()
    {
        UI.MusicSelectGridView.GetSelectedItemIndex(/* … */);
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.UI.LoopScrollRectBase.ScrollToCell);

    B2:
        UnresolvedCall();
    }

    private void SelectCell(MusicSelectGridCell gridCell)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B25;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B39;

    B31:
        if ((w9 & (1UL << 0)) != 0) goto B39;

    B9:
        UnresolvedCall();

    B39:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B24;
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B4;
        if (x0 == 0) goto B24;
        UI.UIPartsCommonBalloon.Hide(/* … */);
        goto B4;

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B43:
        if (x20 == 0) goto B25;
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B25;
        if (x1 == 0) goto B49;
        if (x8 == 0) goto B21;

    B48:
        CallIndirect(x9);

    B21:
        return;

    B49:
        if (x8 != 0) goto B48;
        goto B21;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        goto B27;
        goto B27;

    B27:
        // cmp w1, #1
        if (ArmCondition.NE) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B43;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetMusicCustomScoreDataDic(Dictionary<int, MusicSelectMusicCustomScoreData> musicCustomScoreDataDic)
    {
        TailCall(Unresolved);
    }

    public void SetMysekaiSettingBGM()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B21:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B14;
        UI.MusicSelectGridCell.SetMysekaiSettingBGM(/* … */);
        goto B4;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        return;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        goto B17;
        goto B17;

    B17:
        // cmp w1, #1
        if (ArmCondition.NE) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B13;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetUserInteractable(bool isInteractable)
    {
        if (x0 == 0) goto B3;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.CanvasGroup.set_blocksRaycasts);

    B3:
        UnresolvedCall();
    }

    public void Setup(List<MusicViewDataBase> musicDataList, IReadOnlyList<int> checkedMusicIds, MusicDifficulty difficulty, MusicSelect.CellViewMode cellViewMode, Action<bool, int> onCheckCellEvent, bool isOpenTournament = false, Dictionary<int, MusicSelectMusicCustomScoreData> musicCustomScoreDataDic)
    {
        // Generated implementations: 4, 320 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B38;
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

    B38:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x22 != 0) goto B8;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<CP.ObjectPool<object>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B32;
        UnresolvedCall();
        if (x8 == 0) goto B32;
        UnresolvedCall();
        if (x8 == 0) goto B32;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        UI.MusicSelectGridView.CreateCellDataList(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B15;

    B15:
        if (x0 == 0) goto B32;
        UnityEngine.UI.LoopScrollRectBase.RefillCells(/* … */);
        UI.MusicSelectGridView.SetupListView(/* … */);
        if (x20 == 0) goto B20;
        if (w8 == 0) goto B35;
        if (x1 == 0) goto B23;

    B34:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 != 0) goto B27;
        goto B31;

    B20:
        if (x8 != 0) goto B29;
        goto B31;

    B35:
        UnresolvedCall();
        if (x1 != 0) goto B34;

    B23:
        if (w9 != 0) goto B36;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B31;

    B27:
        if (x9 == 0) goto B29;
        goto B30;

    B29:

    B30:
        CallIndirect(x9);

    B31:
        return;

    B32:
        UnresolvedCall();
    }

    private void SetupListData(IReadOnlyList<MusicViewDataBase> musicDataList)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UI.MusicSelectGridView.CreateCellDataList(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B4;

    B4:
        return;
    }

    private void SetupListView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B13;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        // cmp w20, #0
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w20, #1
        if (ArmCondition.LT) goto B12;
        UI.MusicSelectGridView.GetSelectedItemIndex(/* … */);
        if (x0 == 0) goto B13;
        UnityEngine.UI.LoopScrollRectBase.ScrollToCell(/* … */);
        TailCall(Sekai.UI.MusicSelectGridView.AddMargin);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    private void UnityEngine.UI.LoopScrollDataSource.ProvideData(Transform trans, int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.LT) goto B23;
        // fcmp s0, s1
        // fcmp s0, #0.0
        // fcmp s0, s1
        if (x0 == 0) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B24;
        if (x9 == 0) goto B32;

    B32:
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B24;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B19;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B24;
        UnresolvedCall();
        CallIndirect(x9);
        if (x8 == 0) goto B47;
        // cmp w21, w22
        if (x0 != 0) goto B48;
        goto B24;

    B19:
        if (x20 == 0) goto B24;
        UI.MusicSelectGridCell.SetupEmpty(/* … */);

    B23:
        return;

    B47:
        // cmp w21, w22
        if (x0 == 0) goto B24;

    B48:
        // cmp w21, w22
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B40;
        // cmp w21, w22
        if (ArmCondition.EQ) goto B40;
        if (x0 == 0) goto B24;
        UI.UIPartsCommonBalloon.Hide(/* … */);

    B40:
        if (x0 == 0) goto B24;
        UnresolvedCall();
        return;

    B24:
        UnresolvedCall();
    }

    private GameObject UnityEngine.UI.LoopScrollPrefabSource.GetObject(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        CP.ObjectPool<object>.Get(/* … */);
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Component.get_gameObject);

    B5:
        UnresolvedCall();
    }

    private void UnityEngine.UI.LoopScrollPrefabSource.ReturnObject(Transform trans)
    {
        // Generated implementations: 1, 112 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B17;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B17;
        UnresolvedCall();
        if (w9 == 0) goto B20;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;

    B7:
        return;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B9:
        if (x0 == 0) goto B17;
        CP.ObjectPool<object>.Release(/* … */);
        if (x8 == 0) goto B17;
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (w9 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        return;

    B17:
        UnresolvedCall();
    }

    public void UpdateMusicDataList(List<MusicViewDataBase> musicDataList, IReadOnlyList<int> checkedMusicIds, MusicDifficulty difficulty, MusicSelect.CellViewMode cellViewMode, Dictionary<int, MusicSelectMusicCustomScoreData> musicCustomScoreDataDic)
    {
        // Generated implementations: 1, 24 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UI.MusicSelectGridView.CreateCellDataList(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B6;

    B6:
        UI.MusicSelectGridView.SetupListView(/* … */);
        if (x20 == 0) goto B10;
        if (w8 == 0) goto B12;
        if (x21 != 0) goto B16;
        goto B13;

    B10:
        if (x8 != 0) goto B19;
        goto B25;

    B12:
        UnresolvedCall();
        if (x21 != 0) goto B16;

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B25;
        if (x9 == 0) goto B19;
        goto B24;

    B19:

    B24:
        CallIndirect(x9);

    B25:
        return;
    }

    public void UpdateMusicDifficulty(MusicDifficulty difficulty)
    {
        if ((w8 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B37:
        if (x0 == 0) goto B56;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B4;

    B39:
        if (x21 == 0) goto B52;

    B40:
        UI.MusicSelectGridCell.UpdateDifficulty(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        if ((w9 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B41;

    B28:
        if ((w9 & (1UL << 0)) != 0) goto B41;

    B9:
        UnresolvedCall();

    B41:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B39;
        if (x21 == 0) goto B19;
        if (x8 == 0) goto B51;
        if (x8 == 0) goto B46;

    B46:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B40;
        if (x8 == 0) goto B53;
        if (x0 == 0) goto B54;
        UnresolvedCall();
        goto B40;

    B16:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B50:
        return;

    B19:
        UnresolvedCall();
        goto B55;

    B51:
        UnresolvedCall();
        goto B55;

    B52:
        UnresolvedCall();
        goto B55;

    B53:
        UnresolvedCall();
        goto B55;

    B54:
        UnresolvedCall();

    B55:

    B56:
        UnresolvedCall();
        goto B31;
        goto B31;
        goto B31;
        goto B31;
        goto B31;
        goto B31;
        goto B31;
        goto B31;
        goto B31;

    B31:
        // cmp w1, #1
        if (ArmCondition.NE) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B50;
        UnresolvedCall();

    B34:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void UpdateTournamentBadgeActive()
    {
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B36:
        if (x0 == 0) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        if ((w9 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B38;

    B29:
        if ((w9 & (1UL << 0)) != 0) goto B38;

    B9:
        UnresolvedCall();

    B38:
        UnresolvedCall();
        UnresolvedCall();
        if (x9 == 0) goto B20;
        if (x8 == 0) goto B20;
        // cmp w9, #1
        if (ArmCondition.NE) goto B43;
        if (x0 == 0) goto B20;
        _ = MusicViewDataBase.MusicId;
        PreliminaryTournamentUtility.IsSpecifiedMusic(/* … */);
        goto B44;

    B43:

    B44:
        if (x19 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B4;

    B18:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B19:
        return;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        goto B32;
        goto B32;

    B32:
        // cmp w1, #1
        if (ArmCondition.NE) goto B35;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B19;
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public Action<MusicViewDataBase> get_OnSelectCell()
    {
        return Result();
    }

    public int get_SelectedId()
    {
        return Result();
    }

    public bool get_ShowJacket()
    {
        return Result();
    }

    public void set_OnSelectCell(Action<MusicViewDataBase> value)
    {
        TailCall(Unresolved);
    }

    public void set_SelectedId(int value)
    {
        return;
    }

    public void set_ShowJacket(bool value)
    {
        return;
    }

}
