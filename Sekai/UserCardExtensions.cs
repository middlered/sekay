// Sekai.UserCardExtensions
namespace Sekai;

class UserCardExtensions
{
    public static CardEpisodeStatus EpisodeStatus(UserCard self)
    {
        UserCardExtensions.UserCardEpisodeFirst(/* … */);
        if (x0 == 0) goto B3;
        UserCardExtensions.UserCardEpisodeSecond(/* … */);
        if (x0 == 0) goto B3;
        // cmp w20, #3
        // cmp w10, #3
        // cmp w8, #0
        // cmp w9, #0
        return Result();

    B3:
        UnresolvedCall();
    }

    public static bool IsSkipOrFast(UserCard self)
    {
        UserCardExtensions.UserCardEpisodeFirst(/* … */);
        if (x0 == 0) goto B10;
        // cmp w8, #3
        if (ArmCondition.NE) goto B4;
        UserCardExtensions.UserCardEpisodeFirst(/* … */);
        if (x0 == 0) goto B10;
        // cmp w8, #0
        goto B5;

    B4:

    B5:
        UserCardExtensions.UserCardEpisodeSecond(/* … */);
        if (x0 == 0) goto B10;
        // cmp w8, #3
        if (ArmCondition.NE) goto B9;
        UserCardExtensions.UserCardEpisodeSecond(/* … */);
        if (x0 == 0) goto B10;
        // cmp w8, #0
        return Result();

    B9:
        // cmp w8, #0
        return Result();

    B10:
        UnresolvedCall();
    }

    public static UserCardEpisode UserCardEpisodeFirst(UserCard self)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        if (x8 == 0) goto B5;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B5:
        if ((w9 & (1UL << 0)) != 0) goto B9;

    B6:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B8:
        if ((w9 & (1UL << 0)) == 0) goto B6;

    B9:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #0
        if (ArmCondition.LE) goto B16;
        if (x19 == 0) goto B17;
        if (x8 == 0) goto B17;
        if (w9 == 0) goto B18;
        return Result();

    B16:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        return Result();

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
    }

    public static UserCardEpisode UserCardEpisodeSecond(UserCard self)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        if (x8 == 0) goto B5;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B5:
        if ((w9 & (1UL << 0)) != 0) goto B9;

    B6:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B8:
        if ((w9 & (1UL << 0)) == 0) goto B6;

    B9:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LE) goto B16;
        if (x19 == 0) goto B17;
        if (x8 == 0) goto B17;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B18;
        return Result();

    B16:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        return Result();

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
    }

}
