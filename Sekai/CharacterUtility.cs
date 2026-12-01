// Sekai.CharacterUtility
namespace Sekai;

class CharacterUtility
{
    public CharacterUtility()
    {
        TailCall(System.Object..ctor);
    }

    public static int[] CheckedCharacterIdsToUnCheckedCharacterIds(int[] checkedCharacterIds)
    {
        // Generated implementations: 2, 136 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B13;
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

    B13:
        UnresolvedCall();
        CallConstructor<CharacterUtility.<>c__DisplayClass29_0>(/* … */);
        if (x19 == 0) goto B11;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterGameCharacterList(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x21 != 0) goto B10;
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B11:
        UnresolvedCall();
    }

    public static int[] CheckedCharacterUnitIdsToUnCheckedCharacterUnitIds(int[] checkedCharacterUnitIds)
    {
        // Generated implementations: 2, 136 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B13;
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

    B13:
        UnresolvedCall();
        CallConstructor<CharacterUtility.<>c__DisplayClass30_0>(/* … */);
        if (x19 == 0) goto B11;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        MasterDataManager.GetAllMasterGameCharacterUnit(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x21 != 0) goto B10;
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B11:
        UnresolvedCall();
    }

    public static MasterCharacter2D ConvertGameCharacterUnitToCharacter2D(int characterUnitId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMasterGameCharacterUnit(/* … */);
        if (x0 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        TailCall(Sekai.MasterDataManager.GetMasterCharacter2D);

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public static UnitType FilterTypeToUnitType(CardList.FilterUnit filterUnit)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #6
        if (ArmCondition.HS) goto B4;
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B11;
        if (x0 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B13;

    B7:
        if (w8 == 0) goto B12;
        UnresolvedCall();
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static List<int> GetAllCharacterIds()
    {
        // Generated implementations: 1, 8 bytes total.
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        MasterDataManager.GetMasterGameCharacterList(/* … */);
        if (x0 == 0) goto B19;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;
        if (x19 == 0) goto B18;

    B7:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B19;
        UnresolvedCall();
        // cmp w21, w8
        if (ArmCondition.LT) goto B7;

    B9:
        if (w8 == 0) goto B13;
        if (x20 == 0) goto B14;

    B11:
        if (x19 != 0) goto B17;
        goto B19;

    B13:
        UnresolvedCall();
        if (x20 != 0) goto B11;

    B14:
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B19;

    B17:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        return Result();

    B18:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);

    B19:
        UnresolvedCall();
    }

    public static string GetCharacterFullName(int gameCharacterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.MasterGameCharacter.get_FullName);

    B5:
        UnresolvedCall();
    }

    public static string GetCharacterName(int gameCharacterId, UnitType unitType)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;

    B6:
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B12;
        _ = MasterGameCharacter.FullName;
        CharacterUtility.IsSekaiVirtualSinger(/* … */);
        if (w0 == 0) goto B11;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnitUtility.GetName(/* … */);
        TailCall(System.String.Concat);

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

    public static string GetCharacterName(int gameCharacterUnitId)
    {
        CharacterUtility.ParseGameCharacterUnitIdOf(/* … */);
        TailCall(Sekai.CharacterUtility.GetCharacterName);
    }

    public static Color GetCharacterUnitColor(int gameCharacterUnitId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        MasterDataManager.GetMasterGameCharacterUnit(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.MasterGameCharacterUnit.get_Color);

    B5:
        UnresolvedCall();
    }

    public static UnitType GetCharacterUnitType(int gameCharacterUnitId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        MasterDataManager.GetMasterGameCharacterUnit(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.MasterGameCharacterUnit.get_UnitType);

    B5:
        UnresolvedCall();
    }

    public static CardList.FilterUnit GetFilterUnit(int gameCharacterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.CharacterUtility.UnitTypeToFilterType);

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public static int GetMasterCharacterId(int characterUnitId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterGameCharacterUnit(/* … */);
        if (x0 == 0) goto B5;

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public static MasterGameCharacterUnit GetMasterCharacterUnitId(int characterId, UnitType unitType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.MasterDataManager.GetMasterGameCharacterUnit);

    B4:
        UnresolvedCall();
    }

    public static MasterGameCharacter GetMasterGameCharacter(int charaId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.MasterDataManager.GetMasterGameCharacter);

    B4:
        UnresolvedCall();
    }

    public static string GetMikuCharacterIconSuffix(UnitType unitType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #4
        if (ArmCondition.HI) goto B4;
        return Result();

    B4:
        return Result();
    }

