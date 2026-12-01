// Sekai.Core.CharacterCrossShadow
namespace Sekai.Core;

class CharacterCrossShadow
{
    static CharacterCrossShadow()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        return Result();
    }

    public CharacterCrossShadow()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public static void ClearMeshAndMaterial()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = UnityEngine.Application.isPlaying;
        if (w8 == 0) goto B9;
        if (w9 == 0) goto B14;
        if (w8 == 0) goto B15;

    B7:
        UnityEngine.Object.Destroy(/* … */);
        UnityEngine.Object.Destroy(/* … */);
        if (w8 != 0) goto B13;
        goto B12;

    B9:
        if (w9 == 0) goto B16;
        if (w8 == 0) goto B17;

    B11:
        UnityEngine.Object.DestroyImmediate(/* … */);
        UnityEngine.Object.DestroyImmediate(/* … */);
        if (w8 != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        TailCall(Unresolved);

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B15:
        UnresolvedCall();
        goto B7;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B17:
        UnresolvedCall();
        goto B11;
    }

    private static Mesh CreateMesh()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B22;
        if (w8 == 0) goto B21;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B21;
        // cmp w8, #2
        if (ArmCondition.LS) goto B21;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B21;
        if (x20 == 0) goto B22;
        if (w8 == 0) goto B21;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B21;
        // cmp w8, #2
        if (ArmCondition.LS) goto B21;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B21;
        if (x0 == 0) goto B22;
        if (w8 == 0) goto B21;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B21;
        // cmp w8, #2
        if (ArmCondition.LS) goto B21;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B21;
        // cmp w8, #4
        if (ArmCondition.LS) goto B21;
        // cmp w8, #5
        if (ArmCondition.EQ) goto B21;
        UnresolvedCall();
        CallConstructor<UnityEngine.Mesh>(/* … */);
        if (x22 == 0) goto B22;
        UnityEngine.Mesh.set_vertices(/* … */);
        UnityEngine.Mesh.set_uv(/* … */);
        UnityEngine.Mesh.set_triangles(/* … */);
        UnityEngine.Mesh.RecalculateBounds(/* … */);
        return Result();

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
    }

    protected override void OnSetup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UnityEngine.MaterialPropertyBlock>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.Renderer.GetPropertyBlock);

    B4:
        UnresolvedCall();
    }

    protected override void OnUpdateShadow()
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
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B16;
        _ = UnityEngine.Transform.position;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B16;
        UnityEngine.Transform.set_position(/* … */);
        // fcmp s0, s1
        // fcmp s0, #0.0
        if (x0 == 0) goto B16;
        UnityEngine.Renderer.GetPropertyBlock(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x20 == 0) goto B16;
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x0 == 0) goto B16;
        TailCall(UnityEngine.Renderer.SetPropertyBlock);

    B16:
        UnresolvedCall();
    }

    protected override Material get_Material()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        if (w8 == 0) goto B8;

    B3:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B9;

    B4:
        if (w8 == 0) goto B12;

    B5:
        return Result();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B4;

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnityEngine.Resources.Load<object>(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Material>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B12:
        UnresolvedCall();
        return Result();
    }

    protected override Mesh get_Mesh()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        if (w8 == 0) goto B8;

    B3:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B9;

    B4:
        if (w8 == 0) goto B12;

    B5:
        return Result();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B4;

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        Core.CharacterCrossShadow.CreateMesh(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B12:
        UnresolvedCall();
        return Result();
    }

}
