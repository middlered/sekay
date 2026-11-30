// Sekai.Mysekai.HUD.MysekaiGridManager
namespace Sekai.Mysekai.HUD;

class MysekaiGridManager
{
    public MysekaiGridManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiSingletonMonoBehaviour<object>..ctor);
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B35:
        if (x20 == 0) goto B4;
        if (w8 == 0) goto B4;
        if (x0 == 0) goto B39;
        Mysekai.HUD.MaterialLibrary.DestroyMaterials(/* … */);

    B39:
        if (x0 == 0) goto B41;
        Mysekai.HUD.MaterialLibrary.DestroyMaterials(/* … */);

    B41:
        UnresolvedCall();
        UnresolvedCall();

    B4:
        Mysekai.HUD.MysekaiGridManager.DisposeEvents(/* … */);
        if (x0 == 0) goto B25;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B22;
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
        if ((w9 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B15:
        if ((w9 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        if (x19 == 0) goto B24;
        if (x0 == 0) goto B44;
        Mysekai.HUD.FloorGridController.Dispose(/* … */);

    B44:
        if (x0 == 0) goto B6;
        Mysekai.HUD.WallGridController.Dispose(/* … */);
        goto B6;

    B22:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B23:
        return;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        goto B31;
        goto B31;
        goto B31;
        goto B31;
        goto B31;
        goto B31;

    B31:
        // cmp w1, #1
        if (ArmCondition.NE) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B23;
        UnresolvedCall();

    B34:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void DisposeEvents()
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
        if (w8 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B10;
        Mysekai.EventDispatcher.Remove(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B10;
        Mysekai.EventDispatcher.Remove(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B10;
        Mysekai.EventDispatcher.Remove(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B10;
        Mysekai.EventDispatcher.Remove(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B10;
        TailCall(Sekai.Mysekai.EventDispatcher.Remove);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private MysekaiGridController GetController(MysekaiSiteType siteType, bool errorLog = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B19;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return Result();

    B5:
        if (w20 == 0) goto B18;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B9:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B11:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B12:
        if (w8 == 0) goto B9;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        CP.LogUtility.LogError(/* … */);

    B18:
        return Result();

    B19:
        UnresolvedCall();
    }

    public MysekaiGridController GetOrCreateController(MysekaiSiteType siteType, Transform parent, GridBound bound)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        Mysekai.HUD.MysekaiGridController.Create(/* … */);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;
        goto B10;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B8:
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B10:
        return Result();

    B11:
        UnresolvedCall();
    }

    private void OnChangeGridSettingsReceived(MysekaiEventDataBase obj)
    {
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B4;
        Mysekai.HUD.MysekaiGridManager.GetController(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.HUD.MysekaiGridController.RefreshGridView);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    private void OnChangeLayoutTypeReceived(MysekaiEventDataBase obj)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        _ = Mysekai.GameStateManager.CurrentType;
        // cmp w0, #2
        if (ArmCondition.NE) goto B7;
        if (x19 == 0) goto B7;
        // cmp w11, w10
        if (ArmCondition.LO) goto B7;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B8;

    B7:
        return;

    B8:
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B11;
        Mysekai.HUD.MysekaiGridManager.GetController(/* … */);
        if (x0 == 0) goto B7;
        TailCall(Sekai.Mysekai.HUD.MysekaiGridController.ChangeLayoutType);

    B11:
        UnresolvedCall();
    }

    protected override void OnDestroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Mysekai.HUD.MysekaiGridManager.Dispose(/* … */);
        TailCall(CP.SingletonMonoBehaviour<object>.OnDestroy);
    }

    public void OnHideGridEventReceived(MysekaiEventDataBase obj)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B6;

    B5:
        return;

    B6:
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B9;
        Mysekai.HUD.MysekaiGridManager.GetController(/* … */);
        if (x0 == 0) goto B5;
        if (x0 == 0) goto B9;
        Mysekai.HUD.FloorGridController.SetHide(/* … */);
        if (x0 == 0) goto B9;
        Mysekai.HUD.WallGridController.SetHide(/* … */);
        if (x0 == 0) goto B9;
        TailCall(Sekai.Mysekai.HUD.GridPoleController.SetHide);

    B9:
        UnresolvedCall();
    }

    public void OnReceivedLayoutEdit(MysekaiEventDataBase obj)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B6;

    B5:
        return;

    B6:
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B9;
        Mysekai.HUD.MysekaiGridManager.GetController(/* … */);
        if (x0 == 0) goto B5;
        Mysekai.HUD.MysekaiGridController.GetLightPoleShow(/* … */);
        if (w8 == 0) goto B13;
        if (x0 == 0) goto B9;
        TailCall(Sekai.Mysekai.HUD.GridPoleController.SetShow);

    B13:
        if (x0 == 0) goto B9;
        TailCall(Sekai.Mysekai.HUD.GridPoleController.SetHide);

    B9:
        UnresolvedCall();
    }

    public void OnShowGridEventReceived(MysekaiEventDataBase obj)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B6;

    B5:
        return;

    B6:
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B9;
        Mysekai.HUD.MysekaiGridManager.GetController(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.HUD.MysekaiGridController.SetShow);

    B9:
        UnresolvedCall();
    }

    public void RegisterEvents()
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
        if (w8 == 0) goto B4;
        return;

    B4:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B10;
        Mysekai.EventDispatcher.Register(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B10;
        Mysekai.EventDispatcher.Register(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B10;
        Mysekai.EventDispatcher.Register(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B10;
        Mysekai.EventDispatcher.Register(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B10;
        TailCall(Sekai.Mysekai.EventDispatcher.Register);

    B10:
        UnresolvedCall();
    }

    public void RemoveGridController(MysekaiSiteType siteType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B8;
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        if (x19 == 0) goto B9;
        if (x0 == 0) goto B13;
        Mysekai.HUD.FloorGridController.Dispose(/* … */);

    B13:
        if (x0 == 0) goto B15;
        Mysekai.HUD.WallGridController.Dispose(/* … */);

    B15:
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        CP.GameObjectUtility.Destroy(/* … */);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void UpdateGridColor(GridColorProfile profile)
    {
        UnresolvedCall();
        _ = Mysekai.HUD.MysekaiGridManager.Settings;
        if (x0 == 0) goto B3;
        if (w8 != 0) goto B6;
        Mysekai.HUD.GridMaterialFactory.CreateMaterialLibrary(/* … */);
        UnresolvedCall();
        Mysekai.HUD.GridMaterialFactory.CreateMaterialLibrary(/* … */);
        UnresolvedCall();

    B6:
        _ = Mysekai.HUD.MysekaiGridManager.Settings;
        if (x0 == 0) goto B3;
        if (x0 == 0) goto B9;
        Mysekai.HUD.ColorProfileExtension.SetColor(/* … */);

    B9:
        if (x0 == 0) goto B11;
        TailCall(Sekai.Mysekai.HUD.ColorProfileExtension.SetColor);

    B11:
        return;

    B3:
        UnresolvedCall();
    }

    public GridColorProfile get_CurrentProfile()
    {
        return Result();
    }

    public static MysekaiGridSettings get_Settings()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;
        goto B18;

    B4:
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
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B18;

    B6:
        UnityEngine.Resources.Load<object>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B10;
        goto B18;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B18;

    B10:
        System.String.Concat(/* … */);
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B12:
        if (w8 == 0) goto B21;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        CP.LogUtility.LogError(/* … */);

    B18:
        return Result();

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B15;
    }

    private void set_CurrentProfile(GridColorProfile value)
    {
        TailCall(Unresolved);
    }

}
