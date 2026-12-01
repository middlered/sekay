// Sekai.MusicSelectListView
namespace Sekai;

class MusicSelectListView
{
    public MusicSelectListView()
    {
        TailCall(Sekai.UI.RepeatListVew..ctor);
    }

    private void Awake()
    {
        return;
    }

    private bool CanBeginDrag()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B11;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;

    B6:
        ScreenManager.CanTapByRootCanvas(/* … */);
        if (w0 == 0) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        InputManager.EnableControledTouchCount(/* … */);
        if (w0 == 0) goto B10;
        // cmp w8, #0

    B10:
        return Result();

    B11:
        UnresolvedCall();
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
        CP.MathUtility.Wrap(/* … */);
        // cmp w0, w8
        if (ArmCondition.NE) goto B5;
        // cmp w8, w20
        if (ArmCondition.EQ) goto B19;
        TailCall(CP.SystemUtility.SafeCallback);

    B5:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B22;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        if (w8 == 0) goto B20;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B21;

    B8:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B22;
        if (x0 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B24;

    B11:
        if (w8 == 0) goto B23;
        UnresolvedCall();
        if (x8 == 0) goto B22;
        UnresolvedCall();
        if (x0 == 0) goto B15;
        UnresolvedCall();
        if (x0 == 0) goto B24;

    B15:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B23;
        UnresolvedCall();
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        CP.LogUtility.LogError(/* … */);

    B19:
        return;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B8;

    B21:
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        return;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void EndHighlightListViewItem()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        MusicSelectListView.InitHighlightListViewItem(/* … */);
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

    public override UniTask ExecuteShuffleAsync(float power = 100000, CancellationToken ct)
    {
        // Async MoveNext: 1712 bytes, 132 blocks, 46 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x4
        // Async call: Sekai.UI.ListView.IsHorizontal x1
        // Async call: Sekai.UI.ListView.IsVertical x1
        // Async call: Sekai.UI.ListView.StartSnap x2
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x4
        // Generated implementations: 5, 7024 bytes total.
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

    Cysharp_Threading_Tasks_UniTask_o Sekai_MusicSelectListView__ExecuteShuffleAsync___Il2CppFullySharedGenericType_ (Sekai_MusicSelectListView_o* __this, Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o listViewItem, float power, System_Threading_CancellationToken_o ct, const MethodInfo_45CF118* method) // Native signature
    {
        if (x8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #0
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
        // cmp x9, x8
        if (ArmCondition.NE) goto B4;
        return Result();

    B4:
        UnresolvedCall();
    }

    protected override void ExecuteSnapEndAction()
    {
        UI.ListView.ExecuteSnapEndAction(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        UI.ListView.RefreshListViewItemAll(/* … */);

    B2:
        return;
    }

    protected override void ExecuteSnapStartAction()
    {
        UI.RepeatListVew.ExecuteSnapStartAction(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B2;
        return;

    B2:
        // cmp w8, #2
        if (ArmCondition.NE) goto B4;
        TailCall(Sekai.MusicSelectListView.StartHighlightListViewItem);

    B4:
        CallIndirect(x9);
        TailCall(Sekai.MusicSelectListView.StartHighlightListViewItem);
    }

    public int GetHighlightDataIndex()
    {
        // cmp w8, #2
        if (ArmCondition.NE) goto B2;
        return Result();

    B2:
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
        if ((w8 & (1UL << 0)) == 0) goto B17;
        if (w8 == 0) goto B18;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B19;

    B21:
        if (x20 == 0) goto B20;
        if (x0 == 0) goto B20;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B20;
        CallIndirect(x9);
        if (x0 == 0) goto B20;
        CallIndirect(x9);
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.transform;
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        // cmp x10, x9
        if (ArmCondition.NE) goto B20;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B20;
        if (x0 == 0) goto B20;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B16;
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);

    B16:
        TailCall(Unresolved);

    B17:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B21;

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    protected override void Initialize()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        UI.RepeatListVew.Initialize(/* … */);
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B23;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UI.RepeatListVew.Initialize(/* … */);
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B23;

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B23;
        if (x8 == 0) goto B23;
        if (x8 == 0) goto B23;
        _ = UnityEngine.RectTransform.rect;
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B23;
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B23;
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x20 == 0) goto B23;
        UnityEngine.Material.SetVector(/* … */);
        if (x0 == 0) goto B23;
        UnityEngine.Material.SetVector(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B23;
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        if (x0 == 0) goto B23;
        UnityEngine.Material.SetVector(/* … */);
        if (x0 == 0) goto B23;
        TailCall(UnityEngine.Material.SetVector);

    B23:
        UnresolvedCall();
    }

    public override void OnBeginDrag(PointerEventData eventData)
    {
        MusicSelectListView.CanBeginDrag(/* … */);
        if (w0 == 0) goto B2;
        UI.ListView.OnBeginDrag(/* … */);
        TailCall(Sekai.MusicSelectListView.EndHighlightListViewItem);

    B2:
        return;
    }

    private void OnClickSelectedCell(MusicSelectListCell cell)
    {
        if (w8 == 0) goto B7;
        return;

    B7:
        MusicSelectListView.EndHighlightListViewItem(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);
    }

    protected override void OnInstantiateCallback(ListViewItem listViewItem)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UI.ListView.OnInstantiateCallback(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B8;
        // cmp w10, w9
        if (ArmCondition.LO) goto B7;
        // cmp x8, x1
        if (ArmCondition.NE) goto B7;
        TailCall(Unresolved);

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
    }

    public override void OnPointerDown(PointerEventData pointerEventData)
    {
        UI.RepeatListVew.OnPointerDown(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        // cmp w8, #2
        if (ArmCondition.NE) goto B3;
        goto B4;

    B3:
        CallIndirect(x9);

    B4:
        MusicSelectListView.StartHighlightListViewItem(/* … */);

    B5:
        return;
    }

    public override void OnValueChangedListView(Vector2 d)
    {
        UI.ListView.OnValueChangedListView(/* … */);
        TailCall(Sekai.MusicSelectListView.CheckChangedCenterCell);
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

    public void SetMysekaiSettingBGM()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        if ((w9 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B26:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B4;
        // cmp w11, w10
        if (ArmCondition.LO) goto B4;
        // cmp x9, x8
        if (ArmCondition.NE) goto B4;
        if (x0 == 0) goto B18;
        UI.MusicSelectListCellHighLightContents.SetMysekaiSettingBGM(/* … */);
        if (x0 == 0) goto B18;
        UI.MusicSelectListCellNeutralContents.SetMysekaiSettingBGM(/* … */);
        goto B4;

    B16:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B17:
        return;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        goto B22;
        goto B22;
        goto B22;

    B22:
        // cmp w1, #1
        if (ArmCondition.NE) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B17;
        UnresolvedCall();

    B25:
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

    public void SkipHighlightTweenListViewItem()
    {
        // cmp w8, #2
        if (ArmCondition.NE) goto B2;
        goto B3;

    B2:
        CallIndirect(x9);

    B3:
        MusicSelectListView.StartHighlightListViewItem(/* … */);
        return;
    }

    private IEnumerator SnapSelectedCell(MusicSelectListCell cell)
    {
        // Generated implementations: 6, 1416 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void StartHighlightListViewItem(int targetDataIndex, bool skipTween, bool init = true)
    {
        // Generated implementations: 3, 176 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B62;
        UnresolvedCall();
        MusicSelectListView.InitHighlightListViewItem(/* … */);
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
        if (x0 == 0) goto B62;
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
        goto B61;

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
        if (x0 == 0) goto B62;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B34;
        // cmp x9, x8
        // cmp x9, x8
        UnresolvedCall();
        if (x8 != 0) goto B35;
        goto B62;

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
        if (x8 == 0) goto B62;

    B35:
        if (x0 == 0) goto B62;
        _ = UnityEngine.RectTransform.anchoredPosition;
        CallIndirect(x9);
        if (x0 == 0) goto B62;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B42;
        // cmp w12, w10
        if (ArmCondition.HS) goto B50;
        // cmp w12, w10
        if (ArmCondition.LO) goto B51;

    B40:
        // cmp x10, x9
        UnresolvedCall();
        if (w20 != 0) goto B43;
        goto B52;

    B42:
        UnresolvedCall();
        if (w20 == 0) goto B52;

    B43:
        MusicSelectListView.UpdateHighlightTween(/* … */);
        if (x0 == 0) goto B62;
        CallIndirect(x9);
        if (x20 == 0) goto B62;
        if (x0 == 0) goto B62;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B49;
        if (x0 == 0) goto B62;
        UnityEngine.GameObject.SetActive(/* … */);

    B49:
        goto B57;

    B50:
        // cmp x11, x9
        // cmp w12, w10
        if (ArmCondition.HS) goto B40;

    B51:
        UnresolvedCall();
        if (w20 != 0) goto B43;

    B52:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x25 == 0) goto B62;
        UnresolvedCall();
        if (x8 == 0) goto B62;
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
        if (x20 == 0) goto B62;
        if (x0 == 0) goto B62;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B62;
        CallIndirect(x9);
        UnresolvedCall();
        UnresolvedCall();

    B61:
        return;

    B62:
        UnresolvedCall();
    }

    private void UpdateHighlightTween(Vector2 sizeDelta, MusicSelectListCell targetListViewItem, RectTransform targetListViewItemRect, Vector2 initSizeDelta, Vector2 initAnchoredPos)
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

    public void UpdateTournamentBadgeActive()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        if ((w9 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B26:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B4;
        // cmp w11, w10
        if (ArmCondition.LO) goto B4;
        // cmp x9, x8
        if (ArmCondition.NE) goto B4;
        if (x0 == 0) goto B18;
        UI.MusicSelectListCellContentsBase.UpdateTournamentBadgeActive(/* … */);
        if (x0 == 0) goto B18;
        UI.MusicSelectListCellContentsBase.UpdateTournamentBadgeActive(/* … */);
        goto B4;

    B16:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B17:
        return;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        goto B22;
        goto B22;
        goto B22;

    B22:
        // cmp w1, #1
        if (ArmCondition.NE) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B17;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public Action<ListViewItem> get_OnChangeCenterCell()
    {
        return Result();
    }

    public Action get_OnListMovedCenterUnchanged()
    {
        return Result();
    }

    public void set_OnChangeCenterCell(Action<ListViewItem> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnListMovedCenterUnchanged(Action value)
    {
        TailCall(Unresolved);
    }

}
