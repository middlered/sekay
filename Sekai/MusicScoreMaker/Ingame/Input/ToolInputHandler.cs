// Sekai.MusicScoreMaker.Ingame.Input.ToolInputHandler
namespace Sekai.MusicScoreMaker.Ingame.Input;

class ToolInputHandler
{
    public ToolInputHandler()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void AddListener(ToolInputHandler.OnClickEvent onClickEvent, ToolInputHandler.OnLongPressEvent onLongPressEvent, ToolInputHandler.OnDragEvent onDragEvent, ToolInputHandler.OnPointerDownEvent onPointerDownEvent, ToolInputHandler.OnPointerUpEvent onPointerUpEvent, ToolInputHandler.OnPinchEvent onPinchEvent)
    {
        if (x1 == 0) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        goto B5;

    B4:
        UnresolvedCall();
        // cmp x0, x27
        if (ArmCondition.EQ) goto B8;

    B5:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B4;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B4;
        goto B47;

    B8:
        if (x24 == 0) goto B16;
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        goto B13;

    B12:
        UnresolvedCall();
        // cmp x0, x26
        if (ArmCondition.EQ) goto B16;

    B13:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B12;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B12;
        goto B47;

    B16:
        if (x23 == 0) goto B24;
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        goto B21;

    B20:
        UnresolvedCall();
        // cmp x0, x25
        if (ArmCondition.EQ) goto B24;

    B21:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B20;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B20;
        goto B47;

    B24:
        if (x22 == 0) goto B32;
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();

    B27:
        goto B29;

    B28:
        UnresolvedCall();
        // cmp x0, x24
        if (ArmCondition.EQ) goto B32;

    B29:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B28;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B28;
        goto B47;

    B32:
        if (x21 == 0) goto B40;
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();

    B35:
        goto B37;

    B36:
        UnresolvedCall();
        // cmp x0, x23
        if (ArmCondition.EQ) goto B40;

    B37:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B36;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B36;
        goto B47;

    B40:
        if (x19 == 0) goto B48;
        if ((w8 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();

    B43:
        goto B45;

    B44:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B48;

    B45:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B44;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B44;

    B47:
        UnresolvedCall();

    B48:
        return;
    }

    private void DetectPinch()
    {
        _ = UnityEngine.Input.touchSupported;
        if (w0 == 0) goto B12;
        _ = UnityEngine.Input.touchCount;
        // cmp w0, #1
        if (ArmCondition.LE) goto B12;
        _ = UnityEngine.Input.touchCount;
        // cmp w0, #2
        if (ArmCondition.NE) goto B12;
        UnityEngine.Input.GetTouch(/* … */);
        UnityEngine.Input.GetTouch(/* … */);
        _ = UnityEngine.Touch.position;
        _ = UnityEngine.Touch.position;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if ((w8 & (1UL << 0)) == 0) goto B15;
        // fcmp s1, s2
        if (ArmCondition.LE) goto B14;
        if (x8 == 0) goto B11;
        CallIndirect(x9);

    B11:
        goto B14;

    B12:
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;

    B14:
        return;

    B15:
        goto B14;
    }

    private void OnDisable()
    {
        UnresolvedCall();
        return;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        return;

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        if (x8 == 0) goto B7;
        TailJumpIndirect(x3);

    B7:
        return;
    }

    private void OnLongPress()
    {
        if (x8 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, s1
        if (ArmCondition.MI) goto B7;
        if (x9 == 0) goto B7;
        TailJumpIndirect(x3);

    B7:
        return;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (x1 == 0) goto B9;
        // cmp w8, w9
        if (ArmCondition.NE) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        if (x9 == 0) goto B7;
        CallIndirect(x10);

    B7:

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        if (x8 == 0) goto B3;
        CallIndirect(x9);

    B3:
        UnresolvedCall();
        if (x20 == 0) goto B6;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (x1 == 0) goto B8;
        // cmp w10, #1
        if (ArmCondition.LE) goto B4;
        // cmp w8, w9
        if (ArmCondition.EQ) goto B5;

    B3:
        return;

    B4:
        // cmp w8, w9
        if (ArmCondition.NE) goto B3;

    B5:
        if (x9 == 0) goto B7;
        CallIndirect(x10);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void RemoveAllAndAddListener(ToolInputHandler.OnClickEvent onClickEvent, ToolInputHandler.OnLongPressEvent onLongPressEvent, ToolInputHandler.OnDragEvent onDragEvent, ToolInputHandler.OnPointerDownEvent onPointerDownEvent, ToolInputHandler.OnPointerUpEvent onPointerUpEvent, ToolInputHandler.OnPinchEvent onPinchEvent)
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.MusicScoreMaker.Ingame.Input.ToolInputHandler.AddListener);
    }

    public void RemoveAllListeners()
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private void ResetPointerEventData()
    {
        UnresolvedCall();
        return;
    }

    public void SetActive(bool value)
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    private void SetPointerEventData(PointerEventData eventData)
    {
        UnresolvedCall();
        if (x20 == 0) goto B2;
        return;

    B2:
        UnresolvedCall();
    }

    private void Update()
    {
        if (x8 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, s1
        if (ArmCondition.MI) goto B7;
        if (x8 == 0) goto B7;
        CallIndirect(x9);

    B7:

    B8:
        TailCall(Sekai.MusicScoreMaker.Ingame.Input.ToolInputHandler.DetectPinch);
    }

    private void add__onClickEvent(ToolInputHandler.OnClickEvent value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        goto B4;

    B3:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B7;

    B4:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B3;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B3;
        UnresolvedCall();

    B7:
        return;
    }

    private void add__onDragEvent(ToolInputHandler.OnDragEvent value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        goto B4;

    B3:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B7;

    B4:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B3;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B3;
        UnresolvedCall();

    B7:
        return;
    }

    private void add__onLongPressEvent(ToolInputHandler.OnLongPressEvent value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        goto B4;

    B3:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B7;

    B4:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B3;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B3;
        UnresolvedCall();

    B7:
        return;
    }

    private void add__onPinchEvent(ToolInputHandler.OnPinchEvent value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        goto B4;

    B3:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B7;

    B4:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B3;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B3;
        UnresolvedCall();

    B7:
        return;
    }

    private void add__onPointerDownEvent(ToolInputHandler.OnPointerDownEvent value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        goto B4;

    B3:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B7;

    B4:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B3;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B3;
        UnresolvedCall();

    B7:
        return;
    }

    private void add__onPointerUpEvent(ToolInputHandler.OnPointerUpEvent value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        goto B4;

    B3:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B7;

    B4:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B3;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B3;
        UnresolvedCall();

    B7:
        return;
    }

    private void remove__onClickEvent(ToolInputHandler.OnClickEvent value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        goto B4;

    B3:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B7;

    B4:
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B3;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B3;
        UnresolvedCall();

    B7:
        return;
    }

    private void remove__onDragEvent(ToolInputHandler.OnDragEvent value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        goto B4;

    B3:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B7;

    B4:
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B3;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B3;
        UnresolvedCall();

    B7:
        return;
    }

    private void remove__onLongPressEvent(ToolInputHandler.OnLongPressEvent value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        goto B4;

    B3:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B7;

    B4:
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B3;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B3;
        UnresolvedCall();

    B7:
        return;
    }

    private void remove__onPinchEvent(ToolInputHandler.OnPinchEvent value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        goto B4;

    B3:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B7;

    B4:
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B3;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B3;
        UnresolvedCall();

    B7:
        return;
    }

    private void remove__onPointerDownEvent(ToolInputHandler.OnPointerDownEvent value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        goto B4;

    B3:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B7;

    B4:
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B3;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B3;
        UnresolvedCall();

    B7:
        return;
    }

    private void remove__onPointerUpEvent(ToolInputHandler.OnPointerUpEvent value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        goto B4;

    B3:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B7;

    B4:
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B3;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B3;
        UnresolvedCall();

    B7:
        return;
    }

}
