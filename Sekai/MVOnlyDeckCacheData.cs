// Sekai.MVOnlyDeckCacheData
namespace Sekai;

class MVOnlyDeckCacheData
{
    public MVOnlyDeckCacheData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        MVOnlyDeckCacheData.SetupMVOnlyDeckCharacterDatas(/* … */);
        UnresolvedCall();
        MVOnlyDeckCacheData.SetupMVOnlyDeckCostumeDatas(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<MVOnlyDeckFixCostumeLocalData>(/* … */);
        TailCall(Unresolved);
    }

    public static void DeleteCache()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        TailCall(Unresolved);
    }

    public static void DeleteSettings()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B4:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        PersistentDataUtility.Save<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);
    }

    public UnitType GetMVOnlyDeckFixCostumeUnitType(MasterGameCharacter character, MasterCard card)
    {
        MVOnlyDeckCacheData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B16;
        if (x0 == 0) goto B16;
        _ = MVOnlyDeckFixCostumeLocalData.IsValid;
        if (w0 == 0) goto B7;
        if (x8 == 0) goto B16;
        if (x19 == 0) goto B16;
        // cmp w9, w10
        if (ArmCondition.NE) goto B8;
        return Result();

    B7:
        if (x19 == 0) goto B16;

    B8:
        _ = MasterGameCharacter.SupportUnitType;
        if (w0 == 0) goto B14;
        // cmp w0, #2
        if (ArmCondition.EQ) goto B14;
        // cmp w0, #1
        if (ArmCondition.NE) goto B15;
        if (x20 == 0) goto B14;
        if (w0 == 0) goto B14;
        return Result();

    B14:
        return Result();

    B15:
        return Result();

    B16:
        UnresolvedCall();
    }

    public UnitType GetUnitType(MasterGameCharacter character, MasterCard card)
    {
        if (x1 == 0) goto B9;
        _ = MasterGameCharacter.SupportUnitType;
        if (w0 == 0) goto B7;
        // cmp w0, #2
        if (ArmCondition.EQ) goto B7;
        // cmp w0, #1
        if (ArmCondition.NE) goto B8;
        if (x20 == 0) goto B7;
        if (w0 == 0) goto B7;
        return Result();

    B7:
        return Result();

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    public static void InitMVOnlyDeckCache()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        MVOnlyDeckCacheData.LoadFromStorage(/* … */);
        MVOnlyDeckCacheData.SetupMVOnlyDeckCharacterDatas(/* … */);
        if (x19 == 0) goto B8;
        UnresolvedCall();
        MVOnlyDeckCacheData.SetupMVOnlyDeckCostumeDatas(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<MVOnlyDeckFixCostumeLocalData>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        PersistentDataUtility.Save<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    public static MVOnlyDeckCacheData LoadFromStorage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        return Result();

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        PersistentDataUtility.Load<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 != 0) goto B10;
        UnresolvedCall();
        CallConstructor<MVOnlyDeckCacheData>(/* … */);
        if (x19 == 0) goto B9;

    B10:
        MVOnlyDeckCacheData.SetDefaultValueIfNeeded(/* … */);
        UnresolvedCall();
        return Result();

    B9:
        UnresolvedCall();
    }

    public static void ResetMVOnlyDeckCostumeForMember(int memberIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        MVOnlyDeckCacheData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B19;
        if (x23 == 0) goto B19;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;

    B6:
        if (x9 == 0) goto B19;
        // cmp w9, w20
        if (ArmCondition.EQ) goto B14;
        // cmp w8, w24
        if (ArmCondition.NE) goto B6;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        PersistentDataUtility.Save<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);

    B14:
        UnresolvedCall();
        CallConstructor<MVOnlyDeckCostumeLocalData>(/* … */);
        if (x22 == 0) goto B16;
        UnresolvedCall();
        if (x0 == 0) goto B21;

    B16:
        // cmp w24, w8
        if (ArmCondition.HS) goto B20;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static MVOnlyDeckCacheData SaveIsMusicVideoUseOnlyDeck(bool isMusicVideoUseOnlyDeck)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        MVOnlyDeckCacheData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        MVOnlyDeckCacheData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B7;
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        PersistentDataUtility.Save<__Il2CppFullySharedGenericType>(/* … */);
        MVOnlyDeckCacheData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B7:
        UnresolvedCall();
    }

    public static MVOnlyDeckCacheData SaveMVOnlyDeckCacheData(MVOnlyDeckFixCostumeLocalData mvOnlyDeckFixCostume)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        MVOnlyDeckCacheData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B10;
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        MVOnlyDeckCacheData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B10;
        UnresolvedCall();
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        PersistentDataUtility.Save<__Il2CppFullySharedGenericType>(/* … */);
        MVOnlyDeckCacheData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B10:
        UnresolvedCall();
    }

    public static void SaveToStorage(MVOnlyDeckCacheData data)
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
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (x8 == 0) goto B6;

    B2:
        if (x8 == 0) goto B7;

    B3:
        if (x8 == 0) goto B8;

    B4:
        return;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B2;

    B6:
        MVOnlyDeckCacheData.SetupMVOnlyDeckCharacterDatas(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B7:
        MVOnlyDeckCacheData.SetupMVOnlyDeckCostumeDatas(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B4;

    B8:
        UnresolvedCall();
        CallConstructor<MVOnlyDeckFixCostumeLocalData>(/* … */);
        TailCall(Unresolved);
    }

    public static MVOnlyDeckCharacterLocalData[] SetupMVOnlyDeckCharacterDatas()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;

    B5:
        UnresolvedCall();
        CallConstructor<MVOnlyDeckCharacterLocalData>(/* … */);
        if (x22 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B11;

    B7:
        // cmp x20, x8
        if (ArmCondition.HS) goto B10;
        UnresolvedCall();
        // cmp x20, x8
        if (ArmCondition.LT) goto B5;

    B9:
        return Result();

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();
    }

    public static MVOnlyDeckCostumeLocalData[] SetupMVOnlyDeckCostumeDatas()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;

    B5:
        UnresolvedCall();
        CallConstructor<MVOnlyDeckCostumeLocalData>(/* … */);
        if (x22 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B11;

    B7:
        // cmp x20, x8
        if (ArmCondition.HS) goto B10;
        UnresolvedCall();
        // cmp x20, x8
        if (ArmCondition.LT) goto B5;

    B9:
        return Result();

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();
    }

    public bool get_IsMusicVideoUseOnlyDeck()
    {
        return Result();
    }

    public MVOnlyDeckCharacterLocalData[] get_MVOnlyDeckCharacterDatas()
    {
        return Result();
    }

    public MVOnlyDeckCostumeLocalData[] get_MVOnlyDeckCostumeDatas()
    {
        return Result();
    }

    public MVOnlyDeckFixCostumeLocalData get_MVOnlyDeckFixCostume()
    {
        return Result();
    }

    public void set_IsMusicVideoUseOnlyDeck(bool value)
    {
        return;
    }

    public void set_MVOnlyDeckCharacterDatas(MVOnlyDeckCharacterLocalData[] value)
    {
        TailCall(Unresolved);
    }

    public void set_MVOnlyDeckCostumeDatas(MVOnlyDeckCostumeLocalData[] value)
    {
        TailCall(Unresolved);
    }

    public void set_MVOnlyDeckFixCostume(MVOnlyDeckFixCostumeLocalData value)
    {
        TailCall(Unresolved);
    }

}
