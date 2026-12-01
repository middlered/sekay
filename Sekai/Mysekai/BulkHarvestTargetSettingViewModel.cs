// Sekai.Mysekai.BulkHarvestTargetSettingViewModel
namespace Sekai.Mysekai;

class BulkHarvestTargetSettingViewModel
{
    static BulkHarvestTargetSettingViewModel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        TailCall(Unresolved);
    }

    public BulkHarvestTargetSettingViewModel()
    {
        // Generated implementations: 2, 140 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B24;
        if (x8 == 0) goto B24;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        MasterDataManager.GetMasterMysekaiSites(/* … */);
        if (w8 == 0) goto B8;
        if (x1 != 0) goto B12;
        goto B9;

    B8:
        UnresolvedCall();
        if (x1 != 0) goto B12;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B12:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B20;
        if (x1 == 0) goto B21;

    B14:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B24;

    B15:
        if (x9 == 0) goto B19;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B17;

    B19:
        UnresolvedCall();
        goto B26;

    B20:
        UnresolvedCall();
        if (x1 != 0) goto B14;

    B21:
        if (w9 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B15;

    B24:
        UnresolvedCall();

    B25:

    B26:
        CallIndirect(x9);

    B27:
        if (x25 == 0) goto B85;
        if (x9 == 0) goto B32;

    B30:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B30;

    B32:
        UnresolvedCall();
        goto B34;

    B33:

    B34:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B126;
        if (x25 == 0) goto B86;
        if (x9 == 0) goto B40;

    B38:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B41;
        if (ArmCondition.NE) goto B38;

    B40:
        UnresolvedCall();
        goto B42;

    B41:

    B42:
        CallIndirect(x8);
        if (x0 == 0) goto B87;
        Mysekai.SiteMapUtility.IsReleasedMysekaiSite(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B27;
        UnresolvedCall();
        if (x26 == 0) goto B88;
        UnresolvedCall();
        Mysekai.BulkHarvestMasterUtility.GetOrderedTargetGroups(/* … */);
        if (x0 == 0) goto B93;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x27 == 0) goto B89;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x26 == 0) goto B56;

    B48:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B57;
        if ((w9 & (1UL << 0)) != 0) goto B52;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B53;
        goto B54;

    B52:
        if ((w9 & (1UL << 0)) != 0) goto B54;

    B53:
        UnresolvedCall();

    B54:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B72;
        Mysekai.BulkHarvestMasterUtility.GetOrderedTargets(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B48;

    B56:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B66;

    B57:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x0 != 0) goto B92;
        if (x0 == 0) goto B94;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        Mysekai.BulkHarvestMasterUtility.GetOrderedTargetIds(/* … */);
        if (x0 == 0) goto B90;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x24 == 0) goto B95;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B63;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        goto B64;

    B63:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);

    B64:
        if (x26 == 0) goto B91;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B27;

    B66:
        if ((w9 & (1UL << 0)) != 0) goto B68;
        UnresolvedCall();
        goto B69;

    B68:

    B69:
        if ((w9 & (1UL << 0)) != 0) goto B71;
        UnresolvedCall();

    B71:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B73;

    B72:
        UnresolvedCall();
        goto B96;

    B73:
        Mysekai.BulkHarvestMasterUtility.GetOrderedTargets(/* … */);
        UnresolvedCall();
        goto B96;
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;

    B81:
        // cmp w1, #1
        if (ArmCondition.NE) goto B83;
        UnresolvedCall();
        UnresolvedCall();
        goto B57;

    B83:

    B84:
        UnresolvedCall();
        goto B111;

    B85:
        UnresolvedCall();
        goto B96;

    B86:
        UnresolvedCall();
        goto B96;

    B87:
        UnresolvedCall();
        goto B96;

    B88:
        UnresolvedCall();
        goto B96;

    B89:
        UnresolvedCall();
        goto B96;

    B90:
        UnresolvedCall();
        goto B96;

    B91:
        UnresolvedCall();
        goto B96;

    B92:
        UnresolvedCall();
        goto B96;

    B93:
        UnresolvedCall();
        goto B96;

    B94:
        UnresolvedCall();
        goto B96;

    B95:
        UnresolvedCall();

    B96:
        goto B84;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B110;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;

    B110:

    B111:
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;

    B124:
        // cmp w1, #1
        if (ArmCondition.NE) goto B137;
        UnresolvedCall();
        UnresolvedCall();

    B126:
        if (x19 == 0) goto B134;
        if (x9 == 0) goto B131;

    B129:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B132;
        if (ArmCondition.NE) goto B129;

    B131:
        UnresolvedCall();
        goto B133;

    B132:

    B133:
        CallIndirect(x8);

    B134:
        if (x0 != 0) goto B136;
        return Result();

    B136:
        UnresolvedCall();

    B137:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static int GetSiteTabOrder(MysekaiSiteType siteType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Array.IndexOf<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 31)) != 0) goto B6;
        return Result();

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x8 == 0) goto B10;
        return Result();

    B10:
        UnresolvedCall();
    }

    public IReadOnlyList<MasterMysekaiSiteBulkHarvestTargetGroup> GetTargetGroups(int siteId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        if (x8 == 0) goto B11;
        if ((w8 & (1UL << 0)) == 0) goto B12;

    B6:
        if (w8 == 0) goto B13;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:

    B10:
        return Result();

    B11:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B8;
        goto B9;

    B15:
        UnresolvedCall();
    }

    public IReadOnlyList<MasterMysekaiSiteBulkHarvestTarget> GetTargets(int siteId, int targetGroupId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B17;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B17;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;

    B6:
        if (x8 == 0) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B8:
        if (w8 == 0) goto B15;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:

    B12:
        return Result();

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B17:
        UnresolvedCall();
    }

    public bool IsChecked(int siteId, int targetId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B7;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public int ResolveInitialTabIndex(int preferredSiteId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;

    B4:
        // cmp w21, w8
        if (ArmCondition.GE) goto B9;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B8;
        // cmp w8, w19
        if (ArmCondition.EQ) goto B10;
        if (x0 != 0) goto B4;

    B8:
        UnresolvedCall();

    B9:
        // cmp w8, #1

    B10:
        return Result();
    }

    public List<int> SaveCheckedTargetIds(IReadOnlyDictionary<int, List<int>> checkedTargetIdsBySite)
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B118;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);

    B10:
        if (x22 == 0) goto B113;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B17;

    B16:

    B17:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B98;
        if (x22 == 0) goto B114;
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        CallIndirect(x8);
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
        if (x22 == 0) goto B115;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B39;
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
        if (x22 == 0) goto B116;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.SetEquals(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B39:
        if (x8 != 0) goto B41;
        ApplicationLocalSettings.LoadFromStorage(/* … */);

    B41:
        if ((w9 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B45;
        goto B46;

    B44:
        if ((w9 & (1UL << 0)) != 0) goto B46;

    B45:
        UnresolvedCall();

    B46:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B117;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B67;
        if ((w9 & (1UL << 0)) != 0) goto B51;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B52;
        goto B53;

    B51:
        if ((w9 & (1UL << 0)) != 0) goto B53;

    B52:
        UnresolvedCall();

    B53:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B124;
        if (x22 == 0) goto B125;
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
        // cmp w20, w0
        if (ArmCondition.NE) goto B67;
        if (x8 == 0) goto B128;
        if (x8 == 0) goto B126;
        if ((w9 & (1UL << 0)) != 0) goto B87;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B88;
        goto B89;

    B67:
        if (x8 == 0) goto B120;
        if (x8 == 0) goto B122;
        if ((w9 & (1UL << 0)) != 0) goto B72;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B73;
        goto B74;

    B72:
        if ((w9 & (1UL << 0)) != 0) goto B74;

    B73:
        UnresolvedCall();

    B74:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B77;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B78;
        goto B79;

    B77:
        if ((w9 & (1UL << 0)) != 0) goto B79;

    B78:
        UnresolvedCall();

    B79:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B121;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B83;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B84;
        goto B85;

    B83:
        if ((w9 & (1UL << 0)) != 0) goto B85;

    B84:
        UnresolvedCall();

    B85:
        UnresolvedCall();
        UnresolvedCall();
        if (x24 == 0) goto B119;
        UnresolvedCall();
        goto B10;

    B87:
        if ((w9 & (1UL << 0)) != 0) goto B89;

    B88:
        UnresolvedCall();

    B89:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B127;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        if ((w9 & (1UL << 0)) != 0) goto B94;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B95;
        goto B96;

    B94:
        if ((w9 & (1UL << 0)) != 0) goto B96;

    B95:
        UnresolvedCall();

    B96:
        UnresolvedCall();
        UnresolvedCall();
        if (x24 == 0) goto B129;
        UnresolvedCall();
        goto B10;

    B98:
        if (x22 == 0) goto B106;

    B99:
        if (x9 == 0) goto B103;

    B101:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B104;
        if (ArmCondition.NE) goto B101;

    B103:
        UnresolvedCall();
        goto B105;

    B104:

    B105:
        CallIndirect(x8);

    B106:
        if (x21 != 0) goto B123;
        // cmp w19, #7
        if (ArmCondition.EQ) goto B109;
        if (w19 != 0) goto B112;

    B109:
        if (x24 == 0) goto B118;
        // cmp w8, #0
        if (ArmCondition.LE) goto B112;
        ApplicationLocalSettings.SaveToStorage(/* … */);

    B112:
        return Result();

    B113:
        UnresolvedCall();
        goto B130;

    B114:
        UnresolvedCall();
        goto B130;

    B115:
        UnresolvedCall();
        goto B130;

    B116:
        UnresolvedCall();
        goto B130;

    B117:
        UnresolvedCall();
        goto B130;

    B118:
        UnresolvedCall();

    B119:
        UnresolvedCall();
        goto B130;

    B120:
        UnresolvedCall();
        goto B130;

    B121:
        UnresolvedCall();
        goto B130;

    B122:
        UnresolvedCall();
        goto B130;

    B123:
        UnresolvedCall();

    B124:
        UnresolvedCall();
        goto B130;

    B125:
        UnresolvedCall();
        goto B130;

    B126:
        UnresolvedCall();
        goto B130;

    B127:
        UnresolvedCall();
        goto B130;

    B128:
        UnresolvedCall();
        goto B130;

    B129:
        UnresolvedCall();

    B130:
        goto B162;
        goto B142;
        goto B162;
        goto B162;
        goto B162;
        goto B163;
        goto B162;
        goto B162;
        goto B162;
        goto B162;
        goto B162;
        goto B162;

    B142:
        goto B163;
        goto B162;
        goto B162;
        goto B162;
        goto B162;
        goto B162;
        goto B162;
        goto B162;
        goto B162;
        goto B162;
        goto B162;
        goto B162;
        goto B162;
        goto B162;
        goto B162;
        goto B162;
        goto B162;
        goto B162;
        goto B162;
        goto B162;

    B162:

    B163:
        // cmp w1, #1
        if (ArmCondition.NE) goto B166;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B99;
        goto B106;

    B166:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public IReadOnlyList<BulkHarvestTargetSettingViewModel.SiteTab> get_SiteTabs()
    {
        return Result();
    }

}
