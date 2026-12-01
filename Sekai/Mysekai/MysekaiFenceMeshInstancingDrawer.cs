// Sekai.Mysekai.MysekaiFenceMeshInstancingDrawer
namespace Sekai.Mysekai;

class MysekaiFenceMeshInstancingDrawer
{
    public MysekaiFenceMeshInstancingDrawer()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void BindTransforms(HashSet<Transform> transforms)
    {
        TailCall(Unresolved);
    }

    public void Hide()
    {
        return;
    }

    public void Render()
    {
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B28:
        // cmp w8, #1
        if (ArmCondition.NE) goto B25;
        if (w9 == 0) goto B31;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B25;

    B31:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B25;

    B7:
        if (x8 == 0) goto B25;
        if (x8 == 0) goto B26;
        // cmp w26, #1
        if (ArmCondition.LT) goto B25;
        goto B14;

    B11:
        if (w8 == 0) goto B27;
        UnityEngine.Graphics.RenderMeshInstanced<__Il2CppFullySharedGenericStructType>(/* … */);

    B13:
        // cmp w20, w26
        if (ArmCondition.GE) goto B25;

    B14:
        if (x8 == 0) goto B26;
        if (w9 == 0) goto B27;
        if (w8 == 0) goto B19;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        goto B20;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;

    B20:
        if (x28 == 0) goto B26;
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        System.Math.Min(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();
        goto B11;

    B25:
        return;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
    }

    public void Setup(Texture2D texture2D, Material material, Mesh mesh)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.MaterialPropertyBlock>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x22 == 0) goto B8;
        UnityEngine.MaterialPropertyBlock.SetTexture(/* … */);
        CallConstructor<UnityEngine.RenderParams>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B8;
        if (w8 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        return;

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
    }

    public void Show()
    {
        return;
    }

    public void UpdateMatrix()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B22;
        if (x20 == 0) goto B27;
        UnresolvedCall();
        if (w0 == 0) goto B7;
        // cmp w2, #1
        if (ArmCondition.LT) goto B8;
        System.Array.Clear(/* … */);
        goto B8;

    B7:

    B8:
        if (x0 == 0) goto B27;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B10:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        if ((w9 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B15;
        goto B40;

    B39:
        if ((w9 & (1UL << 0)) != 0) goto B40;

    B15:
        UnresolvedCall();

    B40:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        _ = UnityEngine.GameObject.activeInHierarchy;
        if ((w0 & (1UL << 0)) == 0) goto B10;
        _ = UnityEngine.Transform.localToWorldMatrix;
        if (x20 == 0) goto B25;
        UnresolvedCall();
        goto B10;

    B21:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B22:
        return;

    B23:
        UnresolvedCall();
        goto B26;

    B24:
        UnresolvedCall();
        goto B26;

    B25:
        UnresolvedCall();

    B26:

    B27:
        UnresolvedCall();
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;

    B42:
        // cmp w1, #1
        if (ArmCondition.NE) goto B45;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B22;
        UnresolvedCall();

    B45:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
