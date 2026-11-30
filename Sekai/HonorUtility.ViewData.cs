// Sekai.HonorUtility.ViewData
namespace Sekai;

class HonorUtility.ViewData
{
    public ViewData()
    {
        TailCall(System.Object..ctor);
    }

    public ViewData(MasterBondsHonor master, UserBondsHonor userHonor)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x22 != 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B26;
        if (x0 == 0) goto B26;
        UserDataManager.GetBondHonor(/* … */);

    B6:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        UserDataManager.GetHonorMissionMap(/* … */);
        if (x0 == 0) goto B26;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B26;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        if (x20 == 0) goto B17;
        if (w8 == 0) goto B18;
        if (x21 != 0) goto B22;
        goto B19;

    B15:
        if (x8 == 0) goto B26;

    B17:
        return Result();

    B18:
        UnresolvedCall();
        if (x21 != 0) goto B22;

    B19:
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B22:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        if ((w0 & (1UL << 31)) != 0) goto B25;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B26;
        return Result();

    B25:
        return Result();

    B26:
        UnresolvedCall();
    }

    public ViewData(MasterHonor master, UserHonor userHonor)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x21 != 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B32;
        if (x0 == 0) goto B32;
        UserDataManager.GetHonor(/* … */);

    B6:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        UserDataManager.GetHonorMissionMap(/* … */);
        if (x0 == 0) goto B32;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B32;
        MasterHonor.GetBonus(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        if (x21 == 0) goto B25;
        if (w8 == 0) goto B18;
        if (x22 != 0) goto B22;
        goto B19;

    B15:
        if (x0 == 0) goto B32;
        MasterHonor.GetBonus(/* … */);
        if (x8 != 0) goto B26;
        goto B30;

    B18:
        UnresolvedCall();
        if (x22 != 0) goto B22;

    B19:
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B22:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        if ((w0 & (1UL << 31)) != 0) goto B29;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B32;

    B25:
        if (x8 == 0) goto B30;

    B26:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B32;
        if (x0 == 0) goto B32;
        MasterDataManager.GetMasterHonorGroup(/* … */);
        goto B31;

    B29:
        if (x8 != 0) goto B26;

    B30:

    B31:
        UnresolvedCall();
        return Result();

    B32:
        UnresolvedCall();
    }

    public HonorRarity GetHonorRarity()
    {
        // Generated implementations: 2, 84 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B21;
        _ = MasterHonor.Rarity;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        if (w8 == 0) goto B8;
        if (x0 == 0) goto B21;
        _ = MasterHonor.Rarity;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        return Result();

    B8:
        if (x9 == 0) goto B12;
        if (x8 == 0) goto B21;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B20;
        goto B21;

    B12:
        if (x8 == 0) goto B21;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x20 != 0) goto B19;
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B19:
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B21;

    B20:
        _ = MasterHonorLevel.HonorRarity;
        return Result();

    B21:
        UnresolvedCall();
    }

    public MasterBondsHonor get_BondsMasterData()
    {
        return Result();
    }

    public UserBondsHonor get_BondsUserData()
    {
        return Result();
    }

    public HonorSlot get_EquipSlot()
    {
        return Result();
    }

    public MasterHonorGroup get_HonorGroup()
    {
        return Result();
    }

    public bool get_IsNothing()
    {
        return Result();
    }

    public MasterHonor get_MasterData()
    {
        return Result();
    }

    public long get_SortKeyBonus()
    {
        return Result();
    }

    public long get_SortKeyObtainedAt()
    {
        return Result();
    }

    public UserHonor get_UserData()
    {
        return Result();
    }

    public UserHonorMission[] get_UserHonorMissions()
    {
        return Result();
    }

    public void set_EquipSlot(HonorSlot value)
    {
        return;
    }

    public void set_IsNothing(bool value)
    {
        return;
    }

    public void set_SortKeyBonus(long value)
    {
        return;
    }

    public void set_SortKeyObtainedAt(long value)
    {
        return;
    }

    // Generated implementations without a unique parent method: 4.
}
