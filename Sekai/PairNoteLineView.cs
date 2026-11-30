// Sekai.PairNoteLineView
namespace Sekai;

class PairNoteLineView
{
    static PairNoteLineView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public PairNoteLineView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Add(INote note)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B65;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B10;

    B8:
        return;

    B9:
        CallIndirect(x8);
        if (x0 == 0) goto B8;

    B10:
        if (x9 == 0) goto B14;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B12;

    B14:
        UnresolvedCall();
        goto B16;

    B15:

    B16:
        CallIndirect(x8);
        if (x9 == 0) goto B20;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B18;

    B20:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B23;
        goto B65;

    B22:
        CallIndirect(x8);
        if (x0 == 0) goto B65;

    B23:
        if (x9 == 0) goto B27;

    B25:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B29;
        if (ArmCondition.NE) goto B25;

    B27:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w21, w0
        if (ArmCondition.GE) goto B8;
        goto B30;

    B29:
        CallIndirect(x8);
        // cmp w21, w0
        if (ArmCondition.GE) goto B8;

    B30:
        if (x9 == 0) goto B34;

    B32:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B36;
        if (ArmCondition.NE) goto B32;

    B34:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #0xd
        if (ArmCondition.EQ) goto B8;
        goto B37;

    B36:
        CallIndirect(x8);
        // cmp w0, #0xd
        if (ArmCondition.EQ) goto B8;

    B37:
        if (x9 == 0) goto B41;

    B39:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B43;
        if (ArmCondition.NE) goto B39;

    B41:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B44;
        goto B65;

    B43:
        CallIndirect(x8);
        if (x0 == 0) goto B65;

    B44:
        if (x9 == 0) goto B48;

    B46:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B50;
        if (ArmCondition.NE) goto B46;

    B48:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #0xd
        if (ArmCondition.EQ) goto B8;
        goto B51;

    B50:
        CallIndirect(x8);
        // cmp w0, #0xd
        if (ArmCondition.EQ) goto B8;

    B51:
        if (x9 == 0) goto B55;

    B53:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B57;
        if (ArmCondition.NE) goto B53;

    B55:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #2
        if (ArmCondition.EQ) goto B8;
        goto B58;

    B57:
        CallIndirect(x8);
        // cmp w0, #2
        if (ArmCondition.EQ) goto B8;

    B58:
        UnresolvedCall();
        if (x0 == 0) goto B65;
        UnresolvedCall();
        // cmp w0, #2
        if (ArmCondition.EQ) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B65;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B65;
        UnresolvedCall();
        System.Single.Equals(/* … */);
        if (w0 == 0) goto B8;
        if (x0 == 0) goto B65;
        UnresolvedCall();
        return;

