// Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>
namespace Sekai;

class APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>
{
    public OnAPIEventHandler(object object, IntPtr method)
    {
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B3;
        // cmp w22, #1
        if (ArmCondition.NE) goto B5;
        goto B6;

    B3:
        if (w22 == 0) goto B17;
        if (x21 == 0) goto B16;

    B5:

    B6:
        return Result();

    B17:
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        if (w21 == 0) goto B12;
        if (w0 == 0) goto B14;
        goto B6;

    B11:
        goto B6;

    B12:
        if (w0 == 0) goto B15;
        goto B6;

    B14:
        goto B6;

    B15:
        goto B6;

    B16:
        UnresolvedCall();
        UnresolvedCall();
    }

    public virtual IAsyncResult BeginInvoke(APICore<A, B> apiCore, AsyncCallback callback, object object)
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

    public virtual void Invoke(APICore<A, B> apiCore)
    {
        TailJumpIndirect(x3);
    }

}
