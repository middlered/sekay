// Sekai.Core.Graphics.Bloom
namespace Sekai.Core.Graphics;

class Bloom
{
    static Bloom()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public Bloom()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    private Mesh CreateSheetToTextureMesh()
    {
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UnityEngine.Mesh>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        goto B8;

    B7:

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        // cmp w25, w8
        if (ArmCondition.GE) goto B32;
        if (x0 == 0) goto B34;

    B13:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B34;
        // cmp x28, x8
        if (ArmCondition.GE) goto B23;
        if (x0 == 0) goto B34;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B34;
        // cmp x28, x9
        if (ArmCondition.HS) goto B35;
        UnresolvedCall();
        if (x0 == 0) goto B34;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B34;
        // cmp x28, x9
        if (ArmCondition.HS) goto B35;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 != 0) goto B13;
        goto B34;

    B23:
        if (x0 == 0) goto B34;

    B25:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B34;
        // cmp x26, x8
        if (ArmCondition.GE) goto B7;
        if (x0 == 0) goto B34;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B34;
        // cmp x26, x9
        if (ArmCondition.HS) goto B35;
        UnresolvedCall();
        if (x0 != 0) goto B25;
        goto B34;

    B32:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x19 == 0) goto B34;
        UnityEngine.Mesh.set_vertices(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnityEngine.Mesh.set_uv(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnityEngine.Mesh.set_uv2(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnityEngine.Mesh.set_triangles(/* … */);
        return Result();

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
    }

    private Mesh CreateTextureToSheetMesh()
    {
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UnityEngine.Mesh>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        goto B8;

    B7:

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        // cmp w25, w8
        if (ArmCondition.GE) goto B34;
        if (x0 == 0) goto B36;

    B13:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B36;
        // cmp x26, x8
        if (ArmCondition.GE) goto B23;
        if (x0 == 0) goto B36;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B36;
        // cmp x26, x9
        if (ArmCondition.HS) goto B37;
        UnresolvedCall();
        if (x0 == 0) goto B36;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B36;
        // cmp x26, x9
        if (ArmCondition.HS) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 != 0) goto B13;
        goto B36;

    B23:
        if (x0 == 0) goto B36;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B36;
        if (x0 == 0) goto B36;

    B27:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B36;
        // cmp x28, x8
        if (ArmCondition.GE) goto B7;
        if (x0 == 0) goto B36;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B36;
        // cmp x28, x9
        if (ArmCondition.HS) goto B37;
        UnresolvedCall();
        if (x0 != 0) goto B27;
        goto B36;

    B34:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x19 == 0) goto B36;
        UnityEngine.Mesh.set_vertices(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnityEngine.Mesh.set_uv(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnityEngine.Mesh.set_uv2(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnityEngine.Mesh.set_triangles(/* … */);
        return Result();

    B36:
        UnresolvedCall();

    B37:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) == 0) goto B15;
        if (w8 == 0) goto B16;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B17;

    B3:
        if (w8 == 0) goto B19;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B20;

    B5:
        if (w8 == 0) goto B23;

    B6:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B24;

    B7:
        if (w8 == 0) goto B27;

    B8:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B28;

    B9:
        if (w8 == 0) goto B31;

    B10:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B32;

    B11:
        if (w8 == 0) goto B35;

    B12:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B36;

    B13:
        if (w8 == 0) goto B37;
        TailCall(UnityEngine.Object.DestroyImmediate);

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B17:
        if (x0 == 0) goto B38;
        UnityEngine.RenderTexture.Release(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnityEngine.Object.DestroyImmediate(/* … */);
        if (w8 != 0) goto B6;

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B24:
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        UnityEngine.Object.DestroyImmediate(/* … */);
        if (w8 != 0) goto B8;

    B27:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B28:
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        UnityEngine.Object.DestroyImmediate(/* … */);
        if (w8 != 0) goto B10;

    B31:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B32:
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        UnityEngine.Object.DestroyImmediate(/* … */);
        if (w8 != 0) goto B12;

    B35:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B13;

    B36:
        return;

    B37:
        UnresolvedCall();
        TailCall(UnityEngine.Object.DestroyImmediate);

    B38:
        UnresolvedCall();
    }

    private void DrawBloomSheet(RenderTexture source, RenderTexture dest)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Graphics.SetRenderTarget(/* … */);
        UnityEngine.GL.LoadOrtho(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.Material.SetPass(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x21 == 0) goto B11;
        UnityEngine.Material.SetTexture(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnityEngine.Graphics.DrawMeshNow(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    private void DrawBloomTexture(RenderTexture source, RenderTexture dest)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Graphics.SetRenderTarget(/* … */);
        UnityEngine.GL.LoadOrtho(/* … */);
        if (w8 == 0) goto B8;
        // cmp w21, #1
        if (ArmCondition.LT) goto B13;
        // cmp w21, #1
        if (ArmCondition.NE) goto B14;
        goto B17;

    B8:
        if (w8 != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        // cmp w24, w8
        if (ArmCondition.GE) goto B19;
        UnresolvedCall();
        if (w8 != 0) goto B10;
        goto B9;

    B13:
        goto B19;

    B14:

    B15:
        UnresolvedCall();
        UnresolvedCall();
        // cmp w24, w23
        if (ArmCondition.NE) goto B15;
        // cmp w21, w23
        if (ArmCondition.EQ) goto B19;

    B17:

    B18:
        UnresolvedCall();
        // cmp w21, w23
        if (ArmCondition.NE) goto B18;

    B19:
        if (x0 == 0) goto B33;
        UnityEngine.Material.SetPass(/* … */);
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        if (x21 == 0) goto B33;
        UnityEngine.Material.SetTexture(/* … */);
        if (x0 == 0) goto B33;
        UnityEngine.Material.SetFloat(/* … */);
        if (x0 == 0) goto B33;
        UnityEngine.Material.SetFloat(/* … */);
        if (x0 == 0) goto B33;
        UnityEngine.Material.SetFloat(/* … */);
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        TailCall(UnityEngine.Graphics.DrawMeshNow);

    B33:
        UnresolvedCall();
    }

    public void Execute(RenderTexture source, RenderTexture target)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        CallIndirect(x9);
        if (x0 == 0) goto B10;
        CallIndirect(x9);
        UnityEngine.RenderTexture.GetTemporary(/* … */);
        Core.Graphics.Bloom.DrawBloomSheet(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x21 == 0) goto B10;
        UnityEngine.Material.SetTexture(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Graphics.Blit(/* … */);
        UnityEngine.RenderTexture.ReleaseTemporary(/* … */);
        TailCall(Sekai.Core.Graphics.Bloom.DrawBloomTexture);

    B10:
        UnresolvedCall();
    }

    public void Setup(int width, int height)
    {
        Core.Graphics.Bloom.Dispose(/* … */);
        Core.Graphics.Bloom.SetupMaterial(/* … */);
        Core.Graphics.Bloom.SetupTexture(/* … */);
        Core.Graphics.Bloom.CreateTextureToSheetMesh(/* … */);
        UnresolvedCall();
        Core.Graphics.Bloom.CreateSheetToTextureMesh(/* … */);
        TailCall(Unresolved);
    }

    private void SetupMaterial()
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B10;

    B3:
        if (w8 == 0) goto B11;

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B12;

    B5:
        if (w8 == 0) goto B13;

    B6:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B14;

    B7:
        UnityEngine.Shader.Find(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Material>(/* … */);
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B10:
        UnityEngine.Shader.Find(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Material>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B5;

    B12:
        UnityEngine.Shader.Find(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Material>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B7;

    B14:
        return;
    }

    private void SetupTexture(int width, int height)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B96;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B97;
        System.Array.Clear(/* … */);
        goto B97;

    B6:

    B97:
        if (w8 != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        // cmp w22, w8
        if (ArmCondition.GE) goto B13;
        UnresolvedCall();
        // fcmp s1, s2
        // fcmp s0, s2
        CallConstructor<Core.Graphics.Bloom.Size>(/* … */);
        if (x20 == 0) goto B96;
        UnresolvedCall();
        if (w8 != 0) goto B9;
        goto B8;

    B13:
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 != 0) goto B101;
        UnresolvedCall();

    B101:
        if (x8 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.RenderTexture>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B96;
        UnresolvedCall();
        if (w0 == 0) goto B22;
        // cmp w2, #1
        if (ArmCondition.LT) goto B23;
        System.Array.Clear(/* … */);
        goto B23;

    B22:

    B23:
        if (x0 == 0) goto B96;
        _ = UnityEngine.Texture.texelSize;
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        CallIndirect(x9);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        CallIndirect(x9);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        CallConstructor<Core.Graphics.Bloom.BloomTextureInfo>(/* … */);
        if (x0 == 0) goto B96;
        UnresolvedCall();
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        CallIndirect(x9);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        CallIndirect(x9);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        CallConstructor<Core.Graphics.Bloom.BloomTextureInfo>(/* … */);
        if (x0 == 0) goto B96;
        UnresolvedCall();
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        CallIndirect(x9);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        CallIndirect(x9);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        CallConstructor<Core.Graphics.Bloom.BloomTextureInfo>(/* … */);
        if (x0 == 0) goto B96;
        UnresolvedCall();
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        CallIndirect(x9);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        CallIndirect(x9);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        CallConstructor<Core.Graphics.Bloom.BloomTextureInfo>(/* … */);
        if (x0 == 0) goto B96;
        UnresolvedCall();
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        CallIndirect(x9);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        CallIndirect(x9);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        CallConstructor<Core.Graphics.Bloom.BloomTextureInfo>(/* … */);
        if (x0 == 0) goto B96;
        UnresolvedCall();
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        CallIndirect(x9);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        CallIndirect(x9);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        CallConstructor<Core.Graphics.Bloom.BloomTextureInfo>(/* … */);
        if (x0 == 0) goto B96;
        UnresolvedCall();
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        CallIndirect(x9);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        CallIndirect(x9);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        CallConstructor<Core.Graphics.Bloom.BloomTextureInfo>(/* … */);
        if (x0 == 0) goto B96;
        UnresolvedCall();
        return;

    B96:
        UnresolvedCall();
    }

}
