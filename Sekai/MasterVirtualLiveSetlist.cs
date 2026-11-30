// Sekai.MasterVirtualLiveSetlist
namespace Sekai;

class MasterVirtualLiveSetlist
{
    public MasterVirtualLiveSetlist()
    {
        TailCall(System.Object..ctor);
    }

    public int[] get_Character3dIds()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        if (w8 == 0) goto B7;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x19 == 0) goto B34;
        UnresolvedCall();

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        if (w8 == 0) goto B12;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x19 == 0) goto B34;
        UnresolvedCall();

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        if (w8 == 0) goto B17;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x19 == 0) goto B34;
        UnresolvedCall();

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        if (w8 == 0) goto B22;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x19 == 0) goto B34;
        UnresolvedCall();

    B22:
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        if (w8 == 0) goto B27;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x19 == 0) goto B34;
        UnresolvedCall();

    B27:
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        if (w8 == 0) goto B32;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x19 == 0) goto B34;
        UnresolvedCall();
        goto B33;

    B32:
        if (x19 == 0) goto B34;

    B33:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        return Result();

    B34:
        UnresolvedCall();
    }

    public VirtualLiveSetlistType get_VirtualLiveSetlistType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}
