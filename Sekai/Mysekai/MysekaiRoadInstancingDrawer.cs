// Sekai.Mysekai.MysekaiRoadInstancingDrawer
namespace Sekai.Mysekai;

class MysekaiRoadInstancingDrawer
{
    public MysekaiRoadInstancingDrawer()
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void BindMaterialGraphicsBuffer()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        goto B6;

    B3:

    B4:
        CP.LogUtility.LogError(/* … */);

    B5:
        // cmp x27, #0x1e0
        if (ArmCondition.EQ) goto B36;

    B6:
        if (x8 == 0) goto B14;
        // cmp x22, x9
        if (ArmCondition.HS) goto B37;
        if (x0 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B25;
        if (w8 == 0) goto B5;
        if (x8 == 0) goto B38;
        // cmp x22, x9
        if (ArmCondition.HS) goto B37;
        Mysekai.RoadGraphicsBufferCache.SetToMaterial(/* … */);
        goto B5;

    B14:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B16:
        if (w8 == 0) goto B22;

    B17:
        if ((w8 & (1UL << 0)) == 0) goto B23;

    B18:
        if (w8 != 0) goto B3;
        goto B24;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B24:
        UnresolvedCall();
        goto B3;

    B25:
        if (x8 == 0) goto B31;
        if ((w8 & (1UL << 0)) == 0) goto B32;

    B27:
        if (w8 == 0) goto B33;

    B28:
        if ((w8 & (1UL << 0)) == 0) goto B34;

    B29:
        if (w8 == 0) goto B35;

    B30:
        goto B4;

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B27;

    B32:
        UnresolvedCall();
        if (w8 != 0) goto B28;

    B33:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B29;

    B34:
        UnresolvedCall();
        if (w8 != 0) goto B30;

    B35:
        UnresolvedCall();
        goto B30;

    B36:
        return;

    B37:
        UnresolvedCall();

    B38:
        UnresolvedCall();
    }

    public void ClearRoadCache()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B18;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        if (x21 == 0) goto B18;
        UnresolvedCall();
        if (w0 == 0) goto B11;
        // cmp w2, #1
        if (ArmCondition.LT) goto B12;
        System.Array.Clear(/* … */);
        goto B12;

    B11:

    B12:
        if (x19 == 0) goto B18;
        UnresolvedCall();
        if (w0 == 0) goto B16;
        // cmp w2, #1
        if (ArmCondition.LT) goto B17;
        TailCall(System.Array.Clear);

    B16:

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B15;
        if (w9 == 0) goto B87;
        if (x20 == 0) goto B86;
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        if (x0 == 0) goto B8;
        UnityEngine.GraphicsBuffer.Dispose(/* … */);

    B8:
        if (x0 == 0) goto B10;
        UnityEngine.GraphicsBuffer.Dispose(/* … */);

    B10:
        if (x0 == 0) goto B12;
        UnityEngine.GraphicsBuffer.Dispose(/* … */);

    B12:
        if (x0 == 0) goto B14;
        UnityEngine.GraphicsBuffer.Dispose(/* … */);

    B14:

    B15:
        if (x8 == 0) goto B19;
        if (w9 == 0) goto B87;
        if (x0 == 0) goto B86;
        Mysekai.RoadNativeArrayCache.Dispose(/* … */);

    B19:
        if (x8 == 0) goto B32;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B87;
        if (x20 == 0) goto B86;
        // cmp w8, #1
        if (ArmCondition.NE) goto B32;
        if (x0 == 0) goto B25;
        UnityEngine.GraphicsBuffer.Dispose(/* … */);

    B25:
        if (x0 == 0) goto B27;
        UnityEngine.GraphicsBuffer.Dispose(/* … */);

    B27:
        if (x0 == 0) goto B29;
        UnityEngine.GraphicsBuffer.Dispose(/* … */);

    B29:
        if (x0 == 0) goto B31;
        UnityEngine.GraphicsBuffer.Dispose(/* … */);

