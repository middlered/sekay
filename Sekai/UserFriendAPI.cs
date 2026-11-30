// Sekai.UserFriendAPI
namespace Sekai;

class UserFriendAPI
{
    public static FriendAPIErrorStatus GetErrorFrom<T1, T2>(APICore<T1, T2> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B6;

    B5:
        return Result();

    B6:
        if (x8 == 0) goto B23;
        if (x8 == 0) goto B23;
        if (x8 == 0) goto B10;

    B10:
        // cmp x8, #0
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;

    B11:
        return Result();

    B12:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        return Result();

    B14:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        return Result();

    B16:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        return Result();

    B18:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;

    B20:
        return Result();

    B21:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        System.String.op_Equality(/* … */);
        // cmp w0, #0
        return Result();

    B23:
        UnresolvedCall();
    }

}
