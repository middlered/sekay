// Sekai.UserMvDeckData
namespace Sekai;

class UserMvDeckData
{
    public UserMvDeckData()
    {
        CallConstructor<System.Object>(/* … */);
        UserMvDeckData.CreateUserMvDeck(/* … */);
        TailCall(Unresolved);
    }

    private UserMvDeck[] CreateUserMvDeck()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UserMvDeck>(/* … */);
        if (x19 == 0) goto B36;
        if (x20 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B35;

    B5:
        if (w8 == 0) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UserMvDeck>(/* … */);
        if (x20 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B35;

    B8:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UserMvDeck>(/* … */);
        if (x20 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B35;

    B11:
        // cmp x8, #3
        if (ArmCondition.LO) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UserMvDeck>(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B35;

    B14:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UserMvDeck>(/* … */);
        if (x20 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B35;

    B17:
        // cmp x8, #5
        if (ArmCondition.LO) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UserMvDeck>(/* … */);
        if (x20 == 0) goto B20;
        UnresolvedCall();
        if (x0 == 0) goto B35;

    B20:
        // cmp x8, #6
        if (ArmCondition.LO) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UserMvDeck>(/* … */);
        if (x20 == 0) goto B23;
        UnresolvedCall();
        if (x0 == 0) goto B35;

    B23:
        // cmp x8, #7
        if (ArmCondition.LO) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UserMvDeck>(/* … */);
        if (x20 == 0) goto B26;
        UnresolvedCall();
        if (x0 == 0) goto B35;

    B26:
        // tst w8, #0xfffffff8
        if (ArmCondition.EQ) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UserMvDeck>(/* … */);
        if (x20 == 0) goto B29;
        UnresolvedCall();
        if (x0 == 0) goto B35;

    B29:
        // cmp x8, #9
        if (ArmCondition.LO) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UserMvDeck>(/* … */);
        if (x20 == 0) goto B32;
        UnresolvedCall();
        if (x0 == 0) goto B35;

    B32:
        // cmp x8, #0xa
        if (ArmCondition.LO) goto B34;
        UnresolvedCall();
        return Result();

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();

    B36:
        UnresolvedCall();
    }

    public static void Delete()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        PersistentDataUtility.Delete<__Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        TailCall(Unresolved);
    }

    public static void DeleteCache()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        TailCall(Unresolved);
    }

    public static UserMvDeckData LoadFromStorage()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (x0 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 != 0) goto B2;

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        PersistentDataUtility.Load<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B9;
        if (x8 == 0) goto B10;

    B11:
        UnresolvedCall();
        return Result();

    B9:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UserMvDeckData.CreateUserMvDeck(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B11;

    B10:
        UserMvDeckData.CreateUserMvDeck(/* … */);
        UnresolvedCall();
        goto B11;
    }

    public static void SaveToStorage(UserMvDeckData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        PersistentDataUtility.Save<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);
    }

    private void SetDefaultValueIfNeeded()
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UserMvDeckData.CreateUserMvDeck(/* … */);
        TailCall(Unresolved);
    }

    public UserMvDeck[] get_UserMvDecks()
    {
        return Result();
    }

    public void set_UserMvDecks(UserMvDeck[] value)
    {
        TailCall(Unresolved);
    }

}