    B31:

    B32:
        if (x8 == 0) goto B36;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B87;
        if (x0 == 0) goto B86;
        Mysekai.RoadNativeArrayCache.Dispose(/* … */);

    B36:
        if (x8 == 0) goto B49;
        // cmp x9, #3
        if (ArmCondition.LO) goto B87;
        if (x20 == 0) goto B86;
        // cmp w8, #1
        if (ArmCondition.NE) goto B49;
        if (x0 == 0) goto B42;
        UnityEngine.GraphicsBuffer.Dispose(/* … */);

    B42:
        if (x0 == 0) goto B44;
        UnityEngine.GraphicsBuffer.Dispose(/* … */);

    B44:
        if (x0 == 0) goto B46;
        UnityEngine.GraphicsBuffer.Dispose(/* … */);

    B46:
        if (x0 == 0) goto B48;
        UnityEngine.GraphicsBuffer.Dispose(/* … */);

    B48:

    B49:
        if (x8 == 0) goto B53;
        // cmp x9, #3
        if (ArmCondition.LO) goto B87;
        if (x0 == 0) goto B86;
        Mysekai.RoadNativeArrayCache.Dispose(/* … */);

    B53:
        if (x8 == 0) goto B66;
        // tst w9, #0xfffffffc
        if (ArmCondition.EQ) goto B87;
        if (x20 == 0) goto B86;
        // cmp w8, #1
        if (ArmCondition.NE) goto B66;
        if (x0 == 0) goto B59;
        UnityEngine.GraphicsBuffer.Dispose(/* … */);

    B59:
        if (x0 == 0) goto B61;
        UnityEngine.GraphicsBuffer.Dispose(/* … */);

    B61:
        if (x0 == 0) goto B63;
        UnityEngine.GraphicsBuffer.Dispose(/* … */);

    B63:
        if (x0 == 0) goto B65;
        UnityEngine.GraphicsBuffer.Dispose(/* … */);

    B65:

    B66:
        if (x8 == 0) goto B70;
        // tst w9, #0xfffffffc
        if (ArmCondition.EQ) goto B87;
        if (x0 == 0) goto B86;
        Mysekai.RoadNativeArrayCache.Dispose(/* … */);

    B70:
        if (x21 == 0) goto B86;
        UnresolvedCall();
        if (w0 == 0) goto B74;
        // cmp w2, #1
        if (ArmCondition.LT) goto B75;
        System.Array.Clear(/* … */);
        goto B75;

    B74:

    B75:
        if (x21 == 0) goto B86;
        UnresolvedCall();
        if (w0 == 0) goto B81;
        // cmp w2, #1
        if (ArmCondition.LT) goto B79;
        System.Array.Clear(/* … */);

    B79:
        if (x19 != 0) goto B82;

    B80:
        return;

    B81:
        if (x19 == 0) goto B80;

    B82:
        UnresolvedCall();
        if (w0 == 0) goto B85;
        // cmp w2, #1
        if (ArmCondition.LT) goto B80;
        TailCall(System.Array.Clear);

    B85:
        return;

    B86:
        UnresolvedCall();

