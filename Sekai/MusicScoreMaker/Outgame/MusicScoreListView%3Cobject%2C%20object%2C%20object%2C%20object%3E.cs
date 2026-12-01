// Sekai.MusicScoreMaker.Outgame.MusicScoreListView<object, object, object, object>
namespace Sekai.MusicScoreMaker.Outgame;

class MusicScoreListView<object, object, object, object>
{
    public MusicScoreListView()
    {
        TailCall(Sekai.UI.ListView..ctor);
    }

    private Vector3 CalcAnchoredPosition(int dataIndex)
    {
        if (x0 == 0) goto B11;
        _ = UnityEngine.RectOffset.left;
        if (x0 == 0) goto B11;
        _ = UnityEngine.RectOffset.top;
        // cmp w8, w19
        if (ArmCondition.NE) goto B4;
        goto B6;

    B4:
        if (ArmCondition.GE) goto B7;

    B6:
        goto B10;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:

    B10:
        return Result();

    B11:
        UnresolvedCall();
    }

    private void CancelStaggerAnimation()
    {
        TailCall(Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose);
    }

    private void ChangeSelectedCell(int selectDataIndex, bool isImmediate = false)
    {
        if (x9 == 0) goto B2;
        CallIndirect(x10);

    B2:
        if (w19 == 0) goto B4;
        MusicScoreMaker.Outgame.MusicScoreListView<object, object, object, object>.FocusCellImmediate(/* … */);
        return;

    B4:
        MusicScoreMaker.Outgame.MusicScoreListView<object, object, object, object>.FocusCell(/* … */);
        return;
    }

