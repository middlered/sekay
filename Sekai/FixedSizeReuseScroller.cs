// Sekai.FixedSizeReuseScroller
namespace Sekai;

class FixedSizeReuseScroller
{
    public FixedSizeReuseScroller()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        FixedSizeReuseScroller.CalcShouldCreatePoolObjectCount(/* … */);
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B18;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B8;
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B18;
        UnityEngine.GameObject.SetActive(/* … */);

    B8:
        UnresolvedCall();
        UnresolvedCall();
        if (x9 == 0) goto B18;

    B10:
        // cmp w8, w9
        if (ArmCondition.GE) goto B26;
        if (x8 == 0) goto B18;
        if (w9 != 0) goto B25;
        UnresolvedCall();

    B25:
        UnityEngine.Object.Instantiate<object>(/* … */);
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B18;
        UnityEngine.Object.set_name(/* … */);
        if (x8 == 0) goto B18;
        // cmp w9, w10
        if (ArmCondition.HS) goto B22;
        UnresolvedCall();
        FixedSizeReuseScroller.UpdateItemPositionOf(/* … */);
        FixedSizeReuseScroller.SetupItemIndexOf(/* … */);
        if (x9 != 0) goto B10;

    B18:
        UnresolvedCall();

    B26:
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B18;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B22:
        UnresolvedCall();
    }

    private void BuildDisableItemData(int itemIndex, GameObject obj, out FixedSizeReuseScroller.DisableItemInfo data)
    {
        TailCall(Unresolved);
    }

    private void BuildUpdateItemData(int itemIndex, int dataIndex, GameObject obj, out FixedSizeReuseScroller.UpdateItemInfo data)
    {
        TailCall(Unresolved);
    }

    private Vector2 CalcItemPosition(int row, int column)
    {
        if (x0 == 0) goto B8;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B8;
        _ = UnityEngine.RectTransform.rect;
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        _ = UnityEngine.RectOffset.left;
        if (x0 == 0) goto B8;
        _ = UnityEngine.RectTransform.rect;
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        _ = UnityEngine.RectOffset.top;
        return Result();

    B8:
        UnresolvedCall();
    }

    private ValueTuple<int, int> CalcRowAndColumn(int dataIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w9 == 0) goto B5;
        if (x8 == 0) goto B8;
        goto B7;

    B5:
        if (x8 == 0) goto B8;

    B7:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B8:
        UnresolvedCall();
    }

    private int CalcShouldCreatePoolObjectCount()
    {
        if (x8 == 0) goto B9;
        // cmp w9, #1
        // cmp w9, #0
        if (x0 == 0) goto B9;
        _ = UnityEngine.RectTransform.rect;
        if (x0 == 0) goto B9;
        _ = UnityEngine.RectTransform.rect;
        if ((w8 & (1UL << 0)) == 0) goto B14;
        if (w8 == 0) goto B8;

    B5:
        if (x8 == 0) goto B9;

    B13:
        // cmp w20, #1
        // cmp w21, #1
        // fcmp s1, s0
        // cmp w10, #0
        return Result();

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B8:
        UnresolvedCall();
        if (x8 != 0) goto B13;

    B9:
        UnresolvedCall();
    }

    private void DisableItemObserver(ref FixedSizeReuseScroller.DisableItemInfo info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Invoke(/* … */);

    B4:
        return;
    }

    public IReadOnlyList<RectTransform> GetPoolItemAll()
    {
        return Result();
    }

    public Vector2 GetScrollPosition()
    {
        if (x8 == 0) goto B4;
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.Transform.get_localPosition);

    B4:
        UnresolvedCall();
    }

    private void LateUpdate()
    {
        if (x8 == 0) goto B16;
        // cmp w9, #1
        if (ArmCondition.NE) goto B18;
        if (x0 == 0) goto B16;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B16;
        _ = UnityEngine.RectTransform.rect;
        if (x8 == 0) goto B16;
        if (x9 == 0) goto B16;
        if (x0 == 0) goto B16;
        _ = UnityEngine.RectTransform.anchoredPosition;
        FixedSizeReuseScroller.UpdateInternal(/* … */);
        if (x8 == 0) goto B16;

    B18:
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        if (x0 == 0) goto B16;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B16;
        _ = UnityEngine.RectTransform.rect;
        if (x8 == 0) goto B16;
        if (x9 == 0) goto B16;
        if (x0 == 0) goto B16;
        _ = UnityEngine.RectTransform.anchoredPosition;
        TailCall(Sekai.FixedSizeReuseScroller.UpdateInternal);

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        if (x0 == 0) goto B2;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);

    B2:
        if (x0 == 0) goto B4;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);

    B4:
        if (x0 == 0) goto B6;
        TailCall(UnityEngine.Events.UnityEventBase.RemoveAllListeners);

    B6:
        return;
    }

    private void OnEnable()
    {
        if (x8 == 0) goto B5;
        // cmp w9, #1
        // cmp w9, #0
        return;

    B5:
        UnresolvedCall();
    }

    private void OnUpdatePoolItemImpl(int nextIndexinAllItems)
    {
        if (x8 == 0) goto B52;
        goto B38;

    B37:
        UnityEngine.GameObject.SetActive(/* … */);

    B2:
        if (x8 == 0) goto B52;

    B38:
        // cmp w25, w8
        if (ArmCondition.GE) goto B34;
        // cmp w10, w24
        if (ArmCondition.LE) goto B22;
        if (x8 == 0) goto B52;
        // cmp w23, w9
        if (ArmCondition.HS) goto B35;
        if (x0 == 0) goto B52;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B52;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B15;
        if (x8 == 0) goto B52;
        // cmp w23, w9
        if (ArmCondition.HS) goto B35;
        if (x0 == 0) goto B52;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B52;
        UnityEngine.GameObject.SetActive(/* … */);

    B15:
        FixedSizeReuseScroller.UpdateItemPositionOf(/* … */);
        if (x8 == 0) goto B52;
        // cmp w23, w9
        if (ArmCondition.HS) goto B35;
        if (x0 == 0) goto B52;
        _ = UnityEngine.Component.gameObject;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        if (x0 == 0) goto B2;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Invoke(/* … */);
        goto B2;

    B22:
        if (x8 == 0) goto B52;
        // cmp w23, w9
        if (ArmCondition.HS) goto B35;
        if (x0 == 0) goto B52;
        _ = UnityEngine.Component.gameObject;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();

    B27:
        if (x0 == 0) goto B29;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Invoke(/* … */);

    B29:
        if (x8 == 0) goto B52;
        // cmp w23, w9
        if (ArmCondition.HS) goto B35;
        if (x0 == 0) goto B52;
        _ = UnityEngine.Component.gameObject;
        if (x0 != 0) goto B37;

    B52:
        UnresolvedCall();

    B34:
        return;

    B35:
        UnresolvedCall();
    }

    public void Refresh(bool resetContentPosition = true)
    {
        TailCall(Sekai.FixedSizeReuseScroller.Refresh);
    }

    public void Refresh(int allDataCount, bool resetContentPosition = true)
    {
        if (x8 == 0) goto B22;
        // cmp w9, #0
        if (ArmCondition.LE) goto B6;
        if (w2 != 0) goto B7;

    B23:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        if (x21 == 0) goto B22;
        if (w8 == 0) goto B16;
        if (x0 == 0) goto B22;
        _ = UnityEngine.UI.ScrollRect.normalizedPosition;
        goto B18;

    B6:
        if (w2 == 0) goto B23;

    B7:
        if (x8 == 0) goto B22;
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        if (x21 == 0) goto B22;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B16:
        if (x0 == 0) goto B22;
        _ = UnityEngine.UI.ScrollRect.normalizedPosition;

    B18:
        FixedSizeReuseScroller.SetupScrollRange(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B21;

    B20:
        FixedSizeReuseScroller.SetupItemIndexOf(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B20;

    B21:
        TailCall(Sekai.FixedSizeReuseScroller.LateUpdate);

    B22:
        UnresolvedCall();
    }

    private void ResetupAllItem()
    {
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B2:
        FixedSizeReuseScroller.SetupItemIndexOf(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B2;

    B6:
        return;
    }

    private void ScrollItemObserver()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Events.UnityEvent.Invoke);

    B2:
        return;
    }

    public void SetScrollPosition(Vector2 position)
    {
        if (x8 == 0) goto B4;
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.Transform.set_localPosition);

    B4:
        UnresolvedCall();
    }

    public void SetScrollRectMovementType(ScrollRect.MovementType movementType)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    private void SetupItemIndexOf(int itemIndex)
    {
        // cmp w9, w21
        if (ArmCondition.LE) goto B19;
        if (x8 == 0) goto B36;
        // cmp w20, w9
        if (ArmCondition.HS) goto B37;
        if (x0 == 0) goto B36;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B36;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B11;
        if (x8 == 0) goto B36;
        // cmp w20, w9
        if (ArmCondition.HS) goto B37;
        if (x0 == 0) goto B36;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B36;
        UnityEngine.GameObject.SetActive(/* … */);

    B11:
        FixedSizeReuseScroller.UpdateItemPositionOf(/* … */);
        if (x8 == 0) goto B36;
        // cmp w20, w9
        if (ArmCondition.HS) goto B37;
        if (x0 == 0) goto B36;
        _ = UnityEngine.Component.gameObject;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x0 == 0) goto B18;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Invoke(/* … */);

    B18:
        return;

    B19:
        if (x8 == 0) goto B18;
        // cmp w20, w9
        if (ArmCondition.HS) goto B37;
        if (x0 == 0) goto B36;
        _ = UnityEngine.Component.gameObject;
        UnresolvedCall();
        if (x8 == 0) goto B36;
        // cmp w20, w9
        if (ArmCondition.HS) goto B37;
        if (x0 == 0) goto B36;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B36;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B32;
        if (x8 == 0) goto B36;
        // cmp w20, w9
        if (ArmCondition.HS) goto B37;
        if (x0 == 0) goto B36;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B36;
        UnityEngine.GameObject.SetActive(/* … */);

    B32:
        if ((w8 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();

    B34:
        if (x0 == 0) goto B18;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Invoke(/* … */);
        return;

    B36:
        UnresolvedCall();

    B37:
        UnresolvedCall();
    }

    public void SetupPoolItems()
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B15:
        FixedSizeReuseScroller.CalcShouldCreatePoolObjectCount(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B12;

    B16:
        // cmp w9, w8
        if (ArmCondition.GE) goto B13;
        if (x8 == 0) goto B12;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnityEngine.Object.Instantiate<object>(/* … */);
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B12;
        UnityEngine.Object.set_name(/* … */);
        if (x8 == 0) goto B12;
        // cmp w9, w10
        if (ArmCondition.HS) goto B14;
        UnresolvedCall();
        FixedSizeReuseScroller.UpdateItemPositionOf(/* … */);
        FixedSizeReuseScroller.SetupItemIndexOf(/* … */);
        if (x8 != 0) goto B16;

    B12:
        UnresolvedCall();

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    private void SetupScrollRange(int allItemCount)
    {
        if ((w8 & (1UL << 0)) == 0) goto B34;
        if ((w8 & (1UL << 0)) == 0) goto B35;

    B4:
        if (w9 == 0) goto B7;

    B5:
        if (x8 == 0) goto B31;
        goto B9;

    B34:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B35:
        UnresolvedCall();
        if (w9 != 0) goto B5;

    B7:
        if (x8 == 0) goto B31;

    B9:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B31;
        // cmp w9, #0
        // cmp w21, #0
        // cmp w11, #1
        if (ArmCondition.NE) goto B38;
        // cmp w22, #1
        if (x0 == 0) goto B31;
        _ = UnityEngine.RectTransform.rect;
        if (x8 == 0) goto B31;
        if (x0 == 0) goto B31;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B31;
        _ = UnityEngine.RectOffset.top;
        if (x0 == 0) goto B31;
        _ = UnityEngine.RectOffset.bottom;
        if (x8 == 0) goto B31;

    B38:
        // cmp w9, #1
        if (ArmCondition.NE) goto B29;
        // cmp w21, #1
        if (x0 == 0) goto B31;
        _ = UnityEngine.RectTransform.rect;
        if (x8 == 0) goto B31;
        if (x0 == 0) goto B31;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B31;
        _ = UnityEngine.RectOffset.left;
        if (x0 == 0) goto B31;
        _ = UnityEngine.RectOffset.right;
        if (x8 == 0) goto B31;

    B29:
        if (x0 == 0) goto B31;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        return;

    B31:
        UnresolvedCall();
    }

    public bool TryGetPoolItemAt(int index, out GameObject obj)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        // cmp w9, w20
        if (ArmCondition.LE) goto B7;
        if (ArmCondition.LS) goto B11;
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        goto B8;

    B7:

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        TailCall(UnityEngine.Object.op_Inequality);

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
    }

    public void UpdateAllItem()
    {
        if (x8 == 0) goto B11;
        goto B14;

    B13:
        if (x8 == 0) goto B11;

    B14:
        // cmp w22, w9
        if (ArmCondition.GE) goto B10;
        // cmp w21, w9
        if (ArmCondition.GE) goto B10;
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x0 == 0) goto B13;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Invoke(/* … */);
        goto B13;

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private void UpdateInternal(float directionStartPosition, float directionItemSize, float directionSpacing, float scrollContentPosition)
    {
        if (w8 == 0) goto B4;
        if (x0 == 0) goto B31;
        _ = UnityEngine.UI.ScrollRect.normalizedPosition;
        // cmp w8, #1
        if (ArmCondition.GE) goto B6;
        goto B14;

    B4:
        if (x0 == 0) goto B31;
        _ = UnityEngine.UI.ScrollRect.normalizedPosition;
        // cmp w8, #1
        if (ArmCondition.LT) goto B14;

    B6:
        // fcmp s14, #0.0
        if (ArmCondition.LE) goto B14;
        goto B9;

    B8:
        // cmp w20, w8
        if (ArmCondition.GE) goto B14;

    B9:
        // fcmp s0, s13
        if (ArmCondition.PL) goto B14;
        // cmp w1, w8
        if (ArmCondition.GT) goto B14;
        FixedSizeReuseScroller.OnUpdatePoolItemImpl(/* … */);
        if (x8 == 0) goto B31;
        if (x0 == 0) goto B8;
        UnityEngine.Events.UnityEvent.Invoke(/* … */);
        goto B8;

    B14:
        if (w9 == 0) goto B19;
        if (x8 == 0) goto B31;
        if (x0 == 0) goto B31;
        _ = UnityEngine.RectTransform.sizeDelta;
        // cmp w8, #1
        if (ArmCondition.GE) goto B22;
        goto B30;

    B19:
        if (x8 == 0) goto B31;
        if (x0 == 0) goto B31;
        _ = UnityEngine.RectTransform.sizeDelta;
        // cmp w8, #1
        if (ArmCondition.LT) goto B30;

    B22:
        // fcmp s14, #0.0
        if (ArmCondition.PL) goto B30;
        goto B25;

    B24:
        // cmp w20, w8
        if (ArmCondition.GE) goto B30;

    B25:
        // fcmp s0, s12
        if (ArmCondition.LE) goto B30;
        if (w8 == 0) goto B30;
        if (x9 == 0) goto B31;
        FixedSizeReuseScroller.OnUpdatePoolItemImpl(/* … */);
        if (x0 == 0) goto B24;
        UnityEngine.Events.UnityEvent.Invoke(/* … */);
        goto B24;

    B30:
        return;

    B31:
        UnresolvedCall();
    }

    private void UpdateItemObserver(ref FixedSizeReuseScroller.UpdateItemInfo info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Invoke(/* … */);

    B4:
        return;
    }

    public void UpdateItemOf(int dataIndex)
    {
        // cmp w8, w1
        if (ArmCondition.LE) goto B8;
        if (x8 == 0) goto B9;
        // cmp w21, w9
        if (ArmCondition.HS) goto B10;
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x0 == 0) goto B8;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Invoke(/* … */);

    B8:
        return;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
    }

    private void UpdateItemPositionOf(int itemIndex, int dataIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w9 == 0) goto B5;
        if (x8 == 0) goto B11;
        goto B7;

    B5:
        if (x8 == 0) goto B11;

    B7:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        FixedSizeReuseScroller.CalcItemPosition(/* … */);
        if (x8 == 0) goto B11;
        // cmp w9, w19
        if (ArmCondition.LS) goto B12;
        if (x0 == 0) goto B11;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        return;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
    }

    public bool get_Horizontal()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public Vector2 get_NormalzeScrollPosition()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.UI.ScrollRect.get_normalizedPosition);

    B5:
        UnresolvedCall();
    }

    public int get_PoolCount()
    {
        return Result();
    }

    public Vector2 get_Velocity()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public bool get_Vertical()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public void set_Horizontal(bool value)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    public void set_NormalzeScrollPosition(Vector2 value)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.UI.ScrollRect.set_normalizedPosition);

    B5:
        UnresolvedCall();
    }

    public void set_Velocity(Vector2 value)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    public void set_Vertical(bool value)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

}
