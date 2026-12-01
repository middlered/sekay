// Sekai.Mysekai.Site.SiteObjectView
namespace Sekai.Mysekai.Site;

class SiteObjectView
{
    public SiteObjectView()
    {
        if ((w8 & (1UL << 0)) == 0) goto B12;
        if (x8 == 0) goto B13;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B3:
        if (w8 == 0) goto B15;

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        if (x8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B8:
        if (w8 == 0) goto B18;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiCollisionBox2D>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);

    B12:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B2;

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B15:
        UnresolvedCall();
        goto B4;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B18:
        UnresolvedCall();
        goto B9;
    }

    private void OnDestroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Remove(/* … */);

    B9:
        if (x8 == 0) goto B17;

    B30:
        // cmp x21, x9
        if (ArmCondition.GE) goto B18;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnityEngine.Object.Destroy(/* … */);
        if (x8 == 0) goto B17;
        // cmp x21, x9
        if (ArmCondition.HS) goto B28;
        UnresolvedCall();
        if (x8 != 0) goto B30;

    B17:
        UnresolvedCall();

    B18:
        if (x8 == 0) goto B24;
        if ((w8 & (1UL << 0)) == 0) goto B25;

    B20:
        if (w8 == 0) goto B26;

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B33;

    B22:
        UnresolvedCall();

    B33:
        TailCall(Unresolved);

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B25:
        UnresolvedCall();
        if (w8 != 0) goto B21;

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B22;
        goto B33;

    B28:
        UnresolvedCall();
    }

    public void SetCollisionBox()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Component.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        UnityEngine.Component.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B18;
        _ = UnityEngine.SkinnedMeshRenderer.sharedMesh;
        if (w8 != 0) goto B8;
        goto B10;

    B6:
        if (x20 == 0) goto B18;
        _ = UnityEngine.MeshFilter.mesh;
        if (w8 == 0) goto B10;

    B8:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;

    B9:
        return;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B11:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B18;
        _ = UnityEngine.Transform.position;
        if (x21 == 0) goto B18;
        Mysekai.MysekaiCollisionBox2D.SetCenter(/* … */);
        if (x20 == 0) goto B18;
        _ = UnityEngine.Mesh.bounds;
        _ = UnityEngine.Mesh.bounds;
        if (x21 == 0) goto B18;
        Mysekai.MysekaiCollisionBox2D.SetupHalfExtend(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B18;
        _ = UnityEngine.Transform.eulerAngles;
        if (x20 == 0) goto B18;
        Mysekai.MysekaiCollisionBox2D.SetRotation(/* … */);
        return;

    B18:
        UnresolvedCall();
    }

    public void SetDitherActive(bool active, bool force = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w21 & (1UL << 0)) != 0) goto B4;
        // cmp w8, w19
        if (ArmCondition.EQ) goto B15;

    B4:
        if (x20 == 0) goto B16;
        // cmp w8, #1
        if (w19 == 0) goto B11;
        if (ArmCondition.LT) goto B15;

    B8:
        if (x0 == 0) goto B16;
        UnityEngine.Material.DisableKeyword(/* … */);
        // cmp w19, w8
        if (ArmCondition.LT) goto B8;
        goto B15;

    B11:
        if (ArmCondition.LT) goto B15;

    B13:
        if (x0 == 0) goto B16;
        UnityEngine.Material.EnableKeyword(/* … */);
        // cmp w19, w8
        if (ArmCondition.LT) goto B13;

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    public void SetDitherAlpha(float alpha, bool force = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w20 & (1UL << 0)) != 0) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        // fcmp s0, s1
        // fcmp s0, s1
        // fcmp s1, s0
        if (ArmCondition.MI) goto B13;

    B6:
        if (x20 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.LT) goto B13;

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x19 == 0) goto B14;
        UnityEngine.Material.SetFloat(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B9;

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    public void SetDitherKeyword(bool active)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B23;
        // cmp w8, #1
        if (w19 == 0) goto B14;
        if (ArmCondition.LT) goto B24;
        goto B8;

    B27:
        // cmp x22, x8
        if (ArmCondition.GE) goto B24;

    B8:
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B27;
        goto B28;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B27;

    B28:
        if (x19 == 0) goto B23;
        UnityEngine.Material.DisableKeyword(/* … */);
        goto B27;

    B14:
        if (ArmCondition.LT) goto B24;
        goto B18;

    B31:
        // cmp x22, x8
        if (ArmCondition.GE) goto B24;

    B18:
        if (w8 == 0) goto B21;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B31;
        goto B32;

    B21:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B31;

    B32:
        if (x19 == 0) goto B23;
        UnityEngine.Material.EnableKeyword(/* … */);
        goto B31;

    B24:
        return;

    B23:
        UnresolvedCall();
    }

    public void SetRendererActive(bool active, bool force = false)
    {
        if ((w2 & (1UL << 0)) != 0) goto B2;
        // cmp w8, w19
        if (ArmCondition.EQ) goto B7;

    B2:
        if (x20 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;

    B5:
        if (x0 == 0) goto B8;
        UnityEngine.Renderer.set_enabled(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B5;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void Start()
    {
        // Generated implementations: 2, 132 bytes total.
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
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B40;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B40;
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;

    B6:
        if (w8 == 0) goto B14;

    B7:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B15;

    B8:
        if (w8 == 0) goto B17;

    B9:
        if (x21 != 0) goto B21;
        goto B18;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;

    B12:
        if (x21 == 0) goto B40;
        _ = UnityEngine.MeshFilter.sharedMesh;
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B15:
        if (x0 == 0) goto B40;
        _ = UnityEngine.Mesh.bounds;
        if (w8 != 0) goto B9;

    B17:
        UnresolvedCall();
        if (x21 != 0) goto B21;

    B18:
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B21:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        if (x21 != 0) goto B27;
        if (w9 != 0) goto B26;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B27:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();

    B41:
        if ((w8 & (1UL << 0)) != 0) goto B35;
        if (x20 == 0) goto B40;
        // cmp w8, #1
        if (ArmCondition.LT) goto B35;

    B33:
        if (x0 == 0) goto B40;
        UnityEngine.Material.DisableKeyword(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B33;

    B35:
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B38;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B40;
        Mysekai.Site.SiteObjectManager.Register(/* … */);

    B38:
        Mysekai.Site.SiteObjectView.SetCollisionBox(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B40;
        UnityEngine.Transform.GetPositionAndRotation(/* … */);
        return;

    B40:
        UnresolvedCall();
    }

    public float get_CameraDepth()
    {
        return Result();
    }

    public MysekaiCollisionBox2D get_CollisionBox()
    {
        return Result();
    }

    public bool get_IsCameraDitherTarget()
    {
        return Result();
    }

    public bool get_IsRaycastHit()
    {
        return Result();
    }

    public bool get_IsRendererActive()
    {
        return Result();
    }

    public Bounds get_MeshBounds()
    {
        return Result();
    }

    public Vector3 get_Position()
    {
        return Result();
    }

    public Quaternion get_Rotation()
    {
        return Result();
    }

    public void set_CameraDepth(float value)
    {
        return;
    }

    public void set_IsCameraDitherTarget(bool value)
    {
        return;
    }

    public void set_IsRaycastHit(bool value)
    {
        return;
    }

    private void set_MeshBounds(Bounds value)
    {
        return;
    }

}
