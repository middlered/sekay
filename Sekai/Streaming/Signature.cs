// Sekai.Streaming.Signature
namespace Sekai.Streaming;

class Signature
{
    static Signature()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    public Signature(byte signature)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (w8 == 0) goto B4;
        TailCall(Sekai.Streaming.Signature.AddSignature);

    B4:
        UnresolvedCall();
        TailCall(Sekai.Streaming.Signature.AddSignature);
    }

    private static void AddSignature(byte signature)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x0 != 0) goto B6;
        goto B18;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B18;

    B6:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B18;
        if (x0 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B20;

    B10:
        if (w8 == 0) goto B19;
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnityEngine.Debug.LogErrorFormat(/* … */);
        return;

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x0 == 0) goto B18;
        UnresolvedCall();
        return;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static bool IsValid(byte signature)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x0 == 0) goto B6;

    B3:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public byte get_Next()
    {
        return Result();
    }

    public byte get_Value()
    {
        return Result();
    }

    public static byte op_Implicit(Signature signature)
    {
        if (x0 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    private void set_Value(byte value)
    {
        return;
    }

}
