// Sekai.UI.PageChanger
namespace Sekai.UI;

class PageChanger
{
    public PageChanger()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    protected virtual void CancelScroll()
    {
        TailCall(Unresolved);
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
        if (x20 == 0) goto B15;
        if (x0 == 0) goto B6;
        UnresolvedCall();
        if (x0 == 0) goto B17;

    B6:
        if (w8 == 0) goto B16;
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
        if (w8 != 0) goto B2;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;

    B12:
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        UnresolvedCall();
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        UnresolvedCall();
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();

    B17:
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

    protected virtual void FinishedCellPositionUpdate(int targetPageIndex)
    {
        UnresolvedCall();
        UnresolvedCall();
        UI.PageChanger.SetPage(/* … */);
        TailCall(Unresolved);
    }

    private void InitAutoInterval()
    {
        return;
    }

    protected void InitByMode()
    {
        if ((w8 & (1UL << 0)) == 0) goto B2;

    B2:
        return;
    }

    protected bool IsScrolling()
    {
        // cmp x8, #0
        return Result();
    }

    public void Next()
    {
        TailJumpIndirect(x3);
    }

    public virtual void OnBeginDrag(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #2
        if (ArmCondition.GE) goto B5;

    B4:
        return;

    B5:
        // cmp x8, #0
        if (x8 != 0) goto B4;
        if ((w8 & (1UL << 2)) != 0) goto B14;
        if ((w8 & (1UL << 3)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B10;

    B10:
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B22;
        // cmp x9, x8
        if (ArmCondition.NE) goto B22;
        _ = UnityEngine.RectTransform.anchoredPosition;
        return;

    B14:
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B16:
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B22;
        // cmp x9, x8
        if (ArmCondition.NE) goto B22;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B22;
        UnityEngine.GameObject.SetActive(/* … */);
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B22:
        UnresolvedCall();
    }

    public virtual void OnDrag(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();
        UnresolvedCall();

    B35:
        // cmp w8, #1
        if (ArmCondition.NE) goto B37;
        if ((w8 & (1UL << 2)) != 0) goto B7;
        if ((w8 & (1UL << 3)) == 0) goto B37;
        if (x20 == 0) goto B33;
        goto B37;

    B7:
        if (x20 == 0) goto B33;
        if (x0 == 0) goto B33;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B33;
        // cmp x9, x8
        if (ArmCondition.NE) goto B33;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B33;
        // fcmp s10, s11
        if (ArmCondition.LT) goto B20;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        // fcmp s0, s1
        // fcmp s8, #0.0
        CP.MathUtility.Wrap(/* … */);
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B33;
        CP.MathUtility.Wrap(/* … */);
        if (x0 == 0) goto B33;

    B20:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B33;
        // cmp x9, x8
        if (ArmCondition.NE) goto B33;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B33;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B33;
        // cmp x9, x8
        if (ArmCondition.NE) goto B33;
        _ = UnityEngine.RectTransform.anchoredPosition;
        // fcmp s0, #0.0
        // cmp w20, w8
        if (ArmCondition.EQ) goto B27;
        CP.MathUtility.Wrap(/* … */);
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);

    B27:
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B33;
        // cmp x9, x8
        if (ArmCondition.NE) goto B33;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);

    B37:
        return;

    B33:
        UnresolvedCall();
    }

    public virtual void OnEndDrag(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();

    B24:
        // cmp w8, #1
        if (ArmCondition.NE) goto B22;
        if ((w8 & (1UL << 2)) != 0) goto B8;
        if ((w8 & (1UL << 3)) == 0) goto B22;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        // fcmp s8, #0.0
        // fcmp s0, s1
        goto B21;

    B8:
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B23;
        // cmp x9, x8
        if (ArmCondition.NE) goto B23;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (w8 == 0) goto B28;
        // fcmp s11, s1
        if (ArmCondition.LT) goto B13;
        goto B29;

    B28:
        UnresolvedCall();
        // fcmp s11, s1
        if (ArmCondition.GE) goto B29;

    B13:
        if ((w8 & (1UL << 3)) == 0) goto B15;
        // fcmp s1, s2
        if (ArmCondition.GE) goto B29;

    B15:
        goto B21;

    B29:
        // fcmp s0, #0.0
        if (ArmCondition.LS) goto B20;
        goto B21;

    B20:

    B21:
        CallIndirect(x9);

    B22:
        return;

    B23:
        UnresolvedCall();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if ((w8 & (1UL << 1)) != 0) goto B2;
        return;

    B2:
        TailJumpIndirect(x3);
    }

    public void PageCarouselSetActive(bool isActive)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public void Pause()
    {
        return;
    }

    public void Prev()
    {
        TailJumpIndirect(x3);
    }

    public void Refresh()
    {
        TailCall(Sekai.UI.PageChanger.SetPage);
    }

    public void Resume()
    {
        return;
    }

    public virtual void Scroll(int index)
    {
        if (x8 == 0) goto B2;
        return;

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<UI.PageChanger.<ScrollCore>d__49>(/* … */);
        if (x21 == 0) goto B7;
        UnresolvedCall();
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
    }

    protected IEnumerator ScrollCore(int index)
    {
        // Generated implementations: 6, 540 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<UI.PageChanger.<ScrollCore>d__49>(/* … */);
        if (x21 == 0) goto B5;
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    public void SetPage(int pageIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.transform;
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        // cmp x10, x9
        if (ArmCondition.NE) goto B16;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B17:
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w9 == 0) goto B19;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;

    B12:
        return;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B14:
        if (x0 == 0) goto B16;
        UI.PageCarousel.ChangeCell(/* … */);
        return;

    B16:
        UnresolvedCall();
    }

    public void Setup(Action<PageChangerCell> onInstantiateCell, Action<PageChangerCell, int> onCreateCell, int pageNum, int initPageIndex = 0)
    {
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.UI.PageChanger.Setup);
    }

