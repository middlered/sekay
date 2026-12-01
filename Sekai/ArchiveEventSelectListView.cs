// Sekai.ArchiveEventSelectListView
namespace Sekai;

class ArchiveEventSelectListView
{
    public ArchiveEventSelectListView()
    {
        TailCall(Sekai.UI.ListView..ctor);
    }

    protected override void CheckData()
    {
        UI.ListView.CheckData(/* … */);
        if (x8 == 0) goto B4;
        if (x20 == 0) goto B4;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x8 == 0) goto B4;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        TailCall(Sekai.UI.ListView.UpdateEnabledScroll);

    B4:
        UnresolvedCall();
    }

    public void Finalize()
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public void FocusCell(ArchiveEventStoryCell cell)
    {
        // Generated implementations: 1, 252 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        _ = UnityEngine.RectTransform.rect;
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        _ = UnityEngine.RectTransform.rect;
        if (x21 == 0) goto B11;
        _ = UnityEngine.Transform.localPosition;
        _ = UnityEngine.RectTransform.rect;
        _ = UnityEngine.RectTransform.rect;
        if (x0 == 0) goto B11;
        UnityEngine.UI.ScrollRect.set_verticalNormalizedPosition(/* … */);
        UnresolvedCall();
        ArchiveEventSelectListView.UpdateNonHighLightedCells(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnStart<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        DG.Tweening.TweenExtensions.Play<object>(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    public ArchiveEventStoryCell FocusCellByStoryId(IStorySelectCellData cellData)
    {
        // Generated implementations: 1, 316 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<ArchiveEventSelectListView.<>c__DisplayClass54_0>(/* … */);
        if (x20 == 0) goto B6;
        UnresolvedCall();
        if (x0 == 0) goto B5;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B5:
        UnresolvedCall();
        UI.ListView.RefreshListViewItemAll(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UI.ListView.OnExcuteAllCell(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    private int GetCenterCellIndex()
    {
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x9 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;

    B11:
        // fcmp s5, s1
        if (ArmCondition.MI) goto B8;
        // cmp w8, w0
        if (ArmCondition.NE) goto B11;

    B7:

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    private float GetPosY(RectTransform tr)
    {
        if (x1 == 0) goto B2;
        _ = UnityEngine.Transform.localPosition;
        _ = UnityEngine.RectTransform.rect;
        return Result();

    B2:
        UnresolvedCall();
    }

    protected override float GetSnapTargetPosY(float checkPosY)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        _ = UnityEngine.RectTransform.anchoredPosition;
        return Result();

    B3:
        UnresolvedCall();
    }

    protected override void Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UI.ListView.Initialize(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;
        // fcmp s0, s1
        if (x0 == 0) goto B8;
        UnityEngine.RectOffset.set_top(/* … */);
        if (x0 == 0) goto B8;
        UnityEngine.RectOffset.set_bottom(/* … */);
        ArchiveEventSelectListView.InitializeFadeMaterial(/* … */);
        TailCall(Sekai.ArchiveEventSelectListView.RegisterListViewEvent);

    B8:
        UnresolvedCall();
    }

    private void InitializeFadeMaterial()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B18;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B18;

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B18;
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B18;
        _ = UnityEngine.RectTransform.rect;
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B18;
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B18;
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x20 == 0) goto B18;
        UnityEngine.Material.SetVector(/* … */);
        if (x0 == 0) goto B18;
        TailCall(UnityEngine.Material.SetVector);

    B18:
        UnresolvedCall();
    }

    private void LockAllCellsButton()
    {
        // Generated implementations: 1, 136 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x20 == 0) goto B7;

    B3:
        if (x19 == 0) goto B10;

    B4:
        TailCall(Sekai.UI.ListView.OnExcuteAllCell);

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x20 != 0) goto B3;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B4;

    B10:
        UnresolvedCall();
    }

    private void ObserveOnChangeCenterCell()
    {
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x10 == 0) goto B11;
        // cmp w9, #1
        if (ArmCondition.LT) goto B7;

    B13:
        // fcmp s5, s1
        if (ArmCondition.MI) goto B8;
        // cmp w9, w8
        if (ArmCondition.NE) goto B13;

    B7:

    B8:
        // cmp w8, w9
        if (ArmCondition.NE) goto B10;
        return;

    B10:
        TailCall(CP.SystemUtility.SafeCallback);

    B11:
        UnresolvedCall();
    }

    public override void OnBeginDrag(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        InputManager.EnableControledTouchCount(/* … */);
        if (w0 == 0) goto B10;
        if (x0 == 0) goto B6;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B6:
        if (x8 == 0) goto B11;
        ArchiveEventSelectListView.FocusCellByStoryId(/* … */);
        UI.ListView.OnBeginDrag(/* … */);
        ArchiveEventSelectListView.ResetCurrentCell(/* … */);
        UI.ListView.RefreshListViewItemAll(/* … */);
        if (x8 == 0) goto B9;
        CallIndirect(x9);

    B9:

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private void OnClickCell(ArchiveEventStoryCell cell)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        InputManager.EnableControledTouchCount(/* … */);
        if (w0 == 0) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        if ((w8 & (1UL << 0)) == 0) goto B7;

    B6:
        return;

    B7:
        ArchiveEventSelectListView.LockAllCellsButton(/* … */);
        ArchiveEventSelectListView.ResetCurrentCell(/* … */);
        UI.ListView.RefreshListViewItemAll(/* … */);
        ArchiveEventSelectListView.LockAllCellsButton(/* … */);
        UnresolvedCall();
        ArchiveEventSelectListView.FocusCell(/* … */);
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);

    B8:
        UnresolvedCall();
    }

    private void OnCreateAction(ListViewItem item, int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B26:
        if (x1 == 0) goto B4;
        // cmp w12, w11
        if (ArmCondition.HS) goto B5;

    B4:
        goto B27;

    B5:
        // cmp x10, x9

    B27:
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B30;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B31;
        goto B18;

    B30:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B18;

    B31:
        if (x21 == 0) goto B20;
        if (x20 == 0) goto B23;
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        CallIndirect(x8);
        if (w0 == 0) goto B20;

    B32:
        ArchiveEventSelectListView.ResetCurrentCell(/* … */);

    B18:
        UnresolvedCall();
        return;

    B19:
        CallIndirect(x8);
        if (w0 != 0) goto B32;

    B20:
        if (x20 == 0) goto B23;
        ArchiveEventStoryCell.UnFocusCell(/* … */);
        ArchiveEventStoryCell.set_EnableButton(/* … */);
        return;

    B23:
        UnresolvedCall();
    }

    private void OnInstantiateAction(ListViewItem item)
    {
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

    private void OnSnapEndAction()
    {
        ArchiveEventSelectListView.FocusCell(/* … */);
        TailCall(CP.SystemUtility.SafeCallback);
    }

    private void OnSnapStartAction()
    {
        // Generated implementations: 1, 204 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<ArchiveEventSelectListView.<>c__DisplayClass44_0>(/* … */);
        if (x20 == 0) goto B4;
        UnresolvedCall();
        ArchiveEventSelectListView.LockAllCellsButton(/* … */);
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UI.ListView.OnExcuteAllCell(/* … */);
        TailCall(Sekai.ArchiveEventSelectListView.LockAllCellsButton);

    B4:
        UnresolvedCall();
    }

    public override void OnValueChangedListView(Vector2 d)
    {
        UI.ListView.OnValueChangedListView(/* … */);
        TailCall(Sekai.ArchiveEventSelectListView.ObserveOnChangeCenterCell);
    }

    public void RegisterListViewEvent()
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
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Unresolved);
    }

    private void ResetCurrentCell()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B7:
        if (x0 == 0) goto B10;
        ArchiveEventStoryCell.set_EnableButton(/* … */);
        if (x0 == 0) goto B10;
        ArchiveEventStoryCell.UnFocusCell(/* … */);
        TailCall(Unresolved);

    B10:
        UnresolvedCall();
    }

    public void RestartListViewByLastSelectedCell(List<IStorySelectCellData> viewDatas, List<int> hasCheckedList)
    {
        // Generated implementations: 1, 560 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<ArchiveEventSelectListView.<>c__DisplayClass38_0>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UI.ListView.RefreshListViewItemAll(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UI.ListView.OnExcuteAllCell(/* … */);
        TailCall(Sekai.ArchiveEventSelectListView.FocusCell);

    B4:
        UnresolvedCall();
    }

    public void SetScrollEnable(bool enable)
    {
        if (w1 == 0) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.UI.ListView.OnExcuteAllCell);

    B7:
        TailCall(Sekai.ArchiveEventSelectListView.LockAllCellsButton);
    }

    private void UnLockCellsButton()
    {
        // Generated implementations: 1, 232 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.UI.ListView.OnExcuteAllCell);
    }

    public void UpdateAllItem()
    {
        UI.ListView.RefreshListViewItemAll(/* … */);
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x10 == 0) goto B9;
        // cmp w9, #1
        if (ArmCondition.LT) goto B7;

    B11:
        // fcmp s5, s1
        if (ArmCondition.MI) goto B8;
        // cmp w9, w8
        if (ArmCondition.NE) goto B11;

    B7:

    B8:
        TailCall(Sekai.ArchiveEventSelectListView.OnSnapStartAction);

    B9:
        UnresolvedCall();
    }

    public Sequence UpdateNonHighLightedCells()
    {
        // Generated implementations: 2, 108 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        DG.Tweening.DOTween.Sequence(/* … */);
        if (x8 != 0) goto B6;
        goto B33;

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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        DG.Tweening.DOTween.Sequence(/* … */);
        if (x8 == 0) goto B33;

    B6:
        goto B9;

    B7:
        DG.Tweening.DOTween.To(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);

    B8:
        if (x8 == 0) goto B33;

    B9:
        // cmp w21, w8
        if (ArmCondition.GE) goto B32;
        UnresolvedCall();
        CallConstructor<ArchiveEventSelectListView.<>c__DisplayClass51_0>(/* … */);
        if (x0 == 0) goto B33;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B33;
        UnresolvedCall();
        if (x0 == 0) goto B33;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B33;
        _ = UnityEngine.Component.gameObject;
        if (w8 == 0) goto B17;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;
        goto B18;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B18:
        if (x0 == 0) goto B33;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B22;
        // cmp x9, x8
        // cmp x9, x8
        UnresolvedCall();
        if (x8 != 0) goto B23;
        goto B33;

    B22:
        UnresolvedCall();
        if (x8 == 0) goto B33;

    B23:
        if (x9 == 0) goto B33;
        // fcmp s0, s1
        if (ArmCondition.LE) goto B27;
        if (x0 != 0) goto B29;
        goto B33;

    B27:
        // fcmp s0, s1
        if (ArmCondition.PL) goto B8;
        if (x0 == 0) goto B33;

    B29:
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B33;
        _ = UnityEngine.RectTransform.anchoredPosition;
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();
        goto B7;

    B32:
        return Result();

    B33:
        UnresolvedCall();
    }

    public int get_CenterCellIndex()
    {
        return Result();
    }

    public ArchiveEventStoryCell get_CurrentSelectedCell()
    {
        return Result();
    }

    public bool get_IsBusy()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        return Result();

    B5:
        return Result();
    }

    public bool get_IsFocusing()
    {
        return Result();
    }

    public bool get_IsSnapping()
    {
        return Result();
    }

    private void set_CenterCellIndex(int value)
    {
        return;
    }

    public void set_CurrentSelectedCell(ArchiveEventStoryCell value)
    {
        TailCall(Unresolved);
    }

    private void set_IsFocusing(bool value)
    {
        return;
    }

    private void set_IsSnapping(bool value)
    {
        return;
    }

}
