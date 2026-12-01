// Sekai.Mysekai.SiteMapUtility
namespace Sekai.Mysekai;

class SiteMapUtility
{
    public static Vector3[] GeneratePathFromCurve(AnimationCurve heightCurve, Vector3 startPosition, Vector3 endPosition)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B16;
        _ = UnityEngine.AnimationCurve.length;
        if (w0 == 0) goto B16;
        UnresolvedCall();
        _ = UnityEngine.AnimationCurve.length;
        UnityEngine.AnimationCurve.get_Item(/* … */);
        _ = UnityEngine.Keyframe.time;
        UnityEngine.AnimationCurve.Evaluate(/* … */);
        if (x20 == 0) goto B19;
        if (w8 == 0) goto B18;
        UnityEngine.AnimationCurve.Evaluate(/* … */);
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B18;
        UnityEngine.AnimationCurve.Evaluate(/* … */);
        // cmp x8, #3
        if (ArmCondition.LO) goto B18;
        UnityEngine.AnimationCurve.Evaluate(/* … */);
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B18;
        UnityEngine.AnimationCurve.Evaluate(/* … */);
        // cmp x8, #5
        if (ArmCondition.LO) goto B18;
        UnityEngine.AnimationCurve.Evaluate(/* … */);
        // cmp x8, #6
        if (ArmCondition.LO) goto B18;
        UnityEngine.AnimationCurve.Evaluate(/* … */);
        // cmp x8, #7
        if (ArmCondition.LO) goto B18;
        UnityEngine.AnimationCurve.Evaluate(/* … */);
        // tst w8, #0xfffffff8
        if (ArmCondition.EQ) goto B18;
        UnityEngine.AnimationCurve.Evaluate(/* … */);
        // cmp x8, #9
        if (ArmCondition.LO) goto B18;
        UnityEngine.AnimationCurve.Evaluate(/* … */);
        // cmp x8, #0xa
        if (ArmCondition.LO) goto B18;
        goto B17;

    B16:

