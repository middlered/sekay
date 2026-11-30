// Sekai.Mysekai.HUD.GridLine
namespace Sekai.Mysekai.HUD;

class GridLine
{
    public GridLine()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void CalculateMesh(Mesh mesh, GridLineMeshSettings settings)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B64;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        if (x20 == 0) goto B64;
        UnresolvedCall();
        if (w0 == 0) goto B11;
        // cmp w2, #1
        if (ArmCondition.LT) goto B12;
        System.Array.Clear(/* … */);
        goto B12;

    B11:

    B12:
        if (ArmCondition.LT) goto B35;
        if (x22 == 0) goto B64;
        goto B16;

    B15:
        UnresolvedCall();
        // cmp w8, w19
        if (ArmCondition.EQ) goto B36;

    B16:
        // fcmp s0, s1
        // fcmp s0, #0.0
        // cmp w27, w11
        if (ArmCondition.HS) goto B63;
        // cmp w24, w11
        if (ArmCondition.HS) goto B63;
        // cmp w21, w11
        if (ArmCondition.HS) goto B63;
        // cmp w28, w11
        if (ArmCondition.HS) goto B63;
        if (x23 == 0) goto B64;
        // cmp w27, w12
        if (ArmCondition.HS) goto B63;
        // cmp w24, w12
        if (ArmCondition.HS) goto B63;
        // cmp w21, w12
        if (ArmCondition.HS) goto B63;
        // cmp w28, w12
        if (ArmCondition.HS) goto B63;
        if (x25 == 0) goto B64;
        // cmp w27, w12
        if (ArmCondition.HS) goto B63;
        // cmp w24, w12
        if (ArmCondition.HS) goto B63;
        // cmp w21, w12
        if (ArmCondition.HS) goto B63;
        // cmp w28, w12
        if (ArmCondition.HS) goto B63;
        // cmp w8, #0
        if ((w8 & (1UL << 0)) != 0) goto B33;
        if (x25 == 0) goto B64;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        goto B15;

    B33:
        if (x25 == 0) goto B64;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        goto B15;

    B35:

    B36:
        if (ArmCondition.LT) goto B59;
        if (x22 == 0) goto B64;
        goto B40;

    B39:
        UnresolvedCall();
        // cmp w8, w19
        if (ArmCondition.EQ) goto B59;

    B40:
        // fcmp s0, s1
        // fcmp s0, #0.0
        // cmp w27, w9
        if (ArmCondition.HS) goto B63;
        // cmp w24, w9
        if (ArmCondition.HS) goto B63;
        // cmp w21, w9
        if (ArmCondition.HS) goto B63;
        // cmp w28, w9
        if (ArmCondition.HS) goto B63;
        if (x23 == 0) goto B64;
        // cmp w27, w9
        if (ArmCondition.HS) goto B63;
        // cmp w24, w9
        if (ArmCondition.HS) goto B63;
        // cmp w21, w9
        if (ArmCondition.HS) goto B63;
        // cmp w28, w9
        if (ArmCondition.HS) goto B63;
        if (x25 == 0) goto B64;
        // cmp w27, w9
        if (ArmCondition.HS) goto B63;
        // cmp w24, w9
        if (ArmCondition.HS) goto B63;
        // cmp w21, w9
        if (ArmCondition.HS) goto B63;
        // cmp w28, w9
        if (ArmCondition.HS) goto B63;
        // cmp w8, #0
        if ((w8 & (1UL << 0)) != 0) goto B57;
        if (x25 == 0) goto B64;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        goto B39;

    B57:
        if (x25 == 0) goto B64;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        goto B39;

    B59:
        if (x20 == 0) goto B64;
        UnityEngine.Mesh.set_triangles(/* … */);
        UnityEngine.Mesh.set_vertices(/* … */);
        UnityEngine.Mesh.set_normals(/* … */);
        UnityEngine.Mesh.set_uv(/* … */);
        if (w8 != 0) goto B62;
        UnresolvedCall();

    B62:
        UnityEngine.Mesh.set_subMeshCount(/* … */);
        UnityEngine.Mesh.SetTriangles(/* … */);
        UnityEngine.Mesh.SetTriangles(/* … */);
        return;

    B63:
        UnresolvedCall();

    B64:
        UnresolvedCall();
    }

    public void CreateMesh(Material solidMaterial, Material dotMaterial, GridLineMeshSettings settings)
    {
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if (w8 == 0) goto B10;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B11;

    B3:
        if (w8 == 0) goto B13;

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B14;

    B5:
        if (w8 == 0) goto B16;

    B6:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B17;

    B7:
        if (x0 != 0) goto B18;
        goto B29;

    B9:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B11:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B29;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B5;

    B14:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B29;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B7;

    B17:
        UnresolvedCall();
        CallConstructor<UnityEngine.Mesh>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B29;

    B18:
        UnityEngine.MeshFilter.set_sharedMesh(/* … */);
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        if (x0 == 0) goto B29;
        if (x22 == 0) goto B23;
        UnresolvedCall();
        if (x0 == 0) goto B31;

    B23:
        // cmp w27, w8
        if (ArmCondition.HS) goto B30;
        UnresolvedCall();
        if (x21 == 0) goto B26;
        UnresolvedCall();
        if (x0 == 0) goto B31;

    B26:
        // cmp w22, w8
        if (ArmCondition.HS) goto B30;
        UnresolvedCall();
        if (x0 == 0) goto B29;
        UnityEngine.Renderer.set_sharedMaterials(/* … */);
        Mysekai.HUD.GridLine.CalculateMesh(/* … */);
        return;

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();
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

    private void OnDestroy()
    {
        TailCall(Sekai.Mysekai.HUD.GridLine.Dispose);
    }

}
