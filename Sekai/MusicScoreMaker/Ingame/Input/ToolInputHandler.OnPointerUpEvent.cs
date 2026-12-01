// Sekai.MusicScoreMaker.Ingame.Input.ToolInputHandler.OnPointerUpEvent
namespace Sekai.MusicScoreMaker.Ingame.Input;

class ToolInputHandler.OnPointerUpEvent
{
    public OnPointerUpEvent(object object, IntPtr method)
    {
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B3;
        // cmp w22, #3
        if (ArmCondition.NE) goto B9;
        goto B11;

    B3:
        // cmp w22, #2
        if (ArmCondition.NE) goto B8;
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        if (w21 == 0) goto B13;
        if (w0 == 0) goto B15;
        goto B11;

    B8:
        if (x21 == 0) goto B17;

    B9:
        goto B12;

    B10:

    B11:

    B12:
        return Result();

    B13:
        if (w0 == 0) goto B16;
        goto B11;

    B15:
        goto B11;

    B16:
        goto B11;

    B17:
        UnresolvedCall();
        UnresolvedCall();
    }

    public virtual IAsyncResult BeginInvoke(PointerEventData eventData, bool isLongPress, bool isDragging, AsyncCallback callback, object object)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.NE) goto B4;
        return Result();

    B4:
        UnresolvedCall();
    }

    public virtual void EndInvoke(IAsyncResult result)
    {
        TailCall(Unresolved);
    }

    public virtual void Invoke(PointerEventData eventData, bool isLongPress, bool isDragging)
    {
        TailJumpIndirect(x5);
    }

}
