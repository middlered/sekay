// Sekai.Mysekai.HUD.FloatingGridFace
namespace Sekai.Mysekai.HUD;

class FloatingGridFace
{
    public FloatingGridFace()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnityEngine.Object.Destroy(/* … */);

    B9:
        TailCall(Unresolved);
    }

    private Mesh GetOrCreateMesh(Mesh mesh, GridBound fixtureBound, Vector3 gridPosition, GridType gridType)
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<UnityEngine.Mesh>(/* … */);

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp w24, #1
        if (ArmCondition.NE) goto B16;
        Mysekai.ValueObjectConvertExtensions.GetLocation(/* … */);
        Mysekai.ValueObjectConvertExtensions.GetLocation(/* … */);
        if (x21 == 0) goto B48;
        if (w8 == 0) goto B47;
        // cmp w8, #3
        if (ArmCondition.LS) goto B47;
        if (x22 == 0) goto B48;
        if (w8 == 0) goto B47;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B47;
        // cmp w8, #2
        if (ArmCondition.LS) goto B47;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B47;
        goto B32;

    B16:
        // cmp w27, #3
        if (ArmCondition.HI) goto B33;
        Mysekai.ValueObjectConvertExtensions.GetLocation(/* … */);
        Mysekai.ValueObjectConvertExtensions.GetLocation(/* … */);
        // cmp w27, #1
        if ((w25 & (1UL << 0)) != 0) goto B21;
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        // cmp w8, #0
        // cmp w25, #0
        goto B24;

    B21:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        // cmp w9, #0
        // cmp w25, #0

    B24:
        Mysekai.WallMathUtility.GetWallAxisXYZ(/* … */);
        if (x21 == 0) goto B48;
        if (w8 == 0) goto B47;
        // cmp w8, #3
        if (ArmCondition.LS) goto B47;
        if (x22 == 0) goto B48;
        if (w8 == 0) goto B47;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B47;
        // cmp w8, #2
        if (ArmCondition.LS) goto B47;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B47;

    B32:

    B33:
        if (x23 == 0) goto B48;
        if (w8 == 0) goto B47;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B47;
        // cmp w8, #2
        if (ArmCondition.LS) goto B47;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B47;
        if (x20 == 0) goto B48;
        if (w8 == 0) goto B47;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B47;
        // cmp w8, #2
        if (ArmCondition.LS) goto B47;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B47;
        // cmp w8, #4
        if (ArmCondition.LS) goto B47;
        // cmp w8, #5
        if (ArmCondition.EQ) goto B47;
        if (x19 == 0) goto B48;
        UnityEngine.Mesh.set_triangles(/* … */);
        UnityEngine.Mesh.set_vertices(/* … */);
        UnityEngine.Mesh.set_normals(/* … */);
        UnityEngine.Mesh.set_uv(/* … */);
        UnityEngine.Mesh.set_triangles(/* … */);
        return Result();

    B47:
        UnresolvedCall();

    B48:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        TailCall(Sekai.Mysekai.HUD.FloatingGridFace.Dispose);
    }

    public void Refresh(GridBound fixtureBound, Material material, float fixtureStackHeight, GridType gridType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Mysekai.ValueObjectConvertExtensions.GetLocation(/* … */);
        Mysekai.ValueObjectConvertExtensions.GetLocation(/* … */);
        // cmp w21, #2
        if (ArmCondition.LO) goto B7;
        // cmn w8, #4
        if (ArmCondition.LO) goto B15;
        Mysekai.WallMathUtility.GetWallNormal(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        goto B9;

    B7:
        _ = Mysekai.HUD.MysekaiGridManager.Settings;
        if (x0 == 0) goto B14;

    B9:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B14;
        UnityEngine.Transform.set_localPosition(/* … */);
        Mysekai.HUD.FloatingGridFace.GetOrCreateMesh(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B14;
        UnityEngine.MeshFilter.set_mesh(/* … */);
        if (x0 == 0) goto B14;
        UnityEngine.Renderer.set_material(/* … */);
        if (x0 == 0) goto B14;
        UnityEngine.Renderer.set_enabled(/* … */);
        return;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private void Reset()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;
    }

}