    public static List<MasterGameCharacter> GetUnitCharacters(UnitType unitType)
    {
        // Generated implementations: 2, 60 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B13;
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

    B13:
        UnresolvedCall();
        CallConstructor<CharacterUtility.<>c__DisplayClass22_0>(/* … */);
        if (x20 == 0) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterGameCharacterList(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x20 != 0) goto B10;
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B11:
        UnresolvedCall();
    }

    public static List<UnitType> GetUnitTypesFrom(List<int> characterIds)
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B54;
        MasterDataManager.GetMasterGameCharacterList(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B54;
        // cmp w8, #1
        if (x21 == 0) goto B52;
        if (ArmCondition.LT) goto B14;

    B7:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B54;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B54;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B11:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B54;
        if (x23 == 0) goto B54;
        UnresolvedCall();
        // cmp w22, w8
        if (ArmCondition.LT) goto B7;

    B14:
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B15:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B45;
        if ((w9 & (1UL << 0)) != 0) goto B68;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B68:
        if ((w9 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();

    B22:
        if ((w9 & (1UL << 0)) != 0) goto B69;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B26;
        goto B27;

    B69:
        if ((w9 & (1UL << 0)) != 0) goto B27;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B47;
        // cmp w21, w8
        if (ArmCondition.GE) goto B38;
        if ((w9 & (1UL << 0)) != 0) goto B70;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B33;
        goto B34;

    B70:
        if ((w9 & (1UL << 0)) != 0) goto B34;

    B33:
        UnresolvedCall();

    B34:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B48;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x19 == 0) goto B49;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;
        goto B15;

    B38:
        if ((w9 & (1UL << 0)) != 0) goto B71;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B42;
        goto B43;

    B71:
        if ((w9 & (1UL << 0)) != 0) goto B43;

    B42:
        UnresolvedCall();

    B43:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B50;
        UnresolvedCall();
        goto B15;

    B45:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B46:
        return Result();

    B47:
        UnresolvedCall();
        goto B51;

    B48:
        UnresolvedCall();
        goto B51;

    B49:
        UnresolvedCall();
        goto B51;

    B50:
        UnresolvedCall();

    B51:

    B52:
        if (ArmCondition.LT) goto B54;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);

    B54:
        UnresolvedCall();
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;

    B72:
        // cmp w1, #1
        if (ArmCondition.NE) goto B75;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B46;
        UnresolvedCall();

    B75:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static string GetVoiceName(MasterGameCharacter character, string unit, string prefix, int no)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x23 == 0) goto B22;
        _ = MasterGameCharacter.SupportUnitType;
        // cmp w8, #1
        if (ArmCondition.HI) goto B20;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B6;
        System.Enum.ToString(/* … */);

