// Sekai.AreaObjectCharacter.MoveActionTypeHandler
namespace Sekai;

class AreaObjectCharacter.MoveActionTypeHandler
{
    public MoveActionTypeHandler(object object, IntPtr method)
    {
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B3;
        // cmp w22, #2
        if (ArmCondition.NE) goto B20;
        goto B22;

    B3:
        // cmp w22, #1
        if (ArmCondition.NE) goto B8;
        // cmp w8, #1
        if (ArmCondition.NE) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        if (w21 == 0) goto B12;
        if (w0 == 0) goto B24;
        goto B22;

    B8:
        if (x21 == 0) goto B16;

    B20:
        goto B10;

    B21:

    B22:

    B10:
        return Result();

    B12:
        if (w0 == 0) goto B25;
        goto B22;

    B24:
        goto B22;

    B25:
        goto B22;

    B16:
        UnresolvedCall();
        UnresolvedCall();
    }

    public virtual IAsyncResult BeginInvoke(ActionSetDetailPlayer player, ActionSetPath currentPath, AsyncCallback callback, object object)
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

    public virtual bool Invoke(ActionSetDetailPlayer player, ActionSetPath currentPath)
    {
        TailJumpIndirect(x4);
    }

}
