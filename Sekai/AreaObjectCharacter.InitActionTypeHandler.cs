// Sekai.AreaObjectCharacter.InitActionTypeHandler
namespace Sekai;

class AreaObjectCharacter.InitActionTypeHandler
{
    public InitActionTypeHandler(object object, IntPtr method)
    {
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B3;
        // cmp w22, #3
        if (ArmCondition.NE) goto B20;
        goto B22;

    B3:
        // cmp w22, #2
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

    public virtual IAsyncResult BeginInvoke(ActionSetDetailPlayer player, float progressTime, ActionSetPath currentPath, AsyncCallback callback, object object)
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

    public virtual void Invoke(ActionSetDetailPlayer player, float progressTime, ActionSetPath currentPath)
    {
        TailJumpIndirect(x4);
    }

}
