// Sekai.TalkWindow.CheckAutoModeTalkNextHandler
namespace Sekai;

class TalkWindow.CheckAutoModeTalkNextHandler
{
    public CheckAutoModeTalkNextHandler(object object, IntPtr method)
    {
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B3;
        if (w22 != 0) goto B4;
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

    public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object)
    {
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.NE) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public virtual bool EndInvoke(IAsyncResult result)
    {
        UnresolvedCall();
        if (x0 == 0) goto B2;
        UnresolvedCall();
        return Result();

    B2:
        UnresolvedCall();
    }

    public virtual bool Invoke()
    {
        TailJumpIndirect(x2);
    }

}
