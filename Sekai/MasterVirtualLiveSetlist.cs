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
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B35:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B39;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x20 == 0) goto B34;
        UnresolvedCall();

    B39:
        if ((w8 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();

    B40:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B43;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x20 == 0) goto B34;
        UnresolvedCall();

    B43:
        if ((w8 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();

    B44:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B47;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x20 == 0) goto B34;
        UnresolvedCall();

    B47:
        if ((w8 & (1UL << 0)) != 0) goto B48;
        UnresolvedCall();

    B48:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B51;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x20 == 0) goto B34;
        UnresolvedCall();

    B51:
        if ((w8 & (1UL << 0)) != 0) goto B52;
        UnresolvedCall();

    B52:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B55;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x20 == 0) goto B34;
        UnresolvedCall();

    B55:
        if ((w8 & (1UL << 0)) != 0) goto B56;
        UnresolvedCall();

    B56:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B59;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x20 == 0) goto B34;
        UnresolvedCall();
        goto B33;

    B59:
        if (x20 == 0) goto B34;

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