    B17:
        return Result();

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
    }

    public static int GetMysekaiSiteReleaseRank(MysekaiSiteType currentSiteType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        _ = MasterDataManager.MasterMysekaiRankReleases;
        if (x0 == 0) goto B15;
        // cmp w8, #1
        if (ArmCondition.LT) goto B13;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x25 == 0) goto B15;
        if (x0 == 0) goto B15;
        MasterDataManager.GetMasterMysekaiSiteLevel(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B15;
        if (x0 == 0) goto B15;
        MasterDataManager.GetMasterMysekaiSite(/* … */);
        if (x0 == 0) goto B15;
        // cmp w8, w19
        if (ArmCondition.EQ) goto B14;
        // cmp w23, w8
        if (ArmCondition.LT) goto B6;

    B13:
        return Result();

    B14:
        return Result();

    B15:
        UnresolvedCall();
    }

    public static MasterMysekaiRankRelease GetReleasedHarvestSite(int currentMysekaiRank)
    {
        // Generated implementations: 2, 76 bytes total.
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
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B62;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B62;
        _ = MasterDataManager.MasterMysekaiRankReleases;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B62;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        goto B11;

    B10:

    B11:
        CallIndirect(x8);
        if (x0 == 0) goto B53;
        goto B14;

    B13:
        if (x21 == 0) goto B53;

    B14:
        if (x9 == 0) goto B18;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        goto B20;

    B19:

    B20:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B37;
        if (x21 == 0) goto B56;
        if (x9 == 0) goto B26;

    B24:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B27;
        if (ArmCondition.NE) goto B24;

    B26:
        UnresolvedCall();
        goto B28;

    B27:

    B28:
        CallIndirect(x8);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B55;
        if (x0 == 0) goto B57;
        MasterDataManager.GetMasterMysekaiSiteLevel(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B54;
        if (x0 == 0) goto B58;
        MasterDataManager.GetMasterMysekaiSite(/* … */);
        if (x0 == 0) goto B59;
        // cmp w8, #2
        if (ArmCondition.NE) goto B13;
        // cmp w8, w9
        if (ArmCondition.GT) goto B13;
        if (x19 == 0) goto B60;
        UnresolvedCall();
        goto B13;

    B37:
        if (x21 == 0) goto B45;

    B38:
        if (x9 == 0) goto B42;

    B40:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B43;
        if (ArmCondition.NE) goto B40;

    B42:
        UnresolvedCall();
        goto B44;

    B43:

    B44:
        CallIndirect(x8);

    B45:
        if (x20 != 0) goto B63;
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:
        if (x20 != 0) goto B52;
        if (w9 != 0) goto B51;
        UnresolvedCall();

    B51:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B52:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B53:
        UnresolvedCall();
        goto B61;

    B54:
        UnresolvedCall();
        goto B61;

    B55:
        UnresolvedCall();
        goto B61;

    B56:
        UnresolvedCall();
        goto B61;

    B57:
        UnresolvedCall();
        goto B61;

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
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;

    B82:
        // cmp w1, #1
        if (ArmCondition.NE) goto B84;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B38;
        goto B45;

    B84:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static bool IsReleasedMysekaiSite(MysekaiSiteType currentSiteType)
    {
        // Generated implementations: 1, 52 bytes total.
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
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B57;
        if (x8 == 0) goto B57;
        if (x20 == 0) goto B57;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B57;
        _ = MasterDataManager.MasterMysekaiRankReleases;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B57;
        if (x9 == 0) goto B76;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B78;
        if (ArmCondition.NE) goto B9;

    B76:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B14;
        goto B49;

    B78:
        CallIndirect(x9);
        if (x0 == 0) goto B49;

    B14:
        goto B16;

    B15:
        if (x20 == 0) goto B49;

    B16:
        if (x9 == 0) goto B20;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B18;

    B20:
        UnresolvedCall();
        goto B22;

    B21:

    B22:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B39;
        if (x21 == 0) goto B52;
        if (x9 == 0) goto B28;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B29;
        if (ArmCondition.NE) goto B26;

    B28:
        UnresolvedCall();
        goto B30;

    B29:

    B30:
        CallIndirect(x8);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B51;
        if (x0 == 0) goto B53;
        MasterDataManager.GetMasterMysekaiSiteLevel(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B54;
        if (x0 == 0) goto B55;
        MasterDataManager.GetMasterMysekaiSite(/* … */);
        if (x0 == 0) goto B50;
        // cmp w8, w19
        if (ArmCondition.NE) goto B15;
        // cmp w8, #2
        if (ArmCondition.NE) goto B15;
        if (x21 != 0) goto B40;
        goto B47;

    B39:
        if (x21 == 0) goto B47;

    B40:
        if (x9 == 0) goto B44;

    B42:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B45;
        if (ArmCondition.NE) goto B42;

    B44:
        UnresolvedCall();
        goto B46;

    B45:

    B46:
        CallIndirect(x8);

    B47:
        if (x19 != 0) goto B58;
        return Result();

    B49:
        UnresolvedCall();
        goto B56;

    B50:
        UnresolvedCall();
        goto B56;

    B51:
        UnresolvedCall();
        goto B56;

    B52:
        UnresolvedCall();
        goto B56;

    B53:
        UnresolvedCall();
        goto B56;

    B54:
        UnresolvedCall();
        goto B56;

    B55:
        UnresolvedCall();

    B56:

    B57:
        UnresolvedCall();

    B58:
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

    B79:
        // cmp w1, #1
        if (ArmCondition.NE) goto B81;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B40;
        goto B47;

    B81:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static bool IsReleasedMysekaiSiteOnNow(MysekaiSiteType currentSiteType)
    {
        // Generated implementations: 1, 52 bytes total.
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
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B57;
        if (x8 == 0) goto B57;
        if (x20 == 0) goto B57;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B57;
        _ = MasterDataManager.MasterMysekaiRankReleases;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B57;
        if (x9 == 0) goto B76;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B78;
        if (ArmCondition.NE) goto B9;

    B76:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B14;
        goto B49;

    B78:
        CallIndirect(x9);
        if (x0 == 0) goto B49;

    B14:
        goto B16;

    B15:
        if (x20 == 0) goto B49;

    B16:
        if (x9 == 0) goto B20;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B18;

    B20:
        UnresolvedCall();
        goto B22;

    B21:

    B22:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B39;
        if (x21 == 0) goto B52;
        if (x9 == 0) goto B28;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B29;
        if (ArmCondition.NE) goto B26;

    B28:
        UnresolvedCall();
        goto B30;

    B29:

    B30:
        CallIndirect(x8);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B51;
        if (x0 == 0) goto B53;
        MasterDataManager.GetMasterMysekaiSiteLevel(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B54;
        if (x0 == 0) goto B55;
        MasterDataManager.GetMasterMysekaiSite(/* … */);
        if (x0 == 0) goto B50;
        // cmp w8, w19
        if (ArmCondition.NE) goto B15;
        // cmp w8, #2
        if (ArmCondition.NE) goto B15;
        if (x21 != 0) goto B40;
        goto B47;

    B39:
        if (x21 == 0) goto B47;

    B40:
        if (x9 == 0) goto B44;

    B42:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B45;
        if (ArmCondition.NE) goto B42;

    B44:
        UnresolvedCall();
        goto B46;

    B45:

    B46:
        CallIndirect(x8);

    B47:
        if (x19 != 0) goto B58;
        return Result();

    B49:
        UnresolvedCall();
        goto B56;

    B50:
        UnresolvedCall();
        goto B56;

    B51:
        UnresolvedCall();
        goto B56;

    B52:
        UnresolvedCall();
        goto B56;

    B53:
        UnresolvedCall();
        goto B56;

    B54:
        UnresolvedCall();
        goto B56;

    B55:
        UnresolvedCall();

    B56:

    B57:
        UnresolvedCall();

    B58:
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

    B79:
        // cmp w1, #1
        if (ArmCondition.NE) goto B81;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B40;
        goto B47;

    B81:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static void NotifyHarvestSiteTreasureBoxSpawned()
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
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B18;
        Mysekai.Site.SiteManager.GetCurrentSite(/* … */);
        if (x0 == 0) goto B18;
        if (x9 == 0) goto B22;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B6;

    B22:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B11;
        goto B18;

    B23:
        CallIndirect(x9);
        if (x0 == 0) goto B18;

    B11:
        _ = Mysekai.MysekaiSiteModel.SiteId;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMasterMysekaiSite(/* … */);
        if (x0 == 0) goto B14;
        goto B15;

    B14:

    B15:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        WordingManager.Get(/* … */);
        System.String.Format(/* … */);
        if (w9 != 0) goto B26;
        UnresolvedCall();

    B26:
        TailCall(Sekai.Mysekai.MysekaiUtility.DefaultNotice);

    B18:
        UnresolvedCall();
    }

    public static void NotifyPaperAirplaneFlying()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        WordingManager.Get(/* … */);
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        TailCall(Sekai.Mysekai.MysekaiUtility.DefaultNotice);
    }

}
