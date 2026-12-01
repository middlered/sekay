// Sekai.Mysekai.HomeSiteObstacleController
namespace Sekai.Mysekai;

class HomeSiteObstacleController
{
    public HomeSiteObstacleController(MysekaiSiteView siteView, MysekaiSiteModel siteModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private void AddObstacle(AssetBundleLoader loader)
    {
        // Generated implementations: 1, 24 bytes total.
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
        if (x21 == 0) goto B39;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B39;
        _ = MasterDataManager.MasterMysekaiRanks;
        if (w8 == 0) goto B44;
        if (x21 != 0) goto B40;
        goto B45;

    B44:
        UnresolvedCall();
        if (x21 != 0) goto B40;

    B45:
        if (w9 != 0) goto B46;
        UnresolvedCall();

    B46:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B40:
        System.Linq.Enumerable.Max<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B39;
        _ = Mysekai.MysekaiSiteModel.SiteId;
        if (x22 == 0) goto B39;
        MasterDataManager.GetMasterMysekaiSiteLevel(/* … */);
        if (x0 == 0) goto B39;
        // cmp w24, #1
        if (ArmCondition.LT) goto B35;
        if (x20 == 0) goto B36;
        goto B24;

    B23:
        // cmp w21, w24
        if (ArmCondition.GT) goto B35;

    B24:
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        AssetBundleNames.GetMysekaiHomeObstacleAssetName(/* … */);
        UnresolvedCall();
        CallIndirect(x8);
        if (w8 == 0) goto B29;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B23;
        goto B30;

    B29:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B23;

    B30:
        if (x0 == 0) goto B39;
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        UnityEngine.Object.Instantiate<object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B39;
        UnresolvedCall();
        goto B23;

    B35:
        return;

    B36:
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        AssetBundleNames.GetMysekaiHomeObstacleAssetName(/* … */);

    B39:
        UnresolvedCall();
    }

    private static void AttachSiteObjectView(Transform root)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.GetHierarchyPath(/* … */);
        if (x19 == 0) goto B21;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B21;
        // cmp w8, #1
        if (ArmCondition.LT) goto B20;
        goto B7;

    B6:
        // cmp w21, w8
        if (ArmCondition.GE) goto B20;

    B7:
        if (x20 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B21;
        _ = UnityEngine.Object.name;
        if (x0 == 0) goto B21;
        System.String.Contains(/* … */);
        if (w0 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        SRF.SRFGameObjectExtensions.GetComponentOrAdd<object>(/* … */);

    B12:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B21;
        _ = UnityEngine.Object.name;
        if (x0 == 0) goto B21;
        System.String.Contains(/* … */);
        if (w0 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        SRF.SRFGameObjectExtensions.GetComponentOrAdd<object>(/* … */);

    B16:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B21;
        _ = UnityEngine.Object.name;
        if (x0 == 0) goto B21;
        System.String.Contains(/* … */);
        if (w0 == 0) goto B6;
        _ = UnityEngine.Component.gameObject;
        SRF.SRFGameObjectExtensions.GetComponentOrAdd<object>(/* … */);
        goto B6;

    B20:
        return;

    B21:
        UnresolvedCall();
    }

    private void LoadObstacle()
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        _ = Mysekai.MysekaiSiteModel.AssetBundleName;
        System.String.Concat(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B7;
        TailCall(Sekai.AssetManager.LoadAssetBundleAsync);

    B7:
        UnresolvedCall();
    }

    public void SetDither(int siteLevel, float value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B46;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B34;
        if ((w9 & (1UL << 0)) != 0) goto B70;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B70:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B41;
        // cmp w9, w19
        if (ArmCondition.GE) goto B4;
        if (x0 == 0) goto B43;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B44;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B42;
        // fcmp s8, s9
        if (ArmCondition.PL) goto B25;
        // cmp w8, #1
        if (ArmCondition.LT) goto B4;
        goto B19;

    B73:
        // cmp w27, w8
        if (ArmCondition.GE) goto B4;

    B19:
        if (x0 == 0) goto B36;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B37;
        UnityEngine.GameObject.TryGetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B73;
        if (x0 == 0) goto B40;
        Mysekai.Site.SiteObjectView.SetDitherActive(/* … */);
        if (x0 == 0) goto B38;
        Mysekai.Site.SiteObjectView.SetDitherAlpha(/* … */);
        goto B73;

    B25:
        // cmp w8, #1
        if (ArmCondition.LT) goto B4;
        goto B28;

    B75:
        // cmp w27, w8
        if (ArmCondition.GE) goto B4;

    B28:
        if (x0 == 0) goto B36;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B37;
        UnityEngine.GameObject.TryGetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B75;
        if (x0 == 0) goto B39;
        Mysekai.Site.SiteObjectView.SetDitherActive(/* … */);
        if (x0 == 0) goto B38;
        Mysekai.Site.SiteObjectView.SetDitherAlpha(/* … */);
        goto B75;

    B34:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B35:
        return;

    B36:
        UnresolvedCall();
        goto B45;

    B37:
        UnresolvedCall();
        goto B45;

    B38:
        UnresolvedCall();
        goto B45;

    B39:
        UnresolvedCall();
        goto B45;

    B40:
        UnresolvedCall();
        goto B45;

    B41:
        UnresolvedCall();
        goto B45;

    B42:
        UnresolvedCall();
        goto B45;

    B43:
        UnresolvedCall();
        goto B45;

    B44:
        UnresolvedCall();

    B45:

    B46:
        UnresolvedCall();
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;

    B76:
        // cmp w1, #1
        if (ArmCondition.NE) goto B79;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B35;
        UnresolvedCall();

    B79:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public UniTask Setup()
    {
        // Async MoveNext: 1168 bytes, 73 blocks, 28 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.Mysekai.HomeSiteObstacleController.LoadObstacle x1
        // Async call: Sekai.Mysekai.HomeSiteObstacleController.UpdateView x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteId x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteType x1
        // Async call: Sekai.Mysekai.MysekaiUtility.GetMysekaiSiteUnlockedLevel x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1188 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void UpdateView(int siteLevel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B39;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B26;
        if ((w9 & (1UL << 0)) != 0) goto B62;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B62:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B32;
        if (x0 == 0) goto B33;
        // cmp w8, w19
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B31;
        _ = UnityEngine.GameObject.transform;
        Mysekai.HomeSiteObstacleController.AttachSiteObjectView(/* … */);
        if (x0 == 0) goto B34;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) == 0) goto B4;
        if (x0 == 0) goto B36;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B35;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B37;
        // cmp w8, #1
        if (ArmCondition.LT) goto B4;
        goto B21;

    B20:
        // cmp w26, w8
        if (ArmCondition.GE) goto B4;

    B21:
        if (x0 == 0) goto B28;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B29;
        UnityEngine.GameObject.TryGetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if (x0 == 0) goto B30;
        Mysekai.Site.SiteObjectView.SetDitherActive(/* … */);
        goto B20;

    B26:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B27:
        return;

    B28:
        UnresolvedCall();
        goto B38;

    B29:
        UnresolvedCall();
        goto B38;

    B30:
        UnresolvedCall();
        goto B38;

    B31:
        UnresolvedCall();
        goto B38;

    B32:
        UnresolvedCall();
        goto B38;

    B33:
        UnresolvedCall();
        goto B38;

    B34:
        UnresolvedCall();
        goto B38;

    B35:
        UnresolvedCall();
        goto B38;

    B36:
        UnresolvedCall();
        goto B38;

    B37:
        UnresolvedCall();

    B38:

    B39:
        UnresolvedCall();
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;

    B63:
        // cmp w1, #1
        if (ArmCondition.NE) goto B66;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B27;
        UnresolvedCall();

    B66:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