    public void Setup(int pageNum, int initPageIndex = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x1 == 0) goto B4;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);
        UnresolvedCall();

    B4:
        UI.PageChanger.DestroyPage(/* … */);
        UI.PageChanger.CreatePage(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;
        // cmp w21, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;
        // cmp w21, #0
        UnityEngine.GameObject.SetActive(/* … */);

    B8:
        if (w21 == 0) goto B12;
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;

    B11:
        TailCall(Sekai.UI.PageChanger.SetPage);

    B12:
        return;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B14:
        if (x21 == 0) goto B16;
        UnresolvedCall();
        UI.PageCarousel.Clear(/* … */);
        UI.PageCarousel.Create(/* … */);
        TailCall(Sekai.UI.PageChanger.SetPage);

    B16:
        UnresolvedCall();
    }

    protected virtual void ShowPageScrollCell(int targetPageIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        UnityEngine.GameObject.SetActive(/* … */);
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B5:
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

    private void Update()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (x8 != 0) goto B4;
        if ((w8 & (1UL << 0)) != 0) goto B4;
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, s1
        if (ArmCondition.GE) goto B5;

    B4:
        return;

    B5:
        TailJumpIndirect(x3);
    }

    private void UpdateAutoInterval()
    {
        if (x8 != 0) goto B3;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, s1
        if (ArmCondition.GE) goto B4;

    B3:
        return;

    B4:
        TailJumpIndirect(x3);
    }

    protected virtual IEnumerator UpdateCellPosition(int index)
    {
        // Generated implementations: 6, 748 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<UI.PageChanger.<UpdateCellPosition>d__52>(/* … */);
        if (x21 == 0) goto B5;
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    public Action<PageChangerCell, int> get_OnChangPageCell()
    {
        return Result();
    }

    public Action<PageChangerCell, int> get_OnCreateCell()
    {
        return Result();
    }

    public Action<PageChangerCell> get_OnInstantiateCell()
    {
        return Result();
    }

    public int get_PageIndex()
    {
        return Result();
    }

    public int get_PageNum()
    {
        return Result();
    }

    public void set_OnChangPageCell(Action<PageChangerCell, int> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnCreateCell(Action<PageChangerCell, int> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnInstantiateCell(Action<PageChangerCell> value)
    {
        TailCall(Unresolved);
    }

}
