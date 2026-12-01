// Sekai.UI.SnapScroll
namespace Sekai.UI;

class SnapScroll
{
    public SnapScroll()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public bool CanDragProcess()
    {
        // cmp w8, #2
        if (ArmCondition.GE) goto B2;
        return Result();

    B2:
        // cmp x8, #0
        return Result();
    }

    private void CheckUpdateNextCellEvent(int direction, int targetPageIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B6;
        // cmp w8, w20
        if (ArmCondition.EQ) goto B10;

    B6:
        if (x0 == 0) goto B11;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Invoke(/* … */);
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private void CreatePage()
    {
        if ((w8 & (1UL << 0)) == 0) goto B10;
        if (w8 == 0) goto B11;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B12;

    B3:
        UnresolvedCall();
        _ = UnityEngine.Object.name;
        if (x20 == 0) goto B25;
        if (x0 == 0) goto B6;
        UnresolvedCall();
        if (x0 == 0) goto B27;

    B6:
        if (w8 == 0) goto B26;
        UnresolvedCall();
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        TailCall(CP.LogUtility.LogError);

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnityEngine.Object.Instantiate<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B25;
        UnityEngine.Object.set_name(/* … */);
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B25;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B28;
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.SetActive(/* … */);

    B28:
        if (w9 != 0) goto B30;
        UnresolvedCall();

    B30:
        UnityEngine.Object.Instantiate<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B25;
        TailCall(UnityEngine.Object.set_name);

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void DestroyPage()
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;

    B3:
        if (w8 == 0) goto B14;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B15;

    B5:
        if (x0 == 0) goto B17;
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B23;
        TailCall(UnityEngine.Object.Destroy);

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B10:
        if (x0 == 0) goto B17;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnityEngine.Object.Destroy(/* … */);
        if (w8 != 0) goto B4;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B15:
        return;

    B23:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);

    B17:
        UnresolvedCall();
    }

    private void InitAutoInterval()
    {
        return;
    }

    private void InitByMode()
    {
        if ((w8 & (1UL << 0)) == 0) goto B2;

    B2:
        return;
    }

