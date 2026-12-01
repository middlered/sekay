// Sekai.MusicScoreMaker.Ingame.Input.ToolInputHandler.OnPinchEvent
namespace Sekai.MusicScoreMaker.Ingame.Input;

class ToolInputHandler.OnPinchEvent
{
    public OnPinchEvent(object object, IntPtr method)
    {
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B3;
        // cmp w22, #1
        if (ArmCondition.NE) goto B4;
        goto B5;

    B3:
        if (x20 == 0) goto B6;

    B4:

    B5:
        return Result();

    B6:
        UnresolvedCall();
        UnresolvedCall();
    }

    public virtual IAsyncResult BeginInvoke(float pinchDelta, AsyncCallback callback, object object)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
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

    public virtual void Invoke(float pinchDelta)
    {
        TailJumpIndirect(x2);
    }

}
