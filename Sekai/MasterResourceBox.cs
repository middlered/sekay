// Sekai.MasterResourceBox
namespace Sekai;

class MasterResourceBox
{
    public MasterResourceBox()
    {
        TailCall(System.Object..ctor);
    }

    public bool IsCostumeDetails()
    {
        // Generated implementations: 1, 88 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        if (x8 == 0) goto B7;
        if (w8 == 0) goto B8;
        if (x20 != 0) goto B12;
        goto B9;

    B7:
        return Result();

    B8:
        UnresolvedCall();
        if (x20 != 0) goto B12;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B12:
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);
    }

    public bool IsExistDetails()
    {
        if (x8 == 0) goto B2;
        // cmp x8, #0
        return Result();

    B2:
        return Result();
    }

    public bool get_HasMultipleDetails()
    {
        if (x8 == 0) goto B2;
        // cmp w8, #1
        return Result();

    B2:
        return Result();
    }

}