    public UniTask FadeInAsync(float duration = 0.2, CancellationToken ct)
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask FadeOutAsync(float duration = 0.2, CancellationToken ct)
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void FocusCell(int selectedIndex = 0)
    {
        // Generated implementations: 1, 68 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();
        UI.ListView.ResetScrollRectVelocity(/* … */);
        MusicScoreMaker.Outgame.MusicScoreListView<object, object, object, object>.GetResetNeutralViewAllTween(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        MusicScoreMaker.Outgame.MusicScoreListView<object, object, object, object>.GetSelectedCellSnapTargetY(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x8 == 0) goto B10;
        DG.Tweening.ShortcutExtensions46.DOAnchorPosY(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        MusicScoreMaker.Outgame.MusicScoreListView<object, object, object, object>.GetPlayHighlightTween(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        TailCall(DG.Tweening.TweenExtensions.Play<object>);

    B10:
        UnresolvedCall();
    }

    private void FocusCellImmediate(int selectedIndex = 0)
    {
        if (x0 == 0) goto B2;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B2:
        UI.ListView.ResetScrollRectVelocity(/* … */);
        MusicScoreMaker.Outgame.MusicScoreListView<object, object, object, object>.ResetNeutralViewAll(/* … */);
        MusicScoreMaker.Outgame.MusicScoreListView<object, object, object, object>.GetSelectedCellSnapTargetY(/* … */);
        MusicScoreMaker.Outgame.MusicScoreListView<object, object, object, object>.SnapToTargetPosition(/* … */);
        MusicScoreMaker.Outgame.MusicScoreListView<object, object, object, object>.UpdateHighlightView(/* … */);
        MusicScoreMaker.Outgame.MusicScoreListView<object, object, object, object>.UpdateAnchoredPositionOffset(/* … */);
        MusicScoreMaker.Outgame.MusicScoreListView<object, object, object, object>.UpdateCellPositionAll(/* … */);
        return;
    }

    private Vector3 GetAnchoredPositionOffset(int targetIndex)
    {
        // cmp w8, w1
        if (ArmCondition.NE) goto B2;
        return Result();

    B2:
        if (ArmCondition.GE) goto B4;
        return Result();

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        return Result();
    }

    protected override int GetFirstIndex()
    {
        UI.ListView.IsHorizontal(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        UI.ListView.IsVertical(/* … */);
        if (w0 == 0) goto B12;
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B13;
        _ = UnityEngine.RectOffset.top;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B7:
        // cmp w10, w9
        // fcmp s0, #0.0
        if (ArmCondition.MI) goto B10;
        // cmp w8, w9
        if (ArmCondition.NE) goto B7;
        goto B11;

    B10:

    B11:
        // cmp w19, w8
        // cmp w19, #0

    B12:
        return Result();

    B13:
        UnresolvedCall();
    }

    private Tween GetPlayHighlightTween()
    {
        if ((w8 & (1UL << 0)) == 0) goto B22;
        if (w8 == 0) goto B23;

    B2:
        DG.Tweening.DOTween.Sequence(/* … */);
        if (x0 == 0) goto B24;

    B3:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B8:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x23 == 0) goto B25;
        UnresolvedCall();
        if (x0 == 0) goto B26;
        MusicScoreMaker.Outgame.MusicScoreListView<object, object, object, object>.CalcAnchoredPosition(/* … */);
        // cmp w23, w8
        if (ArmCondition.NE) goto B16;
        MusicScoreMaker.Outgame.MusicScoreListCell<object, object, object>.DoChangeHighlightDisplay(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);

    B16:
        // cmp w23, w8
        if (ArmCondition.NE) goto B19;
        if (x0 == 0) goto B27;
        UnityEngine.GameObject.SetActive(/* … */);

    B19:
        MusicScoreMaker.Outgame.MusicScoreListCell<object, object, object>.DoMovePosition(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        goto B4;

    B20:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B21:
        return Result();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B23:
        UnresolvedCall();
        DG.Tweening.DOTween.Sequence(/* … */);
        if (x0 != 0) goto B3;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        goto B28;

    B26:
        UnresolvedCall();
        goto B28;

    B27:
        UnresolvedCall();

    B28:
        goto B38;
        goto B38;
        goto B38;
        goto B38;
        goto B38;
        goto B38;
        goto B38;
        goto B38;
        goto B38;
        goto B38;

    B38:
        // cmp w1, #1
        if (ArmCondition.NE) goto B41;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B21;
        UnresolvedCall();

    B41:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private Tween GetResetNeutralViewAllTween(float duration)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        DG.Tweening.DOTween.Sequence(/* … */);
        if (x0 != 0) goto B6;
        goto B33;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        DG.Tweening.DOTween.Sequence(/* … */);
        if (x0 == 0) goto B33;

    B6:
        if ((w1 & (1UL << 31)) != 0) goto B33;
        // cmp w1, w8
        if (ArmCondition.GE) goto B33;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B40;
        if (x0 == 0) goto B40;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B11:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B32;
        if ((w9 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B15:
        if ((w9 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        if (x24 == 0) goto B25;
        UnresolvedCall();
        if (x0 == 0) goto B36;
        if (x22 != 0) goto B26;
        goto B34;

    B25:
        if (x22 == 0) goto B34;

    B26:
        if ((w1 & (1UL << 31)) != 0) goto B11;
        if (x0 == 0) goto B35;
        // cmp w1, w8
        if (ArmCondition.GE) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B38;
        if (x23 == 0) goto B37;
        MusicScoreMaker.Outgame.MusicScoreListCell<object, object, object>.ResetNeutralView(/* … */);
        MusicScoreMaker.Outgame.MusicScoreListCell<object, object, object>.DoMovePosition(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        goto B11;

    B32:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B33:
        return Result();

    B34:
        UnresolvedCall();
        goto B39;

    B35:
        UnresolvedCall();
        goto B39;

    B36:
        UnresolvedCall();
        goto B39;

    B37:
        UnresolvedCall();
        goto B39;

    B38:
        UnresolvedCall();

    B39:

    B40:
        UnresolvedCall();
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;

    B51:
        // cmp w1, #1
        if (ArmCondition.NE) goto B54;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B33;
        UnresolvedCall();

    B54:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private float GetSelectedCellSnapTargetY()
    {
        if (x0 == 0) goto B27;
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B27;
        _ = UnityEngine.RectOffset.top;
        // fcmp s8, s1
        if (ArmCondition.LE) goto B7;
        if (w8 == 0) goto B16;
        goto B22;

    B7:
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        _ = UnityEngine.RectTransform.rect;
        // fcmp s8, s1
        if (ArmCondition.PL) goto B14;
        if (x8 == 0) goto B27;
        // cmp w9, w8
        if (ArmCondition.NE) goto B18;
        if (x0 == 0) goto B27;
        _ = UnityEngine.RectOffset.bottom;
        goto B19;

    B14:
        // cmn w8, #1
        if (ArmCondition.EQ) goto B22;
        // cmp w8, w9
        goto B22;

    B16:
        if (x0 == 0) goto B27;
        _ = UnityEngine.RectOffset.top;
        goto B22;

    B18:

    B19:
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        _ = UnityEngine.RectTransform.rect;

    B22:
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        _ = UnityEngine.RectTransform.rect;
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        _ = UnityEngine.RectTransform.rect;
        // fcmp s8, s0
        // fcmp s8, #0.0
        return Result();

    B27:
        UnresolvedCall();
    }

    private Tween GetSnapToTargetPositionTween(float targetPosY, float duration)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        if (x8 == 0) goto B5;
        DG.Tweening.ShortcutExtensions46.DOAnchorPosY(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.SetEase<object>);

    B5:
        UnresolvedCall();
    }

    public override void OnBeginDrag(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        InputManager.EnableControledTouchCount(/* … */);
        if (w0 == 0) goto B5;
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        TailCall(Sekai.UI.ListView.OnBeginDrag);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private void OnClickCell(int selectDataIndex)
    {
        if (w8 == 0) goto B2;

    B1:
        return;

    B2:
        // cmp w8, w1
        if (ArmCondition.EQ) goto B1;
        if (x9 == 0) goto B5;
        CallIndirect(x10);

    B5:
        MusicScoreMaker.Outgame.MusicScoreListView<object, object, object, object>.FocusCell(/* … */);
        return;
    }

    protected override void OnCreateCellCallback(ListViewItem listViewItem, int dataIndex)
    {
        if (x0 == 0) goto B11;
        UI.ListView.OnCreateCellCallback(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x23 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B12;
        MusicScoreMaker.Outgame.MusicScoreListCell<object, object, object>.ResetFadeAnimation(/* … */);
        if ((w19 & (1UL << 31)) != 0) goto B10;
        if (x0 == 0) goto B10;
        // cmp w8, w19
        if (ArmCondition.LE) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w8, w19
        CallIndirect(x9);
        if (x0 == 0) goto B11;
        // cmp w8, w19
        UnityEngine.GameObject.SetActive(/* … */);

    B10:
        return;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
    }

    public void OnDestroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B4:
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        if (x8 == 0) goto B14;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B14;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.RemoveListener(/* … */);
        if (x8 == 0) goto B14;
        if (x19 == 0) goto B10;
        // cmp w11, w10
        if (ArmCondition.LO) goto B10;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B11;

    B10:
        return;

    B11:
        if (x0 == 0) goto B14;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x0 == 0) goto B14;
        TailCall(UnityEngine.Events.UnityEventBase.RemoveAllListeners);

    B14:
        UnresolvedCall();
    }

    public override void OnEndDrag(PointerEventData eventData)
    {
        if (x0 == 0) goto B2;
        UI.ListView.OnEndDrag(/* … */);
        return;

    B2:
        UnresolvedCall();
    }

    protected override void OnInstantiateCallback(ListViewItem listViewItem)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        UI.ListView.OnInstantiateCallback(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x21 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B9;
        MusicScoreMaker.Outgame.MusicScoreListCell<object, object, object>.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
    }

    public UniTask PlayCellStaggerFadeInAsync(CancellationToken externalCt)
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void RefreshVisibleCells()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.ListView.RefreshListViewItemAll);

    B2:
        UnresolvedCall();
    }

    private void ResetNeutralViewAll()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B30;
        if ((w1 & (1UL << 31)) != 0) goto B30;
        // cmp w1, w8
        if (ArmCondition.GE) goto B30;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B37;
        if (x0 == 0) goto B37;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B8:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        if ((w9 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B12:
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x23 == 0) goto B22;
        UnresolvedCall();
        if (x0 == 0) goto B32;
        if (x21 != 0) goto B23;
        goto B31;

    B22:
        if (x21 == 0) goto B31;

    B23:
        if ((w1 & (1UL << 31)) != 0) goto B8;
        if (x0 == 0) goto B33;
        // cmp w1, w8
        if (ArmCondition.GE) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B35;
        if (x22 == 0) goto B34;
        MusicScoreMaker.Outgame.MusicScoreListCell<object, object, object>.ResetNeutralView(/* … */);
        MusicScoreMaker.Outgame.MusicScoreListCell<object, object, object>.MovePosition(/* … */);
        goto B8;

    B29:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B30:
        return;

    B31:
        UnresolvedCall();
        goto B36;

    B32:
        UnresolvedCall();
        goto B36;

    B33:
        UnresolvedCall();
        goto B36;

    B34:
        UnresolvedCall();
        goto B36;

    B35:
        UnresolvedCall();

    B36:

    B37:
        UnresolvedCall();
        goto B47;
        goto B47;
        goto B47;
        goto B47;
        goto B47;
        goto B47;
        goto B47;
        goto B47;
        goto B47;
        goto B47;

    B47:
        // cmp w1, #1
        if (ArmCondition.NE) goto B50;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B30;
        UnresolvedCall();

    B50:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void ResetScrollContentPosition()
    {
        if (x0 == 0) goto B6;
        if (x8 == 0) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x19 == 0) goto B6;
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B6:
        UnresolvedCall();
    }

    protected override void SetListViewItemVertical(ListViewItem listViewItem, int dataIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x23 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.transform;
        MusicScoreMaker.Outgame.MusicScoreListView<object, object, object, object>.CalcAnchoredPosition(/* … */);
        if (x22 == 0) goto B13;
        // cmp x9, x8
        if (ArmCondition.NE) goto B13;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x20 == 0) goto B13;
        CallIndirect(x9);
        if (x21 == 0) goto B13;
        TailJumpIndirect(x4);

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
    }

    public void Setup(Action<int> onChangeSelectCell)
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
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x21 == 0) goto B19;
        UnresolvedCall();
        if (x0 == 0) goto B41;
        if (w8 == 0) goto B20;

    B9:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B21;

    B10:
        if (x0 == 0) goto B40;
        System.Object.GetType(/* … */);
        System.String.Format(/* … */);
        if (x8 == 0) goto B31;
        if ((w8 & (1UL << 0)) == 0) goto B32;

    B13:
        if (w8 == 0) goto B33;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        TailCall(CP.LogUtility.LogError);

    B19:
        if (w8 != 0) goto B9;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B10;

    B21:
        if (x20 == 0) goto B40;
        if (x8 == 0) goto B40;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B40;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.RemoveListener(/* … */);
        if (x8 == 0) goto B40;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B40;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x8 == 0) goto B40;
        if (x22 == 0) goto B30;
        // cmp w11, w10
        if (ArmCondition.LO) goto B30;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B35;

    B30:
        return;

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B32:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B33:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B35:
        if (x0 == 0) goto B40;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B40;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x0 == 0) goto B40;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B40;
        TailCall(UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener);

    B40:
        UnresolvedCall();

    B41:
        UnresolvedCall();
    }

    private void SnapToTargetPosition(float targetPosY)
    {
        if (x0 == 0) goto B6;
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B6:
        UnresolvedCall();
    }

    private void UpdateAnchoredPositionOffset()
    {
        if (x0 == 0) goto B13;

    B2:
        // cmp w21, w8
        if (ArmCondition.GE) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w21, w8
        if (ArmCondition.NE) goto B6;
        if (x25 != 0) goto B12;
        goto B13;

    B6:
        // cmp w8, w21
        if (ArmCondition.GE) goto B9;
        if (x25 != 0) goto B12;
        goto B13;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x25 == 0) goto B13;

    B12:
        if (x0 != 0) goto B2;

    B13:
        UnresolvedCall();

    B14:
        return;
    }

    public void UpdateCellBookmarkState(string musicScoreId, bool isBookmarked)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B35;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B8:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B36;
        _ = MusicScoreMaker.Outgame.MusicScoreListCellData.MusicScoreId;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        if (x8 == 0) goto B42;
        goto B15;

    B14:

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 != 0) goto B59;

