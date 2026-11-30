// Sekai.MusicShop.VocalTypeFilteredData
namespace Sekai.MusicShop;

class VocalTypeFilteredData
{
    public VocalTypeFilteredData()
    {
        TailCall(System.Object..ctor);
    }

    public VocalTypeFilteredData(VocalTypeFilteredData filteredData)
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

    B2:
        CallConstructor<System.Object>(/* … */);
        CharacterUtility.GetUnitCharacters(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x22 != 0) goto B8;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B8:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMasterGameCharacterList(/* … */);
        if (w8 == 0) goto B12;
        if (x22 != 0) goto B16;
        goto B13;

    B12:
        UnresolvedCall();
        if (x22 != 0) goto B16;

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B18;
        System.Linq.Enumerable.ToHashSet<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return Result();

    B18:
        UnresolvedCall();
    }

    public void Setup()
    {
        // Generated implementations: 2, 56 bytes total.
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
        CharacterUtility.GetUnitCharacters(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x21 != 0) goto B8;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B8:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B22;
        UnresolvedCall();
        if (x8 != 0) goto B11;
        System.Linq.Enumerable.ToHashSet<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();

    B11:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        MasterDataManager.GetMasterGameCharacterList(/* … */);
        if (w8 == 0) goto B15;
        if (x21 != 0) goto B19;
        goto B16;

    B15:
        UnresolvedCall();
        if (x21 != 0) goto B19;

    B16:
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B19:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B21;
        return;

    B21:
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);

    B22:
        UnresolvedCall();
    }

    public bool get_IsAllSekaiCharacter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (x9 == 0) goto B5;
        // cmp w9, w8
        return Result();

    B5:
        UnresolvedCall();
    }

    public bool get_IsAllVirtualSingerCharacter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        if (x9 == 0) goto B7;
        // cmp w9, w8
        if (ArmCondition.NE) goto B6;
        // cmp w8, #0
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public bool get_IsAllVirtualSingerGameCharacter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (x9 == 0) goto B5;
        // cmp w9, w8
        return Result();

    B5:
        UnresolvedCall();
    }

    private int[] get_SekaiCharacterAllIds()
    {
        return Result();
    }

    private int[] get_VirtualSingerGameCharacterAllIds()
    {
        return Result();
    }

    private void set_SekaiCharacterAllIds(int[] value)
    {
        TailCall(Unresolved);
    }

    private void set_VirtualSingerGameCharacterAllIds(int[] value)
    {
        TailCall(Unresolved);
    }

    // Generated implementations without a unique parent method: 2.
}
