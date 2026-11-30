// Sekai.UserDeckModel
namespace Sekai;

class UserDeckModel
{
    public UserDeckModel(UserDeck userData)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UserDeckModel.GetMasterGameCharacterUnits(/* … */);
        TailCall(Unresolved);
    }

    public UserDeckModel(int deckId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        if (x8 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UserDeckModel.GetMasterGameCharacterUnits(/* … */);
        UnresolvedCall();
        return Result();

    B6:
        UnresolvedCall();
    }

    private MasterGameCharacterUnit GetMasterGameCharacterUnit(int member)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B10;
        if (w20 != 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B11;

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;

    B9:
        TailCall(Sekai.MasterDataManager.GetMasterGameCharacterUnit);

    B10:
        return Result();

    B11:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B9;

    B12:
        UnresolvedCall();
    }

    private Dictionary<int, MasterGameCharacterUnit> GetMasterGameCharacterUnits()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B13;
        UserDeckModel.GetMasterGameCharacterUnit(/* … */);
        if (x0 != 0) goto B14;

    B4:
        if (x8 == 0) goto B16;

    B5:
        UserDeckModel.GetMasterGameCharacterUnit(/* … */);
        if (x0 != 0) goto B17;

    B6:
        if (x8 == 0) goto B19;

    B7:
        UserDeckModel.GetMasterGameCharacterUnit(/* … */);
        if (x0 != 0) goto B20;

    B8:
        if (x8 == 0) goto B22;

    B9:
        UserDeckModel.GetMasterGameCharacterUnit(/* … */);
        if (x0 != 0) goto B23;

    B10:
        if (x8 == 0) goto B25;

    B11:
        UserDeckModel.GetMasterGameCharacterUnit(/* … */);
        if (x0 != 0) goto B26;

    B12:
        return Result();

    B13:
        UserDeckModel.GetMasterGameCharacterUnit(/* … */);
        if (x0 == 0) goto B4;

    B14:
        if (x19 == 0) goto B28;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x8 != 0) goto B5;

    B16:
        UserDeckModel.GetMasterGameCharacterUnit(/* … */);
        if (x0 == 0) goto B6;

    B17:
        if (x19 == 0) goto B28;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x8 != 0) goto B7;

    B19:
        UserDeckModel.GetMasterGameCharacterUnit(/* … */);
        if (x0 == 0) goto B8;

    B20:
        if (x19 == 0) goto B28;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x8 != 0) goto B9;

    B22:
        UserDeckModel.GetMasterGameCharacterUnit(/* … */);
        if (x0 == 0) goto B10;

    B23:
        if (x19 == 0) goto B28;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x8 != 0) goto B11;

    B25:
        UserDeckModel.GetMasterGameCharacterUnit(/* … */);
        if (x0 == 0) goto B12;

    B26:
        if (x19 == 0) goto B28;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        return Result();

    B28:
        UnresolvedCall();
    }

    public bool IsContainsCharacter(MasterCharacter2D masterCharacter2D)
    {
        // Generated implementations: 1, 448 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>);

    B4:
        UnresolvedCall();
    }

    public int get_DeckId()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public bool get_IsExists()
    {
        // cmp x8, #0
        return Result();
    }

    public int get_Leader()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public Dictionary<int, MasterGameCharacterUnit> get_MasterGameCharacterUnits()
    {
        return Result();
    }

    public int get_Member1()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public int get_Member2()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public int get_Member3()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public int get_Member4()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public int get_Member5()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public string get_Name()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        return Result();

    B5:
        return Result();
    }

    public int get_SubLeader()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public long get_UserId()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    // Generated implementations without a unique parent method: 1.
}
