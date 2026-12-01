// Sekai.Streaming.BlendShapeController
namespace Sekai.Streaming;

class BlendShapeController
{
    public BlendShapeController()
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

    public int GetBlendShapeIndex(string blendShapeName)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<Streaming.BlendShapeController.<>c__DisplayClass11_0>(/* … */);
        if (x21 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B5;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex);

    B5:
        UnresolvedCall();
    }

    public float GetBlendShapeWeight(int shapeIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w19 & (1UL << 31)) != 0) goto B7;
        if (x0 == 0) goto B8;
        // cmp w8, w19
        if (ArmCondition.LE) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B8;

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    private void LateUpdate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B99;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B99:
        // cmp w8, #1
        if (ArmCondition.NE) goto B23;
        if (x0 == 0) goto B63;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        if ((w9 & (1UL << 0)) != 0) goto B101;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B101:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x26 == 0) goto B54;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        if ((w20 & (1UL << 31)) != 0) goto B5;
        if (x0 == 0) goto B57;
        _ = UnityEngine.SkinnedMeshRenderer.sharedMesh;
        if (x0 == 0) goto B56;
        _ = UnityEngine.Mesh.blendShapeCount;
        // cmp w20, w0
        if (ArmCondition.GE) goto B5;
        if (x0 == 0) goto B60;
        UnityEngine.SkinnedMeshRenderer.SetBlendShapeWeight(/* … */);
        goto B5;

    B21:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B22:

    B23:
        if (x0 == 0) goto B63;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B25:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B51;
        if ((w9 & (1UL << 0)) != 0) goto B102;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B30;
        goto B31;

    B102:
        if ((w9 & (1UL << 0)) != 0) goto B31;

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B53;
        // fcmp s0, s8
        if (ArmCondition.LE) goto B25;
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x0 == 0) goto B63;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B35:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B51;
        if ((w9 & (1UL << 0)) != 0) goto B104;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B40;
        goto B105;

    B104:
        if ((w9 & (1UL << 0)) != 0) goto B105;

    B40:
        UnresolvedCall();

    B105:
        UnresolvedCall();
        UnresolvedCall();
        if (x24 == 0) goto B55;
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B35;
        if ((w19 & (1UL << 31)) != 0) goto B35;
        if (x0 == 0) goto B59;
        _ = UnityEngine.SkinnedMeshRenderer.sharedMesh;
        if (x0 == 0) goto B58;
        _ = UnityEngine.Mesh.blendShapeCount;
        // cmp w19, w0
        if (ArmCondition.GE) goto B35;
        if (x0 == 0) goto B61;
        UnityEngine.SkinnedMeshRenderer.SetBlendShapeWeight(/* … */);
        goto B35;

    B51:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B52:
        return;

    B53:
        UnresolvedCall();
        goto B62;

    B54:
        UnresolvedCall();
        goto B62;

    B55:
        UnresolvedCall();
        goto B62;

    B56:
        UnresolvedCall();
        goto B62;

    B57:
        UnresolvedCall();
        goto B62;

    B58:
        UnresolvedCall();
        goto B62;

    B59:
        UnresolvedCall();
        goto B62;

    B60:
        UnresolvedCall();
        goto B62;

    B61:
        UnresolvedCall();

    B62:

    B63:
        UnresolvedCall();
        goto B85;
        goto B85;
        goto B89;
        goto B89;
        goto B85;
        goto B85;
        goto B85;
        goto B85;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B85;
        goto B89;
        goto B85;
        goto B85;
        goto B89;
        goto B89;
        goto B85;
        goto B108;
        goto B89;
        goto B108;

    B85:
        // cmp w1, #1
        if (ArmCondition.NE) goto B88;
        UnresolvedCall();
        UnresolvedCall();
        goto B91;

    B88:
        UnresolvedCall();
        goto B98;

    B89:
        // cmp w1, #1
        if (ArmCondition.NE) goto B107;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B22;
        UnresolvedCall();

    B107:
        UnresolvedCall();
        goto B98;

    B108:
        // cmp w1, #1
        if (ArmCondition.NE) goto B97;
        UnresolvedCall();
        UnresolvedCall();

    B91:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B52;
        UnresolvedCall();

    B97:
        UnresolvedCall();

    B98:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Reset()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B21:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B14;
        goto B4;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        return;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        goto B17;
        goto B17;

    B17:
        // cmp w1, #1
        if (ArmCondition.NE) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B13;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetBlendShapeWeight(int shapeIndex, float weight)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w20 & (1UL << 31)) != 0) goto B7;
        if (x0 == 0) goto B8;
        // cmp w8, w20
        if (ArmCondition.LE) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B8;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void SetOverrideBlendShapeWeight(int shapeIndex, float weight)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;

    B4:
        // cmp w21, w8
        if (ArmCondition.GE) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B13;
        // cmp w8, w20
        if (ArmCondition.EQ) goto B9;
        if (x0 != 0) goto B4;

    B13:
        UnresolvedCall();

    B9:
        if (x0 == 0) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B13;

    B12:
        return;
    }

    public void Setup(bool isSort, int[] lipSyncIndexes, Func<string, bool> ignoreBlendShape)
    {
        // Generated implementations: 1, 92 bytes total.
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

    B2:
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B49;
        // cmp w8, #1
        if (ArmCondition.LT) goto B23;
        goto B6;

    B5:
        // cmp w19, w8
        if (ArmCondition.GE) goto B23;

    B6:
        if (x24 == 0) goto B48;
        _ = UnityEngine.SkinnedMeshRenderer.sharedMesh;
        if (w9 == 0) goto B53;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        goto B11;

    B53:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B11:
        _ = UnityEngine.SkinnedMeshRenderer.sharedMesh;
        if (x0 == 0) goto B48;
        _ = UnityEngine.Mesh.blendShapeCount;
        // cmp w0, #1
        if (ArmCondition.LT) goto B5;
        goto B17;

    B14:
        if (x0 == 0) goto B48;
        UnresolvedCall();

    B16:
        // cmp w25, w26
        if (ArmCondition.EQ) goto B5;

    B17:
        _ = UnityEngine.SkinnedMeshRenderer.sharedMesh;
        if (x0 == 0) goto B48;
        UnityEngine.Mesh.GetBlendShapeName(/* … */);
        UnityEngine.SkinnedMeshRenderer.GetBlendShapeWeight(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B48;
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B48;
        _ = UnityEngine.Object.name;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B14;
        CallIndirect(x8);
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B16;

    B23:
        if (w8 == 0) goto B49;
        if (w8 == 0) goto B28;
        if (x22 == 0) goto B29;

    B26:
        if (x21 != 0) goto B32;
        goto B48;

    B28:
        UnresolvedCall();
        if (x22 != 0) goto B26;

    B29:
        if (w9 != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B48;

    B32:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        if (x19 == 0) goto B48;
        UnresolvedCall();
        if (w0 == 0) goto B36;
        // cmp w2, #1
        if (ArmCondition.LT) goto B37;
        System.Array.Clear(/* … */);
        goto B37;

    B36:

    B37:
        if (x23 == 0) goto B48;
        // cmp w8, #1
        if (ArmCondition.LT) goto B49;
        goto B42;

    B40:
        UnresolvedCall();

    B41:
        // cmp x19, x8
        if (ArmCondition.GE) goto B49;

    B42:
        if ((w21 & (1UL << 31)) != 0) goto B41;
        if (x0 == 0) goto B48;
        // cmp w21, w8
        if (ArmCondition.GE) goto B41;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B48;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B48;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 != 0) goto B40;

    B48:
        UnresolvedCall();

    B49:
        return;
    }

    public int get_BlendShapeCount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        return Result();

    B4:
        UnresolvedCall();
    }

}