    B87:
        UnresolvedCall();
    }

    public void OnUpdate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B115;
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

    B115:
        // cmp w8, #1
        if (ArmCondition.NE) goto B110;
        // cmp w8, #1
        if (ArmCondition.NE) goto B110;
        if (w9 == 0) goto B119;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        goto B110;

    B119:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B110;

    B8:
        if (x8 == 0) goto B113;
        // cmp w25, #1
        if (ArmCondition.LT) goto B110;
        // cmp w8, #1
        if (ArmCondition.NE) goto B58;

    B12:
        if (x0 == 0) goto B113;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B113;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B113;
        _ = UnityEngine.Transform.localToWorldMatrix;
        if (x21 == 0) goto B113;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);
        // cmp w25, w20
        if (ArmCondition.NE) goto B12;
        if (x8 == 0) goto B113;
        if (w9 == 0) goto B111;
        if (x22 == 0) goto B112;

    B21:
        if (x0 == 0) goto B113;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnityEngine.Matrix4x4.GetPosition(/* … */);
        // cmp x25, x20
        if (ArmCondition.NE) goto B21;
        if (x8 == 0) goto B113;
        if (w9 == 0) goto B111;
        if (x8 == 0) goto B113;
        if (x0 == 0) goto B113;
        UnityEngine.GraphicsBuffer.SetData<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x8 == 0) goto B113;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B111;
        if (x23 == 0) goto B112;

    B31:
        if (x0 == 0) goto B113;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnityEngine.Matrix4x4.GetPosition(/* … */);
        // cmp x25, x20
        if (ArmCondition.NE) goto B31;
        if (x8 == 0) goto B113;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B111;
        if (x8 == 0) goto B113;
        if (x0 == 0) goto B113;
        UnityEngine.GraphicsBuffer.SetData<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x8 == 0) goto B113;
        // cmp w9, #3
        if (ArmCondition.LO) goto B111;
        if (x23 == 0) goto B112;

    B41:
        if (x0 == 0) goto B113;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnityEngine.Matrix4x4.GetPosition(/* … */);
        // cmp x25, x20
        if (ArmCondition.NE) goto B41;
        if (x8 == 0) goto B113;
        // cmp w9, #3
        if (ArmCondition.LO) goto B111;
        if (x8 == 0) goto B113;
        if (x0 == 0) goto B113;
        UnityEngine.GraphicsBuffer.SetData<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x8 == 0) goto B113;
        // tst w9, #0xfffffffc
        if (ArmCondition.EQ) goto B111;
        if (x23 == 0) goto B112;

    B51:
        if (x0 == 0) goto B113;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnityEngine.Matrix4x4.GetPosition(/* … */);
        // cmp x25, x20
        if (ArmCondition.NE) goto B51;
        if (x8 == 0) goto B113;
        // tst w9, #0xfffffffc
        if (ArmCondition.EQ) goto B111;
        if (x8 == 0) goto B113;
        if (x0 == 0) goto B113;
        UnityEngine.GraphicsBuffer.SetData<__Il2CppFullySharedGenericStructType>(/* … */);

    B58:

    B59:
        if (x8 == 0) goto B113;
        if (w9 == 0) goto B111;
        if (w8 != 0) goto B63;
        UnresolvedCall();

    B63:
        if (x22 == 0) goto B113;
        UnityEngine.MaterialPropertyBlock.SetInteger(/* … */);
        if (x28 == 0) goto B113;
        if (w8 != 0) goto B67;
        UnresolvedCall();

    B67:
        System.Math.Min(/* … */);
        if (w8 != 0) goto B69;
        UnresolvedCall();

    B69:
        if (w8 == 0) goto B111;
        UnityEngine.Graphics.RenderMeshInstanced<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w20, w25
        if (ArmCondition.LT) goto B59;

    B72:
        if (x8 == 0) goto B113;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B111;
        if (w8 != 0) goto B76;
        UnresolvedCall();

    B76:
        if (x22 == 0) goto B113;
        UnityEngine.MaterialPropertyBlock.SetInteger(/* … */);
        if (x28 == 0) goto B113;
        if (w8 != 0) goto B80;
        UnresolvedCall();

    B80:
        System.Math.Min(/* … */);
        if (w8 != 0) goto B82;
        UnresolvedCall();

    B82:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B111;
        UnityEngine.Graphics.RenderMeshInstanced<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w20, w25
        if (ArmCondition.LT) goto B72;

    B85:
        if (x8 == 0) goto B113;
        // cmp w9, #3
        if (ArmCondition.LO) goto B111;
        if (w8 != 0) goto B89;
        UnresolvedCall();

    B89:
        if (x22 == 0) goto B113;
        UnityEngine.MaterialPropertyBlock.SetInteger(/* … */);
        if (x28 == 0) goto B113;
        if (w8 != 0) goto B93;
        UnresolvedCall();

    B93:
        System.Math.Min(/* … */);
        if (w8 != 0) goto B95;
        UnresolvedCall();

    B95:
        // cmp w8, #3
        if (ArmCondition.LO) goto B111;
        UnityEngine.Graphics.RenderMeshInstanced<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w20, w25
        if (ArmCondition.LT) goto B85;

    B98:
        if (x8 == 0) goto B113;
        // tst w9, #0xfffffffc
        if (ArmCondition.EQ) goto B111;
        if (w8 != 0) goto B102;
        UnresolvedCall();

    B102:
        if (x22 == 0) goto B113;
        UnityEngine.MaterialPropertyBlock.SetInteger(/* … */);
        if (x28 == 0) goto B113;
        if (w8 != 0) goto B106;
        UnresolvedCall();

    B106:
        System.Math.Min(/* … */);
        if (w8 != 0) goto B108;
        UnresolvedCall();

    B108:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B111;
        UnityEngine.Graphics.RenderMeshInstanced<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w20, w25
        if (ArmCondition.LT) goto B98;

    B110:
        return;

    B111:
        UnresolvedCall();

    B112:
        if (x0 != 0) goto B114;

    B113:
        UnresolvedCall();

    B114:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnityEngine.Matrix4x4.GetPosition(/* … */);
        UnresolvedCall();
    }

    private void ReAllocateBuffer()
    {
        // Generated implementations: 1, 104 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x21 == 0) goto B7;

    B3:
        if (x20 != 0) goto B10;
        goto B99;

    B5:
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x21 != 0) goto B3;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B99;

    B10:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAll(/* … */);
        if (x20 == 0) goto B99;
        UnresolvedCall();
        if (w0 == 0) goto B14;
        // cmp w2, #1
        if (ArmCondition.LT) goto B15;
        System.Array.Clear(/* … */);
        goto B15;

    B14:

    B15:
        if (x0 == 0) goto B99;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B17:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B28;
        if ((w9 & (1UL << 0)) != 0) goto B131;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B131:
        if ((w9 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B101;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B102;
        _ = UnityEngine.GameObject.activeInHierarchy;
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if (x0 == 0) goto B106;
        UnresolvedCall();
        goto B17;

    B28:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B29:
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B99;
        UnresolvedCall();
        if (w0 == 0) goto B33;
        // cmp w2, #1
        if (ArmCondition.LT) goto B34;
        System.Array.Clear(/* … */);
        goto B34;

    B33:

    B34:
        if (x0 == 0) goto B99;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B36:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B46;
        if ((w9 & (1UL << 0)) != 0) goto B132;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B41;
        goto B42;

    B132:
        if ((w9 & (1UL << 0)) != 0) goto B42;

    B41:
        UnresolvedCall();

    B42:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B104;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B105;
        _ = UnityEngine.Transform.localToWorldMatrix;
        if (x21 == 0) goto B103;
        UnresolvedCall();
        goto B36;

    B46:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B47:

    B48:
        if (x22 == 0) goto B99;
        // cmp w23, w8
        if (ArmCondition.HS) goto B100;
        if (x8 != 0) goto B55;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B53;
        UnresolvedCall();
        if (x0 == 0) goto B108;

    B53:
        // cmp w23, w8
        if (ArmCondition.HS) goto B100;
        UnresolvedCall();
        if (x22 == 0) goto B99;

    B55:
        // cmp w23, w8
        if (ArmCondition.HS) goto B100;
        if (x0 == 0) goto B99;
        Mysekai.RoadNativeArrayCache.Allocate(/* … */);
        if (x8 == 0) goto B99;
        // cmp w23, w9
        if (ArmCondition.HS) goto B100;
        if (x8 == 0) goto B99;
        if (x25 == 0) goto B99;
        // cmp w23, w9
        if (ArmCondition.HS) goto B100;
        if (x8 != 0) goto B67;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B65;
        UnresolvedCall();
        if (x0 == 0) goto B108;

    B65:
        // cmp w23, w8
        if (ArmCondition.HS) goto B100;
        UnresolvedCall();
        if (x25 == 0) goto B99;

    B67:
        // cmp w23, w8
        if (ArmCondition.HS) goto B100;
        if (x0 == 0) goto B99;
        Mysekai.RoadGraphicsBufferCache.Allocate(/* … */);
        // cmp w24, #0x40
        if (ArmCondition.NE) goto B48;
        goto B73;

    B71:
        CP.LogUtility.LogError(/* … */);

    B72:
        // cmp x21, #4
        if (ArmCondition.EQ) goto B98;

    B73:
        if (x8 == 0) goto B99;
        // cmp x21, x9
        if (ArmCondition.HS) goto B100;
        if (x9 == 0) goto B99;
        // cmp x21, x10
        if (ArmCondition.HS) goto B100;
        if (x22 == 0) goto B85;
        if (w8 == 0) goto B72;
        if (x23 == 0) goto B86;
        // cmp w20, #1
        if (ArmCondition.LT) goto B84;

    B82:
        if (x0 == 0) goto B99;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        Mysekai.RoadNativeArrayCache.CopyFromRoad(/* … */);
        // cmp w20, w24
        if (ArmCondition.NE) goto B82;

    B84:
        Mysekai.RoadGraphicsBufferCache.SetData(/* … */);
        goto B72;

    B85:
        UnresolvedCall();
        goto B87;

    B86:
        UnresolvedCall();

    B87:
        System.String.Format(/* … */);
        if (x8 == 0) goto B93;
        if ((w8 & (1UL << 0)) == 0) goto B94;

    B89:
        if (w8 == 0) goto B95;

    B90:
        if ((w8 & (1UL << 0)) == 0) goto B96;

    B91:
        if (w8 != 0) goto B71;
        goto B97;

    B93:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B89;

    B94:
        UnresolvedCall();
        if (w8 != 0) goto B90;

    B95:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B91;

    B96:
        UnresolvedCall();
        if (w8 != 0) goto B71;

    B97:
        UnresolvedCall();
        goto B71;

    B98:
        Mysekai.MysekaiRoadInstancingDrawer.BindMaterialGraphicsBuffer(/* … */);
        return;

    B99:
        UnresolvedCall();

    B100:
        UnresolvedCall();

    B101:
        UnresolvedCall();
        goto B107;

    B102:
        UnresolvedCall();
        goto B107;

    B103:
        UnresolvedCall();
        goto B107;

    B104:
        UnresolvedCall();
        goto B107;

    B105:
        UnresolvedCall();
        goto B107;

    B106:
        UnresolvedCall();

    B107:

    B108:
        UnresolvedCall();
        UnresolvedCall();
        goto B137;
        goto B137;
        goto B133;
        goto B133;
        goto B133;
        goto B133;
        goto B133;
        goto B133;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B133;
        goto B137;

    B133:
        // cmp w1, #1
        if (ArmCondition.NE) goto B136;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B47;
        UnresolvedCall();

    B136:
        UnresolvedCall();
        goto B130;

    B137:
        // cmp w1, #1
        if (ArmCondition.NE) goto B124;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B29;
        UnresolvedCall();

    B124:
        UnresolvedCall();

    B130:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void RefreshRendering()
    {
        TailCall(Sekai.Mysekai.MysekaiRoadInstancingDrawer.ReAllocateBuffer);
    }

    public void RefreshRoadMatrix()
    {
        return;
    }

    public void RegisterRoad(RoadCell roadCell)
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    public void RegisterRoad(RoadView roadView)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B30;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B30;

    B6:
        if (x21 == 0) goto B36;
        if (x0 == 0) goto B36;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B9:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        if ((w9 & (1UL << 0)) != 0) goto B50;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B50:
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B52;
        if (x27 == 0) goto B33;
        if (x8 == 0) goto B34;
        UnresolvedCall();
        goto B22;

    B52:
        if (x27 == 0) goto B31;

    B22:
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();

    B24:
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        if (x0 == 0) goto B32;
        UnresolvedCall();
        goto B9;

    B29:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B30:
        return;

    B31:
        UnresolvedCall();
        goto B35;

    B32:
        UnresolvedCall();
        goto B35;

    B33:
        UnresolvedCall();
        goto B35;

    B34:
        UnresolvedCall();

    B35:

    B36:
        UnresolvedCall();
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;

    B53:
        // cmp w1, #1
        if (ArmCondition.NE) goto B56;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B30;
        UnresolvedCall();

    B56:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Setup(MysekaiFixtureId fixtureId, MysekaiFixtureColorId colorId, Texture2D texture2D, Material material, Mesh mesh)
    {
        if ((w8 & (1UL << 0)) != 0) goto B47;
        UnresolvedCall();
        UnresolvedCall();

    B47:
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B24;
        if (x8 == 0) goto B45;
        if (w9 == 0) goto B46;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x21 == 0) goto B45;
        UnityEngine.MaterialPropertyBlock.SetTexture(/* … */);
        if (x8 == 0) goto B45;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B46;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x21 == 0) goto B45;
        UnityEngine.MaterialPropertyBlock.SetTexture(/* … */);
        if (x8 == 0) goto B45;
        // cmp x9, #3
        if (ArmCondition.LO) goto B46;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x21 == 0) goto B45;
        UnityEngine.MaterialPropertyBlock.SetTexture(/* … */);
        if (x8 == 0) goto B45;
        // tst w9, #0xfffffffc
        if (ArmCondition.EQ) goto B46;
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        if (x20 == 0) goto B45;
        TailCall(UnityEngine.MaterialPropertyBlock.SetTexture);

    B24:
        UnresolvedCall();
        CallConstructor<UnityEngine.MaterialPropertyBlock>(/* … */);
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:
        if (x22 == 0) goto B45;
        UnityEngine.MaterialPropertyBlock.SetTexture(/* … */);
        CallConstructor<UnityEngine.RenderParams>(/* … */);
        UnresolvedCall();
        if (x26 == 0) goto B45;
        if (w8 == 0) goto B46;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.MaterialPropertyBlock>(/* … */);
        if (w8 != 0) goto B50;
        UnresolvedCall();

    B50:
        if (x22 == 0) goto B45;
        UnityEngine.MaterialPropertyBlock.SetTexture(/* … */);
        CallConstructor<UnityEngine.RenderParams>(/* … */);
        UnresolvedCall();
        if (x26 == 0) goto B45;
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B46;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.MaterialPropertyBlock>(/* … */);
        if (w8 != 0) goto B51;
        UnresolvedCall();

    B51:
        if (x22 == 0) goto B45;
        UnityEngine.MaterialPropertyBlock.SetTexture(/* … */);
        CallConstructor<UnityEngine.RenderParams>(/* … */);
        UnresolvedCall();
        if (x26 == 0) goto B45;
        // cmp x8, #3
        if (ArmCondition.LO) goto B46;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.MaterialPropertyBlock>(/* … */);
        if (w8 != 0) goto B52;
        UnresolvedCall();

    B52:
        if (x22 == 0) goto B45;
        UnityEngine.MaterialPropertyBlock.SetTexture(/* … */);
        CallConstructor<UnityEngine.RenderParams>(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B45;
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B46;
        UnresolvedCall();
        UnresolvedCall();
        return;

    B45:
        UnresolvedCall();

    B46:
        UnresolvedCall();
    }

    public MysekaiFixtureColorId get_FixtureColorId()
    {
        return Result();
    }

    public MysekaiFixtureId get_FixtureId()
    {
        return Result();
    }

    private void set_FixtureColorId(MysekaiFixtureColorId value)
    {
        return;
    }

    private void set_FixtureId(MysekaiFixtureId value)
    {
        return;
    }

}
