// Sekai.Mysekai.Multi.AvatarInfoData
namespace Sekai.Mysekai.Multi;

class AvatarInfoData
{
    public AvatarInfoData()
    {
        TailCall(System.Object..ctor);
    }

    public AvatarInfoData(UserAvatar userAvatar)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B21;
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B25;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        goto B7;

    B25:

    B7:
        if (x19 == 0) goto B22;
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if ((w8 & (1UL << 0)) == 0) goto B13;
        goto B31;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B31;

    B13:
        UnresolvedCall();

    B31:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if ((w8 & (1UL << 0)) == 0) goto B17;
        goto B34;

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B34;

    B17:
        UnresolvedCall();

    B34:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B36;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        goto B20;

    B36:

    B20:

    B21:
        return Result();

    B22:
        UnresolvedCall();
    }

}
