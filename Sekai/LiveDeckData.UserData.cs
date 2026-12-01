// Sekai.LiveDeckData.UserData
namespace Sekai;

class LiveDeckData.UserData
{
    public UserData(UserChallengeLiveSoloDeck userChallengeLiveSoloDeck)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B28;
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B33;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B33;

    B12:
        UnresolvedCall();

    B33:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if ((w8 & (1UL << 0)) == 0) goto B16;
        goto B36;

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B36;

    B16:
        UnresolvedCall();

    B36:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B19;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if ((w8 & (1UL << 0)) == 0) goto B20;
        goto B39;

    B19:
        if ((w8 & (1UL << 0)) != 0) goto B39;

    B20:
        UnresolvedCall();

    B39:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B23;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if ((w8 & (1UL << 0)) == 0) goto B24;
        goto B42;

    B23:
        if ((w8 & (1UL << 0)) != 0) goto B42;

    B24:
        UnresolvedCall();

    B42:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B45;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if ((w8 & (1UL << 0)) == 0) goto B46;
        goto B47;

    B45:
        if ((w8 & (1UL << 0)) != 0) goto B47;

    B46:
        UnresolvedCall();

    B47:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B27;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        return Result();

    B27:
        return Result();

    B28:
        UnresolvedCall();
    }

    public UserData(UserDeck userDeck)
    {
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B2;
        UnresolvedCall();
        return Result();

    B2:
        UnresolvedCall();
    }

    public int get_CharacterId()
    {
        return Result();
    }

    public int get_DeckId()
    {
        return Result();
    }

    public string get_DeckName()
    {
        return Result();
    }

    public int get_Leader()
    {
        return Result();
    }

    public int get_Member1()
    {
        return Result();
    }

    public int get_Member2()
    {
        return Result();
    }

    public int get_Member3()
    {
        return Result();
    }

    public int get_Member4()
    {
        return Result();
    }

    public int get_Member5()
    {
        return Result();
    }

    public int get_SubLeader()
    {
        return Result();
    }

    public void set_CharacterId(int value)
    {
        return;
    }

    public void set_DeckId(int value)
    {
        return;
    }

    public void set_DeckName(string value)
    {
        TailCall(Unresolved);
    }

    public void set_Leader(int value)
    {
        return;
    }

    public void set_Member1(int value)
    {
        return;
    }

    public void set_Member2(int value)
    {
        return;
    }

    public void set_Member3(int value)
    {
        return;
    }

    public void set_Member4(int value)
    {
        return;
    }

    public void set_Member5(int value)
    {
        return;
    }

    public void set_SubLeader(int value)
    {
        return;
    }

}
