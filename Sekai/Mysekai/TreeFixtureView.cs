// Sekai.Mysekai.TreeFixtureView
namespace Sekai.Mysekai;

class TreeFixtureView
{
    public TreeFixtureView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiCollisionBox2D>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void OnDestroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        TailCall(System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Remove);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void SetDitherActive(bool active, bool force = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w21 & (1UL << 0)) != 0) goto B5;
        // cmp w8, w19
        if (ArmCondition.NE) goto B5;

    B4:
        return;

    B5:
        if (x22 == 0) goto B26;
        goto B8;

    B7:
        if (x22 == 0) goto B26;

    B8:
        if (x9 == 0) goto B12;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B10;

    B12:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w21, w0
        if (ArmCondition.LT) goto B15;
        goto B4;

    B14:
        CallIndirect(x8);
        // cmp w21, w0
        if (ArmCondition.GE) goto B4;

    B15:
        if (x22 == 0) goto B26;
        if (x9 == 0) goto B20;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B18;

    B20:
        UnresolvedCall();
        CallIndirect(x8);
        if (w19 == 0) goto B24;

    B21:
        if (x0 == 0) goto B26;
        UnityEngine.Material.DisableKeyword(/* … */);
        goto B7;

    B23:
        CallIndirect(x8);
        if (w19 != 0) goto B21;

    B24:
        if (x0 == 0) goto B26;
        UnityEngine.Material.EnableKeyword(/* … */);
        goto B7;

    B26:
        UnresolvedCall();
    }

    public void SetDitherAlpha(float alpha)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B22;

    B4:
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w20, w0
        if (ArmCondition.LT) goto B11;
        goto B23;

    B10:
        CallIndirect(x8);
        // cmp w20, w0
        if (ArmCondition.GE) goto B23;

    B11:
        if (x21 == 0) goto B22;
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        goto B18;

    B17:

    B18:
        CallIndirect(x8);
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        if (x21 == 0) goto B22;
        UnityEngine.Material.SetFloat(/* … */);
        if (x21 != 0) goto B4;

    B22:
        UnresolvedCall();

    B23:
        return;
    }

    public void Setup(IReadOnlyList<Material> fixtureMaterials)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B4;

    B3:
        return;

    B4:
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;

    B7:
        if (w8 == 0) goto B13;

    B8:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;
        goto B16;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B11:
        if (x20 == 0) goto B19;
        _ = UnityEngine.MeshFilter.sharedMesh;
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B16;

    B14:
        if (x0 == 0) goto B19;
        _ = UnityEngine.Mesh.bounds;

    B16:
        Mysekai.TreeFixtureView.SetDitherActive(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B3;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        Mysekai.TreeFixtureDitherManager.Register(/* … */);
        return;

    B19:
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
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Transform.get_position);

    B2:
        UnresolvedCall();
    }

    public Quaternion get_Rotation()
    {
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Transform.get_rotation);

    B2:
        UnresolvedCall();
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