    B16:
        // cmp w23, #5
        if (ArmCondition.EQ) goto B18;
        if (w23 != 0) goto B35;

    B18:
        if (x0 == 0) goto B41;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B20:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B34;
        if ((w9 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B24:
        if ((w9 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();

    B28:
        if (x23 == 0) goto B39;
        UnresolvedCall();
        if (x0 == 0) goto B40;
        if (x0 == 0) goto B37;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B38;
        _ = MusicScoreMaker.Outgame.MusicScoreListCellData.MusicScoreId;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        CallIndirect(x9);

    B34:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B35:
        return;

    B36:
        UnresolvedCall();
        goto B43;

    B37:
        UnresolvedCall();
        goto B43;

    B38:
        UnresolvedCall();
        goto B43;

    B39:
        UnresolvedCall();
        goto B43;

    B40:
        UnresolvedCall();
        goto B43;

    B41:
        UnresolvedCall();

    B42:
        UnresolvedCall();

    B43:
        goto B61;
        goto B57;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B57;
        goto B57;
        goto B57;
        goto B57;

    B57:
        // cmp w1, #1
        if (ArmCondition.NE) goto B60;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B16;

    B59:
        UnresolvedCall();

    B60:
        UnresolvedCall();
        goto B65;

    B61:
        // cmp w1, #1
        if (ArmCondition.NE) goto B64;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B35;
        UnresolvedCall();

    B64:
        UnresolvedCall();

    B65:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void UpdateCellPositionAll()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B37;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B8:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x23 == 0) goto B18;
        UnresolvedCall();
        if (x0 == 0) goto B31;
        if (w8 != 0) goto B20;
        goto B19;

    B18:
        if (w8 != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        if (x22 == 0) goto B32;
        if ((w8 & (1UL << 31)) != 0) goto B4;
        if (x9 == 0) goto B34;
        // cmp w8, w9
        if (ArmCondition.GE) goto B4;
        _ = UnityEngine.Component.transform;
        if (x21 == 0) goto B35;
        MusicScoreMaker.Outgame.MusicScoreListView<object, object, object, object>.CalcAnchoredPosition(/* … */);
        if (x23 == 0) goto B33;
        // cmp x9, x8
        if (ArmCondition.NE) goto B33;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        goto B4;

    B29:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B30:
        return;

    B31:
        UnresolvedCall();
        goto B36;

    B32:
        UnresolvedCall();
        goto B36;

    B33:
        UnresolvedCall();
        goto B36;

    B34:
        UnresolvedCall();
        goto B36;

    B35:
        UnresolvedCall();

    B36:

    B37:
        UnresolvedCall();
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;

    B49:
        // cmp w1, #1
        if (ArmCondition.NE) goto B52;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B30;
        UnresolvedCall();

    B52:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void UpdateHighlightView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B30;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B5;

    B4:
        MusicScoreMaker.Outgame.MusicScoreListCell<object, object, object>.MovePosition(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
        if ((w9 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B9:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x22 == 0) goto B26;
        UnresolvedCall();
        if (x0 == 0) goto B27;
        MusicScoreMaker.Outgame.MusicScoreListView<object, object, object, object>.CalcAnchoredPosition(/* … */);
        // cmp w22, w8
        if (ArmCondition.NE) goto B20;
        if (x0 == 0) goto B25;
        MusicScoreMaker.Outgame.MusicScoreListCellContentsBase.ChangeVisible(/* … */);
        if (x0 == 0) goto B25;
        MusicScoreMaker.Outgame.MusicScoreListCellContentsBase.ChangeVisible(/* … */);
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.SetActive(/* … */);

    B20:
        // cmp w22, w8
        if (ArmCondition.NE) goto B4;
        if (x0 == 0) goto B28;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B4;

    B23:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B24:
        return;

    B25:
        UnresolvedCall();
        goto B29;

    B26:
        UnresolvedCall();
        goto B29;

    B27:
        UnresolvedCall();
        goto B29;

    B28:
        UnresolvedCall();

    B29:

    B30:
        UnresolvedCall();
        goto B39;
        goto B39;
        goto B39;
        goto B39;
        goto B39;
        goto B39;
        goto B39;
        goto B39;
        goto B39;

    B39:
        // cmp w1, #1
        if (ArmCondition.NE) goto B42;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B24;
        UnresolvedCall();

    B42:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void UpdateListData(IList<TCellData> cellDataList, int selectedIndex = 0, bool isSnap = true)
    {
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B6;
        // cmp w20, #0
        UI.ListView.CreateViewItem(/* … */);
        MusicScoreMaker.Outgame.MusicScoreListView<object, object, object, object>.UpdateAnchoredPositionOffset(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B3;
        MusicScoreMaker.Outgame.MusicScoreListView<object, object, object, object>.FocusCellImmediate(/* … */);

    B3:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailJumpIndirect(x2);

    B6:
        UnresolvedCall();
    }

}
