// Sekai.StampMissionSelectCardLocalCacheData
namespace Sekai;

class StampMissionSelectCardLocalCacheData
{
    public StampMissionSelectCardLocalCacheData()
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public static void Delete()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        PersistentDataUtility.Delete<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);
    }

    public bool Equals(List<UserPanelMissionSheet> cards)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp x9, #0
        // cmp x8, #0
        // ccmp x20, #0, #4, ne
        if (ArmCondition.EQ) goto B33;
        // cmp w8, w9
        if (ArmCondition.NE) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B31;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B30:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        if (x8 != 0) goto B5;

    B31:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B32:
        goto B33;

    B15:

    B33:
        return Result();

    B17:
        UnresolvedCall();
        goto B19;

    B18:
        UnresolvedCall();

    B19:
        goto B25;
        goto B25;
        goto B25;
        goto B25;
        goto B25;
        goto B25;

    B25:
        // cmp w1, #1
        if (ArmCondition.NE) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B28;
        goto B32;

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static StampMissionSelectCardLocalCacheData LoadFromStorage()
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
        if (x19 != 0) goto B9;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();

    B9:
        UnresolvedCall();
        return Result();
    }

    public static void SaveToStorage(StampMissionSelectCardLocalCacheData data)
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

    public UserPanelMissionCampaign get_campain()
    {
        return Result();
    }

    public List<UserPanelMissionSheet> get_selectedCards()
    {
        return Result();
    }

    public void set_campain(UserPanelMissionCampaign value)
    {
        TailCall(Unresolved);
    }

    public void set_selectedCards(List<UserPanelMissionSheet> value)
    {
        TailCall(Unresolved);
    }

}
