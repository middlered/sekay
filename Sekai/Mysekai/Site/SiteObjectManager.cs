// Sekai.Mysekai.Site.SiteObjectManager
namespace Sekai.Mysekai.Site;

class SiteObjectManager
{
    public SiteObjectManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.Mysekai.MysekaiSingletonMonoBehaviour<object>..ctor);
    }

    private void ApplyMaterialDither(SiteObjectView siteObjectView)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B39;
        // cmp w8, #1
        if (ArmCondition.NE) goto B27;
        // cmp w8, #1
        if (ArmCondition.NE) goto B27;
        if (x8 == 0) goto B39;
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        // fcmp s0, s1
        if (ArmCondition.MI) goto B10;

    B8:
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B39;
        // cmp w8, #0
        // fcmp s9, s10
        // ccmp w8, #0, #4, mi
        if (ArmCondition.NE) goto B19;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (w8 == 0) goto B48;
        if (x20 == 0) goto B39;
        // cmp w8, #1
        if (ArmCondition.LT) goto B48;

    B16:
        if (x0 == 0) goto B39;
        UnityEngine.Material.EnableKeyword(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B16;
        goto B48;

    B19:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B39;
        _ = Mysekai.GameStateManager.CurrentType;
        // cmp w0, #5
        if (ArmCondition.NE) goto B28;
        if (w8 == 0) goto B27;
        if (x19 == 0) goto B39;
        // cmp w8, #1
        if (ArmCondition.LT) goto B27;

    B25:
        if (x0 == 0) goto B39;
        UnityEngine.Renderer.set_enabled(/* … */);
        // cmp x20, x8
        if (ArmCondition.LT) goto B25;

    B27:
        return;

    B28:
        if (x8 == 0) goto B39;
        if (x8 == 0) goto B39;
        // fcmp s0, s1
        // fcmp s0, #0.0
        if ((w8 & (1UL << 0)) != 0) goto B45;
        UnresolvedCall();

    B45:
        if ((w8 & (1UL << 0)) != 0) goto B48;
        if (x20 == 0) goto B39;
        // cmp w8, #1
        if (ArmCondition.LT) goto B48;

    B36:
        if (x0 == 0) goto B39;
        UnityEngine.Material.DisableKeyword(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B36;

    B48:
        TailCall(Sekai.Mysekai.Site.SiteObjectView.SetDitherAlpha);

    B39:
        UnresolvedCall();
    }

    public void HideObstacleListIfNeeded(SiteObjectManager.HideMode mode)
    {
        return;
    }

    private bool IsDitherActive(SiteObjectView siteObjectView, float siteObjectDepth, float avatarDepth, bool isIntersect)
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        if (x1 == 0) goto B7;
        // fcmp s0, s1
        if (ArmCondition.PL) goto B4;
        return Result();

    B4:
        if (x8 == 0) goto B7;
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B7;
        // cmp w8, #0
        // fcmp s9, s8
        return Result();

    B7:
        UnresolvedCall();
    }

    protected override void OnInitialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.MysekaiSingletonMonoBehaviour<object>.OnInitialize(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public void Register(SiteObjectView view)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x21 == 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;

    B8:
        if (x0 == 0) goto B13;
        UnityEngine.Material.EnableKeyword(/* … */);
        // cmp x22, x8
        if (ArmCondition.LT) goto B8;

    B10:
        Mysekai.Site.SiteObjectView.SetDitherAlpha(/* … */);
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        TailCall(System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add);

    B13:
        UnresolvedCall();
    }

    public void SetCanUpdateDitherController(bool flag)
    {
        return;
    }

    public void SetIsNeedLowHeightDither(MasterMysekaiCutScene masterCutScene)
    {
        if (x1 == 0) goto B6;
        if (x0 == 0) goto B7;
        // tst w8, #0xfffffffd

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public void SetIsNeedLowHeightDither(bool flag)
    {
        return;
    }

    public void Setup(FieldCamera fieldCamera)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B8;
        UnresolvedCall();
        Mysekai.MysekaiGraphicsConfigLoader.LoadFromResource(/* … */);
        if (x20 == 0) goto B8;
        UnresolvedCall();
        if (x8 == 0) goto B8;
        if (w9 == 0) goto B13;
        TailCall(UnityEngine.Object.op_Inequality);

    B13:
        UnresolvedCall();
        TailCall(UnityEngine.Object.op_Inequality);

    B8:
        UnresolvedCall();
    }

    public void ShowAll()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        if ((w9 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B29:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B21;
        if ((w9 & (1UL << 0)) != 0) goto B5;
        if (x19 == 0) goto B21;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B16:
        if (x0 == 0) goto B21;
        UnityEngine.Renderer.set_enabled(/* … */);
        // cmp x24, x8
        if (ArmCondition.LT) goto B16;
        goto B5;

    B19:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B20:
        return;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        goto B25;
        goto B25;
        goto B25;

    B25:
        // cmp w1, #1
        if (ArmCondition.NE) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B20;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Unregister(SiteObjectView view)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Remove);

    B5:
        UnresolvedCall();
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) != 0) goto B176;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B176:
        if ((w8 & (1UL << 0)) == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B153;
        if (x8 == 0) goto B182;
        if (w9 == 0) goto B183;

    B179:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B35;
        goto B110;

    B8:
        if (x8 == 0) goto B153;
        if (x0 == 0) goto B153;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B11:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B109;
        if ((w9 & (1UL << 0)) != 0) goto B180;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B180:
        if ((w9 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B214;
        if ((w8 & (1UL << 0)) != 0) goto B24;
        if (x25 == 0) goto B214;
        // cmp w8, #1
        if (ArmCondition.LT) goto B24;

    B22:
        if (x0 == 0) goto B214;
        UnityEngine.Renderer.set_enabled(/* … */);
        // cmp x26, x8
        if (ArmCondition.LT) goto B22;

    B24:
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        if (w8 == 0) goto B11;
        if (x20 == 0) goto B214;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B30:
        if (x0 == 0) goto B214;
        UnityEngine.Material.EnableKeyword(/* … */);
        // cmp x25, x8
        if (ArmCondition.LT) goto B30;
        goto B11;

    B182:
        if (w9 != 0) goto B179;

    B183:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B110;

    B35:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B153;
        if (x8 == 0) goto B110;
        if (x0 == 0) goto B153;
        Mysekai.Site.SiteObjectDitherCalculation.OnUpdate(/* … */);
        // cmp w8, #1
        if (ArmCondition.GT) goto B188;
        if (w8 == 0) goto B198;
        // cmp w8, #1
        if (ArmCondition.NE) goto B165;

    B84:
        _ = ClientConfig.Mysekai.PhotoShotHideAreaTileCount;
        if (x8 == 0) goto B153;
        if (x0 == 0) goto B153;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B153;
        _ = UnityEngine.Transform.position;
        if (w8 != 0) goto B89;
        UnresolvedCall();

    B89:
        _ = UnityEngine.Transform.eulerAngles;
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiCollisionBox2D>(/* … */);
        if (x8 == 0) goto B153;
        if (x0 == 0) goto B153;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x20 == 0) goto B108;
        goto B94;

    B93:
        Mysekai.Site.SiteObjectManager.ApplyMaterialDither(/* … */);

    B94:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B109;
        if ((w9 & (1UL << 0)) != 0) goto B187;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B99;
        goto B100;

    B187:
        if ((w9 & (1UL << 0)) != 0) goto B100;

    B99:
        UnresolvedCall();

    B100:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B118;
        Mysekai.MysekaiCollisionBox2D.IsOrientedRectangleCollide(/* … */);
        // cmp w8, w22
        if (ArmCondition.EQ) goto B93;
        if (x25 == 0) goto B111;
        // cmp w8, #1
        if (ArmCondition.LT) goto B93;

    B105:
        if (x0 == 0) goto B111;
        UnityEngine.Renderer.set_enabled(/* … */);
        // cmp x26, x8
        if (ArmCondition.LT) goto B105;
        goto B93;

    B188:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B133;
        // cmp w8, #3
        if (ArmCondition.NE) goto B165;

    B190:
        if (x8 == 0) goto B153;
        if (x0 == 0) goto B153;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B192:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B109;
        if ((w9 & (1UL << 0)) != 0) goto B196;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B197;
        goto B77;

    B196:
        if ((w9 & (1UL << 0)) != 0) goto B77;

    B197:
        UnresolvedCall();

    B77:
        UnresolvedCall();
        UnresolvedCall();
        Mysekai.Site.SiteObjectManager.ApplyMaterialDither(/* … */);
        goto B192;

    B198:
        if (x8 == 0) goto B153;
        if (x0 == 0) goto B153;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B202;

    B201:
        Mysekai.Site.SiteObjectManager.ApplyMaterialDither(/* … */);

    B202:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B109;
        if ((w9 & (1UL << 0)) != 0) goto B206;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B207;
        goto B208;

    B206:
        if ((w9 & (1UL << 0)) != 0) goto B208;

    B207:
        UnresolvedCall();

    B208:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B215;
        if ((w8 & (1UL << 0)) != 0) goto B201;
        if (x24 == 0) goto B215;
        // cmp w8, #1
        if (ArmCondition.LT) goto B201;

    B212:
        if (x0 == 0) goto B215;
        UnityEngine.Renderer.set_enabled(/* … */);
        // cmp x25, x8
        if (ArmCondition.LT) goto B212;
        goto B201;

    B108:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B112;

    B109:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B110:
        return;

    B214:
        UnresolvedCall();
        goto B155;

    B215:
        UnresolvedCall();
        goto B155;

    B111:
        UnresolvedCall();
        goto B155;

    B112:
        if ((w9 & (1UL << 0)) != 0) goto B114;
        UnresolvedCall();
        goto B115;

    B114:

    B115:
        if ((w9 & (1UL << 0)) != 0) goto B117;
        UnresolvedCall();

    B117:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B119;

    B118:
        UnresolvedCall();
        goto B155;

    B119:
        UnresolvedCall();
        goto B155;
        goto B131;
        goto B131;
        goto B131;
        goto B131;
        goto B131;
        goto B131;
        goto B131;
        goto B162;
        goto B222;
        goto B162;
        goto B222;
        goto B131;
        goto B162;

    B222:
        // cmp w1, #1
        if (ArmCondition.NE) goto B226;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B84;
        goto B166;

    B226:
        UnresolvedCall();
        goto B168;
        goto B131;
        goto B171;

    B131:
        // cmp w1, #1
        if (ArmCondition.NE) goto B156;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 != 0) goto B166;

    B133:
        if (x8 == 0) goto B153;
        if (x9 == 0) goto B153;
        if (x0 == 0) goto B153;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B138;

    B137:
        Mysekai.Site.SiteObjectManager.ApplyMaterialDither(/* … */);

    B138:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B109;
        if ((w9 & (1UL << 0)) != 0) goto B227;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B143;
        goto B144;

    B227:
        if ((w9 & (1UL << 0)) != 0) goto B144;

    B143:
        UnresolvedCall();

    B144:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B154;
        // fcmp s9, s8
        // cmp w9, w8
        if (ArmCondition.EQ) goto B137;
        if (x23 == 0) goto B152;
        // cmp w8, #1
        if (ArmCondition.LT) goto B137;

    B149:
        if (x0 == 0) goto B152;
        // fcmp s9, s8
        UnityEngine.Renderer.set_enabled(/* … */);
        // cmp x24, x8
        if (ArmCondition.LT) goto B149;
        goto B137;

    B152:
        UnresolvedCall();
        goto B155;

    B153:
        UnresolvedCall();

    B154:
        UnresolvedCall();

    B155:

    B156:
        UnresolvedCall();
        goto B168;
        goto B233;
        goto B233;
        goto B233;
        goto B233;
        goto B162;

    B162:
        // cmp w1, #1
        if (ArmCondition.NE) goto B231;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B190;
        goto B166;

    B231:
        UnresolvedCall();
        goto B168;
        goto B233;

    B233:
        // cmp w1, #1
        if (ArmCondition.NE) goto B167;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 != 0) goto B166;

    B165:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();

    B166:
        UnresolvedCall();

    B167:
        UnresolvedCall();

    B168:
        UnresolvedCall();
        goto B171;
        goto B171;
        goto B171;
        goto B171;

    B171:
        // cmp w1, #1
        if (ArmCondition.NE) goto B174;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B110;
        UnresolvedCall();

    B174:
        UnresolvedCall();
        goto B168;
        UnresolvedCall();
    }

    public SiteObjectManager.HideMode get_HideModeValue()
    {
        return Result();
    }

    public bool get_IsCanUpdate()
    {
        return Result();
    }

    public bool get_IsNeedLowHeightDither()
    {
        return Result();
    }

    private FieldCamera get__fieldCamera()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    private MysekaiGraphicsConfig get__graphicsConfig()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    private HashSet<SiteObjectView> get__siteObjectViewList()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public void set_IsCanUpdate(bool value)
    {
        return;
    }

    public void set_IsNeedLowHeightDither(bool value)
    {
        return;
    }

}
