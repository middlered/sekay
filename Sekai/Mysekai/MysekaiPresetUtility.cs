// Sekai.Mysekai.MysekaiPresetUtility
namespace Sekai.Mysekai;

class MysekaiPresetUtility
{
    static MysekaiPresetUtility()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    private static void AddSettedFixtureToRequestList(UserMysekaiSiteHousingLayout userMysekaiSiteHousingLayout)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x19 != 0) goto B6;
        goto B17;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x19 == 0) goto B17;

    B6:
        if (x0 == 0) goto B17;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B11;
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        UnresolvedCall();
        return;

    B11:
        UnresolvedCall();
        CallConstructor<ApiData.UserMysekaiSiteHousingLayoutEdit>(/* … */);
        if (x21 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<ApiData.UserMysekaiHousingEditLayoutRequest>(/* … */);
        if (x20 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x0 == 0) goto B17;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        return;

    B17:
        UnresolvedCall();
    }

    public static void ArrangementBondHonorFixtureRequest(int currentSiteId, List<UserMysekaiSiteHousingLayoutData> presetData, UserMysekaiSiteHousingLayout[] cloneUserData)
    {
        // Generated implementations: 2, 112 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B67;

    B65:
        if (x1 == 0) goto B7;

    B66:
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        goto B46;

    B5:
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
        if (w8 != 0) goto B65;

    B67:
        UnresolvedCall();
        if (x1 != 0) goto B66;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B46;

    B10:
        if (w8 != 0) goto B68;
        UnresolvedCall();

    B68:
        if (x1 != 0) goto B70;
        if (w9 != 0) goto B69;
        UnresolvedCall();

    B69:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B70:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B50;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B20;

    B18:
        if (w8 == 0) goto B44;

    B19:
        CP.LogUtility.LogError(/* … */);

    B20:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B45;
        if ((w9 & (1UL << 0)) != 0) goto B71;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B71:
        if ((w9 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x23 == 0) goto B47;
        if (x0 == 0) goto B48;
        MasterDataManager.GetMasterCustomFixture(/* … */);
        if (x0 == 0) goto B35;
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        Mysekai.MysekaiPresetUtility.RemoveBondHonorFixtureOtherSiteIfNeeded(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        Mysekai.MysekaiPresetUtility.RemoveCollectionBaseFixtureOtherSiteIfNeeded(/* … */);
        goto B20;

    B35:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B38;
        if ((w8 & (1UL << 0)) == 0) goto B39;
        goto B40;

    B38:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B40;

    B39:
        UnresolvedCall();

    B40:
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        goto B18;

    B44:
        UnresolvedCall();
        goto B19;

    B45:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B46:
        return;

    B47:
        UnresolvedCall();
        goto B49;

    B48:
        UnresolvedCall();

    B49:

    B50:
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
        goto B72;

    B72:
        // cmp w1, #1
        if (ArmCondition.NE) goto B75;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B46;
        UnresolvedCall();

    B75:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static void ArrangementCanvasFixtureRequest(int currentSiteId, List<UserMysekaiSiteHousingLayoutData> presetData, UserMysekaiSiteHousingLayout[] cloneUserData)
    {
        // Generated implementations: 2, 112 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B69;

    B67:
        if (x1 == 0) goto B7;

    B68:
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        goto B52;

    B5:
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
        if (w8 != 0) goto B67;

    B69:
        UnresolvedCall();
        if (x1 != 0) goto B68;

    B7:
        if (w9 != 0) goto B70;
        UnresolvedCall();

    B70:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B52;

    B10:
        if (w8 == 0) goto B75;
        if (x1 == 0) goto B19;

    B72:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B22;

    B73:
        if (x9 == 0) goto B74;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B15;

    B74:
        UnresolvedCall();
        goto B77;

    B75:
        UnresolvedCall();
        if (x1 != 0) goto B72;

    B19:
        if (w9 != 0) goto B76;
        UnresolvedCall();

    B76:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B73;

    B22:
        UnresolvedCall();

    B23:

    B77:
        CallIndirect(x9);

    B25:
        if (x22 == 0) goto B53;
        if (x9 == 0) goto B30;

    B28:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B28;

    B30:
        UnresolvedCall();
        goto B32;

    B31:

    B32:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B43;
        if (x22 == 0) goto B54;
        if (x9 == 0) goto B38;

    B36:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B39;
        if (ArmCondition.NE) goto B36;

    B38:
        UnresolvedCall();
        goto B40;

    B39:

    B40:
        CallIndirect(x8);
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        Mysekai.MysekaiPresetUtility.GetCanvasPresetModel(/* … */);
        Mysekai.MysekaiPresetUtility.RemoveCanvasOtherSiteIfNeed(/* … */);
        goto B25;

    B43:
        if (x20 == 0) goto B51;

    B44:
        if (x9 == 0) goto B48;

    B46:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B49;
        if (ArmCondition.NE) goto B46;

    B48:
        UnresolvedCall();
        goto B50;

    B49:

    B50:
        CallIndirect(x8);

    B51:
        if (x19 != 0) goto B56;

    B52:
        return;

    B53:
        UnresolvedCall();
        goto B55;

    B54:
        UnresolvedCall();

    B55:

    B56:
        UnresolvedCall();
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;

    B62:
        // cmp w1, #1
        if (ArmCondition.NE) goto B66;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B44;
        goto B51;

    B66:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static void ArrangementCollectionFixtureRequest(int currentSiteId, List<UserMysekaiSiteHousingLayoutData> presetData, UserMysekaiSiteHousingLayout[] cloneUserData)
    {
        // Generated implementations: 2, 112 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B67;

    B65:
        if (x1 == 0) goto B7;

    B66:
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        goto B45;

    B5:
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
        if (w8 != 0) goto B65;

    B67:
        UnresolvedCall();
        if (x1 != 0) goto B66;

    B7:
        if (w9 != 0) goto B68;
        UnresolvedCall();

    B68:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B45;

    B10:
        if (w8 != 0) goto B69;
        UnresolvedCall();

    B69:
        if (x1 != 0) goto B71;
        if (w9 != 0) goto B70;
        UnresolvedCall();

    B70:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B71:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B49;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B19;

    B18:
        Mysekai.MysekaiPresetUtility.RemoveCollectionBaseFixtureOtherSiteIfNeeded(/* … */);

    B19:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B44;
        if ((w9 & (1UL << 0)) != 0) goto B72;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B72:
        if ((w9 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        Mysekai.MysekaiPresetUtility.GetCollectionCounts(/* … */);
        Mysekai.MysekaiPresetUtility.RemoveCollectionOtherSiteIfNeeded(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x23 == 0) goto B46;
        if (x0 == 0) goto B47;
        MasterDataManager.GetMasterCustomFixture(/* … */);
        if (x0 == 0) goto B32;
        if (w8 != 0) goto B18;
        UnresolvedCall();
        goto B18;

    B32:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B35;
        if ((w8 & (1UL << 0)) == 0) goto B36;
        goto B37;

    B35:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B37;

    B36:
        UnresolvedCall();

    B37:
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        if ((w8 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();

    B41:
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        CP.LogUtility.LogError(/* … */);
        goto B19;

    B44:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B45:
        return;

    B46:
        UnresolvedCall();
        goto B48;

    B47:
        UnresolvedCall();

    B48:

    B49:
        UnresolvedCall();
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;

    B73:
        // cmp w1, #1
        if (ArmCondition.NE) goto B76;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B45;
        UnresolvedCall();

    B76:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static void ArrangementGrowingPlantFixtureRequest(int currentSiteId, List<UserMysekaiSiteHousingLayoutData> presetData, UserMysekaiSiteHousingLayout[] cloneUserData)
    {
        // Generated implementations: 2, 112 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B69;

    B67:
        if (x1 == 0) goto B7;

    B68:
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        goto B52;

    B5:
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
        if (w8 != 0) goto B67;

    B69:
        UnresolvedCall();
        if (x1 != 0) goto B68;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B52;

    B10:
        if (w8 == 0) goto B74;
        if (x1 == 0) goto B19;

    B71:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B22;

    B72:
        if (x9 == 0) goto B73;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B15;

    B73:
        UnresolvedCall();
        goto B75;

    B74:
        UnresolvedCall();
        if (x1 != 0) goto B71;

    B19:
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B72;

    B22:
        UnresolvedCall();

    B23:

    B75:
        CallIndirect(x9);

    B25:
        if (x22 == 0) goto B53;
        if (x9 == 0) goto B30;

    B28:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B28;

    B30:
        UnresolvedCall();
        goto B32;

    B31:

    B32:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B43;
        if (x22 == 0) goto B54;
        if (x9 == 0) goto B38;

    B36:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B39;
        if (ArmCondition.NE) goto B36;

    B38:
        UnresolvedCall();
        goto B40;

    B39:

    B40:
        CallIndirect(x8);
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        Mysekai.MysekaiPresetUtility.GetGrowingPlantFixturePresetModel(/* … */);
        Mysekai.MysekaiPresetUtility.RemoveGrowingPlantFixtureOtherSiteIfNeed(/* … */);
        goto B25;

    B43:
        if (x20 == 0) goto B51;

    B44:
        if (x9 == 0) goto B48;

    B46:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B49;
        if (ArmCondition.NE) goto B46;

    B48:
        UnresolvedCall();
        goto B50;

    B49:

    B50:
        CallIndirect(x8);

    B51:
        if (x19 != 0) goto B56;

    B52:
        return;

    B53:
        UnresolvedCall();
        goto B55;

    B54:
        UnresolvedCall();

    B55:

    B56:
        UnresolvedCall();
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;

    B62:
        // cmp w1, #1
        if (ArmCondition.NE) goto B66;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B44;
        goto B51;

    B66:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static void ArrangementHonorFixtureRequest(int currentSiteId, List<UserMysekaiSiteHousingLayoutData> presetData, UserMysekaiSiteHousingLayout[] cloneUserData)
    {
        // Generated implementations: 2, 112 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B67;

    B65:
        if (x1 == 0) goto B7;

    B66:
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        goto B46;

    B5:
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
        if (w8 != 0) goto B65;

    B67:
        UnresolvedCall();
        if (x1 != 0) goto B66;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B46;

    B10:
        if (w8 != 0) goto B68;
        UnresolvedCall();

    B68:
        if (x1 != 0) goto B70;
        if (w9 != 0) goto B69;
        UnresolvedCall();

    B69:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B70:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B50;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B20;

    B18:
        if (w8 == 0) goto B44;

    B19:
        CP.LogUtility.LogError(/* … */);

    B20:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B45;
        if ((w9 & (1UL << 0)) != 0) goto B71;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B71:
        if ((w9 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x23 == 0) goto B47;
        if (x0 == 0) goto B48;
        MasterDataManager.GetMasterCustomFixture(/* … */);
        if (x0 == 0) goto B35;
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        Mysekai.MysekaiPresetUtility.RemoveHonorFixtureOtherSiteIfNeeded(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        Mysekai.MysekaiPresetUtility.RemoveCollectionBaseFixtureOtherSiteIfNeeded(/* … */);
        goto B20;

    B35:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B38;
        if ((w8 & (1UL << 0)) == 0) goto B39;
        goto B40;

    B38:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B40;

    B39:
        UnresolvedCall();

    B40:
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        goto B18;

    B44:
        UnresolvedCall();
        goto B19;

    B45:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B46:
        return;

    B47:
        UnresolvedCall();
        goto B49;

    B48:
        UnresolvedCall();

    B49:

    B50:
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
        goto B72;

    B72:
        // cmp w1, #1
        if (ArmCondition.NE) goto B75;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B46;
        UnresolvedCall();

    B75:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static void ArrangementNormalFixtureRequest(int currentSiteId, List<UserMysekaiSiteHousingLayoutData> presetData, UserMysekaiSiteHousingLayout[] cloneUserData)
    {
        // Generated implementations: 2, 112 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x22 == 0) goto B7;

    B3:
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        goto B57;

    B5:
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
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x22 != 0) goto B3;

    B7:
        if (w9 != 0) goto B77;
        UnresolvedCall();

    B77:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B57;

    B10:
        if (w8 == 0) goto B83;
        if (x22 == 0) goto B84;

    B79:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B87;

    B80:
        if (x9 == 0) goto B81;

    B20:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B88;
        if (ArmCondition.NE) goto B20;

    B81:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B25;
        goto B58;

    B83:
        UnresolvedCall();
        if (x22 != 0) goto B79;

    B84:
        if (w9 != 0) goto B86;
        UnresolvedCall();

    B86:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B80;

    B87:
        UnresolvedCall();

    B88:
        CallIndirect(x9);
        if (x0 == 0) goto B58;

    B25:
        goto B27;

    B26:
        if (x22 == 0) goto B58;

    B27:
        if (x9 == 0) goto B31;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        goto B33;

    B32:

    B33:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B48;
        if (x22 == 0) goto B60;
        if (x9 == 0) goto B39;

    B37:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B40;
        if (ArmCondition.NE) goto B37;

    B39:
        UnresolvedCall();
        goto B41;

    B40:

    B41:
        CallIndirect(x8);
        if (x0 == 0) goto B59;
        if (w8 != 0) goto B93;
        UnresolvedCall();

    B93:
        Mysekai.MysekaiFixtureUtility.IsListUncountedFixtures(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B26;
        if (w8 != 0) goto B47;
        UnresolvedCall();

    B47:
        Mysekai.MysekaiPresetUtility.GetNormalFixturePresetModel(/* … */);
        Mysekai.MysekaiPresetUtility.RemoveNormalFixtureOtherSiteIfNeed(/* … */);
        goto B26;

    B48:
        if (x20 == 0) goto B56;

    B49:
        if (x9 == 0) goto B53;

    B51:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B54;
        if (ArmCondition.NE) goto B51;

    B53:
        UnresolvedCall();
        goto B55;

    B54:

    B55:
        CallIndirect(x8);

    B56:
        if (x19 != 0) goto B63;

    B57:
        return;

    B58:
        UnresolvedCall();
        goto B61;

    B59:
        UnresolvedCall();
        goto B61;

    B60:
        UnresolvedCall();

    B61:

    B63:
        UnresolvedCall();
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;

    B90:
        // cmp w1, #1
        if (ArmCondition.NE) goto B92;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B49;
        goto B56;

    B92:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static void ArrangementPenlightFixtureRequest(int currentSiteId, List<UserMysekaiSiteHousingLayoutData> presetData, UserMysekaiSiteHousingLayout[] cloneUserData)
    {
        // Generated implementations: 2, 112 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B67;

    B65:
        if (x1 == 0) goto B7;

    B66:
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        goto B46;

    B5:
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
        if (w8 != 0) goto B65;

    B67:
        UnresolvedCall();
        if (x1 != 0) goto B66;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B46;

    B10:
        if (w8 != 0) goto B68;
        UnresolvedCall();

    B68:
        if (x1 != 0) goto B70;
        if (w9 != 0) goto B69;
        UnresolvedCall();

    B69:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B70:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B50;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B20;

    B18:
        if (w8 == 0) goto B44;

    B19:
        CP.LogUtility.LogError(/* … */);

    B20:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B45;
        if ((w9 & (1UL << 0)) != 0) goto B71;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B71:
        if ((w9 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x23 == 0) goto B47;
        if (x0 == 0) goto B48;
        MasterDataManager.GetMasterCustomFixture(/* … */);
        if (x0 == 0) goto B35;
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        Mysekai.MysekaiPresetUtility.RemovePenlightOtherSiteIfNeeded(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        Mysekai.MysekaiPresetUtility.RemoveCollectionBaseFixtureOtherSiteIfNeeded(/* … */);
        goto B20;

    B35:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B38;
        if ((w8 & (1UL << 0)) == 0) goto B39;
        goto B40;

    B38:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B40;

    B39:
        UnresolvedCall();

    B40:
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        goto B18;

    B44:
        UnresolvedCall();
        goto B19;

    B45:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B46:
        return;

    B47:
        UnresolvedCall();
        goto B49;

    B48:
        UnresolvedCall();

    B49:

    B50:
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
        goto B72;

    B72:
        // cmp w1, #1
        if (ArmCondition.NE) goto B75;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B46;
        UnresolvedCall();

    B75:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static void ArrangementPhotoFixtureRequest(int currentSiteId, List<UserMysekaiSiteHousingLayoutData> presetData, UserMysekaiSiteHousingLayout[] cloneUserData)
    {
        // Generated implementations: 2, 112 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x22 == 0) goto B7;

    B3:
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        goto B28;

    B5:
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
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x22 != 0) goto B3;

    B7:
        if (w9 != 0) goto B37;
        UnresolvedCall();

    B37:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B28;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x22 != 0) goto B16;
        if (w9 != 0) goto B38;
        UnresolvedCall();

    B38:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B29;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B18:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B27;
        if ((w9 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B39:
        if ((w9 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        Mysekai.MysekaiPresetUtility.GetPhotoFixtureCounts(/* … */);
        Mysekai.MysekaiPresetUtility.RemovePhotoFixtureOtherSiteIfNeed(/* … */);
        goto B18;

    B27:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B28:
        return;

    B29:
        UnresolvedCall();
        goto B33;
        goto B33;
        goto B33;
        goto B33;

    B33:
        // cmp w1, #1
        if (ArmCondition.NE) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B28;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static void ArrangementRecordJacketFixtureRequest(int currentSiteId, List<UserMysekaiSiteHousingLayoutData> presetData, UserMysekaiSiteHousingLayout[] cloneUserData)
    {
        // Generated implementations: 2, 112 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B67;

    B65:
        if (x1 == 0) goto B7;

    B66:
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        goto B46;

    B5:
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
        if (w8 != 0) goto B65;

    B67:
        UnresolvedCall();
        if (x1 != 0) goto B66;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B46;

    B10:
        if (w8 != 0) goto B68;
        UnresolvedCall();

    B68:
        if (x1 != 0) goto B70;
        if (w9 != 0) goto B69;
        UnresolvedCall();

    B69:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B70:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B50;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B20;

    B18:
        if (w8 == 0) goto B44;

    B19:
        CP.LogUtility.LogError(/* … */);

    B20:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B45;
        if ((w9 & (1UL << 0)) != 0) goto B71;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B71:
        if ((w9 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x23 == 0) goto B47;
        if (x0 == 0) goto B48;
        MasterDataManager.GetMasterCustomFixture(/* … */);
        if (x0 == 0) goto B35;
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        Mysekai.MysekaiPresetUtility.RemoveRecordJacketFixtureOtherSiteIfNeeded(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        Mysekai.MysekaiPresetUtility.RemoveCollectionBaseFixtureOtherSiteIfNeeded(/* … */);
        goto B20;

    B35:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B38;
        if ((w8 & (1UL << 0)) == 0) goto B39;
        goto B40;

    B38:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B40;

    B39:
        UnresolvedCall();

    B40:
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        goto B18;

    B44:
        UnresolvedCall();
        goto B19;

    B45:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B46:
        return;

    B47:
        UnresolvedCall();
        goto B49;

    B48:
        UnresolvedCall();

    B49:

    B50:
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
        goto B72;

    B72:
        // cmp w1, #1
        if (ArmCondition.NE) goto B75;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B46;
        UnresolvedCall();

    B75:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static string BuildCardThumbnailAccessUrl(string imagePath)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterConfigToString(/* … */);
        if (w8 == 0) goto B11;
        _ = EnvironmentConfig.SekaiGameAPIDomain;
        if (w9 == 0) goto B12;

    B10:
        TailCall(System.IO.Path.Combine);

    B11:
        UnresolvedCall();
        _ = EnvironmentConfig.SekaiGameAPIDomain;
        if (w9 != 0) goto B10;

    B12:
        UnresolvedCall();
        goto B10;

    B8:
        UnresolvedCall();
    }

    public static void ClearChangedHousingEditLayoutRequestList()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x0 == 0) goto B6;

    B3:
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static List<MysekaiFixtureSurfaceAppearanceData> CloneMysekaiFixtureSurfaceAppearanceDatas(List<MysekaiFixtureSurfaceAppearanceData> dataMysekaiFixtureSurfaceAppearances)
    {
        // Generated implementations: 5, 464 bytes total.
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

    B2:
        if (x19 == 0) goto B66;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        // cmp w27, #1
        if (ArmCondition.LT) goto B65;
        goto B104;

    B68:
        if (x0 == 0) goto B66;

    B63:
        ApiData.MysekaiFixtureSurfaceAppearanceData.Clone(/* … */);
        if (x20 == 0) goto B66;
        UnresolvedCall();

    B103:
        // cmp w27, w21
        if (ArmCondition.EQ) goto B65;

    B104:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiPresetUtility.<>c__DisplayClass65_0>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x24 == 0) goto B66;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B66;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B68;
        if (x0 == 0) goto B66;
        if (w8 == 0) goto B110;
        if ((w8 & (1UL << 0)) == 0) goto B111;

    B108:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B112;
        goto B66;

    B110:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B108;

    B111:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B66;

    B112:
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B24;
        // cmp w8, #4
        if (ArmCondition.NE) goto B24;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B66;
        if (w8 == 0) goto B83;
        if (x1 != 0) goto B85;
        goto B38;

    B24:
        if (x8 == 0) goto B66;
        if (w8 == 0) goto B119;
        if ((w8 & (1UL << 0)) == 0) goto B120;

    B117:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B121;
        goto B66;

    B119:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B117;

    B120:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B66;

    B121:
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B103;
        // cmp w8, #5
        if (ArmCondition.NE) goto B103;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B66;
        if (w8 == 0) goto B94;
        if (x1 != 0) goto B96;
        goto B50;

    B83:
        UnresolvedCall();
        if (x1 != 0) goto B85;

    B38:
        if (w9 != 0) goto B84;
        UnresolvedCall();

    B84:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B85:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B66;
        if (w8 == 0) goto B92;
        if (x1 != 0) goto B100;
        goto B46;

    B92:
        UnresolvedCall();
        if (x1 != 0) goto B100;

    B46:
        if (w9 != 0) goto B93;
        UnresolvedCall();

    B93:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B99;

    B94:
        UnresolvedCall();
        if (x1 != 0) goto B96;

    B50:
        if (w9 != 0) goto B95;
        UnresolvedCall();

    B95:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B96:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B66;
        if (w8 == 0) goto B98;
        if (x1 != 0) goto B100;
        goto B58;

    B98:
        UnresolvedCall();
        if (x1 != 0) goto B100;

    B58:
        if (w9 != 0) goto B60;
        UnresolvedCall();

    B60:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B99:
        UnresolvedCall();

    B100:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B63;
        goto B103;

    B65:
        return Result();

    B66:
        UnresolvedCall();
    }

    public static UserMysekaiSiteHousingLayout[] CloneUserMysekaiSiteHousingLayout()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        if (x8 == 0) goto B25;
        UnresolvedCall();
        // cmp w19, #1
        if (ArmCondition.LT) goto B15;
        if (x20 == 0) goto B17;

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        if (x8 == 0) goto B25;
        // cmp w23, w9
        if (ArmCondition.HS) goto B20;
        if (x0 == 0) goto B25;
        ApiData.UserMysekaiSiteHousingLayout.Clone(/* … */);
        if (x0 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B16;

    B13:
        // cmp w23, w8
        if (ArmCondition.HS) goto B20;
        UnresolvedCall();
        // cmp w19, w23
        if (ArmCondition.NE) goto B7;

    B15:
        return Result();

    B16:
        UnresolvedCall();
        UnresolvedCall();

    B17:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        if (x8 != 0) goto B19;

    B25:
        UnresolvedCall();

    B19:
        if (w9 != 0) goto B26;

    B20:
        UnresolvedCall();

    B26:
        if (x0 == 0) goto B25;
        ApiData.UserMysekaiSiteHousingLayout.Clone(/* … */);
        UnresolvedCall();
    }

    public static List<UserMysekaiSiteHousingLayoutData> CloneUserMysekaiSiteHousingLayoutDatas(List<UserMysekaiSiteHousingLayoutData> original)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        // cmp w22, #1
        if (ArmCondition.LT) goto B9;
        if (x20 == 0) goto B10;

    B6:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B12;
        ApiData.UserMysekaiSiteHousingLayoutData.Clone(/* … */);
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B12;
        ApiData.UserMysekaiSiteHousingLayoutData.RenewMysekaiUniqueId(/* … */);
        // cmp w22, w21
        if (ArmCondition.NE) goto B6;

    B9:
        return Result();

    B10:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B12;
        ApiData.UserMysekaiSiteHousingLayoutData.Clone(/* … */);

    B12:
        UnresolvedCall();
    }

    private static bool CountCustomFixturesByBase(UserMysekaiSiteHousingLayoutData data, Dictionary<int, int> customToBaseMap, Dictionary<int, int> baseFixtureCounts)
    {
        // Generated implementations: 7, 316 bytes total.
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

    B2:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B52;
        if (w8 == 0) goto B22;
        if (x21 == 0) goto B23;

    B5:
        if (w8 == 0) goto B26;

    B6:
        Mysekai.MysekaiPresetUtility.<CountCustomFixturesByBase>g__Increment|20_0<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B27;
        if (x22 == 0) goto B28;

    B8:
        if (w8 == 0) goto B31;

    B9:
        Mysekai.MysekaiPresetUtility.<CountCustomFixturesByBase>g__Increment|20_0<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B32;
        if (x23 == 0) goto B33;

    B11:
        if (w8 == 0) goto B36;

    B12:
        Mysekai.MysekaiPresetUtility.<CountCustomFixturesByBase>g__Increment|20_0<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B37;
        if (x24 == 0) goto B38;

    B14:
        if (w8 == 0) goto B41;

    B15:
        Mysekai.MysekaiPresetUtility.<CountCustomFixturesByBase>g__Increment|20_0<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B42;
        if (x25 == 0) goto B43;

    B17:
        if (w8 == 0) goto B46;

    B18:
        Mysekai.MysekaiPresetUtility.<CountCustomFixturesByBase>g__Increment|20_0<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B47;
        if (x25 == 0) goto B48;

    B20:
        if (w8 == 0) goto B51;

    B21:
        Mysekai.MysekaiPresetUtility.<CountCustomFixturesByBase>g__Increment|20_0<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B22:
        UnresolvedCall();
        if (x21 != 0) goto B5;

    B23:
        if (w9 != 0) goto B25;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B26:
        UnresolvedCall();
        goto B6;

    B27:
        UnresolvedCall();
        if (x22 != 0) goto B8;

    B28:
        if (w9 != 0) goto B30;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B31:
        UnresolvedCall();
        goto B9;

    B32:
        UnresolvedCall();
        if (x23 != 0) goto B11;

    B33:
        if (w9 != 0) goto B35;
        UnresolvedCall();

    B35:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B36:
        UnresolvedCall();
        goto B12;

    B37:
        UnresolvedCall();
        if (x24 != 0) goto B14;

    B38:
        if (w9 != 0) goto B40;
        UnresolvedCall();

    B40:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B41:
        UnresolvedCall();
        goto B15;

    B42:
        UnresolvedCall();
        if (x25 != 0) goto B17;

    B43:
        if (w9 != 0) goto B45;
        UnresolvedCall();

    B45:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B46:
        UnresolvedCall();
        goto B18;

    B47:
        UnresolvedCall();
        if (x25 != 0) goto B20;

    B48:
        if (w9 != 0) goto B50;
        UnresolvedCall();

    B50:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B21;

    B51:
        UnresolvedCall();
        goto B21;

    B52:
        UnresolvedCall();
    }

    public static void DeletePresetThumbnailCache(string imagePath)
    {
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();

    B16:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        if (w8 == 0) goto B12;
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B6:
        UnresolvedCall();
        UnresolvedCall();

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = UnityEngine.Application.temporaryCachePath;
        System.String.Concat(/* … */);
        System.String.Concat(/* … */);
        CP.FileUtility.Exists(/* … */);
        if (w0 == 0) goto B11;
        TailCall(CP.FileUtility.DeleteFile);

    B11:
        return;

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B6;
        goto B7;
    }

    public static UniTask<ValueTuple<bool, UserMysekaiHousingEditLayoutResponse>> ExecutePostUserMysekaiPresetApplyApi(List<UserMysekaiHousingEditLayoutRequest> editList, int groupID, int slotID)
    {
        // Async MoveNext: 1044 bytes, 39 blocks, 11 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Sekai.Mysekai.MysekaiPresetService..ctor x1
        // Async call: Sekai.Mysekai.MysekaiPresetService.SendApplyPresetCell x1
        // Async call: System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x2
        // Generated implementations: 2, 1136 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static UniTask<Texture2D> GetCacheOrDownloadPresetThumbnailTexture(string imagePath, CancellationToken ct)
    {
        // Async MoveNext: 5468 bytes, 299 blocks, 146 conditional branches.
        // Async call: CP.FileUtility.Exists x1
        // Async call: CP.FileUtility.WriteAllBytes x1
        // Async call: CP.LogUtility.LogError x2
        // Async call: Cysharp.Threading.Tasks.UniTask.RunOnThreadPool<__Il2CppFullySharedGenericType> x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x2
        // Async call: Sekai.Mysekai.MysekaiPresetUtility.GetRescaleSize x1
        // Async call: Sekai.Mysekai.MysekaiPresetUtility.RescaleTexture x1
        // Async call: Sekai.Mysekai.MysekaiPresetUtility.TextureWebRequest x1
        // Async call: Sekai.Mysekai.MysekaiPresetUtility.get_CacheDirectoryPath x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.IO.Directory.CreateDirectory x1
        // Async call: System.IO.Directory.Exists x1
        // Async call: System.IO.Path.GetDirectoryName x1
        // Async call: System.Object..ctor x1
        // Async call: System.String.Concat x1
        // Async call: System.String.Format x1
        // Async call: UnityEngine.ImageConversion.EncodeToPNG x1
        // Async call: UnityEngine.ImageConversion.LoadImage x1
        // Async call: UnityEngine.Object.Destroy x2
        // Async call: UnityEngine.Object.op_Equality x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Async call: UnityEngine.Texture2D..ctor x3
        // Async call: UnityEngine.Texture2D.Apply x3
        // Async call: UnityEngine.Texture2D.GetPixels32 x2
        // Async call: UnityEngine.Texture2D.SetPixels32 x2
        // Generated implementations: 3, 5572 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static MysekaiPresetModel GetCanvasPresetModel(List<UserMysekaiSiteHousingLayoutData> presetData, UserMysekaiSiteHousingLayout[] cloneUserData, UserMysekaiCanvasLayout layout, int currentSiteId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiPresetModel>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Mysekai.MysekaiPresetUtility.GetUserCanvasCount(/* … */);
        if (x22 == 0) goto B18;
        if (x21 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;
        goto B12;

    B8:
        if (w8 == 0) goto B11;

    B9:
        Mysekai.MysekaiPresetUtility.GetUserCanvasCount(/* … */);
        // cmp w25, w8
        if (ArmCondition.LT) goto B12;
        goto B17;

    B11:
        UnresolvedCall();
        goto B9;

    B12:
        if (x8 == 0) goto B18;
        // cmp w9, w19
        if (ArmCondition.NE) goto B8;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        Mysekai.MysekaiPresetUtility.GetUserCanvasCount(/* … */);
        // cmp w25, w8
        if (ArmCondition.LT) goto B12;

    B17:
        return Result();

    B18:
        UnresolvedCall();
    }

    private static int GetCollectionCount(List<UserMysekaiSiteHousingLayoutData> presetData, int resourceId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B52;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B52:
        if (x0 == 0) goto B38;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        if ((w9 & (1UL << 0)) != 0) goto B54;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B54:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B34;
        if (x0 == 0) goto B35;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        if ((w9 & (1UL << 0)) != 0) goto B55;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B55:
        if ((w9 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B24;
        // cmp w8, w20
        goto B13;

    B21:

    B22:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B4;
        goto B36;

    B24:
        UnresolvedCall();
        goto B37;
        goto B27;
        goto B27;

    B27:
        // cmp w1, #1
        if (ArmCondition.NE) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        goto B22;

    B29:

    B30:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 != 0) goto B39;
        return Result();

    B32:

    B33:
        UnresolvedCall();
        goto B47;

    B34:
        UnresolvedCall();
        goto B37;

    B35:
        UnresolvedCall();
        goto B37;

    B36:
        UnresolvedCall();

    B37:

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();
        goto B33;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;

    B46:

    B47:
        // cmp w20, #1
        if (ArmCondition.NE) goto B49;
        UnresolvedCall();
        UnresolvedCall();
        goto B30;

    B49:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static MysekaiPresetModel GetCollectionCounts(List<UserMysekaiCustomFixtureCollectionLayout> presetFixtures, UserMysekaiSiteHousingLayout[] cloneUserData, UserMysekaiCustomFixtureCollectionLayout layout, int currentSiteId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiPresetModel>(/* … */);
        if (x23 == 0) goto B45;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x20 == 0) goto B23;
        if (x22 == 0) goto B21;

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        if ((w9 & (1UL << 0)) != 0) goto B65;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B65:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B50;
        // cmp w8, w9
        if (ArmCondition.NE) goto B5;
        goto B5;

    B14:
        if ((w9 & (1UL << 0)) != 0) goto B66;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B66:
        if ((w9 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B50;
        // cmp w8, w9
        if (ArmCondition.EQ) goto B41;

    B21:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B14;
        goto B24;

    B23:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B42;

    B24:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B67:
        if (x21 == 0) goto B45;
        // cmp w8, #1
        if (x22 == 0) goto B39;
        if (ArmCondition.LT) goto B40;
        goto B33;

    B29:
        if (w8 == 0) goto B32;

    B70:
        Mysekai.MysekaiPresetUtility.GetCollectionSiteCount(/* … */);
        // cmp w25, w8
        if (ArmCondition.LT) goto B33;
        goto B40;

    B32:
        UnresolvedCall();
        goto B70;

    B33:
        if (x23 == 0) goto B45;
        // cmp w9, w19
        if (ArmCondition.NE) goto B29;
        if (w8 != 0) goto B72;
        UnresolvedCall();

    B72:
        Mysekai.MysekaiPresetUtility.GetCollectionSiteCount(/* … */);
        // cmp w25, w8
        if (ArmCondition.LT) goto B33;
        goto B40;

    B39:
        if (ArmCondition.GE) goto B44;

    B40:
        return Result();

    B41:
        UnresolvedCall();
        goto B52;

    B42:
        if ((w9 & (1UL << 0)) != 0) goto B46;
        UnresolvedCall();
        goto B47;

    B44:

    B45:
        UnresolvedCall();

    B46:

    B47:
        if ((w9 & (1UL << 0)) != 0) goto B49;
        UnresolvedCall();

    B49:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B51;

    B50:
        UnresolvedCall();
        goto B52;

    B51:
        UnresolvedCall();

    B52:
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;

    B60:
        // cmp w1, #1
        if (ArmCondition.NE) goto B63;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x23 == 0) goto B67;
        UnresolvedCall();

    B63:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static int GetCollectionSiteCount(UserMysekaiSiteHousingLayout user, UserMysekaiCustomFixtureCollectionLayout layout)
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
        if (x19 == 0) goto B50;
        if (x0 == 0) goto B50;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B41;
        if ((w9 & (1UL << 0)) != 0) goto B62;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B62:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B46;
        if (x0 == 0) goto B47;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x20 == 0) goto B22;

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
        if ((w9 & (1UL << 0)) != 0) goto B63;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B63:
        if ((w9 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B32;
        // cmp w8, w9
        goto B14;

    B22:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B26;

    B23:

    B24:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B5;
        goto B48;

    B26:
        if ((w9 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        goto B29;

    B28:

    B29:
        if ((w9 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B33;

    B32:
        UnresolvedCall();
        goto B49;

    B33:
        UnresolvedCall();
        goto B49;
        goto B39;
        goto B39;
        goto B39;
        goto B39;
        goto B39;

    B39:
        // cmp w1, #1
        if (ArmCondition.NE) goto B44;
        UnresolvedCall();
        UnresolvedCall();
        goto B24;

    B41:

    B42:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 != 0) goto B51;
        return Result();

    B44:

    B45:
        UnresolvedCall();
        goto B59;

    B46:
        UnresolvedCall();
        goto B49;

    B47:
        UnresolvedCall();
        goto B49;

    B48:
        UnresolvedCall();

    B49:

    B50:
        UnresolvedCall();

    B51:
        UnresolvedCall();
        goto B45;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;

    B58:

    B59:
        // cmp w20, #1
        if (ArmCondition.NE) goto B61;
        UnresolvedCall();
        UnresolvedCall();
        goto B42;

    B61:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static MysekaiPresetModel GetCustomFixtureCounts(List<UserMysekaiSiteHousingLayoutData> presetData, UserMysekaiSiteHousingLayout[] cloneUserData, int mysekaiFixtureId, int currentSiteId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiPresetModel>(/* … */);
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        Mysekai.MysekaiPresetUtility.GetUseCustomFixtureCount(/* … */);
        if (x23 == 0) goto B18;
        if (x21 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;
        goto B24;

    B23:
        // cmp w26, w8
        if (ArmCondition.GE) goto B17;

    B24:
        if (x28 == 0) goto B18;
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        Mysekai.MysekaiPresetUtility.GetUseCustomFixtureCount(/* … */);
        // cmp w8, w19
        if (ArmCondition.NE) goto B23;
        // cmp w26, w8
        if (ArmCondition.LT) goto B24;

    B17:
        return Result();

    B18:
        UnresolvedCall();
    }

    private static MysekaiPresetModel GetGrowingPlantFixturePresetModel(List<UserMysekaiSiteHousingLayoutData> presetData, UserMysekaiSiteHousingLayout[] cloneUserData, UserMysekaiGrowingPlantLayout fixtureLayoutData, int currentSiteId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiPresetModel>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Mysekai.MysekaiPresetUtility.GetUserGrowingPlantFixtureCount(/* … */);
        if (x22 == 0) goto B18;
        if (x21 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;
        goto B12;

    B8:
        if (w8 == 0) goto B11;

    B9:
        Mysekai.MysekaiPresetUtility.GetUserGrowingPlantFixtureCount(/* … */);
        // cmp w25, w8
        if (ArmCondition.LT) goto B12;
        goto B17;

    B11:
        UnresolvedCall();
        goto B9;

    B12:
        if (x8 == 0) goto B18;
        // cmp w9, w19
        if (ArmCondition.NE) goto B8;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        Mysekai.MysekaiPresetUtility.GetUserGrowingPlantFixtureCount(/* … */);
        // cmp w25, w8
        if (ArmCondition.LT) goto B12;

    B17:
        return Result();

    B18:
        UnresolvedCall();
    }

    public static MasterMysekaiFixture GetHouseFixtureDataFromLayoutData(List<UserMysekaiSiteHousingLayoutData> layouts)
    {
        if ((w8 & (1UL << 0)) != 0) goto B92;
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

    B92:
        if (x0 == 0) goto B74;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B109;
        if ((w9 & (1UL << 0)) != 0) goto B94;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B94:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B105;
        // cmp w9, #2
        if (ArmCondition.NE) goto B4;
        if (x0 == 0) goto B107;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B45;
        if ((w9 & (1UL << 0)) != 0) goto B95;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B19;
        goto B114;

    B95:
        if ((w9 & (1UL << 0)) != 0) goto B114;

    B19:
        UnresolvedCall();

    B114:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B52;
        if (w8 != 0) goto B115;
        UnresolvedCall();

    B115:
        if ((w8 & (1UL << 0)) != 0) goto B117;
        UnresolvedCall();
        UnresolvedCall();

    B117:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B50;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B14;
        if (w8 != 0) goto B121;
        UnresolvedCall();

    B121:
        if ((w8 & (1UL << 0)) != 0) goto B123;
        UnresolvedCall();

    B123:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B50;
        MasterDataManager.GetMasterSystemFixture(/* … */);
        if (x0 == 0) goto B14;
        // cmp w8, #2
        if (ArmCondition.NE) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B53;
        UserDataManager.GetUserMysekaiFixture(/* … */);
        if (x0 == 0) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B129;
        MasterDataManager.GetMysekaiFixtures(/* … */);
        if (x0 == 0) goto B54;
        // cmp w8, #1
        if (ArmCondition.LT) goto B14;

    B126:
        if (x21 == 0) goto B51;
        // cmp w10, w11
        if (ArmCondition.EQ) goto B101;
        if (ArmCondition.NE) goto B126;
        goto B14;

    B101:
        goto B102;

    B45:

    B102:

    B127:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 != 0) goto B106;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B4;
        goto B71;

    B50:
        UnresolvedCall();
        goto B70;

    B51:
        UnresolvedCall();
        goto B70;

    B52:
        UnresolvedCall();
        goto B70;

    B53:
        UnresolvedCall();
        goto B70;

    B54:
        UnresolvedCall();
        goto B70;

    B129:
        UnresolvedCall();
        goto B70;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;

    B68:
        // cmp w1, #1
        if (ArmCondition.NE) goto B79;
        UnresolvedCall();
        UnresolvedCall();
        goto B127;

    B105:
        UnresolvedCall();
        goto B70;

    B106:
        UnresolvedCall();
        goto B70;

    B107:
        UnresolvedCall();

    B70:

    B74:
        UnresolvedCall();

    B79:
        UnresolvedCall();
        goto B83;
        goto B87;
        goto B82;

    B82:

    B83:
        goto B87;
        goto B87;
        goto B87;
        goto B87;

    B87:
        // cmp w1, #1
        if (ArmCondition.NE) goto B89;
        UnresolvedCall();
        UnresolvedCall();

    B109:

    B71:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x0 != 0) goto B111;
        return Result();

    B111:
        UnresolvedCall();

    B89:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static MysekaiPresetModel GetNormalFixturePresetModel(List<UserMysekaiSiteHousingLayoutData> presetData, UserMysekaiSiteHousingLayout[] cloneUserData, UserMysekaiFixtureLayout fixtureLayoutData, int currentSiteId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiPresetModel>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Mysekai.MysekaiPresetUtility.GetUserNormalFixtureCount(/* … */);
        if (x22 == 0) goto B18;
        if (x21 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;
        goto B12;

    B8:
        if (w8 == 0) goto B11;

    B9:
        Mysekai.MysekaiPresetUtility.GetUserNormalFixtureCount(/* … */);
        // cmp w25, w8
        if (ArmCondition.LT) goto B12;
        goto B17;

    B11:
        UnresolvedCall();
        goto B9;

    B12:
        if (x8 == 0) goto B18;
        // cmp w9, w19
        if (ArmCondition.NE) goto B8;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        Mysekai.MysekaiPresetUtility.GetUserNormalFixtureCount(/* … */);
        // cmp w25, w8
        if (ArmCondition.LT) goto B12;

    B17:
        return Result();

    B18:
        UnresolvedCall();
    }

    private static MysekaiPresetModel GetPhotoFixtureCounts(List<UserMysekaiCustomFixturePhotoLayout> presetFixtures, UserMysekaiSiteHousingLayout[] cloneUserData, UserMysekaiCustomFixturePhotoLayout layout, int currentSiteId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiPresetModel>(/* … */);
        if (x23 == 0) goto B45;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x20 == 0) goto B23;
        if (x22 == 0) goto B21;

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        if ((w9 & (1UL << 0)) != 0) goto B65;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B65:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B50;
        // cmp w8, w9
        if (ArmCondition.NE) goto B5;
        goto B5;

    B14:
        if ((w9 & (1UL << 0)) != 0) goto B66;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B66:
        if ((w9 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B50;
        // cmp w8, w9
        if (ArmCondition.EQ) goto B41;

    B21:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B14;
        goto B24;

    B23:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B42;

    B24:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B67:
        if (x21 == 0) goto B45;
        // cmp w8, #1
        if (x22 == 0) goto B39;
        if (ArmCondition.LT) goto B40;
        goto B33;

    B29:
        if (w8 == 0) goto B32;

    B70:
        Mysekai.MysekaiPresetUtility.GetPhotoSiteCount(/* … */);
        // cmp w25, w8
        if (ArmCondition.LT) goto B33;
        goto B40;

    B32:
        UnresolvedCall();
        goto B70;

    B33:
        if (x23 == 0) goto B45;
        // cmp w9, w19
        if (ArmCondition.NE) goto B29;
        if (w8 != 0) goto B72;
        UnresolvedCall();

    B72:
        Mysekai.MysekaiPresetUtility.GetPhotoSiteCount(/* … */);
        // cmp w25, w8
        if (ArmCondition.LT) goto B33;
        goto B40;

    B39:
        if (ArmCondition.GE) goto B44;

    B40:
        return Result();

    B41:
        UnresolvedCall();
        goto B52;

    B42:
        if ((w9 & (1UL << 0)) != 0) goto B46;
        UnresolvedCall();
        goto B47;

    B44:

    B45:
        UnresolvedCall();

    B46:

    B47:
        if ((w9 & (1UL << 0)) != 0) goto B49;
        UnresolvedCall();

    B49:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B51;

    B50:
        UnresolvedCall();
        goto B52;

    B51:
        UnresolvedCall();

    B52:
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;

    B60:
        // cmp w1, #1
        if (ArmCondition.NE) goto B63;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x23 == 0) goto B67;
        UnresolvedCall();

    B63:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static int GetPhotoSiteCount(UserMysekaiSiteHousingLayout user, UserMysekaiCustomFixturePhotoLayout layout)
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
        if (x19 == 0) goto B50;
        if (x0 == 0) goto B50;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B41;
        if ((w9 & (1UL << 0)) != 0) goto B62;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B62:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B46;
        if (x0 == 0) goto B47;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x20 == 0) goto B22;

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
        if ((w9 & (1UL << 0)) != 0) goto B63;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B63:
        if ((w9 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B32;
        // cmp w8, w9
        goto B14;

    B22:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B26;

    B23:

    B24:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B5;
        goto B48;

    B26:
        if ((w9 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        goto B29;

    B28:

    B29:
        if ((w9 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B33;

    B32:
        UnresolvedCall();
        goto B49;

    B33:
        UnresolvedCall();
        goto B49;
        goto B39;
        goto B39;
        goto B39;
        goto B39;
        goto B39;

    B39:
        // cmp w1, #1
        if (ArmCondition.NE) goto B44;
        UnresolvedCall();
        UnresolvedCall();
        goto B24;

    B41:

    B42:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 != 0) goto B51;
        return Result();

    B44:

    B45:
        UnresolvedCall();
        goto B59;

    B46:
        UnresolvedCall();
        goto B49;

    B47:
        UnresolvedCall();
        goto B49;

    B48:
        UnresolvedCall();

    B49:

    B50:
        UnresolvedCall();

    B51:
        UnresolvedCall();
        goto B45;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;

    B58:

    B59:
        // cmp w20, #1
        if (ArmCondition.NE) goto B61;
        UnresolvedCall();
        UnresolvedCall();
        goto B42;

    B61:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static ValueTuple<int, int> GetRescaleSize(int originalWidth, int originalHeight, int newWidth, int newHeight)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w9, w8
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();
    }

    private static int GetUseCustomFixtureCount(List<UserMysekaiSiteHousingLayoutData> presetData, int fixtureId, Dictionary<int, int> customToBaseMap)
    {
        if ((w8 & (1UL << 0)) != 0) goto B234;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B234:
        if (x21 != 0) goto B236;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B236:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B127;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B15;

    B238:
        Mysekai.MysekaiPresetUtility.CountCustomFixturesByBase(/* … */);

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B241;
        if ((w9 & (1UL << 0)) != 0) goto B239;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B20;
        goto B240;

    B239:
        if ((w9 & (1UL << 0)) != 0) goto B240;

    B20:
        UnresolvedCall();

    B240:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B238;
        UnresolvedCall();
        goto B238;

    B241:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B242:
        if (x20 == 0) goto B127;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        // cmp w0, #0
        return Result();

    B127:
        UnresolvedCall();
        goto B244;
        goto B244;
        goto B244;

    B244:
        // cmp w1, #1
        if (ArmCondition.NE) goto B246;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B242;
        UnresolvedCall();

    B246:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static int GetUserCanvasCount(List<UserMysekaiSiteHousingLayoutData> presetData, UserMysekaiCanvasLayout layout)
    {
        if ((w8 & (1UL << 0)) != 0) goto B65;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B65:
        if (x0 == 0) goto B51;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B42;
        if ((w9 & (1UL << 0)) != 0) goto B67;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B67:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B47;
        if (x0 == 0) goto B48;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x20 == 0) goto B23;

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        if ((w9 & (1UL << 0)) != 0) goto B68;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B68:
        if ((w9 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B33;
        // cmp w9, w10
        if (ArmCondition.NE) goto B13;
        // cmp w9, w10
        if (ArmCondition.NE) goto B13;
        // cmp w8, w9
        goto B13;

    B23:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B27;

    B24:

    B25:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B4;
        goto B49;

    B27:
        if ((w9 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();
        goto B30;

    B29:

    B30:
        if ((w9 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B34;

    B33:
        UnresolvedCall();
        goto B50;

    B34:
        UnresolvedCall();
        goto B50;
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;

    B40:
        // cmp w1, #1
        if (ArmCondition.NE) goto B45;
        UnresolvedCall();
        UnresolvedCall();
        goto B25;

    B42:

    B43:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 != 0) goto B52;
        return Result();

    B45:

    B46:
        UnresolvedCall();
        goto B60;

    B47:
        UnresolvedCall();
        goto B50;

    B48:
        UnresolvedCall();
        goto B50;

    B49:
        UnresolvedCall();

    B50:

    B51:
        UnresolvedCall();

    B52:
        UnresolvedCall();
        goto B46;
        goto B59;
        goto B59;
        goto B59;
        goto B59;
        goto B59;
        goto B59;

    B59:

    B60:
        // cmp w20, #1
        if (ArmCondition.NE) goto B62;
        UnresolvedCall();
        UnresolvedCall();
        goto B43;

    B62:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static int GetUserGrowingPlantFixtureCount(List<UserMysekaiSiteHousingLayoutData> presetData, UserMysekaiGrowingPlantLayout fixtureLayoutData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B63;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B63:
        if (x0 == 0) goto B49;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B40;
        if ((w9 & (1UL << 0)) != 0) goto B65;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B65:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B45;
        if (x0 == 0) goto B46;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x20 == 0) goto B21;

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B22;
        if ((w9 & (1UL << 0)) != 0) goto B66;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B66:
        if ((w9 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B31;
        // cmp w8, w9
        goto B13;

    B21:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B25;

    B22:

    B23:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B4;
        goto B47;

    B25:
        if ((w9 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();
        goto B28;

    B27:

    B28:
        if ((w9 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B32;

    B31:
        UnresolvedCall();
        goto B48;

    B32:
        UnresolvedCall();
        goto B48;
        goto B38;
        goto B38;
        goto B38;
        goto B38;
        goto B38;

    B38:
        // cmp w1, #1
        if (ArmCondition.NE) goto B43;
        UnresolvedCall();
        UnresolvedCall();
        goto B23;

    B40:

    B41:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 != 0) goto B50;
        return Result();

    B43:

    B44:
        UnresolvedCall();
        goto B58;

    B45:
        UnresolvedCall();
        goto B48;

    B46:
        UnresolvedCall();
        goto B48;

    B47:
        UnresolvedCall();

    B48:

    B49:
        UnresolvedCall();

    B50:
        UnresolvedCall();
        goto B44;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;

    B57:

    B58:
        // cmp w20, #1
        if (ArmCondition.NE) goto B60;
        UnresolvedCall();
        UnresolvedCall();
        goto B41;

    B60:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static int GetUserNormalFixtureCount(List<UserMysekaiSiteHousingLayoutData> presetData, UserMysekaiFixtureLayout fixtureLayoutData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B64;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B64:
        if (x0 == 0) goto B50;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B41;
        if ((w9 & (1UL << 0)) != 0) goto B66;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B66:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B46;
        if (x0 == 0) goto B47;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x20 == 0) goto B22;

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
        if ((w9 & (1UL << 0)) != 0) goto B67;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B67:
        if ((w9 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B32;
        // cmp w9, w10
        if (ArmCondition.NE) goto B13;
        // cmp w8, w9
        goto B13;

    B22:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B26;

    B23:

    B24:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B4;
        goto B48;

    B26:
        if ((w9 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        goto B29;

    B28:

    B29:
        if ((w9 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B33;

    B32:
        UnresolvedCall();
        goto B49;

    B33:
        UnresolvedCall();
        goto B49;
        goto B39;
        goto B39;
        goto B39;
        goto B39;
        goto B39;

    B39:
        // cmp w1, #1
        if (ArmCondition.NE) goto B44;
        UnresolvedCall();
        UnresolvedCall();
        goto B24;

    B41:

    B42:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 != 0) goto B51;
        return Result();

    B44:

    B45:
        UnresolvedCall();
        goto B59;

    B46:
        UnresolvedCall();
        goto B49;

    B47:
        UnresolvedCall();
        goto B49;

    B48:
        UnresolvedCall();

    B49:

    B50:
        UnresolvedCall();

    B51:
        UnresolvedCall();
        goto B45;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;

    B58:

    B59:
        // cmp w20, #1
        if (ArmCondition.NE) goto B61;
        UnresolvedCall();
        UnresolvedCall();
        goto B42;

    B61:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static bool HasBondsHonorFixture(List<UserMysekaiSiteHousingLayoutData> presetData)
    {
        // Generated implementations: 2, 320 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B98;
        if (w8 == 0) goto B6;

    B2:
        if (x20 == 0) goto B7;

    B3:
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B4:
        goto B53;

    B98:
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
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x20 != 0) goto B3;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B10:
        if (x19 == 0) goto B66;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B51;
        if ((w9 & (1UL << 0)) != 0) goto B100;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B17;
        goto B101;

    B100:
        if ((w9 & (1UL << 0)) != 0) goto B101;

    B17:
        UnresolvedCall();

    B101:
        UnresolvedCall();
        UnresolvedCall();
        if (x26 == 0) goto B59;
        if (x8 == 0) goto B60;
        // cmp w19, #1
        if (ArmCondition.MI) goto B12;
        goto B103;

    B102:

    B24:
        // cmp w19, #0
        if (ArmCondition.LE) goto B12;

    B103:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiPresetUtility.<>c__DisplayClass14_0>(/* … */);
        if (x0 == 0) goto B61;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B62;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B63;
        if (x22 == 0) goto B42;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;

    B42:
        if (x0 == 0) goto B64;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        goto B102;

    B51:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B52:

    B53:
        return Result();

    B59:
        UnresolvedCall();
        goto B65;

    B60:
        UnresolvedCall();
        goto B65;

    B61:
        UnresolvedCall();
        goto B65;

    B62:
        UnresolvedCall();
        goto B65;

    B63:
        UnresolvedCall();
        goto B65;

    B64:
        UnresolvedCall();

    B65:

    B66:
        UnresolvedCall();
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;

    B109:
        // cmp w1, #1
        if (ArmCondition.NE) goto B112;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B52;
        UnresolvedCall();

    B112:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static bool HasCanvasFixture(List<UserMysekaiSiteHousingLayoutData> presetData)
    {
        // Generated implementations: 1, 88 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B66;
        if (w8 == 0) goto B67;

    B64:
        if (x1 == 0) goto B7;

    B65:
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B4:
        goto B36;

    B66:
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
        if (w8 != 0) goto B64;

    B67:
        UnresolvedCall();
        if (x1 != 0) goto B65;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B10:
        if (x19 == 0) goto B45;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B34;
        if ((w9 & (1UL << 0)) != 0) goto B69;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B17;
        goto B70;

    B69:
        if ((w9 & (1UL << 0)) != 0) goto B70;

    B17:
        UnresolvedCall();

    B70:
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B38;
        if (x8 == 0) goto B39;
        // cmp w20, #1
        if (ArmCondition.MI) goto B12;
        goto B73;

    B22:

    B72:
        // cmp w20, #0
        if (ArmCondition.LE) goto B12;

    B73:
        if (x0 == 0) goto B40;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 != 0) goto B76;
        UnresolvedCall();

    B76:
        Mysekai.MysekaiPresetUtility.GetUserCanvasCount(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B42;
        if (x0 == 0) goto B41;
        UserDataManager.GetUserMysekaiCanvas(/* … */);
        if (x0 == 0) goto B78;
        // cmp w8, w22
        if (ArmCondition.GE) goto B72;
        goto B32;

    B78:
        // cmp w8, w22
        if (ArmCondition.GE) goto B72;

    B32:
        if (x0 == 0) goto B43;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        goto B22;

    B34:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B35:

    B36:
        return Result();

    B38:
        UnresolvedCall();
        goto B44;

    B39:
        UnresolvedCall();
        goto B44;

    B40:
        UnresolvedCall();
        goto B44;

    B41:
        UnresolvedCall();
        goto B44;

    B42:
        UnresolvedCall();
        goto B44;

    B43:
        UnresolvedCall();

    B44:

    B45:
        UnresolvedCall();
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;

    B79:
        // cmp w1, #1
        if (ArmCondition.NE) goto B82;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B35;
        UnresolvedCall();

    B82:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static bool HasCollectionFixture(List<UserMysekaiSiteHousingLayoutData> presetData)
    {
        // Generated implementations: 1, 88 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B98;
        if (w8 == 0) goto B99;

    B96:
        if (x1 == 0) goto B7;

    B97:
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B4:
        goto B57;

    B98:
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
        if (w8 != 0) goto B96;

    B99:
        UnresolvedCall();
        if (x1 != 0) goto B97;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B10:
        if (x19 == 0) goto B67;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B101:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B55;
        if ((w9 & (1UL << 0)) != 0) goto B102;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B17;
        goto B103;

    B102:
        if ((w9 & (1UL << 0)) != 0) goto B103;

    B17:
        UnresolvedCall();

    B103:
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B60;
        if (x8 == 0) goto B61;
        // cmp w20, #1
        if (ArmCondition.MI) goto B101;
        goto B25;

    B104:

    B24:
        // cmp w20, #0
        if (ArmCondition.LE) goto B101;

    B25:
        if (x0 == 0) goto B62;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B64;
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        Mysekai.MysekaiPresetUtility.GetCollectionCount(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B63;
        UserDataManager.GetUserCustomProfileResource(/* … */);
        if (x0 == 0) goto B107;
        // cmp w8, w22
        if (ArmCondition.GE) goto B24;
        goto B46;

    B107:
        // cmp w8, w22
        if (ArmCondition.GE) goto B24;

    B46:
        if (x0 == 0) goto B65;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        goto B104;

    B55:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B56:

    B57:
        return Result();

    B60:
        UnresolvedCall();
        goto B66;

    B61:
        UnresolvedCall();
        goto B66;

    B62:
        UnresolvedCall();
        goto B66;

    B63:
        UnresolvedCall();
        goto B66;

    B64:
        UnresolvedCall();
        goto B66;

    B65:
        UnresolvedCall();

    B66:

    B67:
        UnresolvedCall();
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;

    B109:
        // cmp w1, #1
        if (ArmCondition.NE) goto B112;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B56;
        UnresolvedCall();

    B112:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static bool HasGrowingPlantFixture(List<UserMysekaiSiteHousingLayoutData> presetData)
    {
        // Generated implementations: 1, 88 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B66;
        if (w8 == 0) goto B67;

    B64:
        if (x1 == 0) goto B7;

    B65:
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B4:
        goto B36;

    B66:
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
        if (w8 != 0) goto B64;

    B67:
        UnresolvedCall();
        if (x1 != 0) goto B65;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B10:
        if (x19 == 0) goto B45;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B34;
        if ((w9 & (1UL << 0)) != 0) goto B69;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B17;
        goto B70;

    B69:
        if ((w9 & (1UL << 0)) != 0) goto B70;

    B17:
        UnresolvedCall();

    B70:
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B38;
        if (x8 == 0) goto B39;
        // cmp w20, #1
        if (ArmCondition.MI) goto B12;
        goto B73;

    B22:

    B72:
        // cmp w20, #0
        if (ArmCondition.LE) goto B12;

    B73:
        if (x0 == 0) goto B40;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 != 0) goto B76;
        UnresolvedCall();

    B76:
        Mysekai.MysekaiPresetUtility.GetUserGrowingPlantFixtureCount(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B42;
        if (x0 == 0) goto B41;
        UserDataManager.GetUserMysekaiFixture(/* … */);
        if (x0 == 0) goto B78;
        // cmp w8, w22
        if (ArmCondition.GE) goto B72;
        goto B32;

    B78:
        // cmp w8, w22
        if (ArmCondition.GE) goto B72;

    B32:
        if (x0 == 0) goto B43;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        goto B22;

    B34:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B35:

    B36:
        return Result();

    B38:
        UnresolvedCall();
        goto B44;

    B39:
        UnresolvedCall();
        goto B44;

    B40:
        UnresolvedCall();
        goto B44;

    B41:
        UnresolvedCall();
        goto B44;

    B42:
        UnresolvedCall();
        goto B44;

    B43:
        UnresolvedCall();

    B44:

    B45:
        UnresolvedCall();
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;

    B79:
        // cmp w1, #1
        if (ArmCondition.NE) goto B82;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B35;
        UnresolvedCall();

    B82:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static bool HasHonorFixture(List<UserMysekaiSiteHousingLayoutData> presetData)
    {
        // Generated implementations: 2, 320 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B98;
        if (w8 == 0) goto B6;

    B2:
        if (x20 == 0) goto B7;

    B3:
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B4:
        goto B53;

    B98:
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
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x20 != 0) goto B3;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B10:
        if (x19 == 0) goto B66;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B51;
        if ((w9 & (1UL << 0)) != 0) goto B100;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B17;
        goto B101;

    B100:
        if ((w9 & (1UL << 0)) != 0) goto B101;

    B17:
        UnresolvedCall();

    B101:
        UnresolvedCall();
        UnresolvedCall();
        if (x26 == 0) goto B59;
        if (x8 == 0) goto B60;
        // cmp w19, #1
        if (ArmCondition.MI) goto B12;
        goto B103;

    B102:

    B24:
        // cmp w19, #0
        if (ArmCondition.LE) goto B12;

    B103:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiPresetUtility.<>c__DisplayClass15_0>(/* … */);
        if (x0 == 0) goto B61;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B62;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B63;
        if (x22 == 0) goto B42;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;

    B42:
        if (x0 == 0) goto B64;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        goto B102;

    B51:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B52:

    B53:
        return Result();

    B59:
        UnresolvedCall();
        goto B65;

    B60:
        UnresolvedCall();
        goto B65;

    B61:
        UnresolvedCall();
        goto B65;

    B62:
        UnresolvedCall();
        goto B65;

    B63:
        UnresolvedCall();
        goto B65;

    B64:
        UnresolvedCall();

    B65:

    B66:
        UnresolvedCall();
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;

    B109:
        // cmp w1, #1
        if (ArmCondition.NE) goto B112;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B52;
        UnresolvedCall();

    B112:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static bool HasNormalFixture(List<UserMysekaiSiteHousingLayoutData> presetData)
    {
        // Generated implementations: 1, 88 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B82;
        if (w8 == 0) goto B6;

    B2:
        if (x20 == 0) goto B7;

    B3:
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B4:
        goto B48;

    B82:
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
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x20 != 0) goto B3;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B10:
        if (x19 == 0) goto B59;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B102:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B46;
        if ((w9 & (1UL << 0)) != 0) goto B85;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B17;
        goto B104;

    B85:
        if ((w9 & (1UL << 0)) != 0) goto B104;

    B17:
        UnresolvedCall();

    B104:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B121;
        if (x8 == 0) goto B52;
        // cmp w23, #1
        if (ArmCondition.MI) goto B102;
        goto B89;

    B106:
        // cmp w23, #0
        if (ArmCondition.LE) goto B102;

    B89:
        if (x0 == 0) goto B55;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x24 == 0) goto B54;
        if (w8 != 0) goto B108;
        UnresolvedCall();

    B108:
        if ((w8 & (1UL << 0)) != 0) goto B110;
        UnresolvedCall();

    B110:
        if (w8 == 0) goto B113;
        if ((w8 & (1UL << 0)) == 0) goto B114;
        goto B115;

    B113:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B115;

    B114:
        UnresolvedCall();
        UnresolvedCall();

    B115:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B53;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B92;
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B106;

    B92:
        if (w8 != 0) goto B118;
        UnresolvedCall();

    B118:
        Mysekai.MysekaiPresetUtility.GetUserNormalFixtureCount(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B56;
        UserDataManager.GetUserMysekaiFixture(/* … */);
        if (x0 == 0) goto B120;
        // cmp w8, w25
        if (ArmCondition.GE) goto B106;
        goto B44;

    B120:
        // cmp w8, w25
        if (ArmCondition.GE) goto B106;

    B44:
        if (x0 == 0) goto B57;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        goto B106;

    B46:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B47:

    B48:
        return Result();

    B121:
        UnresolvedCall();
        goto B58;

    B52:
        UnresolvedCall();
        goto B58;

    B53:
        UnresolvedCall();
        goto B58;

    B54:
        UnresolvedCall();
        goto B58;

    B55:
        UnresolvedCall();
        goto B58;

    B56:
        UnresolvedCall();
        goto B58;

    B57:
        UnresolvedCall();

    B58:

    B59:
        UnresolvedCall();
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;

    B97:
        // cmp w1, #1
        if (ArmCondition.NE) goto B100;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B47;
        UnresolvedCall();

    B100:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static bool HasPenlightFixture(List<UserMysekaiSiteHousingLayoutData> presetData)
    {
        // Generated implementations: 2, 136 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B100;
        if (w8 == 0) goto B6;

    B2:
        if (x20 == 0) goto B7;

    B3:
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B4:
        goto B55;

    B100:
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
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x20 != 0) goto B3;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B10:
        if (x19 == 0) goto B68;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B53;
        if ((w9 & (1UL << 0)) != 0) goto B102;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B17;
        goto B103;

    B102:
        if ((w9 & (1UL << 0)) != 0) goto B103;

    B17:
        UnresolvedCall();

    B103:
        UnresolvedCall();
        UnresolvedCall();
        if (x26 == 0) goto B61;
        if (x8 == 0) goto B62;
        // cmp w19, #1
        if (ArmCondition.MI) goto B12;
        goto B106;

    B40:

    B105:
        // cmp w19, #0
        if (ArmCondition.LE) goto B12;

    B106:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiPresetUtility.<>c__DisplayClass16_0>(/* … */);
        if (x0 == 0) goto B63;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B64;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B65;
        if (x22 == 0) goto B44;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B105;

    B44:
        if (x0 == 0) goto B66;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        goto B40;

    B53:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B54:

    B55:
        return Result();

    B61:
        UnresolvedCall();
        goto B67;

    B62:
        UnresolvedCall();
        goto B67;

    B63:
        UnresolvedCall();
        goto B67;

    B64:
        UnresolvedCall();
        goto B67;

    B65:
        UnresolvedCall();
        goto B67;

    B66:
        UnresolvedCall();

    B67:

    B68:
        UnresolvedCall();
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;

    B112:
        // cmp w1, #1
        if (ArmCondition.NE) goto B115;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B54;
        UnresolvedCall();

    B115:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static bool HasPhotoFixture(List<UserMysekaiSiteHousingLayoutData> presetData)
    {
        // Generated implementations: 2, 136 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B98;
        if (w8 == 0) goto B6;

    B2:
        if (x20 == 0) goto B7;

    B3:
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B4:
        goto B53;

    B98:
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
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x20 != 0) goto B3;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B10:
        if (x19 == 0) goto B66;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B51;
        if ((w9 & (1UL << 0)) != 0) goto B100;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B17;
        goto B101;

    B100:
        if ((w9 & (1UL << 0)) != 0) goto B101;

    B17:
        UnresolvedCall();

    B101:
        UnresolvedCall();
        UnresolvedCall();
        if (x26 == 0) goto B59;
        if (x8 == 0) goto B60;
        // cmp w19, #1
        if (ArmCondition.MI) goto B12;
        goto B103;

    B102:

    B24:
        // cmp w19, #0
        if (ArmCondition.LE) goto B12;

    B103:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiPresetUtility.<>c__DisplayClass23_0>(/* … */);
        if (x0 == 0) goto B61;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B62;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B63;
        if (x22 == 0) goto B42;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;

    B42:
        if (x0 == 0) goto B64;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        goto B102;

    B51:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B52:

    B53:
        return Result();

    B59:
        UnresolvedCall();
        goto B65;

    B60:
        UnresolvedCall();
        goto B65;

    B61:
        UnresolvedCall();
        goto B65;

    B62:
        UnresolvedCall();
        goto B65;

    B63:
        UnresolvedCall();
        goto B65;

    B64:
        UnresolvedCall();

    B65:

    B66:
        UnresolvedCall();
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;

    B109:
        // cmp w1, #1
        if (ArmCondition.NE) goto B112;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B52;
        UnresolvedCall();

    B112:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static bool HasRecordJacketFixture(List<UserMysekaiSiteHousingLayoutData> presetData)
    {
        // Generated implementations: 2, 136 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B98;
        if (w8 == 0) goto B6;

    B2:
        if (x20 == 0) goto B7;

    B3:
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B4:
        goto B53;

    B98:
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
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x20 != 0) goto B3;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B10:
        if (x19 == 0) goto B66;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B51;
        if ((w9 & (1UL << 0)) != 0) goto B100;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B17;
        goto B101;

    B100:
        if ((w9 & (1UL << 0)) != 0) goto B101;

    B17:
        UnresolvedCall();

    B101:
        UnresolvedCall();
        UnresolvedCall();
        if (x26 == 0) goto B59;
        if (x8 == 0) goto B60;
        // cmp w19, #1
        if (ArmCondition.MI) goto B12;
        goto B103;

    B102:

    B24:
        // cmp w19, #0
        if (ArmCondition.LE) goto B12;

    B103:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiPresetUtility.<>c__DisplayClass13_0>(/* … */);
        if (x0 == 0) goto B61;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B62;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B63;
        if (x22 == 0) goto B42;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;

    B42:
        if (x0 == 0) goto B64;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        goto B102;

    B51:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B52:

    B53:
        return Result();

    B59:
        UnresolvedCall();
        goto B65;

    B60:
        UnresolvedCall();
        goto B65;

    B61:
        UnresolvedCall();
        goto B65;

    B62:
        UnresolvedCall();
        goto B65;

    B63:
        UnresolvedCall();
        goto B65;

    B64:
        UnresolvedCall();

    B65:

    B66:
        UnresolvedCall();
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;

    B109:
        // cmp w1, #1
        if (ArmCondition.NE) goto B112;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B52;
        UnresolvedCall();

    B112:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static bool IncrementBaseFixtureCounts<T>(List<T> list, Func<T, int> getCustomFixtureId, Dictionary<int, int> customToBaseMap, Dictionary<int, int> baseFixtureCounts)
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x21 == 0) goto B32;
        if (ArmCondition.MI) goto B29;
        if (x19 == 0) goto B34;
        if (x23 == 0) goto B35;
        goto B9;

    B8:
        CP.LogUtility.LogError(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);
        // cmp w25, #0
        if (ArmCondition.LE) goto B30;

    B9:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if ((w8 & (1UL << 31)) != 0) goto B11;

    B11:
        CallIndirect(x8);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        MasterDataManager.GetMasterCustomFixture(/* … */);
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B15:
        if (x22 == 0) goto B32;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        // cmp w25, #0
        if (ArmCondition.GT) goto B9;
        goto B30;

    B18:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B25;
        if ((w8 & (1UL << 0)) == 0) goto B26;

    B20:
        if (w8 == 0) goto B27;

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        if (w8 != 0) goto B8;
        UnresolvedCall();
        goto B8;

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B26:
        UnresolvedCall();
        if (w8 != 0) goto B21;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B29:

    B30:
        // cmp x9, x8
        if (ArmCondition.NE) goto B33;
        return Result();

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();

    B34:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();

    B35:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if ((w8 & (1UL << 31)) != 0) goto B37;

    B37:
        CallIndirect(x8);
        UnresolvedCall();
    }

    public static bool IsCellLock(int slotNo)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B7;

    B3:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B8;
        goto B15;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B7:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;

    B8:
        MasterDataManager.GetMasterMysekaiSiteHousingPreset(/* … */);
        if (x0 == 0) goto B15;
        // cmp w8, w19
        if (ArmCondition.GE) goto B11;
        // cmp w8, w19
        if (ArmCondition.GE) goto B12;

    B11:
        return Result();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        Mysekai.MysekaiUtility.HasMysekaiColorfulPass(/* … */);
        return Result();

    B15:
        UnresolvedCall();
    }

    public static bool IsExtendedSlotByPass(int slotNo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMasterMysekaiSiteHousingPreset(/* … */);
        if (x0 == 0) goto B7;
        // cmp w8, w19
        if (ArmCondition.GE) goto B6;
        // cmp w8, w19
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public static bool IsHouseIncludedInLayout(MysekaiSiteType siteType, List<UserMysekaiSiteHousingLayoutData> layouts)
    {
        if ((w8 & (1UL << 0)) != 0) goto B98;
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

    B98:
        if (x20 == 0) goto B93;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B95;
        if ((w9 & (1UL << 0)) != 0) goto B79;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B79:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B89;
        // cmp w9, #2
        if (ArmCondition.NE) goto B4;
        if (x0 == 0) goto B91;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B85;
        if ((w9 & (1UL << 0)) != 0) goto B81;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B19;
        goto B101;

    B81:
        if ((w9 & (1UL << 0)) != 0) goto B101;

    B19:
        UnresolvedCall();

    B101:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B46;
        if (w8 != 0) goto B102;
        UnresolvedCall();

    B102:
        if ((w8 & (1UL << 0)) != 0) goto B104;
        UnresolvedCall();
        UnresolvedCall();

    B104:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B45;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B14;
        if (w8 != 0) goto B108;
        UnresolvedCall();

    B108:
        if ((w8 & (1UL << 0)) != 0) goto B110;
        UnresolvedCall();

    B110:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B45;
        MasterDataManager.GetMasterSystemFixture(/* … */);
        if (x0 == 0) goto B14;
        // cmp w8, #2
        if (ArmCondition.NE) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B115;
        UserDataManager.GetUserMysekaiFixture(/* … */);
        if (x0 == 0) goto B38;
        // cmp w8, #0
        goto B39;

    B85:
        goto B40;

    B38:

    B39:

    B40:

    B113:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 != 0) goto B90;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B4;
        goto B58;

    B45:
        UnresolvedCall();
        goto B92;

    B46:
        UnresolvedCall();
        goto B92;

    B115:
        UnresolvedCall();
        goto B92;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;

    B87:
        // cmp w1, #1
        if (ArmCondition.NE) goto B66;
        UnresolvedCall();
        UnresolvedCall();
        goto B113;

    B89:
        UnresolvedCall();
        goto B92;

    B90:
        UnresolvedCall();
        goto B92;

    B91:
        UnresolvedCall();

    B92:

    B93:
        UnresolvedCall();

    B66:
        UnresolvedCall();
        goto B69;
        goto B74;
        goto B74;
        goto B68;

    B68:

    B69:
        goto B74;
        goto B74;
        goto B74;

    B74:
        // cmp w1, #1
        if (ArmCondition.NE) goto B76;
        UnresolvedCall();
        UnresolvedCall();

    B95:

    B58:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x0 != 0) goto B97;
        return Result();

    B97:
        UnresolvedCall();

    B76:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static bool IsNeedFetchFromAnotherSite()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>);

    B3:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>);
    }

    public static bool IsOverLimitMaxLayout(List<UserMysekaiSiteHousingLayoutData> applyPresetData)
    {
        // Generated implementations: 4, 112 bytes total.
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
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B41;
        Mysekai.Site.SiteManager.GetCurrentSiteId(/* … */);
        if (w8 == 0) goto B43;
        if (x1 != 0) goto B45;
        goto B7;

    B43:
        UnresolvedCall();
        if (x1 != 0) goto B45;

    B7:
        if (w9 != 0) goto B44;
        UnresolvedCall();

    B44:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B45:
        System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B48;
        if (x1 == 0) goto B14;

    B47:
        System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B50;
        goto B41;

    B48:
        UnresolvedCall();
        if (x1 != 0) goto B47;

    B14:
        if (w9 != 0) goto B49;
        UnresolvedCall();

    B49:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B41;

    B50:
        if (x28 == 0) goto B41;
        // cmp w8, #1
        if (ArmCondition.LT) goto B39;
        goto B24;

    B21:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B22:
        System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType>(/* … */);

    B23:
        // cmp w27, w8
        if (ArmCondition.GE) goto B40;

    B24:
        if (x24 == 0) goto B41;
        // cmp w8, w19
        if (ArmCondition.EQ) goto B23;
        if (w8 == 0) goto B29;
        if (x22 != 0) goto B33;
        goto B30;

    B29:
        UnresolvedCall();
        if (x22 != 0) goto B33;

    B30:
        if (w9 != 0) goto B32;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B33:
        System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B36;
        if (x23 != 0) goto B22;
        goto B37;

    B36:
        UnresolvedCall();
        if (x23 != 0) goto B22;

    B37:
        if (w9 != 0) goto B21;
        UnresolvedCall();
        goto B21;

    B39:

    B40:
        Mysekai.SiteEditModeUtility.GetFixturePutLimitPutCost(/* … */);
        // cmp w0, w8
        return Result();

    B41:
        UnresolvedCall();
    }

    private static bool RemoveBondHonorFixtureIfExists(UserMysekaiSiteHousingLayout siteHousingLayout, UserMysekaiCustomFixtureBondsHonorLayout target)
    {
        // Generated implementations: 1, 124 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B38;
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

    B38:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiPresetUtility.<>c__DisplayClass35_0>(/* … */);
        if (x20 == 0) goto B23;
        UnresolvedCall();
        if (x22 == 0) goto B23;
        if (x0 == 0) goto B23;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if ((w9 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B41;

    B40:
        if ((w9 & (1UL << 0)) != 0) goto B41;

    B11:
        UnresolvedCall();

    B41:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B22;
        if (x23 != 0) goto B15;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B15:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x1 == 0) goto B6;
        if (x0 == 0) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        Mysekai.MysekaiPresetUtility.AddSettedFixtureToRequestList(/* … */);

    B20:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B21:
        return Result();

    B22:
        UnresolvedCall();
        goto B25;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();

    B25:
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;

    B33:
        // cmp w1, #1
        if (ArmCondition.NE) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B36;
        goto B21;

    B36:
        UnresolvedCall();

    B37:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static bool RemoveBondHonorFixtureOtherSiteIfNeeded(UserMysekaiCustomFixtureBondsHonorLayout target, List<UserMysekaiSiteHousingLayoutData> presetData, int currentSiteId, UserMysekaiSiteHousingLayout[] cloneUserData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B38;
        if (x0 == 0) goto B38;
        MasterDataManager.GetMasterCustomFixture(/* … */);
        if (x0 == 0) goto B11;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        Mysekai.MysekaiPresetUtility.GetCustomFixtureCounts(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B38;
        UserDataManager.GetUserMysekaiFixture(/* … */);
        if (x0 == 0) goto B19;
        if (x22 != 0) goto B20;
        goto B38;

    B11:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B33;
        if ((w8 & (1UL << 0)) == 0) goto B34;

    B13:
        if (w8 == 0) goto B35;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        CP.LogUtility.LogError(/* … */);
        goto B31;

    B19:
        if (x22 == 0) goto B38;

    B20:
        // cmp w8, w10
        if (ArmCondition.GE) goto B31;
        if (x19 == 0) goto B38;
        // cmp w8, #1
        if (ArmCondition.LT) goto B31;
        goto B25;

    B24:
        // cmp w23, w8
        if (ArmCondition.GE) goto B31;

    B25:
        if (x22 == 0) goto B38;
        // cmp w9, w20
        if (ArmCondition.EQ) goto B24;
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        Mysekai.MysekaiPresetUtility.RemoveBondHonorFixtureIfExists(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B37;
        goto B24;

    B31:

    B32:
        return Result();

    B33:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B34:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B35:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B37:
        goto B32;

    B38:
        UnresolvedCall();
    }

    private static int RemoveByBaseFixtureId<T>(List<T> list, Func<T, int> getCustomFixtureId, int targetBaseFixtureId, Dictionary<int, int> customToBaseMap, int toRemove)
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x22 == 0) goto B22;
        if (ArmCondition.MI) goto B15;
        // cmp w20, #1
        if (ArmCondition.LT) goto B15;
        if (x19 == 0) goto B18;
        if (x23 == 0) goto B19;

    B9:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if ((w8 & (1UL << 31)) != 0) goto B11;

    B11:
        CallIndirect(x8);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        // cmp w0, #0
        // ccmp w8, w24, #0, ne
        if (ArmCondition.NE) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);

    B13:
        if (ArmCondition.LT) goto B15;
        // cmp w20, #0
        if (ArmCondition.GT) goto B9;

    B15:
        // cmp x9, x8
        if (ArmCondition.NE) goto B17;
        return Result();

    B17:
        UnresolvedCall();

    B18:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();

    B19:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if ((w8 & (1UL << 31)) != 0) goto B21;

    B21:
        CallIndirect(x8);

    B22:
        UnresolvedCall();
    }

    private static void RemoveCanvasOtherSiteIfNeed(UserMysekaiCanvasLayout target, MysekaiPresetModel model, int currentSiteId, UserMysekaiSiteHousingLayout[] cloneUserData)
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B78;
        if (x0 == 0) goto B78;
        UserDataManager.GetUserMysekaiCanvas(/* … */);
        if (x0 == 0) goto B7;
        if (x22 != 0) goto B8;
        goto B78;

    B7:
        if (x22 == 0) goto B78;

    B8:
        // cmp w9, #1
        if (ArmCondition.LT) goto B77;
        // cmp w8, w10
        if (ArmCondition.GE) goto B77;
        if (x11 == 0) goto B78;
        // cmp w8, #1
        if (ArmCondition.LT) goto B77;
        goto B82;

    B13:
        // cmp w25, w8
        if (ArmCondition.GE) goto B77;

    B82:
        if (x22 == 0) goto B78;
        // cmp w8, w9
        if (ArmCondition.EQ) goto B13;
        if (x0 == 0) goto B78;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B18:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B56;
        if ((w9 & (1UL << 0)) != 0) goto B83;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B83:
        if ((w9 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        if (x27 == 0) goto B60;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B62;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B29;

    B28:
        Mysekai.MysekaiPresetUtility.AddSettedFixtureToRequestList(/* … */);

    B29:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B42;
        if ((w9 & (1UL << 0)) != 0) goto B84;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B34;
        goto B35;

    B84:
        if ((w9 & (1UL << 0)) != 0) goto B35;

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
        if (x1 == 0) goto B47;
        // cmp w8, w9
        if (ArmCondition.NE) goto B29;
        // cmp w8, w9
        if (ArmCondition.NE) goto B29;
        // cmp w8, w9
        if (ArmCondition.NE) goto B29;
        if (x0 == 0) goto B48;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        if (w8 != 0) goto B28;
        UnresolvedCall();
        goto B28;

    B42:

    B43:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x0 != 0) goto B61;
        // cmp w23, #9
        if (ArmCondition.EQ) goto B18;
        if (w23 == 0) goto B18;
        goto B57;

    B47:
        UnresolvedCall();
        goto B79;

    B48:
        UnresolvedCall();
        goto B79;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;

    B54:
        // cmp w24, #1
        if (ArmCondition.NE) goto B64;
        UnresolvedCall();
        UnresolvedCall();
        goto B43;

    B56:

    B57:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 != 0) goto B76;

    B58:
        // cmp w8, #8
        if (ArmCondition.EQ) goto B13;
        goto B77;

    B60:
        UnresolvedCall();
        goto B79;

    B61:
        UnresolvedCall();
        goto B79;

    B62:
        UnresolvedCall();
        goto B79;

    B64:
        UnresolvedCall();
        goto B74;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;

    B73:

    B74:
        // cmp w24, #1
        if (ArmCondition.NE) goto B80;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B58;

    B76:
        UnresolvedCall();

    B77:
        return;

    B78:
        UnresolvedCall();

    B79:
        UnresolvedCall();

    B80:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static void RemoveCollectionBaseFixtureOtherSiteIfNeeded(MasterMysekaiCustomFixture master, int currentSiteId, List<UserMysekaiSiteHousingLayoutData> presetData, UserMysekaiSiteHousingLayout[] cloneUserData)
    {
        // Generated implementations: 5, 2200 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B111;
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
        UnresolvedCall();
        UnresolvedCall();

    B111:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiPresetUtility.<>c__DisplayClass41_0>(/* … */);
        if (x21 == 0) goto B108;
        UnresolvedCall();
        if (x8 == 0) goto B108;
        if (w8 != 0) goto B113;
        UnresolvedCall();

    B113:
        Mysekai.MysekaiPresetUtility.GetCustomFixtureCounts(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B108;
        if (x0 == 0) goto B108;
        UserDataManager.GetUserMysekaiFixture(/* … */);
        if (x0 == 0) goto B115;
        if (x22 != 0) goto B12;
        goto B108;

    B115:
        if (x22 == 0) goto B108;

    B12:
        // cmp w8, w10
        if (ArmCondition.GE) goto B107;
        if (x19 == 0) goto B108;
        // cmp w8, #1
        if (ArmCondition.LT) goto B107;
        goto B120;

    B16:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B118:

    B119:
        // cmp w26, w8
        if (ArmCondition.GE) goto B107;

    B120:
        if (x22 == 0) goto B108;
        // cmp w8, w20
        if (ArmCondition.EQ) goto B119;
        if (x0 == 0) goto B108;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B123:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        if ((w9 & (1UL << 0)) != 0) goto B124;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B28;
        goto B125;

    B124:
        if ((w9 & (1UL << 0)) != 0) goto B125;

    B28:
        UnresolvedCall();

    B125:
        UnresolvedCall();
        UnresolvedCall();
        if (x27 == 0) goto B65;
        if (x24 != 0) goto B32;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B32:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x1 != 0) goto B49;
        if (x24 != 0) goto B35;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B35:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x1 != 0) goto B53;
        if (x24 != 0) goto B38;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B38:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x1 != 0) goto B57;
        if (x24 != 0) goto B41;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B41:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x1 != 0) goto B61;
        if (x24 != 0) goto B44;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B44:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x1 == 0) goto B123;
        if (x0 == 0) goto B70;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:
        Mysekai.MysekaiPresetUtility.AddSettedFixtureToRequestList(/* … */);
        goto B106;

    B49:
        if (x0 == 0) goto B66;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        if (w8 != 0) goto B52;
        UnresolvedCall();

    B52:
        Mysekai.MysekaiPresetUtility.AddSettedFixtureToRequestList(/* … */);
        goto B106;

    B53:
        if (x0 == 0) goto B67;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        if (w8 != 0) goto B56;
        UnresolvedCall();

    B56:
        Mysekai.MysekaiPresetUtility.AddSettedFixtureToRequestList(/* … */);
        goto B106;

    B57:
        if (x0 == 0) goto B68;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        if (w8 != 0) goto B60;
        UnresolvedCall();

    B60:
        Mysekai.MysekaiPresetUtility.AddSettedFixtureToRequestList(/* … */);
        goto B106;

    B61:
        if (x0 == 0) goto B69;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        if (w8 != 0) goto B64;
        UnresolvedCall();

    B64:
        Mysekai.MysekaiPresetUtility.AddSettedFixtureToRequestList(/* … */);
        goto B106;

    B65:
        UnresolvedCall();
        goto B109;

    B66:
        UnresolvedCall();
        goto B109;

    B67:
        UnresolvedCall();
        goto B109;

    B68:
        UnresolvedCall();
        goto B109;

    B69:
        UnresolvedCall();
        goto B109;

    B70:
        UnresolvedCall();
        goto B109;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;

    B103:
        // cmp w1, #1
        if (ArmCondition.NE) goto B110;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B118;
        UnresolvedCall();

    B106:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B107:
        return;

    B108:
        UnresolvedCall();

    B109:

    B110:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static void RemoveCollectionOtherSiteIfNeeded(UserMysekaiCustomFixtureCollectionLayout target, MysekaiPresetModel collectionModel, int currentSiteId, UserMysekaiSiteHousingLayout[] cloneUserData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B29;
        if (x0 == 0) goto B29;
        UserDataManager.GetUserCustomProfileResource(/* … */);
        if (x0 == 0) goto B7;
        if (x22 != 0) goto B8;
        goto B29;

    B7:
        if (x22 == 0) goto B29;

    B8:
        // cmp w8, w10
        if (ArmCondition.GE) goto B28;
        if (x19 == 0) goto B29;
        // cmp w8, #1
        if (ArmCondition.LT) goto B28;
        goto B15;

    B30:
        // cmp w25, w8
        if (ArmCondition.GE) goto B19;

    B15:
        if (x22 == 0) goto B29;
        // cmp w9, w20
        if (ArmCondition.EQ) goto B30;
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        Mysekai.MysekaiPresetUtility.RemoveFixtureIfExists(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B28;
        goto B30;

    B19:
        // cmp w8, #1
        if (ArmCondition.LT) goto B28;
        goto B24;

    B35:
        // cmp w25, w8
        if (ArmCondition.GE) goto B28;

    B24:
        if (x22 == 0) goto B29;
        // cmp w9, w20
        if (ArmCondition.EQ) goto B35;
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        Mysekai.MysekaiPresetUtility.RemoveFixtureIfExists(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B28;
        goto B35;

    B28:
        return;

    B29:
        UnresolvedCall();
    }

    public static bool RemoveExcessCustomFixturesByBase(List<UserMysekaiSiteHousingLayoutData> presetData)
    {
        // Generated implementations: 6, 144 bytes total.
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
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B150;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B8:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        Mysekai.MysekaiPresetUtility.CountCustomFixturesByBase(/* … */);
        goto B4;

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        if (x21 == 0) goto B150;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B16:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B147;
        if ((w9 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B20:
        if ((w9 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B26;
        goto B27;

    B25:
        if ((w9 & (1UL << 0)) != 0) goto B27;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B149;
        UserDataManager.GetUserMysekaiFixture(/* … */);
        if (x0 == 0) goto B30;
        goto B31;

    B30:

    B31:
        if ((w9 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B35;
        goto B36;

    B34:
        if ((w9 & (1UL << 0)) != 0) goto B36;

    B35:
        UnresolvedCall();

    B36:
        UnresolvedCall();
        UnresolvedCall();
        // cmp w24, w8
        if (ArmCondition.GE) goto B16;
        if ((w9 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B41;
        goto B42;

    B40:
        if ((w9 & (1UL << 0)) != 0) goto B42;

    B41:
        UnresolvedCall();

    B42:
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B43:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B105;
        if ((w9 & (1UL << 0)) != 0) goto B47;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B48;
        goto B49;

    B47:
        if ((w9 & (1UL << 0)) != 0) goto B49;

    B48:
        UnresolvedCall();

    B49:
        UnresolvedCall();
        UnresolvedCall();
        if (x26 == 0) goto B110;
        if (w8 == 0) goto B53;
        if (x24 != 0) goto B57;
        goto B54;

    B53:
        UnresolvedCall();
        if (x24 != 0) goto B57;

    B54:
        if (w9 != 0) goto B56;
        UnresolvedCall();

    B56:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B57:
        if (w8 != 0) goto B59;
        UnresolvedCall();

    B59:
        Mysekai.MysekaiPresetUtility.RemoveByBaseFixtureId<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B62;
        if (x24 != 0) goto B66;
        goto B63;

    B62:
        UnresolvedCall();
        if (x24 != 0) goto B66;

    B63:
        if (w9 != 0) goto B65;
        UnresolvedCall();

    B65:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B66:
        if (w8 != 0) goto B68;
        UnresolvedCall();

    B68:
        Mysekai.MysekaiPresetUtility.RemoveByBaseFixtureId<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B71;
        if (x24 != 0) goto B75;
        goto B72;

    B71:
        UnresolvedCall();
        if (x24 != 0) goto B75;

    B72:
        if (w9 != 0) goto B74;
        UnresolvedCall();

    B74:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B75:
        if (w8 != 0) goto B77;
        UnresolvedCall();

    B77:
        Mysekai.MysekaiPresetUtility.RemoveByBaseFixtureId<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B80;
        if (x24 != 0) goto B84;
        goto B81;

    B80:
        UnresolvedCall();
        if (x24 != 0) goto B84;

    B81:
        if (w9 != 0) goto B83;
        UnresolvedCall();

    B83:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B84:
        if (w8 != 0) goto B86;
        UnresolvedCall();

    B86:
        Mysekai.MysekaiPresetUtility.RemoveByBaseFixtureId<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B89;
        if (x24 != 0) goto B93;
        goto B90;

    B89:
        UnresolvedCall();
        if (x24 != 0) goto B93;

    B90:
        if (w9 != 0) goto B92;
        UnresolvedCall();

    B92:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B93:
        if (w8 != 0) goto B95;
        UnresolvedCall();

    B95:
        Mysekai.MysekaiPresetUtility.RemoveByBaseFixtureId<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B98;
        if (x24 != 0) goto B102;
        goto B99;

    B98:
        UnresolvedCall();
        if (x24 != 0) goto B102;

    B99:
        if (w9 != 0) goto B101;
        UnresolvedCall();

    B101:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B102:
        if (w8 != 0) goto B104;
        UnresolvedCall();

    B104:
        Mysekai.MysekaiPresetUtility.RemoveByBaseFixtureId<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w0, #0
        if (ArmCondition.GT) goto B43;

    B105:

    B106:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 != 0) goto B152;
        // cmp w22, #5
        if (ArmCondition.EQ) goto B16;
        if (w22 == 0) goto B16;
        goto B146;

    B110:
        UnresolvedCall();
        goto B153;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;

    B144:
        // cmp w1, #1
        if (ArmCondition.NE) goto B154;
        UnresolvedCall();
        UnresolvedCall();
        goto B106;

    B146:

    B147:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x0 != 0) goto B151;
        return Result();

    B149:
        UnresolvedCall();
        goto B153;

    B150:
        UnresolvedCall();

    B151:
        UnresolvedCall();

    B152:
        UnresolvedCall();

    B153:

    B154:
        UnresolvedCall();

    B155:
        goto B169;
        goto B157;

    B157:
        goto B155;
        goto B169;
        goto B169;
        goto B172;
        goto B169;
        goto B169;
        goto B169;
        goto B172;
        goto B169;
        goto B172;
        goto B169;
        goto B169;

    B169:
        // cmp w1, #1
        if (ArmCondition.NE) goto B171;
        UnresolvedCall();
        UnresolvedCall();
        goto B147;

    B171:
        UnresolvedCall();
        goto B176;

    B172:
        // cmp w1, #1
        if (ArmCondition.NE) goto B175;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B14;
        UnresolvedCall();

    B175:
        UnresolvedCall();

    B176:
        UnresolvedCall();
        UnresolvedCall();
    }

    private static bool RemoveFixtureIfExists(UserMysekaiSiteHousingLayout siteHousingLayout, UserMysekaiCustomFixtureCollectionLayout target, bool checkOnlyResourceId = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B58;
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

    B58:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiPresetUtility.<>c__DisplayClass45_0>(/* … */);
        if (x20 == 0) goto B38;
        UnresolvedCall();
        if (x19 == 0) goto B38;
        if (x0 == 0) goto B38;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if ((w21 & (1UL << 0)) == 0) goto B65;

    B7:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 == 0) goto B33;
        if ((w9 & (1UL << 0)) != 0) goto B62;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B63;

    B62:
        if ((w9 & (1UL << 0)) != 0) goto B63;

    B12:
        UnresolvedCall();

    B63:
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B36;
        if (x22 != 0) goto B16;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x1 == 0) goto B7;
        goto B69;

    B65:

    B19:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B33;
        if ((w9 & (1UL << 0)) != 0) goto B66;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B24;
        goto B67;

    B66:
        if ((w9 & (1UL << 0)) != 0) goto B67;

    B24:
        UnresolvedCall();

    B67:
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B37;
        if (x22 != 0) goto B28;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B28:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x1 == 0) goto B19;

    B69:
        if (x0 == 0) goto B39;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        Mysekai.MysekaiPresetUtility.AddSettedFixtureToRequestList(/* … */);
        goto B34;

    B33:

    B34:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B35:
        return Result();

    B36:
        UnresolvedCall();
        goto B40;

    B37:
        UnresolvedCall();
        goto B40;

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();

    B40:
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
        if (ArmCondition.NE) goto B57;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B35;
        UnresolvedCall();

    B57:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static bool RemoveFixtureIfExists(UserMysekaiSiteHousingLayout siteHousingLayout, UserMysekaiCustomFixturePenlightLayout target)
    {
        if ((w8 & (1UL << 0)) != 0) goto B38;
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

    B38:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiPresetUtility.<>c__DisplayClass43_0>(/* … */);
        if (x20 == 0) goto B23;
        UnresolvedCall();
        if (x22 == 0) goto B23;
        if (x0 == 0) goto B23;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if ((w9 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B41;

    B40:
        if ((w9 & (1UL << 0)) != 0) goto B41;

    B11:
        UnresolvedCall();

    B41:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B22;
        if (x23 != 0) goto B15;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B15:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x1 == 0) goto B6;
        if (x0 == 0) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        Mysekai.MysekaiPresetUtility.AddSettedFixtureToRequestList(/* … */);

    B20:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B21:
        return Result();

    B22:
        UnresolvedCall();
        goto B25;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();

    B25:
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;

    B33:
        // cmp w1, #1
        if (ArmCondition.NE) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B36;
        goto B21;

    B36:
        UnresolvedCall();

    B37:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static void RemoveGrowingPlantFixtureOtherSiteIfNeed(UserMysekaiGrowingPlantLayout target, MysekaiPresetModel model, int currentSiteId, UserMysekaiSiteHousingLayout[] cloneUserData)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B53;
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

    B53:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiPresetUtility.<>c__DisplayClass29_0>(/* … */);
        if (x21 == 0) goto B50;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B50;
        if (x0 == 0) goto B50;
        UserDataManager.GetUserMysekaiFixture(/* … */);
        if (x0 == 0) goto B55;
        if (x22 != 0) goto B9;
        goto B50;

    B55:
        if (x22 == 0) goto B50;

    B9:
        // cmp w9, #1
        if (ArmCondition.LT) goto B49;
        // cmp w8, w10
        if (ArmCondition.GE) goto B49;
        if (x19 == 0) goto B50;
        // cmp w8, #1
        if (ArmCondition.LT) goto B49;
        goto B59;

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:

    B58:
        // cmp w25, w8
        if (ArmCondition.GE) goto B49;

    B59:
        if (x22 == 0) goto B50;
        // cmp w8, w9
        if (ArmCondition.EQ) goto B58;
        if (x0 == 0) goto B50;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B21:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B60;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B26;
        goto B61;

    B60:
        if ((w9 & (1UL << 0)) != 0) goto B61;

    B26:
        UnresolvedCall();

    B61:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B35;
        if (x24 != 0) goto B30;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B30:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x1 == 0) goto B21;
        if (x0 == 0) goto B36;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        Mysekai.MysekaiPresetUtility.AddSettedFixtureToRequestList(/* … */);
        goto B48;

    B35:
        UnresolvedCall();
        goto B51;

    B36:
        UnresolvedCall();
        goto B51;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;

    B45:
        // cmp w1, #1
        if (ArmCondition.NE) goto B52;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B15;
        UnresolvedCall();

    B48:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B49:
        return;

    B50:
        UnresolvedCall();

    B51:

    B52:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static bool RemoveHonorFixtureIfExists(UserMysekaiSiteHousingLayout siteHousingLayout, UserMysekaiCustomFixtureHonorLayout target)
    {
        // Generated implementations: 1, 76 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B38;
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

    B38:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiPresetUtility.<>c__DisplayClass38_0>(/* … */);
        if (x20 == 0) goto B23;
        UnresolvedCall();
        if (x22 == 0) goto B23;
        if (x0 == 0) goto B23;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if ((w9 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B41;

    B40:
        if ((w9 & (1UL << 0)) != 0) goto B41;

    B11:
        UnresolvedCall();

    B41:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B22;
        if (x23 != 0) goto B15;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B15:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x1 == 0) goto B6;
        if (x0 == 0) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        Mysekai.MysekaiPresetUtility.AddSettedFixtureToRequestList(/* … */);

    B20:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B21:
        return Result();

    B22:
        UnresolvedCall();
        goto B25;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();

    B25:
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;

    B33:
        // cmp w1, #1
        if (ArmCondition.NE) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B36;
        goto B21;

    B36:
        UnresolvedCall();

    B37:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static bool RemoveHonorFixtureOtherSiteIfNeeded(UserMysekaiCustomFixtureHonorLayout target, List<UserMysekaiSiteHousingLayoutData> presetData, int currentSiteId, UserMysekaiSiteHousingLayout[] cloneUserData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B38;
        if (x0 == 0) goto B38;
        MasterDataManager.GetMasterCustomFixture(/* … */);
        if (x0 == 0) goto B11;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        Mysekai.MysekaiPresetUtility.GetCustomFixtureCounts(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B38;
        UserDataManager.GetUserMysekaiFixture(/* … */);
        if (x0 == 0) goto B19;
        if (x22 != 0) goto B20;
        goto B38;

    B11:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B33;
        if ((w8 & (1UL << 0)) == 0) goto B34;

    B13:
        if (w8 == 0) goto B35;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        CP.LogUtility.LogError(/* … */);
        goto B31;

    B19:
        if (x22 == 0) goto B38;

    B20:
        // cmp w8, w10
        if (ArmCondition.GE) goto B31;
        if (x19 == 0) goto B38;
        // cmp w8, #1
        if (ArmCondition.LT) goto B31;
        goto B25;

    B24:
        // cmp w23, w8
        if (ArmCondition.GE) goto B31;

    B25:
        if (x22 == 0) goto B38;
        // cmp w9, w20
        if (ArmCondition.EQ) goto B24;
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        Mysekai.MysekaiPresetUtility.RemoveHonorFixtureIfExists(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B37;
        goto B24;

    B31:

    B32:
        return Result();

    B33:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B34:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B35:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B37:
        goto B32;

    B38:
        UnresolvedCall();
    }

    private static void RemoveNormalFixtureOtherSiteIfNeed(UserMysekaiFixtureLayout target, MysekaiPresetModel model, int currentSiteId, UserMysekaiSiteHousingLayout[] cloneUserData)
    {
        // Generated implementations: 1, 76 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B62;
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

    B62:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiPresetUtility.<>c__DisplayClass49_0>(/* … */);
        if (x21 == 0) goto B59;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B59;
        if (x0 == 0) goto B59;
        UserDataManager.GetUserMysekaiFixture(/* … */);
        if (x0 == 0) goto B64;
        if (x22 != 0) goto B9;
        goto B59;

    B64:
        if (x22 == 0) goto B59;

    B9:
        // cmp w9, #1
        if (ArmCondition.LT) goto B58;
        // cmp w8, w10
        if (ArmCondition.GE) goto B58;
        if (x19 == 0) goto B59;
        // cmp w8, #1
        if (ArmCondition.LT) goto B58;
        goto B68;

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:

    B67:
        // cmp w26, w8
        if (ArmCondition.GE) goto B58;

    B68:
        if (x22 == 0) goto B59;
        // cmp w8, w9
        if (ArmCondition.EQ) goto B67;
        if (x0 == 0) goto B59;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B21:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B69;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B26;
        goto B70;

    B69:
        if ((w9 & (1UL << 0)) != 0) goto B70;

    B26:
        UnresolvedCall();

    B70:
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B39;
        if (x25 != 0) goto B72;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B72:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x24 == 0) goto B21;
        if (x0 == 0) goto B40;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        if (w8 != 0) goto B73;
        UnresolvedCall();

    B73:
        Mysekai.MysekaiPresetUtility.AddSettedFixtureToRequestList(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiUniqueID>(/* … */);
        if (x22 == 0) goto B41;
        Mysekai.FixtureManager.GetFixture(/* … */);
        if (x0 == 0) goto B57;
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        Mysekai.MysekaiPresetUtility.RemoveStackedFixture(/* … */);
        goto B57;

    B39:
        UnresolvedCall();
        goto B60;

    B40:
        UnresolvedCall();
        goto B60;

    B41:
        UnresolvedCall();
        goto B60;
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
        if (ArmCondition.NE) goto B61;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B15;
        UnresolvedCall();

    B57:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B58:
        return;

    B59:
        UnresolvedCall();

    B60:

    B61:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static bool RemovePenlightOtherSiteIfNeeded(UserMysekaiCustomFixturePenlightLayout target, List<UserMysekaiSiteHousingLayoutData> presetData, int currentSiteId, UserMysekaiSiteHousingLayout[] cloneUserData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B38;
        if (x0 == 0) goto B38;
        MasterDataManager.GetMasterCustomFixture(/* … */);
        if (x0 == 0) goto B11;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        Mysekai.MysekaiPresetUtility.GetCustomFixtureCounts(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B38;
        UserDataManager.GetUserMysekaiFixture(/* … */);
        if (x0 == 0) goto B19;
        if (x22 != 0) goto B20;
        goto B38;

    B11:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B33;
        if ((w8 & (1UL << 0)) == 0) goto B34;

    B13:
        if (w8 == 0) goto B35;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        CP.LogUtility.LogError(/* … */);
        goto B31;

    B19:
        if (x22 == 0) goto B38;

    B20:
        // cmp w8, w10
        if (ArmCondition.GE) goto B31;
        if (x19 == 0) goto B38;
        // cmp w8, #1
        if (ArmCondition.LT) goto B31;
        goto B25;

    B24:
        // cmp w23, w8
        if (ArmCondition.GE) goto B31;

    B25:
        if (x22 == 0) goto B38;
        // cmp w9, w20
        if (ArmCondition.EQ) goto B24;
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        Mysekai.MysekaiPresetUtility.RemoveFixtureIfExists(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B37;
        goto B24;

    B31:

    B32:
        return Result();

    B33:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B34:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B35:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B37:
        goto B32;

    B38:
        UnresolvedCall();
    }

    private static void RemovePhotoFixtureOtherSiteIfNeed(UserMysekaiCustomFixturePhotoLayout target, MysekaiPresetModel model, int currentSiteId, UserMysekaiSiteHousingLayout[] cloneUserData)
    {
        // Generated implementations: 2, 96 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B109;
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

    B109:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiPresetUtility.<>c__DisplayClass47_0>(/* … */);
        if (x21 == 0) goto B103;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B103;
        if (x0 == 0) goto B103;
        MasterDataManager.GetMasterCustomFixture(/* … */);
        if (x0 == 0) goto B50;
        if (x9 == 0) goto B103;
        // cmp w8, #1
        if (ArmCondition.LT) goto B46;
        goto B113;

    B9:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B10:

    B11:
        // cmp w28, w8
        if (ArmCondition.GE) goto B46;

    B113:
        if (x24 == 0) goto B103;
        // cmp w8, w10
        if (ArmCondition.EQ) goto B11;
        if (x0 == 0) goto B103;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B16:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        if ((w9 & (1UL << 0)) != 0) goto B114;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B21;
        goto B115;

    B114:
        if ((w9 & (1UL << 0)) != 0) goto B115;

    B21:
        UnresolvedCall();

    B115:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B31;
        if (x26 != 0) goto B25;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B25:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x1 == 0) goto B16;
        if (x0 == 0) goto B33;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        Mysekai.MysekaiPresetUtility.AddSettedFixtureToRequestList(/* … */);
        if (x22 == 0) goto B32;
        goto B16;

    B31:
        UnresolvedCall();
        goto B104;

    B32:
        UnresolvedCall();
        goto B104;

    B33:
        UnresolvedCall();
        goto B104;
        goto B117;
        goto B117;
        goto B117;
        goto B117;
        goto B117;
        goto B117;
        goto B117;
        goto B117;
        goto B117;

    B117:
        // cmp w1, #1
        if (ArmCondition.NE) goto B126;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x24 == 0) goto B10;
        UnresolvedCall();

    B46:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B103;
        UserDataManager.GetUserMysekaiFixture(/* … */);
        if (x0 == 0) goto B59;
        if (x22 != 0) goto B60;
        goto B103;

    B50:
        if (x8 == 0) goto B103;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B99;
        if ((w8 & (1UL << 0)) == 0) goto B100;

    B53:
        if (w8 == 0) goto B101;

    B54:
        if ((w8 & (1UL << 0)) != 0) goto B56;

    B55:
        UnresolvedCall();

    B56:
        if (w8 != 0) goto B120;
        UnresolvedCall();

    B120:
        CP.LogUtility.LogError(/* … */);
        goto B98;

    B59:
        if (x22 == 0) goto B103;

    B60:
        // cmp w8, w10
        if (ArmCondition.GE) goto B98;
        // cmp w8, #1
        if (ArmCondition.LT) goto B98;
        goto B122;

    B63:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B64:

    B65:
        // cmp w19, w8
        if (ArmCondition.GE) goto B98;

    B122:
        if (x22 == 0) goto B103;
        // cmp w8, w10
        if (ArmCondition.EQ) goto B65;
        if (x0 == 0) goto B103;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B70:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B63;
        if ((w9 & (1UL << 0)) != 0) goto B123;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B75;
        goto B76;

    B123:
        if ((w9 & (1UL << 0)) != 0) goto B76;

    B75:
        UnresolvedCall();

    B76:
        UnresolvedCall();
        UnresolvedCall();
        if (x28 == 0) goto B84;
        if (x24 != 0) goto B79;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B79:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x1 == 0) goto B70;
        if (x0 == 0) goto B85;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        if (w8 != 0) goto B83;
        UnresolvedCall();

    B83:
        Mysekai.MysekaiPresetUtility.AddSettedFixtureToRequestList(/* … */);
        goto B97;

    B84:
        UnresolvedCall();
        goto B104;

    B85:
        UnresolvedCall();
        goto B104;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;

    B94:
        // cmp w1, #1
        if (ArmCondition.NE) goto B105;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B64;
        UnresolvedCall();

    B97:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B98:
        return;

    B99:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B53;

    B100:
        UnresolvedCall();
        if (w8 != 0) goto B54;

    B101:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B55;
        goto B56;

    B103:
        UnresolvedCall();

    B104:

    B105:
        UnresolvedCall();
        goto B108;

    B126:
        UnresolvedCall();

    B108:
        UnresolvedCall();
        UnresolvedCall();
    }

    private static bool RemoveRecordJacketFixtureIfExists(UserMysekaiSiteHousingLayout siteHousingLayout, UserMysekaiCustomFixtureRecordJacketLayout target)
    {
        // Generated implementations: 1, 548 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B38;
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

    B38:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiPresetUtility.<>c__DisplayClass32_0>(/* … */);
        if (x20 == 0) goto B23;
        UnresolvedCall();
        if (x22 == 0) goto B23;
        if (x0 == 0) goto B23;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if ((w9 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B41;

    B40:
        if ((w9 & (1UL << 0)) != 0) goto B41;

    B11:
        UnresolvedCall();

    B41:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B22;
        if (x23 != 0) goto B15;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B15:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x1 == 0) goto B6;
        if (x0 == 0) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        Mysekai.MysekaiPresetUtility.AddSettedFixtureToRequestList(/* … */);

    B20:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B21:
        return Result();

    B22:
        UnresolvedCall();
        goto B25;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();

    B25:
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;

    B33:
        // cmp w1, #1
        if (ArmCondition.NE) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B36;
        goto B21;

    B36:
        UnresolvedCall();

    B37:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static bool RemoveRecordJacketFixtureOtherSiteIfNeeded(UserMysekaiCustomFixtureRecordJacketLayout target, List<UserMysekaiSiteHousingLayoutData> presetData, int currentSiteId, UserMysekaiSiteHousingLayout[] cloneUserData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B38;
        if (x0 == 0) goto B38;
        MasterDataManager.GetMasterCustomFixture(/* … */);
        if (x0 == 0) goto B11;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        Mysekai.MysekaiPresetUtility.GetCustomFixtureCounts(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B38;
        UserDataManager.GetUserMysekaiFixture(/* … */);
        if (x0 == 0) goto B19;
        if (x22 != 0) goto B20;
        goto B38;

    B11:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B33;
        if ((w8 & (1UL << 0)) == 0) goto B34;

    B13:
        if (w8 == 0) goto B35;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        CP.LogUtility.LogError(/* … */);
        goto B31;

    B19:
        if (x22 == 0) goto B38;

    B20:
        // cmp w8, w10
        if (ArmCondition.GE) goto B31;
        if (x19 == 0) goto B38;
        // cmp w8, #1
        if (ArmCondition.LT) goto B31;
        goto B25;

    B24:
        // cmp w23, w8
        if (ArmCondition.GE) goto B31;

    B25:
        if (x22 == 0) goto B38;
        // cmp w9, w20
        if (ArmCondition.EQ) goto B24;
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        Mysekai.MysekaiPresetUtility.RemoveRecordJacketFixtureIfExists(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B37;
        goto B24;

    B31:

    B32:
        return Result();

    B33:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B34:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B35:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B37:
        goto B32;

    B38:
        UnresolvedCall();
    }

    private static void RemoveStackedCustomFixture(FixtureController target, UserMysekaiSiteHousingLayoutData layerData)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B209;
        _ = Mysekai.FixtureController.CustomData;
        if (x0 == 0) goto B209;
        _ = Mysekai.FixtureController.UId;
        if (x0 == 0) goto B209;
        CallIndirect(x9);
        if (w8 == 0) goto B275;
        if ((w8 & (1UL << 0)) == 0) goto B276;

    B274:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B277;
        goto B209;

    B275:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B274;

    B276:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B209;

    B277:
        MasterDataManager.GetMasterCustomFixture(/* … */);
        if (x0 == 0) goto B279;
        if (w8 == 0) goto B21;

    B279:
        if (w8 == 0) goto B283;
        if ((w8 & (1UL << 0)) == 0) goto B284;

    B281:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B285;
        goto B209;

    B283:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B281;

    B284:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B209;

    B285:
        MasterDataManager.GetMasterCustomFixture(/* … */);
        if (x0 == 0) goto B76;
        // cmp w8, #2
        if (ArmCondition.NE) goto B76;
        if (x19 == 0) goto B209;
        if (x0 == 0) goto B209;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B290:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B301;
        if ((w9 & (1UL << 0)) != 0) goto B294;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B295;
        goto B296;

    B294:
        if ((w9 & (1UL << 0)) != 0) goto B296;

    B295:
        UnresolvedCall();

    B296:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B51;
        if (x0 == 0) goto B52;
        System.String.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B290;
        if (x0 == 0) goto B303;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);

    B301:
        goto B207;

    B21:
        if (x19 == 0) goto B209;
        if (x0 == 0) goto B209;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B24:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B50;
        if ((w9 & (1UL << 0)) != 0) goto B229;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B44;
        goto B45;

    B229:
        if ((w9 & (1UL << 0)) != 0) goto B45;

    B44:
        UnresolvedCall();

    B45:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B53;
        if (x0 == 0) goto B302;
        System.String.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        if (x0 == 0) goto B304;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);

    B50:
        goto B207;

    B51:
        UnresolvedCall();
        goto B213;

    B52:
        UnresolvedCall();
        goto B213;

    B53:
        UnresolvedCall();
        goto B213;

    B302:
        UnresolvedCall();
        goto B213;

    B303:
        UnresolvedCall();
        goto B213;

    B304:
        UnresolvedCall();
        goto B213;
        goto B69;
        goto B69;
        goto B315;
        goto B315;
        goto B69;
        goto B69;
        goto B69;
        goto B315;
        goto B315;
        goto B315;
        goto B69;
        goto B315;

    B69:
        // cmp w1, #1
        if (ArmCondition.NE) goto B314;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B279;
        goto B214;

    B314:
        UnresolvedCall();
        goto B226;

    B315:
        // cmp w1, #1
        if (ArmCondition.NE) goto B103;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 != 0) goto B214;

    B76:
        if (w8 == 0) goto B318;
        if ((w8 & (1UL << 0)) == 0) goto B319;

    B317:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B320;
        goto B209;

    B318:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B317;

    B319:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B209;

    B320:
        MasterDataManager.GetMasterCustomFixture(/* … */);
        if (x0 == 0) goto B112;
        // cmp w8, #3
        if (ArmCondition.NE) goto B112;
        if (x19 == 0) goto B209;
        if (x0 == 0) goto B209;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B87:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B98;
        if ((w9 & (1UL << 0)) != 0) goto B232;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B92;
        goto B93;

    B232:
        if ((w9 & (1UL << 0)) != 0) goto B93;

    B92:
        UnresolvedCall();

    B93:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B99;
        if (x0 == 0) goto B100;
        System.String.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B87;
        if (x0 == 0) goto B101;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);

    B98:
        goto B207;

    B99:
        UnresolvedCall();
        goto B213;

    B100:
        UnresolvedCall();
        goto B213;

    B101:
        UnresolvedCall();
        goto B213;

    B103:
        UnresolvedCall();
        goto B226;
        goto B110;
        goto B110;
        goto B110;
        goto B110;
        goto B110;
        goto B110;

    B110:
        // cmp w1, #1
        if (ArmCondition.NE) goto B139;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 != 0) goto B214;

    B112:
        if (w8 == 0) goto B324;
        if ((w8 & (1UL << 0)) == 0) goto B325;

    B323:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B326;
        goto B209;

    B324:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B323;

    B325:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B209;

    B326:
        MasterDataManager.GetMasterCustomFixture(/* … */);
        if (x0 == 0) goto B148;
        // cmp w8, #4
        if (ArmCondition.NE) goto B148;
        if (x19 == 0) goto B209;
        if (x0 == 0) goto B209;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B123:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B134;
        if ((w9 & (1UL << 0)) != 0) goto B235;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B128;
        goto B129;

    B235:
        if ((w9 & (1UL << 0)) != 0) goto B129;

    B128:
        UnresolvedCall();

    B129:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B135;
        if (x0 == 0) goto B136;
        System.String.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B123;
        if (x0 == 0) goto B137;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);

    B134:
        goto B207;

    B135:
        UnresolvedCall();
        goto B213;

    B136:
        UnresolvedCall();
        goto B213;

    B137:
        UnresolvedCall();
        goto B213;

    B139:
        UnresolvedCall();
        goto B226;
        goto B146;
        goto B146;
        goto B146;
        goto B146;
        goto B146;
        goto B146;

    B146:
        // cmp w1, #1
        if (ArmCondition.NE) goto B175;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 != 0) goto B214;

    B148:
        if (w8 == 0) goto B330;
        if ((w8 & (1UL << 0)) == 0) goto B331;

    B329:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B332;
        goto B209;

    B330:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B329;

    B331:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B209;

    B332:
        MasterDataManager.GetMasterCustomFixture(/* … */);
        if (x0 == 0) goto B334;
        // cmp w8, #5
        if (ArmCondition.NE) goto B334;
        if (x19 == 0) goto B209;
        if (x0 == 0) goto B209;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B159:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B170;
        if ((w9 & (1UL << 0)) != 0) goto B238;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B164;
        goto B165;

    B238:
        if ((w9 & (1UL << 0)) != 0) goto B165;

    B164:
        UnresolvedCall();

    B165:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B171;
        if (x0 == 0) goto B172;
        System.String.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B159;
        if (x0 == 0) goto B173;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);

    B170:
        goto B207;

    B171:
        UnresolvedCall();
        goto B213;

    B172:
        UnresolvedCall();
        goto B213;

    B173:
        UnresolvedCall();
        goto B213;

    B175:
        UnresolvedCall();
        goto B226;
        goto B182;
        goto B182;
        goto B182;
        goto B182;
        goto B182;
        goto B182;

    B182:
        // cmp w1, #1
        if (ArmCondition.NE) goto B215;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 != 0) goto B214;

    B334:
        if (w8 == 0) goto B337;
        if ((w8 & (1UL << 0)) == 0) goto B338;

    B336:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B339;
        goto B209;

    B337:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B336;

    B338:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B209;

    B339:
        MasterDataManager.GetMasterCustomFixture(/* … */);
        if (x0 == 0) goto B208;
        // cmp w8, #1
        if (ArmCondition.NE) goto B208;
        if (x19 == 0) goto B209;
        if (x0 == 0) goto B209;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B269:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B206;
        if ((w9 & (1UL << 0)) != 0) goto B272;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B200;
        goto B201;

    B272:
        if ((w9 & (1UL << 0)) != 0) goto B201;

    B200:
        UnresolvedCall();

    B201:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B210;
        if (x0 == 0) goto B211;
        System.String.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B269;
        if (x0 == 0) goto B212;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);

    B206:

    B207:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B208:
        return;

    B209:
        UnresolvedCall();

    B210:
        UnresolvedCall();
        goto B213;

    B211:
        UnresolvedCall();
        goto B213;

    B212:
        UnresolvedCall();

    B213:

    B214:
        UnresolvedCall();

    B215:
        UnresolvedCall();
        goto B226;
        goto B222;
        goto B222;
        goto B222;
        goto B222;
        goto B222;
        goto B222;

    B222:
        // cmp w1, #1
        if (ArmCondition.NE) goto B225;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B208;
        UnresolvedCall();

    B225:
        UnresolvedCall();

    B226:
        UnresolvedCall();
        UnresolvedCall();
    }

    private static void RemoveStackedFixture(FixtureController removeTarget, UserMysekaiSiteHousingLayoutData layerData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B145;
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

    B145:
        if (x0 == 0) goto B111;
        Mysekai.FixtureController.GetStackFixtureUidList(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B95;
        if (x20 == 0) goto B111;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B171;

    B6:
        if (w8 == 0) goto B70;

    B7:
        Mysekai.MysekaiPresetUtility.RemoveStackedCustomFixture(/* … */);

    B171:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B93;
        if ((w9 & (1UL << 0)) != 0) goto B148;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B172;

    B148:
        if ((w9 & (1UL << 0)) != 0) goto B172;

    B13:
        UnresolvedCall();

    B172:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B98;
        Mysekai.FixtureManager.GetFixture(/* … */);
        if (x0 == 0) goto B171;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        Mysekai.MysekaiPresetUtility.RemoveStackedFixture(/* … */);
        _ = Mysekai.FixtureController.UId;
        if (x0 == 0) goto B99;
        CallIndirect(x9);
        _ = Mysekai.FixtureController.FixtureId;
        if (w8 != 0) goto B174;
        UnresolvedCall();

    B174:
        if ((w8 & (1UL << 0)) != 0) goto B176;
        UnresolvedCall();

    B176:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B193;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B179;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B6;

    B179:
        _ = Mysekai.FixtureController.FixtureId;
        if (w8 != 0) goto B180;
        UnresolvedCall();

    B180:
        if ((w8 & (1UL << 0)) != 0) goto B182;
        UnresolvedCall();

    B182:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B194;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B51;
        // cmp w8, #7
        if (ArmCondition.NE) goto B51;
        if (x19 == 0) goto B197;
        if (x0 == 0) goto B199;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B36:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B47;
        if ((w9 & (1UL << 0)) != 0) goto B154;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B41;
        goto B185;

    B154:
        if ((w9 & (1UL << 0)) != 0) goto B185;

    B41:
        UnresolvedCall();

    B185:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B73;
        if (x0 == 0) goto B74;
        System.String.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B36;
        if (x0 == 0) goto B76;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);

    B47:

    B186:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 != 0) goto B198;
        // cmp w23, #3
        if (ArmCondition.EQ) goto B171;
        if (w23 != 0) goto B93;

    B51:
        if (x19 == 0) goto B106;
        if (x0 == 0) goto B105;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B54:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B65;
        if ((w9 & (1UL << 0)) != 0) goto B157;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B59;
        goto B189;

    B157:
        if ((w9 & (1UL << 0)) != 0) goto B189;

    B59:
        UnresolvedCall();

    B189:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B71;
        if (x0 == 0) goto B72;
        System.String.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B54;
        if (x0 == 0) goto B75;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);

    B65:

    B66:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 != 0) goto B104;
        // cmp w22, #3
        if (ArmCondition.EQ) goto B171;
        if (w22 == 0) goto B171;
        goto B93;

    B70:
        UnresolvedCall();
        goto B7;

    B71:
        UnresolvedCall();
        goto B110;

    B72:
        UnresolvedCall();
        goto B110;

    B73:
        UnresolvedCall();
        goto B110;

    B74:
        UnresolvedCall();
        goto B110;

    B75:
        UnresolvedCall();
        goto B110;

    B76:
        UnresolvedCall();
        goto B110;
        goto B191;
        goto B191;
        goto B91;
        goto B91;
        goto B191;
        goto B191;
        goto B191;
        goto B191;

    B191:
        // cmp w1, #1
        if (ArmCondition.NE) goto B195;
        UnresolvedCall();
        UnresolvedCall();
        goto B186;
        goto B91;
        goto B91;
        goto B91;
        goto B91;

    B91:
        // cmp w1, #1
        if (ArmCondition.NE) goto B96;
        UnresolvedCall();
        UnresolvedCall();
        goto B66;

    B93:

    B94:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B112;

    B95:
        return;

    B96:

    B97:
        UnresolvedCall();
        goto B125;

    B98:
        UnresolvedCall();
        goto B110;

    B99:
        UnresolvedCall();
        goto B110;

    B193:
        UnresolvedCall();
        goto B110;

    B194:
        UnresolvedCall();
        goto B110;

    B195:

    B196:
        UnresolvedCall();
        goto B125;

    B104:
        UnresolvedCall();
        goto B110;

    B105:
        UnresolvedCall();
        goto B110;

    B106:
        UnresolvedCall();
        goto B110;

    B197:
        UnresolvedCall();
        goto B110;

    B198:
        UnresolvedCall();
        goto B110;

    B199:
        UnresolvedCall();

    B110:

    B111:
        UnresolvedCall();

    B112:
        UnresolvedCall();
        goto B97;
        goto B196;
        goto B140;
        goto B124;
        goto B124;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B124;

    B124:

    B125:
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;

    B140:
        // cmp w1, #1
        if (ArmCondition.NE) goto B142;
        UnresolvedCall();
        UnresolvedCall();
        goto B94;

    B142:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static Color32[] RescaleTexture(Color32[] originalPixels, int originalWidth, int originalHeight, int newWidth, int newHeight)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        // cmp w22, #1
        if (ArmCondition.LT) goto B12;
        // cmp w21, #1
        if (ArmCondition.LT) goto B12;
        if (x19 == 0) goto B14;
        if (x0 == 0) goto B13;

    B17:
        // fcmp s3, s2

    B18:
        // fcmp s3, s2
        // cmp w4, w5
        if (ArmCondition.HS) goto B15;
        // cmp x2, x5
        if (ArmCondition.HS) goto B15;
        if (ArmCondition.NE) goto B18;
        // cmp x8, x13
        if (ArmCondition.NE) goto B17;

    B12:
        return Result();

    B13:
        // fcmp s1, s3
        // fcmp s0, s3
        // cmp w8, w9
        if (ArmCondition.HS) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    public static void ShowSlotLockExpiredPassDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        WordingManager.Get(/* … */);
        if (x19 == 0) goto B8;
        TailCall(Sekai.ScreenManager.ShowSubWindowDialog<object>);

    B8:
        UnresolvedCall();
    }

    public static UserMysekaiSiteHousingLayout[] SortMysekaiSiteHousingLayouts(int currentSiteId, UserMysekaiSiteHousingLayout[] cloneUserData)
    {
        // Generated implementations: 3, 184 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B18;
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

    B18:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiPresetUtility.<>c__DisplayClass56_0>(/* … */);
        if (x21 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B6;
        if (x20 != 0) goto B10;
        goto B7;

    B6:
        UnresolvedCall();
        if (x20 != 0) goto B10;

    B7:
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.ThenByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x20 != 0) goto B16;
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
        System.Linq.Enumerable.ThenByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B17:
        UnresolvedCall();
    }

    private static UniTask<Texture2D> TextureWebRequest(string imagePath, CancellationToken ct)
    {
        // Async MoveNext: 2144 bytes, 123 blocks, 49 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: CP.UnityWebRequestClient..ctor x1
        // Async call: CP.UnityWebRequestClient.SendRequest x1
        // Async call: CP.UnityWebRequestClient.SetUpRequest x1
        // Async call: CP.UnityWebRequestClient.WaitForResponse x1
        // Async call: CP.UnityWebRequestClient.get_ResponseTexture x1
        // Async call: Cysharp.Threading.Tasks.EnumeratorAsyncExtensions.ToUniTask x1
        // Async call: Sekai.Mysekai.MysekaiPresetUtility.BuildCardThumbnailAccessUrl x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add x1
        // Async call: System.String.Format x1
        // Async call: UnityEngine.Networking.DownloadHandlerTexture..ctor x1
        // Generated implementations: 2, 2236 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static string get_CacheDirectoryPath()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = UnityEngine.Application.temporaryCachePath;
        TailCall(System.String.Concat);
    }

    public static Dictionary<int, UserMysekaiHousingEditLayoutRequest> get_ChangedHousingEditLayoutRequestList()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    // Generated implementations without a unique parent method: 3.
}
