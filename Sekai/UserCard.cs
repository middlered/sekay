// Sekai.UserCard
namespace Sekai;

class UserCard
{
    public UserCard()
    {
        TailCall(System.Object..ctor);
    }

    public UserCard(AnotherUserCard source)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B9;
        if ((w8 & (1UL << 0)) == 0) goto B10;

    B5:
        if (w8 == 0) goto B11;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B7:
        UnresolvedCall();

    B8:
        TailCall(Unresolved);

    B9:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B10:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B11:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B7;
        goto B8;

    B13:
        UnresolvedCall();
    }

    public UserCard(UserCard source)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B5;
        goto B20;

    B5:

    B20:
        UnresolvedCall();
        UnresolvedCall();
        if (x25 == 0) goto B15;

    B21:
        // cmp x23, x8
        if (ArmCondition.GE) goto B26;
        if (x8 == 0) goto B15;
        // cmp x23, x9
        if (ArmCondition.HS) goto B17;
        UnresolvedCall();
        CallConstructor<UserCardEpisode>(/* … */);
        if (x21 == 0) goto B24;
        UnresolvedCall();
        if (x0 == 0) goto B18;

    B24:
        // cmp x23, x8
        if (ArmCondition.HS) goto B17;
        UnresolvedCall();
        if (x25 != 0) goto B21;

    B15:
        UnresolvedCall();

    B26:
        return Result();

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool get_DoneSpecialTraining()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(System.String.op_Equality);
    }

    public TrainingStatus get_TrainingStatus()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}
