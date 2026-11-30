// Sekai.Mysekai.RoadCell
namespace Sekai.Mysekai;

class RoadCell
{
    public RoadCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void AttachComponents()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;
    }

    public void ChangeUseLocalPosition(bool use)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B24;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;

    B6:

    B7:
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (x1 == 0) goto B12;

    B9:
        if (x24 != 0) goto B13;
        goto B25;

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x1 != 0) goto B9;

    B12:
        UnresolvedCall();
        CallConstructor<UnityEngine.MaterialPropertyBlock>(/* … */);
        UnresolvedCall();
        if (x24 == 0) goto B25;

    B13:
        UnityEngine.Renderer.GetPropertyBlock(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B19;
        if (x0 == 0) goto B20;

    B15:
        Mysekai.MysekaiMaterialExtension.SetLocalMapping(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B16:
        if (x1 == 0) goto B22;

    B17:
        if (x24 != 0) goto B23;
        goto B25;

    B19:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 != 0) goto B15;

    B20:
        UnresolvedCall();
        CallConstructor<UnityEngine.MaterialPropertyBlock>(/* … */);
        UnresolvedCall();
        Mysekai.MysekaiMaterialExtension.SetLocalMapping(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B21:
        UnresolvedCall();
        UnresolvedCall();
        if (x1 != 0) goto B17;

    B22:
        UnresolvedCall();
        CallConstructor<UnityEngine.MaterialPropertyBlock>(/* … */);
        UnresolvedCall();
        if (x24 == 0) goto B25;

    B23:
        UnityEngine.Renderer.SetPropertyBlock(/* … */);
        // cmp w21, #4
        if (ArmCondition.NE) goto B7;

    B24:
        return;

    B25:
        UnresolvedCall();
    }

    private void CreateMaterialCache(bool preview)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        // cmp w0, #0
        // ccmp w20, #0, #4, eq
        if (ArmCondition.EQ) goto B33;

    B6:
        if ((w8 & (1UL << 0)) == 0) goto B10;
        if (x1 == 0) goto B11;

    B8:
        if (x24 != 0) goto B12;
        goto B34;

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x1 != 0) goto B8;

    B11:
        UnresolvedCall();
        CallConstructor<UnityEngine.MaterialPropertyBlock>(/* … */);
        UnresolvedCall();
        if (x24 == 0) goto B34;

    B12:
        UnityEngine.Renderer.GetPropertyBlock(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B20;
        if (x24 == 0) goto B21;

    B14:
        if (w8 == 0) goto B22;

    B15:
        if (w8 == 0) goto B23;

    B16:
        if ((w8 & (1UL << 0)) == 0) goto B24;

    B17:
        if (w8 == 0) goto B25;

    B18:
        if (x24 != 0) goto B26;
        goto B34;

    B20:
        UnresolvedCall();
        UnresolvedCall();
        if (x24 != 0) goto B14;

    B21:
        UnresolvedCall();
        CallConstructor<UnityEngine.MaterialPropertyBlock>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B24:
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B25:
        UnresolvedCall();
        if (x24 == 0) goto B34;

    B26:
        UnityEngine.MaterialPropertyBlock.SetVector(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B30;
        if (x1 == 0) goto B31;

    B28:
        if (x24 != 0) goto B32;
        goto B34;

    B30:
        UnresolvedCall();
        UnresolvedCall();
        if (x1 != 0) goto B28;

    B31:
        UnresolvedCall();
        CallConstructor<UnityEngine.MaterialPropertyBlock>(/* … */);
        UnresolvedCall();
        if (x24 == 0) goto B34;

    B32:
        UnityEngine.Renderer.SetPropertyBlock(/* … */);
        // cmp w20, #4
        if (ArmCondition.NE) goto B6;

    B33:
        return;

    B34:
        UnresolvedCall();
    }

    public Vector4 GetAlphaTilingOffset(int materialIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w20, #3
        if (ArmCondition.HI) goto B6;
        TailJumpIndirect(x10);
        if (w8 != 0) goto B13;
        goto B12;

    B6:
        return Result();
        if (w8 != 0) goto B13;
        goto B12;
        if (w8 != 0) goto B13;
        goto B12;
        if (w8 != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        // cmp w19, #0
        // cmp w20, #0
        Mysekai.TextureTilingOffsetLibrary.Get(/* … */);
        return Result();
    }

    public bool IsAlphaClipOn(int materialIndex)
    {
        // cmp w1, #3
        if (ArmCondition.HI) goto B3;
        TailJumpIndirect(x10);
        // tst w8, w10
        return Result();

    B3:
        return Result();
        // tst w8, w10
        return Result();
        // tst w8, w10
        return Result();
        // tst w8, w10
        return Result();
    }

    public void SetupRenderer(bool preview)
    {
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if (w8 == 0) goto B10;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B11;

    B3:
        Mysekai.RoadCell.CreateMaterialCache(/* … */);
        if (w20 == 0) goto B5;

    B4:
        Mysekai.RoadCell.ChangeUseLocalPosition(/* … */);

    B5:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;

    B7:
        if ((w20 & (1UL << 0)) == 0) goto B16;

    B8:
        return;

    B9:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B11:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        Mysekai.RoadCell.CreateMaterialCache(/* … */);
        if (w20 != 0) goto B4;
        goto B5;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B14:
        if (x22 == 0) goto B29;
        _ = UnityEngine.MeshFilter.sharedMesh;
        UnresolvedCall();
        if ((w20 & (1UL << 0)) != 0) goto B8;

    B16:
        if (w8 == 0) goto B21;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B22;

    B18:
        if (w8 == 0) goto B25;

    B19:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;
        goto B26;

    B21:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B18;

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnityEngine.Object.Destroy(/* … */);
        if (w8 != 0) goto B19;

    B25:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B26:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        UnityEngine.Object.Destroy(/* … */);
        return;

    B29:
        UnresolvedCall();
    }

    private void UpdateRoadConnection(RoadCell.NeighbourData neighbourData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B112;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B112;

    B6:

    B7:
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (x1 == 0) goto B12;

    B9:
        if (x27 != 0) goto B13;
        goto B113;

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x1 != 0) goto B9;

    B12:
        UnresolvedCall();
        CallConstructor<UnityEngine.MaterialPropertyBlock>(/* … */);
        UnresolvedCall();
        if (x27 == 0) goto B113;

    B13:
        UnityEngine.Renderer.GetPropertyBlock(/* … */);
        // cmp w20, #3
        if (ArmCondition.HI) goto B94;
        TailJumpIndirect(x8);
        if ((w8 & (1UL << 0)) == 0) goto B35;
        if (x27 == 0) goto B36;

    B17:
        if (w8 == 0) goto B37;

    B18:
        if (x27 != 0) goto B38;
        goto B113;
        if ((w8 & (1UL << 0)) == 0) goto B48;
        if (x27 == 0) goto B49;

    B22:
        if (w8 == 0) goto B50;

    B23:
        if (x27 != 0) goto B51;
        goto B113;
        if ((w8 & (1UL << 0)) == 0) goto B64;
        if (x27 == 0) goto B65;

    B27:
        if (w8 == 0) goto B66;

    B28:
        if (x27 != 0) goto B67;
        goto B113;
        if ((w8 & (1UL << 0)) == 0) goto B77;
        if (x27 == 0) goto B78;

    B32:
        if (w8 == 0) goto B79;

    B33:
        if (x27 != 0) goto B80;
        goto B113;

    B35:
        UnresolvedCall();
        UnresolvedCall();
        if (x27 != 0) goto B17;

    B36:
        UnresolvedCall();
        CallConstructor<UnityEngine.MaterialPropertyBlock>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B37:
        UnresolvedCall();
        if (x27 == 0) goto B113;

    B38:
        UnityEngine.MaterialPropertyBlock.SetInt(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();
        UnresolvedCall();

    B40:
        if (x0 != 0) goto B42;
        UnresolvedCall();
        CallConstructor<UnityEngine.MaterialPropertyBlock>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B113;

    B42:
        UnityEngine.MaterialPropertyBlock.SetInt(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();
        UnresolvedCall();

    B44:
        if (x0 != 0) goto B46;
        UnresolvedCall();
        CallConstructor<UnityEngine.MaterialPropertyBlock>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B113;

    B46:
        UnityEngine.MaterialPropertyBlock.SetInt(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B60;
        goto B61;

    B48:
        UnresolvedCall();
        UnresolvedCall();
        if (x27 != 0) goto B22;

    B49:
        UnresolvedCall();
        CallConstructor<UnityEngine.MaterialPropertyBlock>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B23;

    B50:
        UnresolvedCall();
        if (x27 == 0) goto B113;

    B51:
        UnityEngine.MaterialPropertyBlock.SetInt(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B53;
        UnresolvedCall();
        UnresolvedCall();

    B53:
        if (x0 != 0) goto B55;
        UnresolvedCall();
        CallConstructor<UnityEngine.MaterialPropertyBlock>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B113;

    B55:
        UnityEngine.MaterialPropertyBlock.SetInt(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B57;
        UnresolvedCall();
        UnresolvedCall();

    B57:
        if (x0 != 0) goto B59;
        UnresolvedCall();
        CallConstructor<UnityEngine.MaterialPropertyBlock>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B113;

    B59:
        UnityEngine.MaterialPropertyBlock.SetInt(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B61;

    B60:
        UnresolvedCall();
        UnresolvedCall();

    B61:
        if (x0 != 0) goto B63;
        UnresolvedCall();
        CallConstructor<UnityEngine.MaterialPropertyBlock>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B113;

    B63:
        goto B93;

    B64:
        UnresolvedCall();
        UnresolvedCall();
        if (x27 != 0) goto B27;

    B65:
        UnresolvedCall();
        CallConstructor<UnityEngine.MaterialPropertyBlock>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B28;

    B66:
        UnresolvedCall();
        if (x27 == 0) goto B113;

    B67:
        UnityEngine.MaterialPropertyBlock.SetInt(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B69;
        UnresolvedCall();
        UnresolvedCall();

    B69:
        if (x0 != 0) goto B71;
        UnresolvedCall();
        CallConstructor<UnityEngine.MaterialPropertyBlock>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B113;

    B71:
        UnityEngine.MaterialPropertyBlock.SetInt(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B73;
        UnresolvedCall();
        UnresolvedCall();

    B73:
        if (x0 != 0) goto B75;
        UnresolvedCall();
        CallConstructor<UnityEngine.MaterialPropertyBlock>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B113;

    B75:
        UnityEngine.MaterialPropertyBlock.SetInt(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B89;
        goto B90;

    B77:
        UnresolvedCall();
        UnresolvedCall();
        if (x27 != 0) goto B32;

    B78:
        UnresolvedCall();
        CallConstructor<UnityEngine.MaterialPropertyBlock>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B33;

    B79:
        UnresolvedCall();
        if (x27 == 0) goto B113;

    B80:
        UnityEngine.MaterialPropertyBlock.SetInt(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B82;
        UnresolvedCall();
        UnresolvedCall();

    B82:
        if (x0 != 0) goto B84;
        UnresolvedCall();
        CallConstructor<UnityEngine.MaterialPropertyBlock>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B113;

    B84:
        UnityEngine.MaterialPropertyBlock.SetInt(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B86;
        UnresolvedCall();
        UnresolvedCall();

    B86:
        if (x0 != 0) goto B88;
        UnresolvedCall();
        CallConstructor<UnityEngine.MaterialPropertyBlock>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B113;

    B88:
        UnityEngine.MaterialPropertyBlock.SetInt(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B90;

    B89:
        UnresolvedCall();
        UnresolvedCall();

    B90:
        if (x0 != 0) goto B92;
        UnresolvedCall();
        CallConstructor<UnityEngine.MaterialPropertyBlock>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B113;

    B92:

    B93:
        UnityEngine.MaterialPropertyBlock.SetInt(/* … */);

    B94:
        if ((w8 & (1UL << 0)) == 0) goto B99;
        if (x0 == 0) goto B100;

    B96:
        // cmp w20, #3
        if (ArmCondition.HI) goto B101;

    B97:
        TailJumpIndirect(x11);
        goto B105;

    B99:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 != 0) goto B96;

    B100:
        UnresolvedCall();
        CallConstructor<UnityEngine.MaterialPropertyBlock>(/* … */);
        UnresolvedCall();
        // cmp w20, #3
        if (ArmCondition.LS) goto B97;

    B101:
        Mysekai.MysekaiMaterialExtension.EnableAlphaClip(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B106;
        goto B107;
        goto B105;

    B105:
        // tst w8, w10
        Mysekai.MysekaiMaterialExtension.EnableAlphaClip(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B107;

    B106:
        UnresolvedCall();
        UnresolvedCall();

    B107:
        if (x1 == 0) goto B110;
        if (x27 != 0) goto B111;
        goto B113;

    B110:
        UnresolvedCall();
        CallConstructor<UnityEngine.MaterialPropertyBlock>(/* … */);
        UnresolvedCall();
        if (x27 == 0) goto B113;

    B111:
        UnityEngine.Renderer.SetPropertyBlock(/* … */);
        // cmp w20, #4
        if (ArmCondition.NE) goto B7;

    B112:
        return;

    B113:
        UnresolvedCall();
    }

    public void UpdateView(RoadCell.NeighbourData neighbourData)
    {
        TailCall(Sekai.Mysekai.RoadCell.UpdateRoadConnection);
    }

    public void UpdateView(TileNeighbourData data)
    {
        CallConstructor<Mysekai.RoadCell.NeighbourData>(/* … */);
        TailCall(Sekai.Mysekai.RoadCell.UpdateRoadConnection);
    }

    public bool get_IsConnectXMinus()
    {
        return Result();
    }

    public bool get_IsConnectXPlus()
    {
        return Result();
    }

    public bool get_IsConnectYMinus()
    {
        return Result();
    }

    public bool get_IsConnectYPlus()
    {
        return Result();
    }

    public static MaterialPropertyBlock get_MaterialPropertyBlock()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (x0 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 != 0) goto B2;

    B4:
        UnresolvedCall();
        CallConstructor<UnityEngine.MaterialPropertyBlock>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public Mesh get_Mesh()
    {
        return Result();
    }

    private void set_Mesh(Mesh value)
    {
        TailCall(Unresolved);
    }

}
