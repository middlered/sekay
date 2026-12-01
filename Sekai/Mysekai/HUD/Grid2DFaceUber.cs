// Sekai.Mysekai.HUD.Grid2DFaceUber
namespace Sekai.Mysekai.HUD;

class Grid2DFaceUber
{
    static Grid2DFaceUber()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        TailCall(Unresolved);
    }

    public Grid2DFaceUber()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void CreateTextureIfNeeded(Vector2Int textureSize)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B14;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B6:
        if (x0 == 0) goto B16;
        CallIndirect(x9);
        // cmp w0, w20
        if (ArmCondition.NE) goto B11;
        if (x0 == 0) goto B16;
        CallIndirect(x9);
        // cmp w0, w21
        if (ArmCondition.NE) goto B11;
        return;

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnityEngine.Object.Destroy(/* … */);

    B14:
        UnresolvedCall();
        CallConstructor<UnityEngine.Texture2D>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B16;
        TailCall(UnityEngine.Texture.set_wrapMode);

    B16:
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
        UnresolvedCall();
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B13;
        goto B16;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B16;

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnityEngine.Object.Destroy(/* … */);

    B16:
        TailCall(Unresolved);
    }

    private Vector3 GetGridNormal(GridType gridType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B1;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B1:
        // cmp w8, #5
        if (ArmCondition.HS) goto B4;
        return Result();

    B4:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B6:
        if (w8 == 0) goto B14;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B14:
        UnresolvedCall();
        goto B7;
    }

    private Mesh GetOrCreateMesh(Mesh mesh, GridType gridType, GridBound bound)
    {
        if ((w8 & (1UL << 0)) == 0) goto B13;
        if (w8 == 0) goto B14;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B64;

    B3:
        UnresolvedCall();
        CallConstructor<UnityEngine.Mesh>(/* … */);

    B64:
        Mysekai.ValueObjectConvertExtensions.GetLocation(/* … */);
        Mysekai.ValueObjectConvertExtensions.GetLocation(/* … */);
        Mysekai.HUD.Grid2DFaceUber.GetGridNormal(/* … */);
        Mysekai.ValueObjectConvertExtensions.ToGrid2D(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B65;
        UnresolvedCall();

    B65:
        // cmp w21, #2
        if (ArmCondition.LE) goto B74;
        // cmp w21, #3
        if (ArmCondition.EQ) goto B8;
        // cmp w21, #4
        if (ArmCondition.EQ) goto B26;
        // cmp w21, #5
        if (ArmCondition.NE) goto B62;
        if (x8 == 0) goto B61;
        if (w9 == 0) goto B60;
        // cmp w9, #1
        if (ArmCondition.EQ) goto B60;
        // cmp w9, #3
        if (ArmCondition.LS) goto B60;
        goto B41;

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;
        goto B64;

    B74:
        // cmp w21, #1
        if (ArmCondition.EQ) goto B82;
        // cmp w21, #2
        if (ArmCondition.NE) goto B62;
        if (x8 == 0) goto B61;
        if (w9 == 0) goto B60;
        // cmp w9, #1
        if (ArmCondition.EQ) goto B60;
        // cmp w9, #3
        if (ArmCondition.LS) goto B60;
        goto B31;

    B8:
        if (x8 == 0) goto B61;
        if (w9 == 0) goto B60;
        // cmp w9, #1
        if (ArmCondition.EQ) goto B60;
        // cmp w9, #3
        if (ArmCondition.LS) goto B60;
        goto B41;

    B26:
        if (x8 == 0) goto B61;
        if (w9 == 0) goto B60;
        // cmp w9, #1
        if (ArmCondition.EQ) goto B60;
        // cmp w9, #3
        if (ArmCondition.LS) goto B60;

    B31:
        if (x8 == 0) goto B61;
        if (w9 == 0) goto B60;
        // cmp w9, #2
        if (ArmCondition.LS) goto B60;
        goto B45;

    B82:
        if (x8 == 0) goto B61;
        if (w9 == 0) goto B60;
        // cmp w9, #1
        if (ArmCondition.EQ) goto B60;
        // cmp w9, #3
        if (ArmCondition.LS) goto B60;

    B41:
        if (x8 == 0) goto B61;
        if (w9 == 0) goto B60;
        // cmp w9, #2
        if (ArmCondition.LS) goto B60;

    B45:
        // cmp w9, #3
        if (ArmCondition.EQ) goto B60;
        if (x8 == 0) goto B61;
        if (w9 == 0) goto B60;
        // cmp w9, #1
        if (ArmCondition.EQ) goto B60;
        // cmp w9, #2
        if (ArmCondition.LS) goto B60;
        // cmp w9, #3
        if (ArmCondition.EQ) goto B60;
        // cmp w9, #4
        if (ArmCondition.LS) goto B60;
        // cmp w9, #5
        if (ArmCondition.EQ) goto B60;
        if (x8 == 0) goto B61;
        if (w9 == 0) goto B60;
        // cmp w9, #1
        if (ArmCondition.EQ) goto B60;
        // cmp w9, #2
        if (ArmCondition.LS) goto B60;
        // cmp w9, #3
        if (ArmCondition.EQ) goto B60;
        if (x19 == 0) goto B61;
        UnityEngine.Mesh.set_triangles(/* … */);
        UnityEngine.Mesh.set_vertices(/* … */);
        UnityEngine.Mesh.set_uv(/* … */);
        UnityEngine.Mesh.set_normals(/* … */);
        UnityEngine.Mesh.set_triangles(/* … */);
        return Result();

    B60:
        UnresolvedCall();

    B61:
        UnresolvedCall();

    B62:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        TailCall(Sekai.Mysekai.HUD.Grid2DFaceUber.Dispose);
    }

    private static Color32 PackGridFillState(GridFillState state)
    {
        // Generated implementations: 1, 128 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;

    B3:
        UnresolvedCall();

    B4:
        if (x8 == 0) goto B19;
        // cmp w21, w9
        if (ArmCondition.GE) goto B12;
        if (w9 != 0) goto B8;
        UnresolvedCall();
        if (x8 == 0) goto B19;

    B8:
        // cmp w21, w9
        if (ArmCondition.HS) goto B20;
        // tst w9, w19
        if (ArmCondition.NE) goto B13;
        if (w8 != 0) goto B4;
        goto B3;

    B12:
        return Result();

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();
        if (x8 == 0) goto B19;

    B15:
        // cmp w21, w9
        if (ArmCondition.HS) goto B20;
        if (w8 == 0) goto B23;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B23;
        // cmp w14, #0
        // cmp w8, #0x40
        // cmp w8, #0x20
        // cmp w8, #0x10
        // cmp w8, #8
        // cmp w8, #4

    B23:
        // tst w8, #1
        return Result();

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
    }

    private void RefreshGridColor(MaterialPropertyBlock matProps)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;

    B7:
        return;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B9:
        if (x8 == 0) goto B31;
        if (w8 == 0) goto B33;
        if ((w22 & (1UL << 0)) == 0) goto B16;

    B12:
        if (x20 == 0) goto B31;
        if (x8 != 0) goto B18;
        goto B31;

    B33:
        UnresolvedCall();
        if ((w22 & (1UL << 0)) != 0) goto B12;

    B16:
        if (x20 == 0) goto B31;
        if (x8 == 0) goto B31;

    B18:
        if (x19 == 0) goto B31;
        UnityEngine.MaterialPropertyBlock.SetColor(/* … */);
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        if (x8 == 0) goto B31;
        UnityEngine.MaterialPropertyBlock.SetColor(/* … */);
        if (x8 == 0) goto B31;
        UnityEngine.MaterialPropertyBlock.SetColor(/* … */);
        if (x8 == 0) goto B31;
        UnityEngine.MaterialPropertyBlock.SetColor(/* … */);
        if (x8 == 0) goto B31;
        UnityEngine.MaterialPropertyBlock.SetColor(/* … */);
        if (x8 == 0) goto B31;
        UnityEngine.MaterialPropertyBlock.SetColor(/* … */);
        if (x8 == 0) goto B31;
        UnityEngine.MaterialPropertyBlock.SetColor(/* … */);
        if (x8 == 0) goto B31;
        UnityEngine.MaterialPropertyBlock.SetColor(/* … */);
        if (x8 == 0) goto B31;
        UnityEngine.MaterialPropertyBlock.SetColor(/* … */);
        if (x8 == 0) goto B31;
        TailCall(UnityEngine.MaterialPropertyBlock.SetColor);

    B31:
        UnresolvedCall();
    }

    private void RefreshMaterial()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        UnityEngine.Renderer.GetPropertyBlock(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x20 == 0) goto B12;
        UnityEngine.MaterialPropertyBlock.SetTexture(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x20 == 0) goto B13;
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        Mysekai.HUD.Grid2DFaceUber.RefreshGridColor(/* … */);
        if (x0 == 0) goto B14;
        UnityEngine.Renderer.SetPropertyBlock(/* … */);
        return;

    B11:
        UnresolvedCall();
        goto B27;

    B12:
        UnresolvedCall();
        goto B27;

    B13:
        UnresolvedCall();
        goto B27;

    B14:
        UnresolvedCall();
        goto B27;
        goto B21;
        goto B21;
        goto B21;
        goto B21;
        goto B21;
        goto B21;

    B21:
        // cmp w1, #1
        if (ArmCondition.NE) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        CP.LogUtility.LogError(/* … */);
        TailCall(CP.LogUtility.LogException);

    B26:
        UnresolvedCall();
        UnresolvedCall();

    B27:
        UnresolvedCall();

    B28:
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

    public void Setup(Grid2DModel gridModel, GridType gridType, Material uberMaterial)
    {
        UnresolvedCall();
        if (x22 == 0) goto B3;
        if (x8 == 0) goto B3;
        Mysekai.HUD.Grid2DFaceUber.SetupRenderer(/* … */);
        return;

    B3:
        UnresolvedCall();
    }

    public void Setup(GridBound bound, Grid2DTileTable tileTable, GridType gridType, Material uberMaterial)
    {
        Mysekai.HUD.Grid2DFaceUber.SetupRenderer(/* … */);
        return;
    }

    private void SetupRenderer(GridBound roomBound, Grid2DTileTable tileTable, GridType gridType, Material uberMaterial)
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

    B2:
        if (x8 != 0) goto B4;
        UnresolvedCall();
        CallConstructor<UnityEngine.MaterialPropertyBlock>(/* … */);
        UnresolvedCall();

    B4:
        Mysekai.ValueObjectConvertExtensions.ToGrid2D(/* … */);
        Mysekai.HUD.Grid2DTileCount.ToVector(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B16;
        if (x8 == 0) goto B74;
        if ((w8 & (1UL << 0)) == 0) goto B75;

    B9:
        if (w8 == 0) goto B76;

    B72:
        if ((w8 & (1UL << 0)) != 0) goto B77;

    B73:
        UnresolvedCall();
        goto B12;

    B74:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B75:
        UnresolvedCall();
        if (w8 != 0) goto B72;

    B76:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B73;

    B77:

    B12:
        if (w8 != 0) goto B78;
        UnresolvedCall();

    B78:
        CP.LogUtility.LogError(/* … */);
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B80;
        UnresolvedCall();

    B80:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B53;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();

    B16:
        if (w8 == 0) goto B26;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B27;
        goto B36;

    B26:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B36;

    B27:
        if (x8 == 0) goto B39;
        if ((w8 & (1UL << 0)) == 0) goto B40;

    B29:
        if (w8 == 0) goto B41;

    B30:
        if ((w8 & (1UL << 0)) != 0) goto B32;

    B31:
        UnresolvedCall();

    B32:
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        CP.LogUtility.LogError(/* … */);
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B43;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B44;

    B36:
        if (w8 == 0) goto B46;

    B37:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B47;
        goto B49;

    B39:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B29;

    B40:
        UnresolvedCall();
        if (w8 != 0) goto B30;

    B41:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B31;
        goto B32;

    B43:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B36;

    B44:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B53;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B37;

    B46:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B49;

    B47:
        if (x0 == 0) goto B53;
        UnityEngine.Renderer.set_sharedMaterial(/* … */);

    B49:
        Mysekai.HUD.Grid2DFaceUber.CreateTextureIfNeeded(/* … */);
        Mysekai.HUD.Grid2DFaceUber.UpdateTextureColor(/* … */);

    B50:
        Mysekai.HUD.Grid2DFaceUber.GetOrCreateMesh(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B54;
        UnityEngine.MeshFilter.set_sharedMesh(/* … */);

    B52:
        Mysekai.HUD.Grid2DFaceUber.RefreshMaterial(/* … */);
        return;

    B53:
        UnresolvedCall();

    B54:
        UnresolvedCall();
        goto B70;
        goto B56;

    B56:
        // cmp w1, #1
        if (ArmCondition.NE) goto B71;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B61;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B60;
        UnresolvedCall();

    B60:
        CP.LogUtility.LogError(/* … */);
        CP.LogUtility.LogException(/* … */);
        goto B50;

    B61:
        UnresolvedCall();
        UnresolvedCall();
        goto B70;
        UnresolvedCall();
        goto B71;
        goto B64;

    B64:
        // cmp w1, #1
        if (ArmCondition.NE) goto B71;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B69;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B68;
        UnresolvedCall();

    B68:
        CP.LogUtility.LogError(/* … */);
        CP.LogUtility.LogException(/* … */);
        goto B52;

    B69:
        UnresolvedCall();
        UnresolvedCall();

    B70:
        UnresolvedCall();

    B71:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void UpdateTextureColor(Grid2DTileTable tileTable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        UnityEngine.Texture2D.GetPixelData<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x20 == 0) goto B6;
        Unity.Jobs.IJobParallelForExtensions.Schedule<__Il2CppFullySharedGenericStructType>(/* … */);
        Unity.Jobs.JobHandle.Complete(/* … */);
        if (x0 == 0) goto B6;
        UnityEngine.Texture2D.Apply(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

}
