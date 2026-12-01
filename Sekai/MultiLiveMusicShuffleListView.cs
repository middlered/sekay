// Sekai.MultiLiveMusicShuffleListView
namespace Sekai;

class MultiLiveMusicShuffleListView
{
    public MultiLiveMusicShuffleListView()
    {
        TailCall(Sekai.UI.RepeatListVew..ctor);
    }

    private void CheckChangedCenterCell()
    {
        // Generated implementations: 1, 36 bytes total.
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
        CallIndirect(x9);
        // cmp w0, w8
        if (ArmCondition.EQ) goto B17;
        CP.MathUtility.Wrap(/* … */);
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        if (w8 == 0) goto B18;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B19;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B20;
        if (x0 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B22;

    B9:
        if (w8 == 0) goto B21;
        UnresolvedCall();
        if (x8 == 0) goto B20;
        UnresolvedCall();
        if (x0 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B22;

    B13:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B21;
        UnresolvedCall();
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        CP.LogUtility.LogError(/* … */);

    B17:
        return;

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B19:
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        return;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void CheckSelectedMusic()
    {
        // Generated implementations: 1, 140 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B62;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B62:
        UnresolvedCall();
        CallConstructor<MultiLiveMusicShuffleListView.<>c__DisplayClass23_0>(/* … */);
        if (x20 == 0) goto B46;
        if (x21 != 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B5:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B46;
        if (x9 == 0) goto B57;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B8;

    B57:
        UnresolvedCall();
        goto B58;

    B11:

    B58:
        CallIndirect(x9);

    B13:
        if (x19 == 0) goto B43;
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
        if ((w0 & (1UL << 0)) == 0) goto B32;
        if (x19 == 0) goto B44;
        if (x9 == 0) goto B26;

    B24:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B27;
        if (ArmCondition.NE) goto B24;

    B26:
        UnresolvedCall();
        goto B28;

    B27:

    B28:
        CallIndirect(x8);
        if (x0 == 0) goto B42;
        // cmp w11, w10
        if (ArmCondition.LO) goto B42;
        // cmp x9, x8
        if (ArmCondition.NE) goto B42;
        MultiLiveMusicShuffleListCell.CheckSelectedMusic(/* … */);
        goto B13;

    B32:
        if (x20 == 0) goto B40;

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
        if (x19 != 0) goto B47;
        return;

    B42:
        UnresolvedCall();
        goto B45;

    B43:
        UnresolvedCall();
        goto B45;

    B44:
        UnresolvedCall();

    B45:

    B46:
        UnresolvedCall();

    B47:
        UnresolvedCall();
        goto B59;
        goto B59;
        goto B59;
        goto B59;

    B59:
        // cmp w1, #1
        if (ArmCondition.NE) goto B61;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B33;
        goto B40;

    B61:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void EndHighlightListViewItem()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        MultiLiveMusicShuffleListView.InitHighlightListViewItem(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnityEngine.Object.GetInstanceID(/* … */);
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        DG.Tweening.DOTween.Kill(/* … */);
        UI.ListView.RefreshListViewItemAll(/* … */);
        return;
    }

    protected override void ExecuteSnapEndAction()
    {
        UI.ListView.ExecuteSnapEndAction(/* … */);
        TailCall(Sekai.MultiLiveMusicShuffleListView.CheckSelectedMusic);
    }

    protected override void ExecuteSnapStartAction()
    {
        UI.RepeatListVew.ExecuteSnapStartAction(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B2;
        return;

    B2:
        CallIndirect(x9);
        TailCall(Sekai.MultiLiveMusicShuffleListView.StartHighlightListViewItem);
    }

    public int GetHighlightDataIndex()
    {
        TailJumpIndirect(x2);
    }

    private string GetHighlightListViewItemTweenId()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Object.GetInstanceID(/* … */);
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        return Result();
    }

    private void InitHighlightListViewItem()
    {
        if ((w8 & (1UL << 0)) == 0) goto B14;
        if (w8 == 0) goto B15;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B16;

    B3:
        if (x0 == 0) goto B17;
        MultiLiveMusicShuffleListCell.ChangeNotHighlightedDisplay(/* … */);
        if (x0 == 0) goto B17;
        _ = UnityEngine.Component.transform;
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        // cmp x10, x9
        if (ArmCondition.NE) goto B17;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B17;
        if (x0 == 0) goto B17;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B13;
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);

    B13:
        TailCall(Unresolved);

    B14:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B16:
        return;

    B17:
        UnresolvedCall();
    }

    protected override void Initialize()
    {
        TailCall(Sekai.UI.RepeatListVew.Initialize);
    }

    protected override void OnInstantiateCallback(ListViewItem listViewItem)
    {
        TailCall(Sekai.UI.ListView.OnInstantiateCallback);
    }

    public override void OnValueChangedListView(Vector2 d)
    {
        UI.ListView.OnValueChangedListView(/* … */);
        TailCall(Sekai.MultiLiveMusicShuffleListView.CheckChangedCenterCell);
    }

    public void SkipHighlightTweenListViewItem()
    {
        CallIndirect(x9);
        MultiLiveMusicShuffleListView.StartHighlightListViewItem(/* … */);
        return;
    }

    private IEnumerator SnapSelectedCell(MultiLiveMusicShuffleListCell cell)
    {
        // Generated implementations: 6, 1408 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<MultiLiveMusicShuffleListView.<SnapSelectedCell>d__20>(/* … */);
        if (x21 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    private void StartHighlightListViewItem(int targetDataIndex, bool skipTween, bool init = true)
    {
        // Generated implementations: 3, 148 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B64;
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

    B64:
        UnresolvedCall();
        CallConstructor<MultiLiveMusicShuffleListView.<>c__DisplayClass24_0>(/* … */);
        if (x21 == 0) goto B59;
        UnresolvedCall();
        MultiLiveMusicShuffleListView.InitHighlightListViewItem(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Object.GetInstanceID(/* … */);
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        DG.Tweening.DOTween.Kill(/* … */);
        CallIndirect(x9);
        if (x0 == 0) goto B59;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B13;
        // cmp w12, w10
        if (ArmCondition.HS) goto B23;
        // cmp w12, w10
        if (ArmCondition.LO) goto B24;

    B11:
        // cmp x10, x9
        UnresolvedCall();
        if (w8 != 0) goto B14;
        goto B25;

    B13:
        UnresolvedCall();
        if (w8 == 0) goto B25;

    B14:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B26;

    B15:
        if (x8 == 0) goto B30;
        if ((w8 & (1UL << 0)) == 0) goto B31;

    B17:
        if (w8 == 0) goto B32;

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        CP.LogUtility.LogError(/* … */);
        goto B58;

    B23:
        // cmp x11, x9
        // cmp w12, w10
        if (ArmCondition.HS) goto B11;

    B24:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B25:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B15;

    B26:
        if (x0 == 0) goto B59;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B34;
        // cmp x9, x8
        // cmp x9, x8
        UnresolvedCall();
        if (x8 != 0) goto B35;
        goto B59;

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B31:
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B34:
        UnresolvedCall();
        if (x8 == 0) goto B59;

    B35:
        if (x0 == 0) goto B59;
        _ = UnityEngine.RectTransform.anchoredPosition;
        CallIndirect(x9);
        if (x0 == 0) goto B59;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B62;
        // cmp w12, w10
        if (ArmCondition.HS) goto B50;
        // cmp w12, w10
        if (ArmCondition.LO) goto B63;

    B61:
        // cmp x10, x9
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.EQ) goto B43;
        goto B65;

    B62:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B65;

    B43:
        MultiLiveMusicShuffleListView.UpdateHighlightTween(/* … */);
        if (x0 == 0) goto B59;
        MultiLiveMusicShuffleListCell.ChangeHighlightDisplay(/* … */);
        if (x21 == 0) goto B59;
        if (x0 == 0) goto B59;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B49;
        if (x0 == 0) goto B59;
        UnityEngine.GameObject.SetActive(/* … */);

    B49:
        goto B57;

    B50:
        // cmp x11, x9
        // cmp w12, w10
        if (ArmCondition.HS) goto B61;

    B63:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.EQ) goto B43;

    B65:
        UnresolvedCall();
        CallConstructor<MultiLiveMusicShuffleListView.<>c__DisplayClass24_1>(/* … */);
        if (x25 == 0) goto B59;
        UnresolvedCall();
        if (x8 == 0) goto B59;
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B56;
        UnresolvedCall();

    B56:
        DG.Tweening.DOTween.To(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetId<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetDelay<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);

    B57:
        UnresolvedCall();
        UnresolvedCall();

    B58:
        return;

    B59:
        UnresolvedCall();
    }

    private void UpdateHighlightTween(Vector2 sizeDelta, MultiLiveMusicShuffleListCell targetListViewItem, RectTransform targetListViewItemRect, Vector2 initSizeDelta, Vector2 initAnchoredPos)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B36;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        UI.ListView.IsHorizontal(/* … */);
        if (w0 == 0) goto B19;
        if (x0 == 0) goto B36;
        goto B8;

    B6:
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);

    B7:
        if (x0 == 0) goto B36;

    B8:
        // cmp w22, w8
        if (ArmCondition.GE) goto B35;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;
        goto B13;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B13:
        if (x23 == 0) goto B36;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B36;
        // cmp x9, x8
        if (ArmCondition.NE) goto B36;
        _ = UnityEngine.RectTransform.anchoredPosition;
        _ = UnityEngine.RectTransform.anchoredPosition;
        // fcmp s8, s0
        if (ArmCondition.GT) goto B6;
        _ = UnityEngine.RectTransform.anchoredPosition;
        _ = UnityEngine.RectTransform.anchoredPosition;
        // fcmp s8, s0
        if (ArmCondition.MI) goto B6;
        goto B7;

    B19:
        UI.ListView.IsVertical(/* … */);
        if (w0 == 0) goto B35;
        if (x0 == 0) goto B36;
        goto B24;

    B22:
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);

    B23:
        if (x0 == 0) goto B36;

    B24:
        // cmp w22, w8
        if (ArmCondition.GE) goto B35;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B28;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B23;
        goto B29;

    B28:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B23;

    B29:
        if (x23 == 0) goto B36;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B36;
        // cmp x9, x8
        if (ArmCondition.NE) goto B36;
        _ = UnityEngine.RectTransform.anchoredPosition;
        _ = UnityEngine.RectTransform.anchoredPosition;
        // fcmp s8, s1
        if (ArmCondition.GT) goto B22;
        _ = UnityEngine.RectTransform.anchoredPosition;
        _ = UnityEngine.RectTransform.anchoredPosition;
        // fcmp s8, s1
        if (ArmCondition.MI) goto B22;
        goto B23;

    B35:
        return;

    B36:
        UnresolvedCall();
    }

    public Action<ListViewItem> get_OnChangeCenterCell()
    {
        return Result();
    }

    public void set_OnChangeCenterCell(Action<ListViewItem> value)
    {
        TailCall(Unresolved);
    }

}
