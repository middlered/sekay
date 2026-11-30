// Sekai.UserVirtualLiveAction
namespace Sekai;

class UserVirtualLiveAction
{
    public UserVirtualLiveAction()
    {
        TailCall(System.Object..ctor);
    }

    public bool Equals(UserVirtualLiveAction target)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B34;
        if (x19 == 0) goto B34;
        if (x8 == 0) goto B34;
        // cmp w9, w8
        if (ArmCondition.NE) goto B13;

    B7:
        // cmp w21, w8
        if (ArmCondition.GE) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B34;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B34;
        CallIndirect(x9);
        if (w0 == 0) goto B14;
        if (x0 != 0) goto B7;
        goto B34;

    B13:

    B14:
        return Result();

    B15:
        if (x0 == 0) goto B34;
        if (x8 == 0) goto B34;
        // cmp w9, w8
        if (ArmCondition.NE) goto B37;

    B19:
        // cmp w21, w8
        if (ArmCondition.GE) goto B25;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B34;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B34;
        CallIndirect(x9);
        if (w0 == 0) goto B14;
        if (x0 != 0) goto B19;
        goto B34;

    B25:
        if (x0 == 0) goto B34;
        if (x8 == 0) goto B34;
        // cmp w9, w8
        if (ArmCondition.NE) goto B37;

    B29:
        // cmp w21, w8
        if (ArmCondition.GE) goto B35;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B34;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B34;
        CallIndirect(x9);
        if (w0 == 0) goto B14;
        if (x0 != 0) goto B29;

    B34:
        UnresolvedCall();

    B35:
        // cmp w8, w9
        if (ArmCondition.NE) goto B37;
        // cmp w8, w9
        return Result();

    B37:
        return Result();
    }

}