    B65:
        UnresolvedCall();
    }

    public void Clear()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B13;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        if (x20 == 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;
        UnresolvedCall();

    B10:
        if (x0 == 0) goto B13;
        UnityEngine.Mesh.set_vertices(/* … */);
        if (x0 == 0) goto B13;
        TailCall(UnityEngine.MeshFilter.set_mesh);

    B13:
        UnresolvedCall();
    }

    private void ClearVertex()
    {
        if (x8 == 0) goto B4;
        // cmp w9, #1
        if (ArmCondition.LT) goto B3;
        TailCall(Unresolved);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public void Execute()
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
        if (x0 == 0) goto B140;
        goto B7;

    B4:
        if (x0 == 0) goto B140;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);

    B6:
        if (x0 == 0) goto B140;

    B7:
        // cmp w20, w8
        if (ArmCondition.GE) goto B33;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B140;
        if (x9 == 0) goto B13;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B11;

    B13:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #1
        if (ArmCondition.GT) goto B4;
        goto B16;

    B15:
        CallIndirect(x8);
        // cmp w0, #1
        if (ArmCondition.GT) goto B4;

    B16:
        if (x0 == 0) goto B140;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B140;
        if (x9 == 0) goto B22;

    B20:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B20;

    B22:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B25;
        goto B140;

    B24:
        CallIndirect(x8);
        if (x0 == 0) goto B140;

    B25:
        if (x9 == 0) goto B29;

    B27:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B27;

    B29:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #2
        if (ArmCondition.GE) goto B4;
        goto B6;

    B31:
        CallIndirect(x8);
        // cmp w0, #2
        if (ArmCondition.GE) goto B4;
        goto B6;

    B33:
        goto B36;

    B34:

    B35:

    B36:
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        // cmp x20, x8
        if (ArmCondition.GE) goto B137;
        if (x0 == 0) goto B140;
        // cmp x20, x8
        if (ArmCondition.GE) goto B56;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B140;
        if (x9 == 0) goto B46;

    B44:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B55;
        if (ArmCondition.NE) goto B44;

    B46:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #1
        if (ArmCondition.NE) goto B56;

    B47:
        if (x0 == 0) goto B140;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B140;
        if (x9 == 0) goto B53;

    B51:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B62;
        if (ArmCondition.NE) goto B51;

    B53:
        UnresolvedCall();
        CallIndirect(x8);
        // fcmp s0, #0.0
        if (ArmCondition.LS) goto B35;
        goto B63;

    B55:
        CallIndirect(x8);
        // cmp w0, #1
        if (ArmCondition.EQ) goto B47;

    B56:
        if (x8 == 0) goto B140;
        // cmp w28, w9
        if (ArmCondition.HS) goto B136;
        // cmp w11, w9
        if (ArmCondition.HS) goto B136;
        // cmp w11, w9
        if (ArmCondition.HS) goto B136;
        // cmp w10, w9
        if (ArmCondition.HS) goto B136;
        goto B35;

    B62:
        CallIndirect(x8);
        // fcmp s0, #0.0
        if (ArmCondition.LS) goto B35;

    B63:
        if (w8 == 0) goto B66;
        if (x9 != 0) goto B67;
        goto B70;

    B66:
        UnresolvedCall();
        if (x9 == 0) goto B70;

    B67:

    B68:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B72;
        if (ArmCondition.NE) goto B68;

    B70:
        UnresolvedCall();
        CallIndirect(x8);
        if (x22 != 0) goto B73;
        goto B140;

    B72:
        CallIndirect(x8);
        if (x22 == 0) goto B140;

    B73:
        // cmp w0, w8
        if (ArmCondition.HS) goto B136;
        if (x9 == 0) goto B78;

    B76:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B80;
        if (ArmCondition.NE) goto B76;

    B78:
        UnresolvedCall();
        CallIndirect(x8);
        if (x22 != 0) goto B81;
        goto B140;

    B80:
        CallIndirect(x8);
        if (x22 == 0) goto B140;

    B81:
        // cmp w0, w8
        if (ArmCondition.HS) goto B136;
        if (x9 == 0) goto B86;

    B84:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B88;
        if (ArmCondition.NE) goto B84;

    B86:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B89;
        goto B140;

    B88:
        CallIndirect(x8);
        if (x0 == 0) goto B140;

    B89:
        if (x9 == 0) goto B93;

    B91:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B95;
        if (ArmCondition.NE) goto B91;

    B93:
        UnresolvedCall();
        CallIndirect(x8);
        if (x26 != 0) goto B96;
        goto B140;

    B95:
        CallIndirect(x8);
        if (x26 == 0) goto B140;

    B96:
        // cmp w0, w8
        if (ArmCondition.HS) goto B136;
        if (x9 == 0) goto B101;

    B99:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B103;
        if (ArmCondition.NE) goto B99;

    B101:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B104;
        goto B140;

    B103:
        CallIndirect(x8);
        if (x0 == 0) goto B140;

    B104:
        if (x9 == 0) goto B108;

    B106:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B110;
        if (ArmCondition.NE) goto B106;

    B108:
        UnresolvedCall();
        CallIndirect(x8);
        if (x26 != 0) goto B111;
        goto B140;

    B110:
        CallIndirect(x8);
        if (x26 == 0) goto B140;

    B111:
        // cmp w0, w8
        if (ArmCondition.HS) goto B136;
        if (x9 == 0) goto B116;

    B114:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B117;
        if (ArmCondition.NE) goto B114;

    B116:
        UnresolvedCall();
        goto B118;

    B117:

    B118:
        CallIndirect(x8);
        Live.LiveConfig.GetNoteViewProgress(/* … */);
        if (x9 == 0) goto B122;

    B120:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B126;
        if (ArmCondition.NE) goto B120;

    B122:
        UnresolvedCall();
        CallIndirect(x8);
        // fcmp s0, #0.0
        if (ArmCondition.GE) goto B127;

    B123:
        if (w8 == 0) goto B131;

    B124:
        if (x9 != 0) goto B132;
        goto B140;

    B126:
        CallIndirect(x8);
        // fcmp s0, #0.0
        if (ArmCondition.LT) goto B123;

    B127:
        // cmp w11, w10
        if (ArmCondition.HS) goto B129;
        goto B130;

    B129:
        // cmp x9, x8

    B130:
        // cmp x8, #0
        if (w8 != 0) goto B124;

    B131:
        UnresolvedCall();
        if (x9 == 0) goto B140;

    B132:
        // cmp w28, w8
        if (ArmCondition.HS) goto B136;
        // cmp w11, w8
        if (ArmCondition.HS) goto B136;
        // cmp w11, w8
        if (ArmCondition.HS) goto B136;
        // cmp w10, w8
        if (ArmCondition.LO) goto B34;

    B136:
        UnresolvedCall();

    B137:
        if (x0 == 0) goto B140;
        UnityEngine.Mesh.set_vertices(/* … */);
        if (x0 == 0) goto B140;
        UnityEngine.MeshFilter.set_mesh(/* … */);
        return;

    B140:
        UnresolvedCall();
    }

    public void Setup()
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
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B37;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B37;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        UnityEngine.Resources.Load<object>(/* … */);
        if (x22 == 0) goto B37;
        UnityEngine.Renderer.set_material(/* … */);
        if (x0 == 0) goto B37;
        _ = UnityEngine.Renderer.material;
        UnresolvedCall();
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x21 == 0) goto B37;
        UnityEngine.Material.SetTexture(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Mesh>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        // cmp x26, x8
        if (ArmCondition.GE) goto B30;
        if (x11 == 0) goto B37;
        // cmp w25, w12
        if (ArmCondition.HS) goto B36;
        // cmp w8, w12
        if (ArmCondition.HS) goto B36;
        // cmp w10, w12
        if (ArmCondition.HS) goto B36;
        // cmp w9, w12
        if (ArmCondition.HS) goto B36;
        if (x11 == 0) goto B37;
        // cmp w13, w12
        if (ArmCondition.HS) goto B36;
        // cmp w13, w12
        if (ArmCondition.HS) goto B36;
        // cmp w13, w12
        if (ArmCondition.HS) goto B36;
        // cmp w13, w12
        if (ArmCondition.HS) goto B36;
        // cmp w10, w12
        if (ArmCondition.HS) goto B36;
        // cmp w27, w12
        if (ArmCondition.HS) goto B36;
        if (w8 != 0) goto B15;
        goto B14;

    B30:
        if (x0 == 0) goto B37;
        UnityEngine.Mesh.set_vertices(/* … */);
        if (x0 == 0) goto B37;
        UnityEngine.Mesh.set_uv(/* … */);
        if (x0 == 0) goto B37;
        UnityEngine.Mesh.set_triangles(/* … */);
        if (x0 == 0) goto B37;
        UnityEngine.Mesh.MarkDynamic(/* … */);
        if (x0 == 0) goto B37;
        TailCall(UnityEngine.MeshFilter.set_mesh);

    B36:
        UnresolvedCall();

    B37:
        UnresolvedCall();
    }

    public Material get_Material()
    {
        return Result();
    }

    private void set_Material(Material value)
    {
        TailCall(Unresolved);
    }

}
