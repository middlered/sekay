// Sekai.Mysekai.SiteEnvironmentUtility
namespace Sekai.Mysekai;

class SiteEnvironmentUtility
{
    public static SiteEnvironmentEffector EmitEffect(GameObject prefab, Transform targetTransform, SiteEnvironmentEffector.RotationType rotationType = (SiteEnvironmentEffector.RotationType)0)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B15;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;

    B6:
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B12;

    B9:
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B16;
        Mysekai.SiteEnvironmentEffector.Setup(/* … */);
        goto B14;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B9;

    B12:
        if (x20 == 0) goto B16;
        Mysekai.SiteEnvironmentEffector.Setup(/* … */);

    B14:
        Mysekai.SiteEnvironmentEffector.Play(/* … */);

    B15:
        return Result();

    B16:
        UnresolvedCall();
    }

    public static void ExecuteReleaseAPI(int mysekaiSiteId)
    {
        // Generated implementations: 1, 296 bytes total.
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
        if (x8 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<Api.PostUserMysekaiReleaseApi>(/* … */);
        _ = APIExecutor.Instance;
        if (w8 == 0) goto B8;
        if (x21 == 0) goto B9;

    B6:
        if (x20 == 0) goto B12;

    B7:
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B8:
        UnresolvedCall();
        if (x21 != 0) goto B6;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 != 0) goto B7;

    B12:
        UnresolvedCall();
    }

    public static int GetFixedHomesitePhenomenaId()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterMysekaiSite(/* … */);
        if (x0 == 0) goto B9;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        Mysekai.SiteLayoutUtility.GetUserMysekaiSiteHousingLayout(/* … */);
        if (x0 == 0) goto B8;

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    public static string GetPhenomenaAssetBundleName(int phenomenaId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = ClientConfig.Mysekai.DeliveryPhenomenaId;
        // cmp w0, w19
        if (ArmCondition.NE) goto B4;
        TailCall(Sekai.ClientConfig.Mysekai.get_DeliveryPhenomenaAssetBundleName);

    B4:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        MasterDataManager.GetMysekaiPhenomena(/* … */);
        if (x0 != 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        MasterDataManager.GetMysekaiPhenomena(/* … */);
        if (x0 == 0) goto B9;

    B8:
        return Result();

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    public static MasterMysekaiPhenomena GetSiteEnvironment(int siteId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        MasterDataManager.GetMasterMysekaiSite(/* … */);
        if (x0 == 0) goto B11;
        // cmp w8, #2
        if (ArmCondition.HS) goto B8;
        Mysekai.SiteEnvironmentUtility.GetFixedHomesitePhenomenaId(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w19 == 0) goto B21;
        if (x0 == 0) goto B15;
        TailCall(Sekai.MasterDataManager.GetMysekaiPhenomena);

    B8:
        if (ArmCondition.NE) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        if (x19 != 0) goto B14;
        goto B15;

    B11:
        return Result();

    B21:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        if (x19 == 0) goto B15;

    B14:
        TailCall(Sekai.MasterDataManager.GetMysekaiPhenomena);

    B15:
        UnresolvedCall();
    }

    public static int GetSiteEnvironmentId(int siteId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        Mysekai.SiteEnvironmentUtility.GetSiteEnvironment(/* … */);
        if (x0 == 0) goto B4;
        return Result();

    B4:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        return Result();

    B6:
        UnresolvedCall();
    }

    public static bool HasTodayEnvironment()
    {
        // Generated implementations: 1, 104 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        if (x8 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        if (w8 == 0) goto B9;
        if (x20 != 0) goto B13;
        goto B10;

    B8:
        return Result();

    B9:
        UnresolvedCall();
        if (x20 != 0) goto B13;

    B10:
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B13:
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B14:
        UnresolvedCall();
    }

    public static void StopEffect(SiteEnvironmentEffector effector, bool immediate = false)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x20 == 0) goto B8;
        TailCall(Sekai.Mysekai.SiteEnvironmentEffector.Stop);

    B8:
        UnresolvedCall();
    }

}
