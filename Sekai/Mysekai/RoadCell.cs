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
        if (x1 == 0) goto B26;

    B9:
        if (x24 != 0) goto B13;
        goto B25;

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x1 != 0) goto B9;

    B26:
        UnresolvedCall();
        CallConstructor<UnityEngine.MaterialPropertyBlock>(/* … */);
        UnresolvedCall();
        if (x24 == 0) goto B25;

    B13:
        UnityEngine.Renderer.GetPropertyBlock(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B19;
        if (x0 == 0) goto B27;

    B15:
        Mysekai.MysekaiMaterialExtension.SetLocalMapping(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B16:
        if (x1 == 0) goto B28;

    B17:
        if (x24 != 0) goto B23;
        goto B25;

    B19:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 != 0) goto B15;

    B27:
        UnresolvedCall();
        CallConstructor<UnityEngine.MaterialPropertyBlock>(/* … */);
        UnresolvedCall();
        Mysekai.MysekaiMaterialExtension.SetLocalMapping(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B21:
        UnresolvedCall();
        UnresolvedCall();
        if (x1 != 0) goto B17;

    B28:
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
        if (x1 == 0) goto B35;

    B8:
        if (x24 != 0) goto B12;
        goto B34;

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x1 != 0) goto B8;

    B35:
        UnresolvedCall();
        CallConstructor<UnityEngine.MaterialPropertyBlock>(/* … */);
        UnresolvedCall();
        if (x24 == 0) goto B34;

    B12:
        UnityEngine.Renderer.GetPropertyBlock(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B20;
        if (x24 == 0) goto B36;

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

    B36:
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
        if (x1 == 0) goto B37;

    B28:
        if (x24 != 0) goto B32;
        goto B34;

    B30:
        UnresolvedCall();
        UnresolvedCall();
        if (x1 != 0) goto B28;

    B37:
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
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        // cmp w20, #1
        if (ArmCondition.GT) goto B17;
        if (w20 == 0) goto B9;
        // cmp w20, #1
        if (ArmCondition.NE) goto B20;
        if (w8 != 0) goto B19;
        goto B12;

    B17:
        // cmp w20, #3
        if (ArmCondition.EQ) goto B11;
        // cmp w20, #2
        if (ArmCondition.NE) goto B20;
        if (w8 != 0) goto B19;
        goto B12;

    B9:
        if (w8 != 0) goto B19;
        goto B12;

    B11:
        if (w8 != 0) goto B19;

    B12:
        UnresolvedCall();

    B19:
        Mysekai.TextureTilingOffsetLibrary.Get(/* … */);

    B20:
        return Result();
    }

    public bool IsAlphaClipOn(int materialIndex)
    {
        // cmp w1, #3
        if (ArmCondition.HI) goto B8;
        return Result();

    B8:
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
        if ((w8 & (1UL << 0)) == 0) goto B116;
        if (w9 == 0) goto B117;

    B115:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B112;
        goto B118;

    B116:
        UnresolvedCall();
        UnresolvedCall();
        if (w9 != 0) goto B115;

    B117:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B118;

    B112:
        return;

    B118:

    B7:
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (x1 == 0) goto B119;

    B9:
        if (x27 != 0) goto B120;
        goto B113;

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x1 != 0) goto B9;

    B119:
        UnresolvedCall();
        CallConstructor<UnityEngine.MaterialPropertyBlock>(/* … */);
        UnresolvedCall();
        if (x27 == 0) goto B113;

    B120:
        UnityEngine.Renderer.GetPropertyBlock(/* … */);
        // cmp w21, #1
        if (ArmCondition.GT) goto B123;
        if (w21 == 0) goto B25;
        // cmp w21, #1
        if (ArmCondition.NE) goto B147;
        if ((w8 & (1UL << 0)) == 0) goto B35;
        if (x27 == 0) goto B125;

    B17:
        if (w8 == 0) goto B126;

    B18:
        if (x27 != 0) goto B127;
        goto B113;

    B123:
        // cmp w21, #3
        if (ArmCondition.EQ) goto B30;
        // cmp w21, #2
        if (ArmCondition.NE) goto B147;
        if ((w8 & (1UL << 0)) == 0) goto B139;
        if (x27 == 0) goto B140;

    B22:
        if (w8 == 0) goto B37;

    B23:
        if (x27 != 0) goto B38;
        goto B113;

    B25:
        if ((w8 & (1UL << 0)) == 0) goto B48;
        if (x27 == 0) goto B159;

    B27:
        if (w8 == 0) goto B50;

    B28:
        if (x27 != 0) goto B51;
        goto B113;

    B30:
        if ((w8 & (1UL << 0)) == 0) goto B164;
        if (x27 == 0) goto B165;

    B32:
        if (w8 == 0) goto B166;

    B33:
        if (x27 != 0) goto B167;
        goto B113;

    B35:
        UnresolvedCall();
        UnresolvedCall();
        if (x27 != 0) goto B17;

    B125:
        UnresolvedCall();
        CallConstructor<UnityEngine.MaterialPropertyBlock>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B126:
        UnresolvedCall();
        if (x27 == 0) goto B113;

    B127:
        UnityEngine.MaterialPropertyBlock.SetInt(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B129;
        UnresolvedCall();
        UnresolvedCall();

    B129:
        if (x0 != 0) goto B131;
        UnresolvedCall();
        CallConstructor<UnityEngine.MaterialPropertyBlock>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B113;

    B131:
        UnityEngine.MaterialPropertyBlock.SetInt(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B133;
        UnresolvedCall();
        UnresolvedCall();

    B133:
        if (x0 != 0) goto B135;
        UnresolvedCall();
        CallConstructor<UnityEngine.MaterialPropertyBlock>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B113;

    B135:
        UnityEngine.MaterialPropertyBlock.SetInt(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B137;

    B136:
        UnresolvedCall();
        UnresolvedCall();

    B137:
        if (x0 != 0) goto B63;
        UnresolvedCall();
        CallConstructor<UnityEngine.MaterialPropertyBlock>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B113;

    B63:
        goto B93;

    B139:
        UnresolvedCall();
        UnresolvedCall();
        if (x27 != 0) goto B22;

    B140:
        UnresolvedCall();
        CallConstructor<UnityEngine.MaterialPropertyBlock>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B23;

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
        if (x0 != 0) goto B143;
        UnresolvedCall();
        CallConstructor<UnityEngine.MaterialPropertyBlock>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B113;

    B143:
        UnityEngine.MaterialPropertyBlock.SetInt(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B145;

    B144:
        UnresolvedCall();
        UnresolvedCall();

    B145:
        if (x0 != 0) goto B92;
        UnresolvedCall();
        CallConstructor<UnityEngine.MaterialPropertyBlock>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B113;

    B92:

    B93:
        UnityEngine.MaterialPropertyBlock.SetInt(/* … */);

    B147:
        if ((w8 & (1UL << 0)) == 0) goto B99;
        if (x0 == 0) goto B151;

    B148:
        // cmp w21, #3
        if (ArmCondition.HI) goto B152;

    B149:
        Mysekai.MysekaiMaterialExtension.EnableAlphaClip(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B153;
        goto B154;

    B99:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 != 0) goto B148;

    B151:
        UnresolvedCall();
        CallConstructor<UnityEngine.MaterialPropertyBlock>(/* … */);
        UnresolvedCall();
        // cmp w21, #3
        if (ArmCondition.LS) goto B149;

    B152:
        Mysekai.MysekaiMaterialExtension.EnableAlphaClip(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B154;

    B153:
        UnresolvedCall();
        UnresolvedCall();

    B154:
        if (x1 == 0) goto B157;
        if (x27 != 0) goto B158;
        goto B113;

    B157:
        UnresolvedCall();
        CallConstructor<UnityEngine.MaterialPropertyBlock>(/* … */);
        UnresolvedCall();
        if (x27 == 0) goto B113;

    B158:
        UnityEngine.Renderer.SetPropertyBlock(/* … */);
        // cmp w21, #4
        if (ArmCondition.NE) goto B7;
        goto B112;

    B48:
        UnresolvedCall();
        UnresolvedCall();
        if (x27 != 0) goto B27;

    B159:
        UnresolvedCall();
        CallConstructor<UnityEngine.MaterialPropertyBlock>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B28;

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
        if (x0 != 0) goto B162;
        UnresolvedCall();
        CallConstructor<UnityEngine.MaterialPropertyBlock>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B113;

    B162:
        UnityEngine.MaterialPropertyBlock.SetInt(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B136;
        goto B137;

    B164:
        UnresolvedCall();
        UnresolvedCall();
        if (x27 != 0) goto B32;

    B165:
        UnresolvedCall();
        CallConstructor<UnityEngine.MaterialPropertyBlock>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B33;

    B166:
        UnresolvedCall();
        if (x27 == 0) goto B113;

    B167:
        UnityEngine.MaterialPropertyBlock.SetInt(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B169;
        UnresolvedCall();
        UnresolvedCall();

    B169:
        if (x0 != 0) goto B59;
        UnresolvedCall();
        CallConstructor<UnityEngine.MaterialPropertyBlock>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B113;

    B59:
        UnityEngine.MaterialPropertyBlock.SetInt(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B61;
        UnresolvedCall();
        UnresolvedCall();

    B61:
        if (x0 != 0) goto B75;
        UnresolvedCall();
        CallConstructor<UnityEngine.MaterialPropertyBlock>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B113;

    B75:
        UnityEngine.MaterialPropertyBlock.SetInt(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B144;
        goto B145;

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
        if (x0 == 0) goto B5;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 != 0) goto B2;

    B5:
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