    B6:
        UnresolvedCall();
        if (x0 == 0) goto B22;
        if (x21 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B23;

    B9:
        if (w8 == 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B23;

    B12:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B21;
        UnresolvedCall();
        if (x20 == 0) goto B15;
        UnresolvedCall();
        if (x0 == 0) goto B23;

    B15:
        // cmp w8, #2
        if (ArmCondition.LS) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B18;
        UnresolvedCall();
        if (x0 == 0) goto B23;

    B18:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B21;
        UnresolvedCall();
        System.String.Format(/* … */);
        return Result();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        return Result();

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static bool IsEnabledFlipDisplay(Character2DModel character2D)
    {
        if (x0 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B9;
        if (w8 != 0) goto B8;
        _ = Character2DModel.CharacterId;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B8;
        // cmp w8, #1
        return Result();

    B8:
        return Result();

    B9:
        TailCall(Sekai.Character2DModel.get_IsEnabledFlipDisplay);

    B10:
        UnresolvedCall();
    }

    private static bool IsEnabledGameCharacterFlipDisplay(int gameCharacterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B5;
        // cmp w8, #1
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public static bool IsMiku(int characterId)
    {
        // cmp w0, #0x15
        return Result();
    }

    public static bool IsSekaiVirtualSinger(int gameCharacterId, UnitType unitType)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B6;
        goto B28;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;

    B6:
        MasterDataManager.GetMasterGameCharacterUnit(/* … */);
        if (x0 == 0) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B25;
        // cmp w8, #1
        if (ArmCondition.NE) goto B27;
        _ = MasterGameCharacterUnit.UnitType;
        // cmp w8, #5
        return Result();

    B13:
        UnresolvedCall();
        System.Enum.ToString(/* … */);
        System.String.Format(/* … */);
        if (x8 != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        if ((w8 & (1UL << 0)) == 0) goto B22;
        if (w8 == 0) goto B23;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B25:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 != 0) goto B15;
        goto B14;

    B27:
        return Result();

    B28:
        UnresolvedCall();
    }

    public static string LoadSystemVoice(MasterGameCharacter character, MasterCard card)
    {
        if (x1 == 0) goto B5;
        TailCall(Sekai.CharacterUtility.LoadSystemVoice);

    B5:
        UnresolvedCall();
    }

    public static string LoadSystemVoice(MasterGameCharacter character, string supportUnit)
    {
        if ((w8 & (1UL << 0)) == 0) goto B44;
        if ((w8 & (1UL << 0)) == 0) goto B45;

    B43:
        if (x8 != 0) goto B6;
        goto B20;

    B44:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B43;

    B45:
        UnresolvedCall();
        if (x8 == 0) goto B20;

    B6:
        if (x8 == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B18;
        if (x20 == 0) goto B21;
        _ = MasterGameCharacter.SupportUnitType;
        // cmp w0, #1
        if (ArmCondition.HI) goto B11;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;

    B11:

    B12:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        MasterDataManager.GetMasterCharacter2D(/* … */);
        if (x0 == 0) goto B18;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        AssetBundleNames.GetSystemVoiceBundleName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        SoundManager.LoadSoundBundle(/* … */);
        return Result();

    B18:

    B19:
        return Result();

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        goto B40;

    B22:
        UnresolvedCall();
        goto B40;

    B23:
        UnresolvedCall();
        goto B40;
        goto B34;
        goto B34;
        goto B34;
        goto B34;
        goto B34;
        goto B34;
        goto B34;
        goto B34;
        goto B34;
        goto B34;

    B34:
        // cmp w1, #1
        if (ArmCondition.NE) goto B41;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B39;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        CP.LogUtility.LogException(/* … */);
        UnresolvedCall();
        goto B19;

    B39:
        UnresolvedCall();
        UnresolvedCall();

    B40:
        UnresolvedCall();

    B41:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static ValueTuple<int, UnitType> ParseGameCharacterUnitIdOf(int gameCharacterUnitId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        MasterDataManager.GameCharacterUnitId2GameCharacterId(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        MasterDataManager.GameCharacterUnitId2UnitType(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B5:
        UnresolvedCall();
    }

    public static void PlaySystemVoice(MasterGameCharacter character, string unit, string prefix, int no, Action onFinished, Action<CriAtomExOutputAnalyzer> onPlay)
    {
        if ((w8 & (1UL << 0)) == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B15:
        if (x8 != 0) goto B6;
        goto B13;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B17:
        UnresolvedCall();
        if (x8 == 0) goto B13;

    B6:
        if (x8 == 0) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B10;
        CharacterUtility.GetVoiceName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        TailCall(Sekai.SoundManager.PlayVoice);

    B10:
        if (x19 == 0) goto B12;
        TailJumpIndirect(x2);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public static void PlaySystemVoice(string voiceFileName, Action onFinished, Action<CriAtomExOutputAnalyzer> onPlay)
    {
        if ((w8 & (1UL << 0)) == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B16:
        if (x8 != 0) goto B6;
        goto B13;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B18:
        UnresolvedCall();
        if (x8 == 0) goto B13;

    B6:
        if (x8 == 0) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        TailCall(Sekai.SoundManager.PlayVoice);

    B10:
        if (x19 == 0) goto B22;
        TailJumpIndirect(x2);

    B22:
        return;

    B13:
        UnresolvedCall();
    }

    public static int[] UncheckedCharacterIdsToCheckedCharacterIds(int[] uncheckedCharacterIds)
    {
        // Generated implementations: 2, 136 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B15;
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

    B15:
        UnresolvedCall();
        CallConstructor<CharacterUtility.<>c__DisplayClass27_0>(/* … */);
        if (x19 == 0) goto B13;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        MasterDataManager.GetMasterGameCharacterList(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x22 != 0) goto B10;
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        return Result();

    B12:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B13:
        UnresolvedCall();
    }

    public static int[] UncheckedCharacterUnitIdsToCheckedCharacterUnitIds(int[] uncheckedCharacterIds)
    {
        // Generated implementations: 2, 136 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B15;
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

    B15:
        UnresolvedCall();
        CallConstructor<CharacterUtility.<>c__DisplayClass28_0>(/* … */);
        if (x19 == 0) goto B13;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        MasterDataManager.GetAllMasterGameCharacterUnit(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x22 != 0) goto B10;
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        return Result();

    B12:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B13:
        UnresolvedCall();
    }

    public static CardList.FilterUnit UnitTypeToFilterType(UnitType unitType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #6
        if (ArmCondition.HS) goto B4;
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B11;
        if (x0 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B13;

    B7:
        if (w8 == 0) goto B12;
        UnresolvedCall();
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
    }

}
