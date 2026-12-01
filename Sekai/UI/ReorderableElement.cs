// Sekai.UI.ReorderableElement
namespace Sekai.UI;

class ReorderableElement
{
    public ReorderableElement()
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Component.GetComponentInParent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        if (x22 == 0) goto B27;
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        goto B12;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;

    B8:
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B12;

    B10:
        return;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B10;

    B12:
        if (x20 == 0) goto B27;
        // cmp w8, w9
        if (ArmCondition.NE) goto B10;
        if (x8 == 0) goto B27;
        if ((w9 & (1UL << 0)) != 0) goto B31;
        if (x0 == 0) goto B27;
        CallIndirect(x9);

    B31:
        // cmp w8, #1
        if (ArmCondition.NE) goto B26;
        if (x0 == 0) goto B27;
        UI.ReorderableList.ScreenPointToLocalPoint(/* … */);
        if (w0 == 0) goto B24;
        _ = UI.ReorderableElement.RectTransform;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.localPosition;
        goto B25;

    B24:
        UnresolvedCall();

    B25:

    B26:
        UnresolvedCall();
        return;

    B27:
        UnresolvedCall();
    }

    public void OnDrag(PointerEventData eventData)
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B32;
        if (x22 == 0) goto B33;
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        goto B12;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;

    B8:
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B12;
        goto B32;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B32;

    B12:
        if (x19 == 0) goto B33;
        // cmp w8, w9
        if (ArmCondition.NE) goto B32;
        if (x0 == 0) goto B33;
        // cmp w8, #1
        if (ArmCondition.NE) goto B23;
        // cmp w8, #1
        if (ArmCondition.NE) goto B23;
        UI.ReorderableList.ScreenPointToLocalPoint(/* … */);
        if (w0 == 0) goto B31;
        _ = UI.ReorderableElement.RectTransform;
        if (x0 == 0) goto B33;
        _ = UnityEngine.Transform.localPosition;
        if (x8 == 0) goto B33;
        if (x8 == 0) goto B33;
        // cmp w9, #1
        if (ArmCondition.EQ) goto B42;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B43;

    B39:
        _ = UI.ReorderableElement.RectTransform;
        if (x0 != 0) goto B44;
        goto B33;

    B23:
        if (x0 == 0) goto B33;
        CallIndirect(x9);

    B31:
        UnresolvedCall();

    B32:
        return;

    B42:
        // cmp w8, #1
        if (ArmCondition.NE) goto B39;

    B43:
        _ = UI.ReorderableElement.RectTransform;
        if (x0 == 0) goto B33;

    B44:
        _ = UnityEngine.Transform.localPosition;
        // fcmp s0, s1
        UnresolvedCall();
        _ = UI.ReorderableElement.RectTransform;
        if (x0 == 0) goto B33;
        UnityEngine.Transform.set_localPosition(/* … */);
        goto B31;

    B33:
        UnresolvedCall();
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        if (x22 == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        goto B12;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;

    B8:
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B12;

    B10:
        return;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B10;

    B12:
        if (x0 == 0) goto B19;
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;
        UI.ReorderableList.EndOrder(/* … */);
        goto B18;

    B16:
        if (x0 == 0) goto B19;
        CallIndirect(x9);

    B18:
        UnresolvedCall();
        return;

    B19:
        UnresolvedCall();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B19;
        if (x22 == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        goto B12;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;

    B8:
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B12;
        goto B19;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B19;

    B12:
        if (x19 == 0) goto B20;
        // cmp w8, w9
        if (ArmCondition.NE) goto B19;
        if (x0 == 0) goto B20;
        if ((w8 & (1UL << 0)) != 0) goto B18;
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UI.ReorderableList.SelectTo(/* … */);

    B18:
        TailCall(Unresolved);

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B17;
        if (x22 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        goto B20;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;

    B8:
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B17;

    B20:
        if ((w8 & (1UL << 0)) != 0) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B15;
        if (x19 == 0) goto B18;
        // cmp w9, #1
        if (ArmCondition.HI) goto B15;

    B15:
        TailCall(Unresolved);

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B20;

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();

    B28:
        // cmp w8, #1
        if (ArmCondition.NE) goto B25;
        if (x22 == 0) goto B27;
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B6:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        goto B29;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B29;

    B10:
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B29;
        goto B25;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B25;

    B29:
        if ((w8 & (1UL << 0)) != 0) goto B30;
        if (x20 == 0) goto B27;
        if (x0 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();

    B32:
        if (x0 == 0) goto B27;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B27;
        // cmp w8, #1
        if (ArmCondition.NE) goto B25;
        if ((w8 & (1UL << 0)) == 0) goto B26;

    B25:
        return;

    B26:
        TailCall(Sekai.UI.ReorderableList.EndOrder);

    B27:
        UnresolvedCall();
    }

    private void Update()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        if (x21 == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        goto B22;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;

    B8:
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B22;

    B10:
        return;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B10;

    B22:
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        if (x0 == 0) goto B20;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        // fcmp s8, s0
        if (ArmCondition.LE) goto B19;
        UI.ReorderableList.BeginOrder(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B20;
        UnityEngine.Transform.set_localScale(/* … */);

    B19:
        _ = UnityEngine.Time.deltaTime;
        return;

    B20:
        UnresolvedCall();
    }

    public bool get_Draggable()
    {
        return Result();
    }

    public bool get_Interactable()
    {
        return Result();
    }

    public bool get_IsMoving()
    {
        return Result();
    }

    public Vector2 get_MoveDirection()
    {
        return Result();
    }

    public RectTransform get_RectTransform()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B8;
        // cmp x9, x8
        // cmp x9, x8
        goto B9;

    B8:

    B9:
        UnresolvedCall();
        return Result();
    }

    public void set_Draggable(bool value)
    {
        return;
    }

    public void set_Interactable(bool value)
    {
        if (x8 == 0) goto B5;

    B2:
        // cmp w21, w9
        if (ArmCondition.GE) goto B5;
        if (x0 == 0) goto B6;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        if (x8 != 0) goto B2;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private void set_IsMoving(bool value)
    {
        return;
    }

    private void set_MoveDirection(Vector2 value)
    {
        return;
    }

}
