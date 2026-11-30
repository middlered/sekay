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
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        if (w8 == 0) goto B7;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;

    B7:
        if (x19 == 0) goto B22;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        if (w8 == 0) goto B12;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        if (w8 == 0) goto B16;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        if (w8 == 0) goto B20;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;

    B20:

    B21:
        return Result();

    B22:
        UnresolvedCall();
    }

}
