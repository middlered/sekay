// Sekai.Core.CharacterDirectionalShadow
namespace Sekai.Core;

class CharacterDirectionalShadow
{
    static CharacterDirectionalShadow()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public CharacterDirectionalShadow()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private float CalculateShadowAlpha(bool isAdjustShadowAlpha, float toeHeight)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B5;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B7;

    B5:
        return Result();

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B5;

    B7:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        // fcmp s0, s1
        // fcmp s0, #0.0
        return Result();
    }

    public static void ClearMeshAndMaterial()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (w8 == 0) goto B6;

    B3:
        TailCall(UnityEngine.Object.DestroyImmediate);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B6:
        UnresolvedCall();
        TailCall(UnityEngine.Object.DestroyImmediate);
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
        if (x0 == 0) goto B5;
        UnityEngine.Renderer.GetPropertyBlock(/* … */);
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Renderer.set_enabled);

    B5:
        UnresolvedCall();
    }

    protected override void OnUpdateShadow()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B40;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B40;

    B6:
        if (x0 == 0) goto B36;
        _ = UnityEngine.Renderer.enabled;
        if (w0 == 0) goto B40;
        if (x0 == 0) goto B36;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();

    B39:
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B16;
        goto B26;

    B40:
        return;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B26;

    B16:
        if (x0 == 0) goto B36;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B42;
        UnresolvedCall();

    B42:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B45;
        goto B26;

    B45:
        if ((w8 & (1UL << 0)) != 0) goto B46;
        UnresolvedCall();

    B46:

    B26:
        if (x20 == 0) goto B36;
        UnityEngine.Transform.set_forward(/* … */);
        UnityEngine.Transform.set_localScale(/* … */);
        if (w9 == 0) goto B50;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B33;

    B29:
        if (w8 != 0) goto B49;

    B30:
        UnresolvedCall();

    B49:
        // cmp w8, #0
        TailCall(UnityEngine.Transform.set_position);

    B50:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B29;

    B33:
        if (x8 == 0) goto B36;
        if (w8 != 0) goto B49;
        goto B30;

    B36:
        UnresolvedCall();
    }

    public void SetMaterial(Material material)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if (w8 == 0) goto B8;
        if (x0 == 0) goto B11;
        UnityEngine.Renderer.set_sharedMaterial(/* … */);
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.Renderer.set_enabled);

    B8:
        if (x0 == 0) goto B11;
        UnityEngine.Renderer.set_sharedMaterial(/* … */);
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.Renderer.set_enabled);

    B11:
        UnresolvedCall();
    }

    public void SetPropertyData(float width, float height, bool isAdjustShadow, Color color, bool isAdjustShadowAlpha)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.Single.Equals(/* … */);
        if (w0 == 0) goto B18;
        System.Single.Equals(/* … */);
        if (w0 == 0) goto B18;
        System.Single.Equals(/* … */);
        if (w0 == 0) goto B18;
        System.Single.Equals(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        if (w8 == 0) goto B20;

    B7:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;

    B8:
        // fcmp s9, s8
        if (ArmCondition.EQ) goto B10;

    B9:
        Core.CharacterDirectionalShadow.CalculateShadowAlpha(/* … */);

    B10:
        // fcmp s9, s8
        if (w8 == 0) goto B17;
        if (x0 == 0) goto B24;
        UnityEngine.Renderer.GetPropertyBlock(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x20 == 0) goto B24;
        UnityEngine.MaterialPropertyBlock.SetColor(/* … */);
        if (x0 == 0) goto B24;
        UnityEngine.Renderer.SetPropertyBlock(/* … */);

    B17:
        return;

    B18:

    B19:
        if (w8 != 0) goto B7;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B21:
        if (x0 == 0) goto B24;
        _ = UnityEngine.Transform.position;
        // fcmp s9, s8
        if (ArmCondition.NE) goto B9;
        goto B10;

    B24:
        UnresolvedCall();
    }

    public void SetTargetLight(Transform targetLightTransform)
    {
        TailCall(Unresolved);
    }

    public void SetToeInitHeight(float initHeight)
    {
        return;
    }

    protected override Material get_Material()
    {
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
        Core.CharacterDirectionalShadow.CreateMesh(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B12:
        UnresolvedCall();
        return Result();
    }

}
