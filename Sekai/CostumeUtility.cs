// Sekai.CostumeUtility
namespace Sekai;

class CostumeUtility
{
    static CostumeUtility()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        TailCall(Unresolved);
    }

    public CostumeUtility()
    {
        TailCall(System.Object..ctor);
    }

    public static bool CheckNoneCostume(int costume3dId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    public static MasterCostume3D GetAvailableHeadCostume3D(int characterId, UnitType partType, int hairCostume3dId)
    {
        // Generated implementations: 3, 404 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B14;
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

    B14:
        UnresolvedCall();
        CallConstructor<CostumeUtility.<>c__DisplayClass22_0>(/* … */);
        if (x22 == 0) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        MasterDataManager.GetMasterCostume3dModelNotAvailablePatterns(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        CostumeUtility.GetEnableCostume3DList(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x20 != 0) goto B12;
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B12:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B13:
        UnresolvedCall();
    }

    public static string GetCostumeName(int resourceId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMasterCostume3D(/* … */);
        if (x0 == 0) goto B6;
        if (x0 == 0) goto B6;
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public static string GetCostumeNameAndColor(int resourceId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        MasterDataManager.GetMasterCostume3D(/* … */);
        if (x0 == 0) goto B5;
        TailCall(System.String.Concat);

    B5:
        UnresolvedCall();
    }

    public static MasterCostume3D GetCostumeShopMainItem(MasterCostume3DShopItem shopItem)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B8;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterCostume3D(/* … */);
        if (x0 == 0) goto B6;
        return Result();

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        TailCall(Sekai.MasterDataManager.GetMasterCostume3D);

    B8:
        UnresolvedCall();
    }

    public static int GetDefaultCostumeId(int gameCharacterId, CostumePartType partType, UnitType unit)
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        MasterDataManager.GetMasterCostume3DMap(/* … */);
        if (x0 == 0) goto B27;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B27;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if ((w9 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B41:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B23;
        UnresolvedCall();
        System.Enum.Equals(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        System.Enum.ToString(/* … */);
        if (x22 == 0) goto B24;
        System.String.Equals(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        // cmp w8, w21
        if (ArmCondition.NE) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        MasterDataManager.GetMasterCostume3DModel(/* … */);
        if (x0 == 0) goto B6;
        goto B21;

    B20:

    B21:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B22:
        return Result();

    B23:
        UnresolvedCall();
        goto B26;

    B24:
        UnresolvedCall();
        goto B26;

    B25:
        UnresolvedCall();

    B26:

    B27:
        UnresolvedCall();
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;

    B42:
        // cmp w1, #1
        if (ArmCondition.NE) goto B45;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B22;
        UnresolvedCall();

    B45:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static string GetDesigner(MasterCostume3DShopItem item)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        if (w20 != 0) goto B11;
        if (w20 == 0) goto B8;

    B11:
        UnresolvedCall();
        CallConstructor<MasterCostume3DDataModel>(/* … */);
        if (x19 == 0) goto B8;
        _ = MasterCostume3DDataModel.ExistsDesigner;
        if ((w0 & (1UL << 0)) == 0) goto B8;
        TailCall(Sekai.MasterCostume3DDataModel.get_Designer);

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    public static List<MasterCostume3D> GetEnableCostume3DList(int gameCharacterId, UnitType partType)
    {
        // Generated implementations: 3, 172 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B84;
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

    B84:
        UnresolvedCall();
        CallConstructor<CostumeUtility.<>c__DisplayClass13_0>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (x22 == 0) goto B28;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        MasterDataManager.GetMasterCostume3DMap(/* … */);
        if (x0 == 0) goto B28;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x23 != 0) goto B87;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B87:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B89;
        if (x22 != 0) goto B16;
        goto B90;

    B89:
        UnresolvedCall();
        if (x22 != 0) goto B16;

    B90:
        if (w9 != 0) goto B91;
        UnresolvedCall();

    B91:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B96;
        if (x22 == 0) goto B97;

    B18:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B28;

    B93:
        if (x9 == 0) goto B94;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B99;
        if (ArmCondition.NE) goto B21;

    B94:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B31;
        goto B64;

    B96:
        UnresolvedCall();
        if (x22 != 0) goto B18;

    B97:
        if (w9 != 0) goto B98;
        UnresolvedCall();

    B98:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B93;

    B28:
        UnresolvedCall();

    B99:
        CallIndirect(x9);
        if (x0 == 0) goto B64;

    B31:
        goto B33;

    B32:
        if (x22 == 0) goto B64;

    B33:
        if (x9 == 0) goto B37;

    B35:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B38;
        if (ArmCondition.NE) goto B35;

    B37:
        UnresolvedCall();
        goto B39;

    B38:

    B39:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B54;
        if (x22 == 0) goto B66;
        if (x9 == 0) goto B45;

    B43:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B46;
        if (ArmCondition.NE) goto B43;

    B45:
        UnresolvedCall();
        goto B47;

    B46:

    B47:
        CallIndirect(x8);
        if (x0 == 0) goto B65;
        // cmp w8, w21
        if (ArmCondition.NE) goto B32;
        // cmp w8, #1
        if (ArmCondition.NE) goto B32;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B67;
        MasterDataManager.GetMasterCostume3DModel(/* … */);
        if (x0 == 0) goto B32;
        if (x19 == 0) goto B68;
        UnresolvedCall();
        goto B32;

    B54:
        if (x21 == 0) goto B62;

    B55:
        if (x9 == 0) goto B59;

    B57:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B60;
        if (ArmCondition.NE) goto B57;

    B59:
        UnresolvedCall();
        goto B61;

    B60:

    B61:
        CallIndirect(x8);

    B62:
        if (x20 != 0) goto B70;
        return Result();

    B64:
        UnresolvedCall();
        goto B69;

    B65:
        UnresolvedCall();
        goto B69;

    B66:
        UnresolvedCall();
        goto B69;

    B67:
        UnresolvedCall();
        goto B69;

    B68:
        UnresolvedCall();

    B69:

    B70:
        UnresolvedCall();
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;

    B100:
        // cmp w1, #1
        if (ArmCondition.NE) goto B102;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B55;
        goto B62;

    B102:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static ValueTuple<CostumeReleaseConditionType, string> GetReleaseCondition(MasterCostume3DDataModel targetCostume)
    {
        if ((w8 & (1UL << 0)) != 0) goto B22;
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

    B22:
        UnresolvedCall();
        CallConstructor<CostumeUtility.<>c__DisplayClass5_0>(/* … */);
        if (x19 == 0) goto B21;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        _ = MasterCostume3DDataModel.Id;
        if (x20 == 0) goto B21;
        MasterDataManager.GetMasterCardCostume3D(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B13;
        if (x0 == 0) goto B21;
        MasterDataManager.GetMasterCard(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B21;
        if (x0 == 0) goto B21;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B21;
        _ = MasterGameCharacter.FullName;
        System.String.Format(/* … */);
        goto B20;

    B13:
        if (x0 == 0) goto B21;
        MasterDataManager.GetMasterCostume3DShopItemMap(/* … */);
        if (x0 == 0) goto B21;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B19;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        MasterDataManager.GetMasterReleaseCondition(/* … */);
        if (x0 == 0) goto B21;
        goto B20;

    B19:

    B20:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B21:
        UnresolvedCall();
    }

    public static ValueTuple<CostumeReleaseConditionType, string> GetReleaseCondition(MasterCostume3DDataModel targetCostume, UserCostume3DStatus status)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B18;
        _ = MasterCostume3DDataModel.HowToObtain;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        if (x20 == 0) goto B19;
        _ = UserCostume3DStatus.Status;
        if (w0 == 0) goto B15;
        // cmp w0, #1
        if (ArmCondition.EQ) goto B11;
        // cmp w0, #2
        if (ArmCondition.NE) goto B20;

    B8:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B9:
        return Result();

    B10:
        _ = MasterCostume3DDataModel.HowToObtain;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B14;

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        WordingManager.Get(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B14:
        return Result();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        CostumeUtility.GetReleaseCondition(/* … */);
        goto B9;

    B18:
        UnresolvedCall();
        goto B42;

    B19:
        UnresolvedCall();
        goto B42;

    B20:
        _ = UserCostume3DStatus.Status;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        goto B42;
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;

    B36:
        // cmp w1, #1
        if (ArmCondition.NE) goto B43;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B41;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        CP.LogUtility.LogException(/* … */);
        goto B8;

    B41:
        UnresolvedCall();
        UnresolvedCall();

    B42:
        UnresolvedCall();

    B43:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static string GetReleaseConditionText(MasterCostume3DDataModel targetCostume, UserCostume3DStatus status)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CostumeUtility.GetReleaseCondition(/* … */);
        return Result();
    }

    public static string GetReleaseConditionText(ref MasterReleaseCondition retMasterReleaseCondition, MasterCostume3DDataModel targetCostume, UserCostume3DStatus status)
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

    B2:
        UnresolvedCall();
        if (x20 == 0) goto B44;
        _ = MasterCostume3DDataModel.HowToObtain;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B107;
        if (x21 == 0) goto B46;
        _ = UserCostume3DStatus.Status;
        if (w0 == 0) goto B12;
        // cmp w0, #1
        if (ArmCondition.NE) goto B42;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        WordingManager.Get(/* … */);
        goto B113;

    B107:
        _ = MasterCostume3DDataModel.HowToObtain;
        goto B113;

    B12:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = MasterCostume3DDataModel.Id;
        if (x21 == 0) goto B47;
        MasterDataManager.GetMasterCardCostume3D(/* … */);
        if (x21 == 0) goto B21;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B48;
        MasterDataManager.GetMasterCard(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B49;
        if (x0 == 0) goto B50;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B51;
        _ = MasterGameCharacter.FullName;
        System.String.Format(/* … */);
        goto B113;

    B21:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B52;
        MasterDataManager.GetMasterCostume3DShopItemMap(/* … */);
        if (x0 == 0) goto B53;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B54;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B25:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B37;
        if ((w9 & (1UL << 0)) != 0) goto B108;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B30;
        goto B31;

    B108:
        if ((w9 & (1UL << 0)) != 0) goto B31;

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B45;
        _ = MasterCostume3DDataModel.Id;
        // cmp w25, w0
        if (ArmCondition.EQ) goto B34;
        _ = MasterCostume3DDataModel.Id;
        // cmp w25, w0
        if (ArmCondition.NE) goto B25;

    B34:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B56;
        MasterDataManager.GetMasterReleaseCondition(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B57;
        goto B38;

    B37:

    B38:

    B110:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B55;
        if (w20 == 0) goto B42;
        // cmp w20, #0xb
        if (ArmCondition.NE) goto B113;

    B42:

    B113:
        return Result();

    B44:
        UnresolvedCall();
        goto B105;

    B45:
        UnresolvedCall();
        goto B105;

    B46:
        UnresolvedCall();
        goto B105;

    B47:
        UnresolvedCall();
        goto B105;

    B48:
        UnresolvedCall();
        goto B105;

    B49:
        UnresolvedCall();
        goto B105;

    B50:
        UnresolvedCall();
        goto B105;

    B51:
        UnresolvedCall();
        goto B105;

    B52:
        UnresolvedCall();
        goto B105;

    B53:
        UnresolvedCall();
        goto B105;

    B54:
        UnresolvedCall();
        goto B105;

    B55:
        UnresolvedCall();
        goto B105;

    B56:
        UnresolvedCall();
        goto B105;

    B57:
        UnresolvedCall();
        goto B105;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B94;
        goto B94;
        goto B94;

    B94:
        goto B99;

    B95:
        // cmp w19, #1
        if (ArmCondition.NE) goto B98;
        UnresolvedCall();
        UnresolvedCall();
        goto B110;

    B98:
        UnresolvedCall();

    B99:
        // cmp w19, #1
        if (ArmCondition.NE) goto B106;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B104;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B103;
        UnresolvedCall();

    B103:
        CP.LogUtility.LogException(/* … */);
        goto B42;

    B104:
        UnresolvedCall();
        UnresolvedCall();

    B105:
        UnresolvedCall();

    B106:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static List<int> GetWearableCharacters(MasterCard card, bool includeSelf = true)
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B71;
        MasterDataManager.GetMasterReleaseConditionMap(/* … */);
        if (x0 == 0) goto B71;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B71;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B35;
        if ((w9 & (1UL << 0)) != 0) goto B112;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B112:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x24 == 0) goto B68;
        System.Enum.ToString(/* … */);
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        if (x19 == 0) goto B69;
        // cmp w8, w9
        if (ArmCondition.NE) goto B6;
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B71;
        MasterDataManager.GetMasterCostume3DShopItemMap(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B71;
        MasterDataManager.GetMasterCostume3DDictionary(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B71;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B71;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x22 == 0) goto B37;

    B22:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B36;
        if ((w9 & (1UL << 0)) != 0) goto B113;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B27;
        goto B28;

    B113:
        if ((w9 & (1UL << 0)) != 0) goto B28;

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B70;
        // cmp w9, w10
        if (ArmCondition.NE) goto B22;
        // cmp w8, #1
        if (ArmCondition.LT) goto B22;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B22;
        if (x8 == 0) goto B72;
        if (x21 == 0) goto B73;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B22;

    B35:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        goto B67;

    B36:
        goto B49;

    B37:

    B38:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 == 0) goto B48;
        if ((w9 & (1UL << 0)) != 0) goto B114;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B43;
        goto B44;

    B114:
        if ((w9 & (1UL << 0)) != 0) goto B44;

    B43:
        UnresolvedCall();

    B44:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B70;
        // cmp w9, w10
        if (ArmCondition.NE) goto B38;
        // cmp w8, #1
        if (ArmCondition.LT) goto B38;
        UnresolvedCall();
        goto B80;

    B48:

    B49:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 != 0) goto B74;
        if ((w8 & (1UL << 0)) == 0) goto B53;
        if (x21 == 0) goto B71;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B54;

    B53:
        if (x21 == 0) goto B71;

    B54:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x19 == 0) goto B63;

    B56:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B64;
        if ((w9 & (1UL << 0)) != 0) goto B115;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B61;
        goto B62;

    B115:
        if ((w9 & (1UL << 0)) != 0) goto B62;

    B61:
        UnresolvedCall();

    B62:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        goto B56;

    B63:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B75;

    B64:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B65:
        if (x19 == 0) goto B71;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);

    B67:
        return Result();

    B68:
        UnresolvedCall();
        goto B80;

    B69:
        UnresolvedCall();
        goto B80;

    B70:
        UnresolvedCall();
        goto B80;

    B71:
        UnresolvedCall();

    B72:
        UnresolvedCall();
        goto B80;

    B73:
        UnresolvedCall();
        goto B80;

    B74:
        UnresolvedCall();

    B75:
        if ((w8 & (1UL << 0)) != 0) goto B77;
        UnresolvedCall();

    B77:
        if ((w8 & (1UL << 0)) != 0) goto B79;
        UnresolvedCall();

    B79:
        UnresolvedCall();
        UnresolvedCall();

    B80:
        goto B99;
        goto B99;
        goto B99;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B99;
        goto B95;
        goto B99;
        goto B95;
        goto B95;
        goto B116;

    B95:
        // cmp w1, #1
        if (ArmCondition.NE) goto B98;
        UnresolvedCall();
        UnresolvedCall();
        goto B49;

    B98:
        UnresolvedCall();
        goto B111;

    B99:
        // cmp w1, #1
        if (ArmCondition.NE) goto B102;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B65;
        UnresolvedCall();

    B102:
        UnresolvedCall();
        goto B111;
        goto B116;
        goto B116;
        goto B116;
        goto B116;

    B116:
        // cmp w1, #1
        if (ArmCondition.NE) goto B109;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B67;
        UnresolvedCall();

    B109:
        UnresolvedCall();

    B111:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static List<int> GetWearableCharacters(int cardId, bool includeSelf = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterCard(/* … */);
        if (w9 == 0) goto B9;
        TailCall(Sekai.CostumeUtility.GetWearableCharacters);

    B9:
        UnresolvedCall();
        TailCall(Sekai.CostumeUtility.GetWearableCharacters);

    B6:
        UnresolvedCall();
    }

    public static UserCharacterCostume3D GetWearingCostumeFromCard(MasterGameCharacter character, MasterCard card, bool ignoreFixCostumeAPI = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B26;
        if (x20 == 0) goto B5;
        goto B7;

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        UserDataManager.GetCharacterCostume3D(/* … */);

    B7:
        _ = MasterGameCharacter.SupportUnitType;
        if (w0 == 0) goto B10;
        // cmp w0, #1
        if (ArmCondition.EQ) goto B15;
        // cmp w0, #2
        if (ArmCondition.NE) goto B13;

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        UserDataManager.GetCharacterCostume3D(/* … */);

    B12:

    B13:
        if (x22 == 0) goto B27;
        return Result();

    B15:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B30;
        UserDataManager.GetCostumeFixUnit(/* … */);
        if (w0 == 0) goto B20;
        if ((w21 & (1UL << 0)) != 0) goto B20;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        UserDataManager.GetCharacterCostume3D(/* … */);
        goto B12;

    B20:
        if (x20 == 0) goto B24;
        if (w8 == 0) goto B24;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B33;
        UserDataManager.GetCharacterCostume3D(/* … */);
        goto B12;

    B24:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        UserDataManager.GetCharacterCostume3D(/* … */);
        goto B12;

    B26:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Exception>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        goto B61;

    B27:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Exception>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        goto B61;

    B28:
        UnresolvedCall();
        goto B61;

    B29:
        UnresolvedCall();
        goto B61;

    B30:
        UnresolvedCall();
        goto B61;

    B31:
        UnresolvedCall();
        goto B61;

    B32:
        UnresolvedCall();
        goto B61;

    B33:
        UnresolvedCall();
        goto B61;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;

    B54:
        // cmp w1, #1
        if (ArmCondition.NE) goto B63;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B60;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B58;
        UnresolvedCall();

    B58:
        CP.LogUtility.LogException(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B62;
        TailCall(Sekai.UserDataManager.GetCharacterCostume3D);

    B60:
        UnresolvedCall();
        UnresolvedCall();

    B61:

    B62:
        UnresolvedCall();
        UnresolvedCall();

    B63:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static UserCharacterCostume3D GetWearingCostumeFromCard(MasterGameCharacter character, UnitType unitType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B13;
        _ = MasterGameCharacter.SupportUnitType;
        if (w0 == 0) goto B6;
        // cmp w0, #1
        if (ArmCondition.EQ) goto B8;
        // cmp w0, #2
        if (ArmCondition.NE) goto B12;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        UserDataManager.GetCharacterCostume3D(/* … */);
        goto B10;

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        UserDataManager.GetCharacterCostume3D(/* … */);

    B10:
        if (x0 == 0) goto B12;
        return Result();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Exception>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        goto B31;

    B13:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Exception>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        goto B31;

    B14:
        UnresolvedCall();
        goto B31;

    B15:
        UnresolvedCall();
        goto B31;
        goto B24;
        goto B24;
        goto B24;
        goto B24;
        goto B24;
        goto B24;
        goto B24;
        goto B24;

    B24:
        // cmp w1, #1
        if (ArmCondition.NE) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        CP.LogUtility.LogException(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        TailCall(Sekai.UserDataManager.GetCharacterCostume3D);

    B30:
        UnresolvedCall();
        UnresolvedCall();

    B31:

    B32:
        UnresolvedCall();
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static bool IsChangeableUnit(MasterGameCharacter masterGameCharacter)
    {
        if (x0 == 0) goto B2;
        _ = MasterGameCharacter.SupportUnitType;
        // cmp w0, #1
        return Result();

    B2:
        UnresolvedCall();
    }

    public static void SafeGetAccessoryCostume(UserCharacterCostume3D userCostume3D, out MasterCostume3D costume3D, out MasterCostume3DModel costume3DModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterCostume3DDictionary(/* … */);
        if (x20 == 0) goto B11;
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        CallConstructor<MasterCostume3D>(/* … */);
        UnresolvedCall();

    B12:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = UserCharacterCostume3D.UnitType;
        if (x22 == 0) goto B11;
        MasterDataManager.GetMasterCostume3DModel(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B10;
        return;

    B10:
        UnresolvedCall();
        CallConstructor<MasterCostume3DModel>(/* … */);
        UnresolvedCall();
        return;

    B11:
        UnresolvedCall();
    }

    public static void SafeGetBodyCostume(UserCharacterCostume3D userCostume3D, out MasterCostume3D costume3D, out MasterCostume3DModel costume3DModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterCostume3DDictionary(/* … */);
        if (x19 == 0) goto B12;
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        CallConstructor<MasterCostume3D>(/* … */);
        UnresolvedCall();

    B14:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = UserCharacterCostume3D.UnitType;
        if (x22 == 0) goto B12;
        MasterDataManager.GetMasterCostume3DModel(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B15;
        return;

    B15:
        UnresolvedCall();
        CallConstructor<MasterCostume3DModel>(/* … */);
        UnresolvedCall();
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        return;

    B12:
        UnresolvedCall();
    }

    public static void SafeGetHairCostume(UserCharacterCostume3D userCostume3D, out MasterCostume3D costume3D, out MasterCostume3DModel costume3DModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterCostume3DDictionary(/* … */);
        if (x19 == 0) goto B12;
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        CallConstructor<MasterCostume3D>(/* … */);
        UnresolvedCall();

    B14:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = UserCharacterCostume3D.UnitType;
        if (x22 == 0) goto B12;
        MasterDataManager.GetMasterCostume3DModel(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B15;
        return;

    B15:
        UnresolvedCall();
        CallConstructor<MasterCostume3DModel>(/* … */);
        UnresolvedCall();
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        return;

    B12:
        UnresolvedCall();
    }

    public static List<MasterCardCostume3D> SortCostumeReward(List<MasterCardCostume3D> costumes)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x20 != 0) goto B9;
        goto B6;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 != 0) goto B9;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x20 != 0) goto B15;
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B15:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);
    }

    public static UserResource[] SortCostumeReward(UserResource[] costumes)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x20 != 0) goto B9;
        goto B6;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 != 0) goto B9;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x20 != 0) goto B15;
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B15:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);
    }

    // Generated implementations without a unique parent method: 5.
}