    private bool IsScrolling()
    {
        // cmp x8, #0
        return Result();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #2
        if (ArmCondition.LT) goto B4;
        if (x8 == 0) goto B5;

    B4:
        return;

    B5:
        if (x20 == 0) goto B14;
        // cmp w8, w9
        if (ArmCondition.NE) goto B4;
        // tst w8, #0xc
        if (ArmCondition.EQ) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B10;

    B10:
        if (x0 == 0) goto B14;
        _ = UnityEngine.RectTransform.anchoredPosition;

    B12:
        if (x0 == 0) goto B14;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Invoke(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    public void OnDrag(PointerEventData eventData)
    {
        // cmp w8, #2
        if (ArmCondition.LT) goto B7;
        if (x8 != 0) goto B7;
        if (x1 == 0) goto B21;
        // cmp w8, w9
        if (ArmCondition.NE) goto B7;
        if ((w8 & (1UL << 2)) != 0) goto B24;
        if ((w8 & (1UL << 3)) == 0) goto B7;

    B7:
        return;

    B24:
        if (x0 == 0) goto B21;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x0 == 0) goto B21;
        _ = UnityEngine.RectTransform.rect;
        // fcmp s9, #0.0
        // fcmp s11, s10
        if (ArmCondition.GE) goto B15;
        if (x0 == 0) goto B21;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        goto B17;

    B15:
        UnresolvedCall();
        UnresolvedCall();
        CP.MathUtility.Wrap(/* … */);
        CP.MathUtility.Wrap(/* … */);
        if (x0 == 0) goto B21;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        UI.SnapScroll.SetPage(/* … */);

    B17:
        CP.MathUtility.Wrap(/* … */);
        UI.SnapScroll.CheckUpdateNextCellEvent(/* … */);
        if (x0 == 0) goto B21;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B21;
        _ = UnityEngine.RectTransform.rect;
        if (x0 == 0) goto B21;
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B21:
        UnresolvedCall();
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        // cmp w8, #2
        if (ArmCondition.LT) goto B9;
        if (x8 != 0) goto B9;
        if (x1 == 0) goto B27;
        // cmp w8, w9
        if (ArmCondition.NE) goto B9;
        if ((w8 & (1UL << 2)) != 0) goto B29;
        if ((w8 & (1UL << 3)) == 0) goto B25;
        // fcmp s2, s3
        if (ArmCondition.LT) goto B16;
        // fcmp s0, #0.0
        if (ArmCondition.LS) goto B31;
        goto B16;

    B9:
        return;

    B29:
        if (x0 == 0) goto B27;
        _ = UnityEngine.RectTransform.rect;
        if (x0 == 0) goto B27;
        _ = UnityEngine.RectTransform.anchoredPosition;
        // fcmp s1, s2
        if (ArmCondition.GE) goto B18;
        if ((w8 & (1UL << 3)) == 0) goto B15;
        // fcmp s2, s3
        if (ArmCondition.GE) goto B17;

    B15:
        goto B21;

    B31:

    B16:
        goto B22;

    B17:

    B18:
        // fcmp s0, #0.0
        if (ArmCondition.LS) goto B20;
        goto B21;

    B20:

    B21:
        if (x8 != 0) goto B25;

    B22:
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        UnresolvedCall();

    B25:
        if (x0 == 0) goto B27;
        TailCall(UnityEngine.Events.UnityEvent.Invoke);

    B27:
        UnresolvedCall();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (x1 == 0) goto B6;
        // cmp w8, w9
        if (ArmCondition.NE) goto B5;
        if ((w8 & (1UL << 1)) == 0) goto B4;
        UI.SnapScroll.ScrollToNextIndex(/* … */);

    B4:

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private IEnumerator ScrollCore(int index)
    {
        // Generated implementations: 6, 932 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public void ScrollTo(int index)
    {
        if (x8 == 0) goto B2;
        return;

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        TailCall(Unresolved);
    }

    public void ScrollToNextIndex()
    {
        if (x8 == 0) goto B2;
        return;

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        TailCall(Unresolved);
    }

    public void ScrollToPrevIndex()
    {
        if (x8 == 0) goto B2;
        return;

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        TailCall(Unresolved);
    }

    public void SetPage(int pageIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B9;
        _ = UnityEngine.RectTransform.anchoredPosition;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B7;

    B7:
        if (x0 == 0) goto B9;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Invoke(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    public void Setup(int pageNum)
    {
        if (x1 == 0) goto B2;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);
        UnresolvedCall();

    B2:
        UI.SnapScroll.DestroyPage(/* … */);
        UI.SnapScroll.CreatePage(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        // cmp w19, #0
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        UnresolvedCall();
    }

    public void Setup(int pageNum, int startPageIndex, Vector2 spaceSize)
    {
        if (x1 == 0) goto B2;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);
        UnresolvedCall();

    B2:
        UI.SnapScroll.DestroyPage(/* … */);
        UI.SnapScroll.CreatePage(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        // cmp w21, #0
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(Sekai.UI.SnapScroll.SetPage);

    B4:
        UnresolvedCall();
    }

    private void StopScrolling()
    {
        if (x1 == 0) goto B2;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);
        TailCall(Unresolved);

    B2:
        return;
    }

    private void UnityEngine.EventSystems.IPointerDownHandler.OnPointerDown(PointerEventData eventData)
    {
        if (x1 == 0) goto B7;
        // cmp w9, #1
        if (ArmCondition.HI) goto B6;

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private void UnityEngine.EventSystems.IPointerUpHandler.OnPointerUp(PointerEventData eventData)
    {
        if (x1 == 0) goto B7;
        // cmp w8, w9
        if (ArmCondition.NE) goto B6;

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (x8 != 0) goto B3;
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B3:

    B4:
        return;

    B9:
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, s1
        if (ArmCondition.LT) goto B4;
        TailCall(Sekai.UI.SnapScroll.ScrollToNextIndex);
    }

    private void UpdateAutoInterval()
    {
        if (x8 != 0) goto B2;
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B2:

    B3:
        return;

    B8:
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, s1
        if (ArmCondition.LT) goto B3;
        TailCall(Sekai.UI.SnapScroll.ScrollToNextIndex);
    }

    public RectTransform get_CurrentPageCell()
    {
        return Result();
    }

    public int get_CurrentPageIndex()
    {
        return Result();
    }

    public int get_MaxPageCount()
    {
        return Result();
    }

    public SnapScroll.ControlMode get_Mode()
    {
        return Result();
    }

    public RectTransform get_NextPageCell()
    {
        return Result();
    }

    public SnapScroll.UpdateCellEvent get_OnBeginDragCell()
    {
        return Result();
    }

    public UnityEvent get_OnEndDragCell()
    {
        return Result();
    }

    public UnityEvent get_OnFinishScroll()
    {
        return Result();
    }

    public UnityEvent get_OnStartScroll()
    {
        return Result();
    }

    public SnapScroll.UpdateCellEvent get_OnUpdateCurrentCell()
    {
        return Result();
    }

    public SnapScroll.UpdateCellEvent get_OnUpdateNextCell()
    {
        return Result();
    }

    public Vector2 get_SpaceSize()
    {
        return Result();
    }

    public void set_Mode(SnapScroll.ControlMode value)
    {
        return;
    }

    public void set_SpaceSize(Vector2 value)
    {
        return;
    }

}
