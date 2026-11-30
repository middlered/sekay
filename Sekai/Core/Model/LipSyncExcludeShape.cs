// Sekai.Core.Model.LipSyncExcludeShape
namespace Sekai.Core.Model;

class LipSyncExcludeShape
{
    public LipSyncExcludeShape()
    {
        TailCall(UnityEngine.ScriptableObject..ctor);
    }

    public LipSyncExcludeShape CreateInstance()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(UnityEngine.Object.Instantiate<object>);

    B3:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Instantiate<object>);
    }

    private float GetMaxWeight(List<int> shapeList)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B8:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B15;
        UnityEngine.SkinnedMeshRenderer.GetBlendShapeWeight(/* … */);
        // fcmp s0, s8
        if (ArmCondition.LE) goto B4;
        goto B4;

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        return Result();

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        goto B19;
        goto B19;
        goto B19;

    B19:
        // cmp w1, #1
        if (ArmCondition.NE) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B14;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetupShapeMap(SkinnedMeshRenderer skinnedMeshRenderer)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x25 == 0) goto B23;
        // cmp w8, #1
        if (x19 == 0) goto B11;
        if (ArmCondition.LT) goto B12;
        goto B7;

    B6:
        // cmp x26, x8
        if (ArmCondition.GE) goto B12;

    B7:
        _ = UnityEngine.SkinnedMeshRenderer.sharedMesh;
        if (x0 == 0) goto B23;
        UnityEngine.Mesh.GetBlendShapeIndex(/* … */);
        // cmn w0, #1
        if (ArmCondition.EQ) goto B6;
        if (x8 == 0) goto B23;
        UnresolvedCall();
        goto B6;

    B11:
        if (ArmCondition.GE) goto B23;

    B12:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B23;
        // cmp w8, #1
        if (x19 == 0) goto B21;
        if (ArmCondition.LT) goto B22;
        goto B17;

    B16:
        // cmp x23, x8
        if (ArmCondition.GE) goto B22;

    B17:
        _ = UnityEngine.SkinnedMeshRenderer.sharedMesh;
        if (x0 == 0) goto B23;
        UnityEngine.Mesh.GetBlendShapeIndex(/* … */);
        // cmn w0, #1
        if (ArmCondition.EQ) goto B16;
        if (x8 == 0) goto B23;
        UnresolvedCall();
        goto B16;

    B21:
        if (ArmCondition.GE) goto B23;

    B22:
        return;

    B23:
        UnresolvedCall();
    }

    public void UpdateExclude()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Core.Model.LipSyncExcludeShape.GetMaxWeight(/* … */);
        // fcmp s0, #0.0
        if (ArmCondition.LS) goto B16;
        if (x0 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if ((w9 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B9:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B17;
        UnityEngine.SkinnedMeshRenderer.GetBlendShapeWeight(/* … */);
        // fcmp s0, #0.0
        if (ArmCondition.LS) goto B5;
        if (x0 == 0) goto B18;
        UnityEngine.SkinnedMeshRenderer.SetBlendShapeWeight(/* … */);
        goto B5;

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B16:
        return;

    B17:
        UnresolvedCall();
        goto B19;

    B18:
        UnresolvedCall();

    B19:

    B20:
        UnresolvedCall();
        goto B25;
        goto B25;
        goto B25;
        goto B25;
        goto B25;

    B25:
        // cmp w1, #1
        if (ArmCondition.NE) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B16;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
