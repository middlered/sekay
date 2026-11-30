// Sekai.SoundManager.DestroyPlayerHandler
namespace Sekai;

class SoundManager.DestroyPlayerHandler
{
    public DestroyPlayerHandler(object object, IntPtr method)
    {
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B3;
        // cmp w22, #1
        if (ArmCondition.NE) goto B5;
        goto B7;

    B3:
        if (w22 == 0) goto B6;
        if (x20 == 0) goto B9;

    B5:
        goto B8;

    B6:

    B7:

    B8:
        return Result();

    B9:
        UnresolvedCall();
        UnresolvedCall();
    }

    public virtual IAsyncResult BeginInvoke(string playerName, AsyncCallback callback, object object)
    {
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.NE) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public virtual void EndInvoke(IAsyncResult result)
    {
        TailCall(Unresolved);
    }

    public virtual void Invoke(string playerName)
    {
        TailJumpIndirect(x3);
    }

}
