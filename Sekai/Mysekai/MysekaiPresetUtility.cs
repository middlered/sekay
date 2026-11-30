// Sekai.Mysekai.MysekaiPresetUtility
namespace Sekai.Mysekai;

class MysekaiPresetUtility
{
    static MysekaiPresetUtility()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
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
        // Generated implementations: 2, 116 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x22 == 0) goto B7;

    B3:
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
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x22 != 0) goto B3;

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
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x22 != 0) goto B16;
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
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
        if ((w9 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B24:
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
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;

    B61:
        // cmp w1, #1
        if (ArmCondition.NE) goto B64;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B46;
        UnresolvedCall();

    B64:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static void ArrangementCanvasFixtureRequest(int currentSiteId, List<UserMysekaiSiteHousingLayoutData> presetData, UserMysekaiSiteHousingLayout[] cloneUserData)
    {
        // Generated implementations: 2, 116 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x22 == 0) goto B7;

    B3:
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
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x22 != 0) goto B3;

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
        if (w8 == 0) goto B18;
        if (x22 == 0) goto B19;

    B12:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B22;

    B13:
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        goto B24;

    B18:
        UnresolvedCall();
        if (x22 != 0) goto B12;

    B19:
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B13;

    B22:
        UnresolvedCall();

    B23:

    B24:
        CallIndirect(x8);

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
        // Generated implementations: 2, 116 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x22 == 0) goto B7;

    B3:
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
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x22 != 0) goto B3;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B45;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x22 != 0) goto B16;
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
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
        if ((w9 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B23:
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
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;

    B61:
        // cmp w1, #1
        if (ArmCondition.NE) goto B64;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B45;
        UnresolvedCall();

    B64:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static void ArrangementGrowingPlantFixtureRequest(int currentSiteId, List<UserMysekaiSiteHousingLayoutData> presetData, UserMysekaiSiteHousingLayout[] cloneUserData)
    {
        // Generated implementations: 2, 116 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x22 == 0) goto B7;

    B3:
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
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x22 != 0) goto B3;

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
        if (w8 == 0) goto B18;
        if (x22 == 0) goto B19;

    B12:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B22;

    B13:
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        goto B24;

    B18:
        UnresolvedCall();
        if (x22 != 0) goto B12;

    B19:
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B13;

    B22:
        UnresolvedCall();

    B23:

    B24:
        CallIndirect(x8);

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
        // Generated implementations: 2, 116 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x22 == 0) goto B7;

    B3:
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
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x22 != 0) goto B3;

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
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x22 != 0) goto B16;
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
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
        if ((w9 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B24:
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
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;

    B61:
        // cmp w1, #1
        if (ArmCondition.NE) goto B64;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B46;
        UnresolvedCall();

    B64:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static void ArrangementNormalFixtureRequest(int currentSiteId, List<UserMysekaiSiteHousingLayoutData> presetData, UserMysekaiSiteHousingLayout[] cloneUserData)
    {
        // Generated implementations: 2, 116 bytes total.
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
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B57;

    B10:
        if (w8 == 0) goto B13;
        if (x22 != 0) goto B17;
        goto B14;

    B13:
        UnresolvedCall();
        if (x22 != 0) goto B17;

    B14:
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B17:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B62;
        if (x9 == 0) goto B22;

    B20:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B20;

    B22:
        UnresolvedCall();
        goto B24;

    B23:

    B24:
        CallIndirect(x8);
        if (x0 == 0) goto B58;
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
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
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

    B62:
        UnresolvedCall();

    B63:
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

    B72:
        // cmp w1, #1
        if (ArmCondition.NE) goto B76;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B49;
        goto B56;

    B76:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static void ArrangementPenlightFixtureRequest(int currentSiteId, List<UserMysekaiSiteHousingLayoutData> presetData, UserMysekaiSiteHousingLayout[] cloneUserData)
    {
        // Generated implementations: 2, 116 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x22 == 0) goto B7;

    B3:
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
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x22 != 0) goto B3;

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
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x22 != 0) goto B16;
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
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
        if ((w9 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B24:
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
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;

    B61:
        // cmp w1, #1
        if (ArmCondition.NE) goto B64;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B46;
        UnresolvedCall();

    B64:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static void ArrangementPhotoFixtureRequest(int currentSiteId, List<UserMysekaiSiteHousingLayoutData> presetData, UserMysekaiSiteHousingLayout[] cloneUserData)
    {
        // Generated implementations: 2, 116 bytes total.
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
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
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
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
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
        if ((w9 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B22:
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
        // Generated implementations: 2, 116 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x22 == 0) goto B7;

    B3:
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
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x22 != 0) goto B3;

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
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x22 != 0) goto B16;
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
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
        if ((w9 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B24:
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
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;

    B61:
        // cmp w1, #1
        if (ArmCondition.NE) goto B64;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B46;
        UnresolvedCall();

    B64:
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
        if (w8 == 0) goto B6;
        _ = EnvironmentConfig.SekaiGameAPIDomain;
        if (w8 == 0) goto B7;

    B5:
        TailCall(System.IO.Path.Combine);

    B6:
        UnresolvedCall();
        _ = EnvironmentConfig.SekaiGameAPIDomain;
        if (w8 != 0) goto B5;

    B7:
        UnresolvedCall();
        goto B5;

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
        goto B6;

    B5:
        // cmp w27, w21
        if (ArmCondition.EQ) goto B65;

    B6:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiPresetUtility.<>c__DisplayClass61_0>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x24 == 0) goto B66;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B66;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (x0 != 0) goto B63;
        goto B66;

    B11:
        if (x0 == 0) goto B66;
        if (w8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B14:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B18;
        goto B66;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B17:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B66;

    B18:
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B24;
        // cmp w8, #4
        if (ArmCondition.NE) goto B24;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B66;
        if (w8 == 0) goto B37;
        if (x24 != 0) goto B41;
        goto B38;

    B24:
        if (x8 == 0) goto B66;
        if (w8 == 0) goto B29;
        if ((w8 & (1UL << 0)) == 0) goto B30;

    B27:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B31;
        goto B66;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B27;

    B30:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B66;

    B31:
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B5;
        // cmp w8, #5
        if (ArmCondition.NE) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B66;
        if (w8 == 0) goto B49;
        if (x24 != 0) goto B53;
        goto B50;

    B37:
        UnresolvedCall();
        if (x24 != 0) goto B41;

    B38:
        if (w9 != 0) goto B40;
        UnresolvedCall();

    B40:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B41:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B66;
        if (w8 == 0) goto B45;
        if (x24 != 0) goto B62;
        goto B46;

    B45:
        UnresolvedCall();
        if (x24 != 0) goto B62;

    B46:
        if (w9 != 0) goto B48;
        UnresolvedCall();

    B48:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B61;

    B49:
        UnresolvedCall();
        if (x24 != 0) goto B53;

    B50:
        if (w9 != 0) goto B52;
        UnresolvedCall();

    B52:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B53:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B66;
        if (w8 == 0) goto B57;
        if (x24 != 0) goto B62;
        goto B58;

    B57:
        UnresolvedCall();
        if (x24 != 0) goto B62;

    B58:
        if (w9 != 0) goto B60;
        UnresolvedCall();

    B60:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B61:
        UnresolvedCall();

    B62:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B5;

    B63:
        ApiData.MysekaiFixtureSurfaceAppearanceData.Clone(/* … */);
        if (x20 == 0) goto B66;
        UnresolvedCall();
        goto B5;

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
        if (x0 == 0) goto B22;
        if (x8 == 0) goto B22;
        UnresolvedCall();
        // cmp w19, #1
        if (ArmCondition.LT) goto B15;
        if (x20 == 0) goto B17;

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        if (x8 == 0) goto B22;
        // cmp w23, w9
        if (ArmCondition.HS) goto B20;
        if (x0 == 0) goto B22;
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
        if (x0 == 0) goto B22;
        if (x8 == 0) goto B22;
        if (w9 != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        if (x0 != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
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

    public static void DeletePresetThumbnailCache(string imagePath)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        goto B11;

    B3:
        UnresolvedCall();
        UnresolvedCall();
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;

    B4:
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
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static UniTask<Texture2D> GetCacheOrDownloadPresetThumbnailTexture(string imagePath, CancellationToken ct)
    {
        // Async MoveNext: 5560 bytes, 302 blocks, 148 conditional branches.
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
        // Generated implementations: 3, 5664 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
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
        if (x19 == 0) goto B38;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;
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
        if (x8 == 0) goto B34;
        if (x0 == 0) goto B35;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        if ((w9 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B17:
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
        if (x21 == 0) goto B23;
        if (x22 == 0) goto B21;

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        if ((w9 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B9:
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
        if ((w9 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B17:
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

    B25:
        if (x19 == 0) goto B45;
        // cmp w8, #1
        if (x22 == 0) goto B39;
        if (ArmCondition.LT) goto B40;
        goto B33;

    B29:
        if (w8 == 0) goto B32;

    B30:
        Mysekai.MysekaiPresetUtility.GetCollectionSiteCount(/* … */);
        // cmp w24, w8
        if (ArmCondition.LT) goto B33;
        goto B40;

    B32:
        UnresolvedCall();
        goto B30;

    B33:
        if (x23 == 0) goto B45;
        // cmp w9, w20
        if (ArmCondition.NE) goto B29;
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        Mysekai.MysekaiPresetUtility.GetCollectionSiteCount(/* … */);
        // cmp w24, w8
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
        if (x23 == 0) goto B25;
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
        if ((w9 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B9:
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
        if ((w9 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B18:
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiPresetModel>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Mysekai.MysekaiPresetUtility.GetUseCustomFixtureCount(/* … */);
        if (x22 == 0) goto B18;
        if (x21 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;
        goto B12;

    B8:
        if (w8 == 0) goto B11;

    B9:
        Mysekai.MysekaiPresetUtility.GetUseCustomFixtureCount(/* … */);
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
        Mysekai.MysekaiPresetUtility.GetUseCustomFixtureCount(/* … */);
        // cmp w25, w8
        if (ArmCondition.LT) goto B12;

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
        if (x21 == 0) goto B74;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B70;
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
        if (x8 == 0) goto B73;
        // cmp w9, #2
        if (ArmCondition.NE) goto B4;
        if (x0 == 0) goto B76;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B45;
        if ((w9 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B18:
        if ((w9 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B51;
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();

    B25:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B49;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B14;
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B49;
        MasterDataManager.GetMasterSystemFixture(/* … */);
        if (x0 == 0) goto B14;
        // cmp w8, #2
        if (ArmCondition.NE) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B52;
        UserDataManager.GetUserMysekaiFixture(/* … */);
        if (x0 == 0) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B53;
        MasterDataManager.GetMysekaiFixtures(/* … */);
        if (x0 == 0) goto B54;
        // cmp w8, #1
        if (ArmCondition.LT) goto B14;

    B40:
        if (x10 == 0) goto B50;
        // cmp w11, w12
        if (ArmCondition.EQ) goto B44;
        if (ArmCondition.NE) goto B40;
        goto B14;

    B44:
        goto B46;

    B45:

    B46:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 != 0) goto B77;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B4;
        goto B71;

    B49:
        UnresolvedCall();
        goto B78;

    B50:
        UnresolvedCall();
        goto B78;

    B51:
        UnresolvedCall();
        goto B78;

    B52:
        UnresolvedCall();
        goto B78;

    B53:
        UnresolvedCall();
        goto B78;

    B54:
        UnresolvedCall();
        goto B78;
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
        goto B46;

    B70:

    B71:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x0 != 0) goto B75;
        // cmp w23, #9
        return Result();

    B73:
        UnresolvedCall();
        goto B78;

    B74:
        UnresolvedCall();

    B75:
        UnresolvedCall();

    B76:
        UnresolvedCall();
        goto B78;

    B77:
        UnresolvedCall();

    B78:

    B79:
        UnresolvedCall();
        goto B83;
        goto B82;
        goto B87;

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
        goto B71;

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
        if (x21 == 0) goto B23;
        if (x22 == 0) goto B21;

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        if ((w9 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B9:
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
        if ((w9 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B17:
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

    B25:
        if (x19 == 0) goto B45;
        // cmp w8, #1
        if (x22 == 0) goto B39;
        if (ArmCondition.LT) goto B40;
        goto B33;

    B29:
        if (w8 == 0) goto B32;

    B30:
        Mysekai.MysekaiPresetUtility.GetPhotoSiteCount(/* … */);
        // cmp w24, w8
        if (ArmCondition.LT) goto B33;
        goto B40;

    B32:
        UnresolvedCall();
        goto B30;

    B33:
        if (x23 == 0) goto B45;
        // cmp w9, w20
        if (ArmCondition.NE) goto B29;
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        Mysekai.MysekaiPresetUtility.GetPhotoSiteCount(/* … */);
        // cmp w24, w8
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
        if (x23 == 0) goto B25;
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
        if ((w9 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B9:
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
        if ((w9 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B18:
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

    private static int GetUseCustomFixtureCount(List<UserMysekaiSiteHousingLayoutData> presetData, int fixtureId)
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

    B2:
        if (x19 == 0) goto B189;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B170;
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
        if (x8 == 0) goto B176;
        if (x0 == 0) goto B177;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B15;

    B13:

    B14:
        // cmp w8, w20

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B25;
        if ((w9 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B19:
        if ((w9 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B116;
        if (x0 == 0) goto B117;
        MasterDataManager.GetMasterCustomFixture(/* … */);
        if (x0 != 0) goto B13;
        goto B14;

    B25:

    B26:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 != 0) goto B175;
        if (x0 == 0) goto B178;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B31;

    B29:

    B30:
        // cmp w8, w20

    B31:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B41;
        if ((w9 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B36;
        goto B37;

    B35:
        if ((w9 & (1UL << 0)) != 0) goto B37;

    B36:
        UnresolvedCall();

    B37:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B118;
        if (x0 == 0) goto B119;
        MasterDataManager.GetMasterCustomFixture(/* … */);
        if (x0 != 0) goto B29;
        goto B30;

    B41:

    B42:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 != 0) goto B179;
        // cmp w28, #0xd
        if (ArmCondition.EQ) goto B45;
        if (w28 != 0) goto B170;

    B45:
        if (x0 == 0) goto B180;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B49;

    B47:

    B48:
        // cmp w8, w20

    B49:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B59;
        if ((w9 & (1UL << 0)) != 0) goto B53;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B54;
        goto B55;

    B53:
        if ((w9 & (1UL << 0)) != 0) goto B55;

    B54:
        UnresolvedCall();

    B55:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B120;
        if (x0 == 0) goto B121;
        MasterDataManager.GetMasterCustomFixture(/* … */);
        if (x0 != 0) goto B47;
        goto B48;

    B59:

    B60:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 != 0) goto B181;
        // cmp w28, #0x12
        if (ArmCondition.EQ) goto B63;
        if (w28 != 0) goto B170;

    B63:
        if (x0 == 0) goto B182;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B67;

    B65:

    B66:
        // cmp w8, w20

    B67:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B77;
        if ((w9 & (1UL << 0)) != 0) goto B71;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B72;
        goto B73;

    B71:
        if ((w9 & (1UL << 0)) != 0) goto B73;

    B72:
        UnresolvedCall();

    B73:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B122;
        if (x0 == 0) goto B123;
        MasterDataManager.GetMasterCustomFixture(/* … */);
        if (x0 != 0) goto B65;
        goto B66;

    B77:

    B78:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 != 0) goto B183;
        // cmp w28, #0x17
        if (ArmCondition.EQ) goto B81;
        if (w28 != 0) goto B170;

    B81:
        if (x0 == 0) goto B185;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B85;

    B83:

    B84:
        // cmp w8, w20

    B85:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B95;
        if ((w9 & (1UL << 0)) != 0) goto B89;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B90;
        goto B91;

    B89:
        if ((w9 & (1UL << 0)) != 0) goto B91;

    B90:
        UnresolvedCall();

    B91:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B124;
        if (x0 == 0) goto B125;
        MasterDataManager.GetMasterCustomFixture(/* … */);
        if (x0 != 0) goto B83;
        goto B84;

    B95:

    B96:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 != 0) goto B184;
        // cmp w28, #0x1c
        if (ArmCondition.EQ) goto B99;
        if (w28 != 0) goto B170;

    B99:
        if (x0 == 0) goto B186;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B103;

    B101:

    B102:
        // cmp w8, w20

    B103:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B113;
        if ((w9 & (1UL << 0)) != 0) goto B107;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B108;
        goto B109;

    B107:
        if ((w9 & (1UL << 0)) != 0) goto B109;

    B108:
        UnresolvedCall();

    B109:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B126;
        if (x0 == 0) goto B127;
        MasterDataManager.GetMasterCustomFixture(/* … */);
        if (x0 != 0) goto B101;
        goto B102;

    B113:

    B114:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B4;
        goto B187;

    B116:
        UnresolvedCall();
        goto B188;

    B117:
        UnresolvedCall();
        goto B188;

    B118:
        UnresolvedCall();
        goto B188;

    B119:
        UnresolvedCall();
        goto B188;

    B120:
        UnresolvedCall();
        goto B188;

    B121:
        UnresolvedCall();
        goto B188;

    B122:
        UnresolvedCall();
        goto B188;

    B123:
        UnresolvedCall();
        goto B188;

    B124:
        UnresolvedCall();
        goto B188;

    B125:
        UnresolvedCall();
        goto B188;

    B126:
        UnresolvedCall();
        goto B188;

    B127:
        UnresolvedCall();
        goto B188;
        goto B158;
        goto B158;
        goto B158;
        goto B158;
        goto B160;
        goto B160;
        goto B160;
        goto B160;
        goto B158;
        goto B162;
        goto B162;
        goto B162;
        goto B162;
        goto B160;
        goto B164;
        goto B164;
        goto B164;
        goto B164;
        goto B162;
        goto B166;
        goto B166;
        goto B166;
        goto B166;
        goto B168;
        goto B168;
        goto B168;
        goto B168;
        goto B164;
        goto B166;
        goto B168;

    B158:
        // cmp w1, #1
        if (ArmCondition.NE) goto B173;
        UnresolvedCall();
        UnresolvedCall();
        goto B114;

    B160:
        // cmp w28, #1
        if (ArmCondition.NE) goto B199;
        UnresolvedCall();
        UnresolvedCall();
        goto B96;

    B162:
        // cmp w28, #1
        if (ArmCondition.NE) goto B197;
        UnresolvedCall();
        UnresolvedCall();
        goto B78;

    B164:
        // cmp w28, #1
        if (ArmCondition.NE) goto B195;
        UnresolvedCall();
        UnresolvedCall();
        goto B60;

    B166:
        // cmp w28, #1
        if (ArmCondition.NE) goto B193;
        UnresolvedCall();
        UnresolvedCall();
        goto B42;

    B168:
        // cmp w28, #1
        if (ArmCondition.NE) goto B191;
        UnresolvedCall();
        UnresolvedCall();
        goto B26;

    B170:

    B171:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 != 0) goto B190;
        return Result();

    B173:

    B174:
        UnresolvedCall();
        goto B228;

    B175:
        UnresolvedCall();
        goto B188;

    B176:
        UnresolvedCall();
        goto B188;

    B177:
        UnresolvedCall();
        goto B188;

    B178:
        UnresolvedCall();
        goto B188;

    B179:
        UnresolvedCall();
        goto B188;

    B180:
        UnresolvedCall();
        goto B188;

    B181:
        UnresolvedCall();
        goto B188;

    B182:
        UnresolvedCall();
        goto B188;

    B183:
        UnresolvedCall();
        goto B188;

    B184:
        UnresolvedCall();
        goto B188;

    B185:
        UnresolvedCall();
        goto B188;

    B186:
        UnresolvedCall();
        goto B188;

    B187:
        UnresolvedCall();

    B188:

    B189:
        UnresolvedCall();

    B190:
        UnresolvedCall();

    B191:
        UnresolvedCall();
        goto B228;

    B193:
        UnresolvedCall();
        goto B228;

    B195:
        UnresolvedCall();
        goto B228;

    B197:
        UnresolvedCall();
        goto B228;

    B199:
        UnresolvedCall();
        goto B228;
        goto B174;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;

    B227:

    B228:
        // cmp w28, #1
        if (ArmCondition.NE) goto B231;
        UnresolvedCall();
        UnresolvedCall();
        goto B171;

    B231:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static int GetUserCanvasCount(List<UserMysekaiSiteHousingLayoutData> presetData, UserMysekaiCanvasLayout layout)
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
        if (x19 == 0) goto B51;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B42;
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
        if (x8 == 0) goto B47;
        if (x0 == 0) goto B48;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x20 == 0) goto B23;

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        if ((w9 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B17:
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
        if (x19 == 0) goto B49;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B40;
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
        if (x8 == 0) goto B45;
        if (x0 == 0) goto B46;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x20 == 0) goto B21;

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B22;
        if ((w9 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B17:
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
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B41;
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
        if (x8 == 0) goto B46;
        if (x0 == 0) goto B47;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x20 == 0) goto B22;

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
        if ((w9 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B17:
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
        // Generated implementations: 3, 372 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x20 == 0) goto B7;

    B3:
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B4:
        goto B53;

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
        if ((w9 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B16:
        if ((w9 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        if (x25 == 0) goto B54;
        if (x8 == 0) goto B55;
        // cmp w19, #1
        if (ArmCondition.MI) goto B12;
        goto B25;

    B22:
        if (w8 == 0) goto B50;

    B23:
        CP.LogUtility.LogError(/* … */);

    B24:
        // cmp w19, #0
        if (ArmCondition.LE) goto B12;

    B25:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiPresetUtility.<>c__DisplayClass14_0>(/* … */);
        if (x0 == 0) goto B57;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B58;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B56;
        if (x0 == 0) goto B59;
        MasterDataManager.GetMasterCustomFixture(/* … */);
        if (x0 == 0) goto B33;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B61;
        UserDataManager.GetUserMysekaiFixture(/* … */);
        if (x0 == 0) goto B38;
        goto B39;

    B33:
        if (x8 == 0) goto B64;
        UnresolvedCall();
        if (x8 == 0) goto B63;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B44;
        if ((w8 & (1UL << 0)) == 0) goto B45;
        goto B46;

    B38:

    B39:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B60;
        if (x23 == 0) goto B42;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        // cmp w27, w22
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B42:
        if (x0 == 0) goto B62;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        goto B24;

    B44:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B46;

    B45:
        UnresolvedCall();

    B46:
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        goto B22;

    B50:
        UnresolvedCall();
        goto B23;

    B51:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B52:

    B53:
        return Result();

    B54:
        UnresolvedCall();
        goto B65;

    B55:
        UnresolvedCall();
        goto B65;

    B56:
        UnresolvedCall();
        goto B65;

    B57:
        UnresolvedCall();
        goto B65;

    B58:
        UnresolvedCall();
        goto B65;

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
        goto B94;
        goto B94;
        goto B94;
        goto B94;

    B94:
        // cmp w1, #1
        if (ArmCondition.NE) goto B97;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B52;
        UnresolvedCall();

    B97:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static bool HasCanvasFixture(List<UserMysekaiSiteHousingLayoutData> presetData)
    {
        // Generated implementations: 2, 180 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x20 == 0) goto B7;

    B3:
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B4:
        goto B36;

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
        if (x19 == 0) goto B45;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B34;
        if ((w9 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B16:
        if ((w9 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        if (x24 == 0) goto B37;
        if (x8 == 0) goto B38;
        // cmp w19, #1
        if (ArmCondition.MI) goto B12;
        goto B24;

    B22:

    B23:
        // cmp w19, #0
        if (ArmCondition.LE) goto B12;

    B24:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiPresetUtility.<>c__DisplayClass20_0>(/* … */);
        if (x0 == 0) goto B41;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B40;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B42;
        if (x0 == 0) goto B39;
        UserDataManager.GetUserMysekaiCanvas(/* … */);
        if (x0 == 0) goto B31;
        // cmp w8, w21
        if (ArmCondition.GE) goto B23;
        goto B32;

    B31:
        // cmp w8, w21
        if (ArmCondition.GE) goto B23;

    B32:
        if (x0 == 0) goto B43;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        goto B22;

    B34:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B35:

    B36:
        return Result();

    B37:
        UnresolvedCall();
        goto B44;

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
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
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
        if (x19 == 0) goto B35;
        UnresolvedCall();

    B63:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static bool HasCollectionFixture(List<UserMysekaiSiteHousingLayoutData> presetData)
    {
        // Generated implementations: 1, 88 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x20 == 0) goto B7;

    B3:
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B4:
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
        if (x19 == 0) goto B67;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B55;
        if ((w9 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B16:
        if ((w9 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        if (x27 == 0) goto B58;
        if (x8 == 0) goto B59;
        // cmp w20, #1
        if (ArmCondition.MI) goto B12;
        goto B25;

    B22:
        if (w8 == 0) goto B54;

    B23:
        CP.LogUtility.LogError(/* … */);

    B24:
        // cmp w20, #0
        if (ArmCondition.LE) goto B12;

    B25:
        if (x0 == 0) goto B60;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B61;
        if (x0 == 0) goto B62;
        MasterDataManager.GetMasterCustomFixture(/* … */);
        if (x0 == 0) goto B35;
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        Mysekai.MysekaiPresetUtility.GetUseCustomFixtureCount(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B63;
        UserDataManager.GetUserMysekaiFixture(/* … */);
        if (x0 == 0) goto B38;
        if (w8 != 0) goto B40;
        goto B39;

    B35:
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B48;
        if ((w8 & (1UL << 0)) == 0) goto B49;
        goto B50;

    B38:
        if (w8 != 0) goto B40;

    B39:
        UnresolvedCall();

    B40:
        Mysekai.MysekaiPresetUtility.GetCollectionCount(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B64;
        UserDataManager.GetUserCustomProfileResource(/* … */);
        if (x0 == 0) goto B44;
        // cmp w28, w22
        if (ArmCondition.GE) goto B45;
        goto B46;

    B44:
        // cmp w28, w22
        if (ArmCondition.LT) goto B46;

    B45:
        // cmp w8, w23
        if (ArmCondition.GE) goto B24;

    B46:
        if (x0 == 0) goto B65;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        goto B24;

    B48:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B50;

    B49:
        UnresolvedCall();

    B50:
        if (w8 != 0) goto B52;
        UnresolvedCall();

    B52:
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        goto B22;

    B54:
        UnresolvedCall();
        goto B23;

    B55:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B56:

    B57:
        return Result();

    B58:
        UnresolvedCall();
        goto B66;

    B59:
        UnresolvedCall();
        goto B66;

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
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;

    B92:
        // cmp w1, #1
        if (ArmCondition.NE) goto B95;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B56;
        UnresolvedCall();

    B95:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static bool HasGrowingPlantFixture(List<UserMysekaiSiteHousingLayoutData> presetData)
    {
        // Generated implementations: 2, 136 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x20 == 0) goto B7;

    B3:
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B4:
        goto B36;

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
        if (x19 == 0) goto B45;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B34;
        if ((w9 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B16:
        if ((w9 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        if (x24 == 0) goto B37;
        if (x8 == 0) goto B38;
        // cmp w19, #1
        if (ArmCondition.MI) goto B12;
        goto B24;

    B22:

    B23:
        // cmp w19, #0
        if (ArmCondition.LE) goto B12;

    B24:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiPresetUtility.<>c__DisplayClass12_0>(/* … */);
        if (x0 == 0) goto B41;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B40;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B42;
        if (x0 == 0) goto B39;
        UserDataManager.GetUserMysekaiFixture(/* … */);
        if (x0 == 0) goto B31;
        // cmp w8, w21
        if (ArmCondition.GE) goto B23;
        goto B32;

    B31:
        // cmp w8, w21
        if (ArmCondition.GE) goto B23;

    B32:
        if (x0 == 0) goto B43;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        goto B22;

    B34:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B35:

    B36:
        return Result();

    B37:
        UnresolvedCall();
        goto B44;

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
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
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
        if (x19 == 0) goto B35;
        UnresolvedCall();

    B63:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static bool HasHonorFixture(List<UserMysekaiSiteHousingLayoutData> presetData)
    {
        // Generated implementations: 3, 372 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x20 == 0) goto B7;

    B3:
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B4:
        goto B53;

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
        if ((w9 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B16:
        if ((w9 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        if (x25 == 0) goto B54;
        if (x8 == 0) goto B55;
        // cmp w19, #1
        if (ArmCondition.MI) goto B12;
        goto B25;

    B22:
        if (w8 == 0) goto B50;

    B23:
        CP.LogUtility.LogError(/* … */);

    B24:
        // cmp w19, #0
        if (ArmCondition.LE) goto B12;

    B25:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiPresetUtility.<>c__DisplayClass15_0>(/* … */);
        if (x0 == 0) goto B57;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B58;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B56;
        if (x0 == 0) goto B59;
        MasterDataManager.GetMasterCustomFixture(/* … */);
        if (x0 == 0) goto B33;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B61;
        UserDataManager.GetUserMysekaiFixture(/* … */);
        if (x0 == 0) goto B38;
        goto B39;

    B33:
        if (x8 == 0) goto B64;
        UnresolvedCall();
        if (x8 == 0) goto B63;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B44;
        if ((w8 & (1UL << 0)) == 0) goto B45;
        goto B46;

    B38:

    B39:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B60;
        if (x23 == 0) goto B42;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        // cmp w27, w22
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B42:
        if (x0 == 0) goto B62;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        goto B24;

    B44:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B46;

    B45:
        UnresolvedCall();

    B46:
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        goto B22;

    B50:
        UnresolvedCall();
        goto B23;

    B51:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B52:

    B53:
        return Result();

    B54:
        UnresolvedCall();
        goto B65;

    B55:
        UnresolvedCall();
        goto B65;

    B56:
        UnresolvedCall();
        goto B65;

    B57:
        UnresolvedCall();
        goto B65;

    B58:
        UnresolvedCall();
        goto B65;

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
        goto B94;
        goto B94;
        goto B94;
        goto B94;

    B94:
        // cmp w1, #1
        if (ArmCondition.NE) goto B97;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B52;
        UnresolvedCall();

    B97:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static bool HasNormalFixture(List<UserMysekaiSiteHousingLayoutData> presetData)
    {
        // Generated implementations: 2, 164 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x20 == 0) goto B7;

    B3:
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B4:
        goto B48;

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

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B46;
        if ((w9 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B16:
        if ((w9 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B49;
        if (x8 == 0) goto B50;
        // cmp w22, #1
        if (ArmCondition.MI) goto B12;
        goto B23;

    B22:
        // cmp w22, #0
        if (ArmCondition.LE) goto B12;

    B23:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiPresetUtility.<>c__DisplayClass21_0>(/* … */);
        if (x0 == 0) goto B53;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x24 == 0) goto B54;
        UnresolvedCall();
        if (x8 == 0) goto B52;
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        if (w8 == 0) goto B33;
        if ((w8 & (1UL << 0)) == 0) goto B34;
        goto B35;

    B33:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B35;

    B34:
        UnresolvedCall();
        UnresolvedCall();

    B35:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B51;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B38;
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;

    B38:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B56;
        if (x0 == 0) goto B55;
        UserDataManager.GetUserMysekaiFixture(/* … */);
        if (x0 == 0) goto B43;
        // cmp w8, w24
        if (ArmCondition.GE) goto B22;
        goto B44;

    B43:
        // cmp w8, w24
        if (ArmCondition.GE) goto B22;

    B44:
        if (x0 == 0) goto B57;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        goto B22;

    B46:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B47:

    B48:
        return Result();

    B49:
        UnresolvedCall();
        goto B58;

    B50:
        UnresolvedCall();
        goto B58;

    B51:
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
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;

    B78:
        // cmp w1, #1
        if (ArmCondition.NE) goto B81;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B47;
        UnresolvedCall();

    B81:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static bool HasPenlightFixture(List<UserMysekaiSiteHousingLayoutData> presetData)
    {
        // Generated implementations: 2, 136 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x20 == 0) goto B7;

    B3:
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B4:
        goto B55;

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
        if ((w9 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B16:
        if ((w9 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        if (x27 == 0) goto B56;
        if (x8 == 0) goto B57;
        // cmp w20, #1
        if (ArmCondition.MI) goto B12;
        goto B25;

    B22:
        if (w8 == 0) goto B52;

    B23:
        CP.LogUtility.LogError(/* … */);

    B24:
        // cmp w20, #0
        if (ArmCondition.LE) goto B12;

    B25:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiPresetUtility.<>c__DisplayClass16_0>(/* … */);
        if (x0 == 0) goto B59;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B60;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B61;
        if (x0 == 0) goto B58;
        MasterDataManager.GetMasterCustomFixture(/* … */);
        if (x0 == 0) goto B35;
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        Mysekai.MysekaiPresetUtility.GetUseCustomFixtureCount(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B62;
        UserDataManager.GetUserMysekaiFixture(/* … */);
        if (x0 == 0) goto B40;
        goto B41;

    B35:
        if (x8 == 0) goto B66;
        UnresolvedCall();
        if (x8 == 0) goto B65;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B46;
        if ((w8 & (1UL << 0)) == 0) goto B47;
        goto B48;

    B40:

    B41:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B63;
        if (x24 == 0) goto B44;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w26, w23
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B44:
        if (x0 == 0) goto B64;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        goto B24;

    B46:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B48;

    B47:
        UnresolvedCall();

    B48:
        if (w8 != 0) goto B50;
        UnresolvedCall();

    B50:
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        goto B22;

    B52:
        UnresolvedCall();
        goto B23;

    B53:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B54:

    B55:
        return Result();

    B56:
        UnresolvedCall();
        goto B67;

    B57:
        UnresolvedCall();
        goto B67;

    B58:
        UnresolvedCall();
        goto B67;

    B59:
        UnresolvedCall();
        goto B67;

    B60:
        UnresolvedCall();
        goto B67;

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
        goto B96;
        goto B96;
        goto B96;
        goto B96;
        goto B96;
        goto B96;
        goto B96;
        goto B96;
        goto B96;
        goto B96;
        goto B96;
        goto B96;
        goto B96;
        goto B96;
        goto B96;
        goto B96;
        goto B96;
        goto B96;
        goto B96;
        goto B96;
        goto B96;
        goto B96;
        goto B96;
        goto B96;
        goto B96;
        goto B96;
        goto B96;
        goto B96;

    B96:
        // cmp w1, #1
        if (ArmCondition.NE) goto B99;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B54;
        UnresolvedCall();

    B99:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static bool HasPhotoFixture(List<UserMysekaiSiteHousingLayoutData> presetData)
    {
        // Generated implementations: 3, 184 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x20 == 0) goto B7;

    B3:
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B4:
        goto B53;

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
        if ((w9 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B16:
        if ((w9 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        if (x25 == 0) goto B54;
        if (x8 == 0) goto B55;
        // cmp w19, #1
        if (ArmCondition.MI) goto B12;
        goto B25;

    B22:
        if (w8 == 0) goto B50;

    B23:
        CP.LogUtility.LogError(/* … */);

    B24:
        // cmp w19, #0
        if (ArmCondition.LE) goto B12;

    B25:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiPresetUtility.<>c__DisplayClass19_0>(/* … */);
        if (x0 == 0) goto B57;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B58;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B56;
        if (x0 == 0) goto B59;
        MasterDataManager.GetMasterCustomFixture(/* … */);
        if (x0 == 0) goto B33;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B61;
        UserDataManager.GetUserMysekaiFixture(/* … */);
        if (x0 == 0) goto B38;
        goto B39;

    B33:
        if (x8 == 0) goto B64;
        UnresolvedCall();
        if (x8 == 0) goto B63;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B44;
        if ((w8 & (1UL << 0)) == 0) goto B45;
        goto B46;

    B38:

    B39:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B60;
        if (x23 == 0) goto B42;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w27, w22
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B42:
        if (x0 == 0) goto B62;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        goto B24;

    B44:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B46;

    B45:
        UnresolvedCall();

    B46:
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        goto B22;

    B50:
        UnresolvedCall();
        goto B23;

    B51:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B52:

    B53:
        return Result();

    B54:
        UnresolvedCall();
        goto B65;

    B55:
        UnresolvedCall();
        goto B65;

    B56:
        UnresolvedCall();
        goto B65;

    B57:
        UnresolvedCall();
        goto B65;

    B58:
        UnresolvedCall();
        goto B65;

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
        goto B94;
        goto B94;
        goto B94;
        goto B94;

    B94:
        // cmp w1, #1
        if (ArmCondition.NE) goto B97;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B52;
        UnresolvedCall();

    B97:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static bool HasRecordJacketFixture(List<UserMysekaiSiteHousingLayoutData> presetData)
    {
        // Generated implementations: 3, 184 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x20 == 0) goto B7;

    B3:
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B4:
        goto B53;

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
        if ((w9 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B16:
        if ((w9 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        if (x25 == 0) goto B54;
        if (x8 == 0) goto B55;
        // cmp w19, #1
        if (ArmCondition.MI) goto B12;
        goto B25;

    B22:
        if (w8 == 0) goto B50;

    B23:
        CP.LogUtility.LogError(/* … */);

    B24:
        // cmp w19, #0
        if (ArmCondition.LE) goto B12;

    B25:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiPresetUtility.<>c__DisplayClass13_0>(/* … */);
        if (x0 == 0) goto B57;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B58;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B56;
        if (x0 == 0) goto B59;
        MasterDataManager.GetMasterCustomFixture(/* … */);
        if (x0 == 0) goto B33;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B61;
        UserDataManager.GetUserMysekaiFixture(/* … */);
        if (x0 == 0) goto B38;
        goto B39;

    B33:
        if (x8 == 0) goto B64;
        UnresolvedCall();
        if (x8 == 0) goto B63;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B44;
        if ((w8 & (1UL << 0)) == 0) goto B45;
        goto B46;

    B38:

    B39:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B60;
        if (x23 == 0) goto B42;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w27, w22
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B42:
        if (x0 == 0) goto B62;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        goto B24;

    B44:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B46;

    B45:
        UnresolvedCall();

    B46:
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        goto B22;

    B50:
        UnresolvedCall();
        goto B23;

    B51:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B52:

    B53:
        return Result();

    B54:
        UnresolvedCall();
        goto B65;

    B55:
        UnresolvedCall();
        goto B65;

    B56:
        UnresolvedCall();
        goto B65;

    B57:
        UnresolvedCall();
        goto B65;

    B58:
        UnresolvedCall();
        goto B65;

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
        goto B94;
        goto B94;
        goto B94;
        goto B94;

    B94:
        // cmp w1, #1
        if (ArmCondition.NE) goto B97;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B52;
        UnresolvedCall();

    B97:
        UnresolvedCall();
        UnresolvedCall();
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
        if (x20 == 0) goto B61;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B57;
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
        if (x8 == 0) goto B60;
        // cmp w9, #2
        if (ArmCondition.NE) goto B4;
        if (x0 == 0) goto B63;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B37;
        if ((w9 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B18:
        if ((w9 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B45;
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();

    B25:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B44;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B14;
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B44;
        MasterDataManager.GetMasterSystemFixture(/* … */);
        if (x0 == 0) goto B14;
        // cmp w8, #2
        if (ArmCondition.NE) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B46;
        UserDataManager.GetUserMysekaiFixture(/* … */);
        if (x0 == 0) goto B38;
        // cmp w8, #0
        goto B39;

    B37:
        goto B40;

    B38:

    B39:

    B40:

    B41:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 != 0) goto B64;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B4;
        goto B58;

    B44:
        UnresolvedCall();
        goto B65;

    B45:
        UnresolvedCall();
        goto B65;

    B46:
        UnresolvedCall();
        goto B65;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;

    B55:
        // cmp w1, #1
        if (ArmCondition.NE) goto B66;
        UnresolvedCall();
        UnresolvedCall();
        goto B41;

    B57:

    B58:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x0 != 0) goto B62;
        // cmp w23, #7
        return Result();

    B60:
        UnresolvedCall();
        goto B65;

    B61:
        UnresolvedCall();

    B62:
        UnresolvedCall();

    B63:
        UnresolvedCall();
        goto B65;

    B64:
        UnresolvedCall();

    B65:

    B66:
        UnresolvedCall();
        goto B69;
        goto B68;

    B68:

    B69:
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;

    B74:
        // cmp w1, #1
        if (ArmCondition.NE) goto B76;
        UnresolvedCall();
        UnresolvedCall();
        goto B58;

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
        if (w8 == 0) goto B6;
        if (x20 != 0) goto B10;
        goto B7;

    B6:
        UnresolvedCall();
        if (x20 != 0) goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B13;
        if (x22 != 0) goto B17;
        goto B14;

    B13:
        UnresolvedCall();
        if (x22 != 0) goto B17;

    B14:
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B17:
        System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B41;
        if (x20 == 0) goto B41;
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
        CallConstructor<Mysekai.MysekaiPresetUtility.<>c__DisplayClass31_0>(/* … */);
        if (x20 == 0) goto B23;
        UnresolvedCall();
        if (x22 == 0) goto B23;
        if (x0 == 0) goto B23;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if ((w9 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B10:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x28 == 0) goto B22;
        if (x24 != 0) goto B15;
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
        goto B14;

    B13:
        // cmp w25, w8
        if (ArmCondition.GE) goto B77;

    B14:
        if (x22 == 0) goto B78;
        // cmp w8, w9
        if (ArmCondition.EQ) goto B13;
        if (x0 == 0) goto B78;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B18:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B56;
        if ((w9 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B22:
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
        if ((w9 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B34;
        goto B35;

    B33:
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
        // Generated implementations: 5, 2220 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiPresetUtility.<>c__DisplayClass37_0>(/* … */);
        if (x21 == 0) goto B108;
        UnresolvedCall();
        if (x8 == 0) goto B108;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        Mysekai.MysekaiPresetUtility.GetCustomFixtureCounts(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B108;
        if (x0 == 0) goto B108;
        UserDataManager.GetUserMysekaiFixture(/* … */);
        if (x0 == 0) goto B11;
        if (x22 != 0) goto B12;
        goto B108;

    B11:
        if (x22 == 0) goto B108;

    B12:
        // cmp w8, w10
        if (ArmCondition.GE) goto B107;
        if (x26 == 0) goto B108;
        // cmp w8, #1
        if (ArmCondition.LT) goto B107;
        goto B19;

    B16:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B17:

    B18:
        // cmp w19, w8
        if (ArmCondition.GE) goto B107;

    B19:
        if (x27 == 0) goto B108;
        // cmp w8, w9
        if (ArmCondition.EQ) goto B18;
        if (x0 == 0) goto B108;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B23:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        if ((w9 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B28;
        goto B29;

    B27:
        if ((w9 & (1UL << 0)) != 0) goto B29;

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
        if (x26 == 0) goto B65;
        if (x20 != 0) goto B32;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B32:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x1 != 0) goto B49;
        if (x20 != 0) goto B35;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B35:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x1 != 0) goto B53;
        if (x20 != 0) goto B38;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B38:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x1 != 0) goto B57;
        if (x20 != 0) goto B41;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B41:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x1 != 0) goto B61;
        if (x20 != 0) goto B44;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B44:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x1 == 0) goto B23;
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
        if (x20 == 0) goto B17;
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

    B12:
        Mysekai.MysekaiPresetUtility.RemoveFixtureIfExists(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B28;

    B14:
        // cmp w24, w8
        if (ArmCondition.GE) goto B19;

    B15:
        if (x22 == 0) goto B29;
        // cmp w9, w20
        if (ArmCondition.EQ) goto B14;
        if (w8 != 0) goto B12;
        UnresolvedCall();
        goto B12;

    B19:
        // cmp w8, #1
        if (ArmCondition.LT) goto B28;
        goto B24;

    B21:
        Mysekai.MysekaiPresetUtility.RemoveFixtureIfExists(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B28;

    B23:
        // cmp w24, w8
        if (ArmCondition.GE) goto B28;

    B24:
        if (x22 == 0) goto B29;
        // cmp w9, w20
        if (ArmCondition.EQ) goto B23;
        if (w8 != 0) goto B21;
        UnresolvedCall();
        goto B21;

    B28:
        return;

    B29:
        UnresolvedCall();
    }

    private static bool RemoveFixtureIfExists(UserMysekaiSiteHousingLayout siteHousingLayout, UserMysekaiCustomFixtureCollectionLayout target, bool checkOnlyResourceId = false)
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
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiPresetUtility.<>c__DisplayClass41_0>(/* … */);
        if (x20 == 0) goto B38;
        UnresolvedCall();
        if (x23 == 0) goto B38;
        if (x0 == 0) goto B38;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if ((w21 & (1UL << 0)) == 0) goto B18;

    B7:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 == 0) goto B33;
        if ((w9 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B11:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B36;
        if (x23 != 0) goto B16;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x1 == 0) goto B7;
        goto B29;

    B18:

    B19:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B33;
        if ((w9 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B23:
        if ((w9 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B37;
        if (x23 != 0) goto B28;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B28:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x1 == 0) goto B19;

    B29:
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
        CallConstructor<Mysekai.MysekaiPresetUtility.<>c__DisplayClass39_0>(/* … */);
        if (x20 == 0) goto B23;
        UnresolvedCall();
        if (x22 == 0) goto B23;
        if (x0 == 0) goto B23;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if ((w9 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B10:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x28 == 0) goto B22;
        if (x24 != 0) goto B15;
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
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiPresetUtility.<>c__DisplayClass25_0>(/* … */);
        if (x21 == 0) goto B50;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B50;
        if (x0 == 0) goto B50;
        UserDataManager.GetUserMysekaiFixture(/* … */);
        if (x0 == 0) goto B8;
        if (x22 != 0) goto B9;
        goto B50;

    B8:
        if (x22 == 0) goto B50;

    B9:
        // cmp w9, #1
        if (ArmCondition.LT) goto B49;
        // cmp w8, w10
        if (ArmCondition.GE) goto B49;
        if (x11 == 0) goto B50;
        // cmp w8, #1
        if (ArmCondition.LT) goto B49;
        goto B17;

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:

    B16:
        // cmp w26, w8
        if (ArmCondition.GE) goto B49;

    B17:
        if (x23 == 0) goto B50;
        // cmp w8, w9
        if (ArmCondition.EQ) goto B16;
        if (x0 == 0) goto B50;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B21:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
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
        if (x19 == 0) goto B35;
        if (x25 != 0) goto B30;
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
        if (x23 == 0) goto B15;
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
        CallConstructor<Mysekai.MysekaiPresetUtility.<>c__DisplayClass34_0>(/* … */);
        if (x20 == 0) goto B23;
        UnresolvedCall();
        if (x22 == 0) goto B23;
        if (x0 == 0) goto B23;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if ((w9 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B10:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x28 == 0) goto B22;
        if (x24 != 0) goto B15;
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

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiPresetUtility.<>c__DisplayClass45_0>(/* … */);
        if (x21 == 0) goto B59;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B59;
        if (x0 == 0) goto B59;
        UserDataManager.GetUserMysekaiFixture(/* … */);
        if (x0 == 0) goto B8;
        if (x22 != 0) goto B9;
        goto B59;

    B8:
        if (x22 == 0) goto B59;

    B9:
        // cmp w9, #1
        if (ArmCondition.LT) goto B58;
        // cmp w8, w10
        if (ArmCondition.GE) goto B58;
        if (x11 == 0) goto B59;
        // cmp w8, #1
        if (ArmCondition.LT) goto B58;
        goto B17;

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:

    B16:
        // cmp w27, w8
        if (ArmCondition.GE) goto B58;

    B17:
        if (x23 == 0) goto B59;
        // cmp w8, w9
        if (ArmCondition.EQ) goto B16;
        if (x0 == 0) goto B59;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B21:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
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
        if (x24 == 0) goto B39;
        if (x26 != 0) goto B30;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B30:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x25 == 0) goto B21;
        if (x0 == 0) goto B40;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        Mysekai.MysekaiPresetUtility.AddSettedFixtureToRequestList(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiUniqueID>(/* … */);
        if (x23 == 0) goto B41;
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
        if (x23 == 0) goto B15;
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

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiPresetUtility.<>c__DisplayClass43_0>(/* … */);
        if (x20 == 0) goto B103;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B103;
        if (x0 == 0) goto B103;
        MasterDataManager.GetMasterCustomFixture(/* … */);
        if (x0 == 0) goto B50;
        if (x9 == 0) goto B103;
        // cmp w8, #1
        if (ArmCondition.LT) goto B46;
        goto B12;

    B9:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B10:

    B11:
        // cmp w28, w8
        if (ArmCondition.GE) goto B46;

    B12:
        if (x25 == 0) goto B103;
        // cmp w8, w10
        if (ArmCondition.EQ) goto B11;
        if (x0 == 0) goto B103;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B16:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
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
        if (x21 == 0) goto B31;
        if (x27 != 0) goto B25;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B25:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x1 == 0) goto B16;
        if (x0 == 0) goto B32;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        Mysekai.MysekaiPresetUtility.AddSettedFixtureToRequestList(/* … */);
        if (x22 == 0) goto B33;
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
        goto B43;
        goto B43;
        goto B43;
        goto B43;
        goto B43;
        goto B43;
        goto B43;
        goto B43;
        goto B43;

    B43:
        // cmp w1, #1
        if (ArmCondition.NE) goto B107;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x25 == 0) goto B10;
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
        if (w8 != 0) goto B58;
        UnresolvedCall();

    B58:
        CP.LogUtility.LogError(/* … */);
        goto B98;

    B59:
        if (x22 == 0) goto B103;

    B60:
        // cmp w8, w10
        if (ArmCondition.GE) goto B98;
        // cmp w8, #1
        if (ArmCondition.LT) goto B98;
        goto B66;

    B63:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B64:

    B65:
        // cmp w19, w8
        if (ArmCondition.GE) goto B98;

    B66:
        if (x23 == 0) goto B103;
        // cmp w8, w10
        if (ArmCondition.EQ) goto B65;
        if (x0 == 0) goto B103;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B70:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B63;
        if ((w9 & (1UL << 0)) != 0) goto B74;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B75;
        goto B76;

    B74:
        if ((w9 & (1UL << 0)) != 0) goto B76;

    B75:
        UnresolvedCall();

    B76:
        UnresolvedCall();
        UnresolvedCall();
        if (x28 == 0) goto B84;
        if (x25 != 0) goto B79;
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
        if (x23 == 0) goto B64;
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

    B107:
        UnresolvedCall();

    B108:
        UnresolvedCall();
        UnresolvedCall();
    }

    private static bool RemoveRecordJacketFixtureIfExists(UserMysekaiSiteHousingLayout siteHousingLayout, UserMysekaiCustomFixtureRecordJacketLayout target)
    {
        // Generated implementations: 1, 572 bytes total.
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
        CallConstructor<Mysekai.MysekaiPresetUtility.<>c__DisplayClass28_0>(/* … */);
        if (x20 == 0) goto B23;
        UnresolvedCall();
        if (x22 == 0) goto B23;
        if (x0 == 0) goto B23;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if ((w9 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B10:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x28 == 0) goto B22;
        if (x24 != 0) goto B15;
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
        if (w8 == 0) goto B9;
        if ((w8 & (1UL << 0)) == 0) goto B10;

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B11;
        goto B209;

    B9:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B10:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B209;

    B11:
        MasterDataManager.GetMasterCustomFixture(/* … */);
        if (x0 == 0) goto B13;
        if (w8 == 0) goto B36;

    B13:
        if (w8 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B15:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B19;
        goto B209;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B18:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B209;

    B19:
        MasterDataManager.GetMasterCustomFixture(/* … */);
        if (x0 == 0) goto B76;
        // cmp w8, #2
        if (ArmCondition.NE) goto B76;
        if (x19 == 0) goto B209;
        if (x0 == 0) goto B209;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B24:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B35;
        if ((w9 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B29;
        goto B30;

    B28:
        if ((w9 & (1UL << 0)) != 0) goto B30;

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B51;
        if (x0 == 0) goto B52;
        System.String.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        if (x0 == 0) goto B55;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);

    B35:
        goto B207;

    B36:
        if (x19 == 0) goto B209;
        if (x0 == 0) goto B209;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B39:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B50;
        if ((w9 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B44;
        goto B45;

    B43:
        if ((w9 & (1UL << 0)) != 0) goto B45;

    B44:
        UnresolvedCall();

    B45:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B53;
        if (x0 == 0) goto B54;
        System.String.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B39;
        if (x0 == 0) goto B56;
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

    B54:
        UnresolvedCall();
        goto B213;

    B55:
        UnresolvedCall();
        goto B213;

    B56:
        UnresolvedCall();
        goto B213;
        goto B69;
        goto B69;
        goto B74;
        goto B74;
        goto B69;
        goto B69;
        goto B69;
        goto B74;
        goto B74;
        goto B74;
        goto B69;
        goto B74;

    B69:
        // cmp w1, #1
        if (ArmCondition.NE) goto B73;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B13;
        goto B214;

    B73:
        UnresolvedCall();
        goto B226;

    B74:
        // cmp w1, #1
        if (ArmCondition.NE) goto B103;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 != 0) goto B214;

    B76:
        if (w8 == 0) goto B80;
        if ((w8 & (1UL << 0)) == 0) goto B81;

    B78:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B82;
        goto B209;

    B80:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B78;

    B81:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B209;

    B82:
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
        if ((w9 & (1UL << 0)) != 0) goto B91;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B92;
        goto B93;

    B91:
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
        if (w8 == 0) goto B116;
        if ((w8 & (1UL << 0)) == 0) goto B117;

    B114:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B118;
        goto B209;

    B116:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B114;

    B117:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B209;

    B118:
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
        if ((w9 & (1UL << 0)) != 0) goto B127;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B128;
        goto B129;

    B127:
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
        if (w8 == 0) goto B152;
        if ((w8 & (1UL << 0)) == 0) goto B153;

    B150:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B154;
        goto B209;

    B152:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B150;

    B153:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B209;

    B154:
        MasterDataManager.GetMasterCustomFixture(/* … */);
        if (x0 == 0) goto B184;
        // cmp w8, #5
        if (ArmCondition.NE) goto B184;
        if (x19 == 0) goto B209;
        if (x0 == 0) goto B209;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B159:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B170;
        if ((w9 & (1UL << 0)) != 0) goto B163;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B164;
        goto B165;

    B163:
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

    B184:
        if (w8 == 0) goto B188;
        if ((w8 & (1UL << 0)) == 0) goto B189;

    B186:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B190;
        goto B209;

    B188:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B186;

    B189:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B209;

    B190:
        MasterDataManager.GetMasterCustomFixture(/* … */);
        if (x0 == 0) goto B208;
        // cmp w8, #1
        if (ArmCondition.NE) goto B208;
        if (x19 == 0) goto B209;
        if (x0 == 0) goto B209;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B195:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B206;
        if ((w9 & (1UL << 0)) != 0) goto B199;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B200;
        goto B201;

    B199:
        if ((w9 & (1UL << 0)) != 0) goto B201;

    B200:
        UnresolvedCall();

    B201:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B210;
        if (x0 == 0) goto B211;
        System.String.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B195;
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

    B2:
        if (x20 == 0) goto B111;
        Mysekai.FixtureController.GetStackFixtureUidList(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B95;
        if (x20 == 0) goto B111;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B8;

    B6:
        if (w8 == 0) goto B70;

    B7:
        Mysekai.MysekaiPresetUtility.RemoveStackedCustomFixture(/* … */);

    B8:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B93;
        if ((w9 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B12:
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B98;
        Mysekai.FixtureManager.GetFixture(/* … */);
        if (x0 == 0) goto B8;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        Mysekai.MysekaiPresetUtility.RemoveStackedFixture(/* … */);
        _ = Mysekai.FixtureController.UId;
        if (x0 == 0) goto B99;
        CallIndirect(x9);
        _ = Mysekai.FixtureController.FixtureId;
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B100;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B26;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B6;

    B26:
        _ = Mysekai.FixtureController.FixtureId;
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B101;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B51;
        // cmp w8, #7
        if (ArmCondition.NE) goto B51;
        if (x19 == 0) goto B107;
        if (x0 == 0) goto B109;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B36:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B47;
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
        if (x22 == 0) goto B73;
        if (x0 == 0) goto B74;
        System.String.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B36;
        if (x0 == 0) goto B76;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);

    B47:

    B48:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 != 0) goto B108;
        // cmp w23, #3
        if (ArmCondition.EQ) goto B8;
        if (w23 != 0) goto B93;

    B51:
        if (x19 == 0) goto B105;
        if (x0 == 0) goto B106;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B54:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B65;
        if ((w9 & (1UL << 0)) != 0) goto B58;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B59;
        goto B60;

    B58:
        if ((w9 & (1UL << 0)) != 0) goto B60;

    B59:
        UnresolvedCall();

    B60:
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
        if (ArmCondition.EQ) goto B8;
        if (w22 == 0) goto B8;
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
        goto B85;
        goto B85;
        goto B91;
        goto B91;
        goto B85;
        goto B85;
        goto B85;
        goto B85;

    B85:
        // cmp w1, #1
        if (ArmCondition.NE) goto B102;
        UnresolvedCall();
        UnresolvedCall();
        goto B48;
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

    B100:
        UnresolvedCall();
        goto B110;

    B101:
        UnresolvedCall();
        goto B110;

    B102:

    B103:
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

    B107:
        UnresolvedCall();
        goto B110;

    B108:
        UnresolvedCall();
        goto B110;

    B109:
        UnresolvedCall();

    B110:

    B111:
        UnresolvedCall();

    B112:
        UnresolvedCall();
        goto B97;
        goto B103;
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

    B7:
        // fcmp s2, s3

    B8:
        // fcmp s2, s3
        // cmp w1, w2
        if (ArmCondition.HS) goto B15;
        // cmp x2, x3
        if (ArmCondition.HS) goto B15;
        // cmp x13, x15
        if (ArmCondition.NE) goto B8;
        // cmp x8, x12
        if (ArmCondition.NE) goto B7;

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
        // Generated implementations: 3, 192 bytes total.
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
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiPresetUtility.<>c__DisplayClass52_0>(/* … */);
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
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.ThenByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x20 != 0) goto B16;
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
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
        // Async MoveNext: 2184 bytes, 126 blocks, 52 conditional branches.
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
        // Generated implementations: 2, 2276 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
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
