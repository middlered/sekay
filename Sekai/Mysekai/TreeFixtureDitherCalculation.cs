// Sekai.Mysekai.TreeFixtureDitherCalculation
namespace Sekai.Mysekai;

class TreeFixtureDitherCalculation
{
    public TreeFixtureDitherCalculation(TreeFixtureDitherManagerModel model)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    private void ExecuteDitherCalculation(Camera camera, PlayerAvatarPresenter avatar, int numObjects, HashSet<TreeFixtureView> treeFixtureViews)
    {
        if ((w8 & (1UL << 0)) != 0) goto B84;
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

    B84:
        CallConstructor<Unity.Collections.NativeArray<__Il2CppFullySharedGenericStructType>>(/* … */);
        CallConstructor<Unity.Collections.NativeArray<__Il2CppFullySharedGenericStructType>>(/* … */);
        CallConstructor<Unity.Collections.NativeArray<__Il2CppFullySharedGenericStructType>>(/* … */);
        CallConstructor<Unity.Collections.NativeArray<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x19 == 0) goto B35;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        if ((w9 & (1UL << 0)) != 0) goto B85;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B85:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B34;
        if ((w8 & (1UL << 0)) == 0) goto B4;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B38;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B37;
        _ = UnityEngine.Transform.rotation;
        Unity.Mathematics.float3.op_Implicit(/* … */);
        Unity.Mathematics.float3.op_Implicit(/* … */);
        Unity.Mathematics.quaternion.op_Implicit(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B36;
        _ = UnityEngine.Transform.position;
        Unity.Mathematics.float3.op_Implicit(/* … */);
        goto B4;

    B16:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B89:
        Mysekai.TreeFixtureDitherCalculation.RunRaycastJob(/* … */);
        if (x20 == 0) goto B35;
        _ = UnityEngine.Camera.worldToCameraMatrix;
        Unity.Mathematics.float4x4.op_Implicit(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        Unity.Jobs.IJobParallelForExtensions.Schedule<__Il2CppFullySharedGenericStructType>(/* … */);
        Unity.Jobs.JobHandle.CompleteAll(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B21:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B30;
        if ((w9 & (1UL << 0)) != 0) goto B91;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B26;
        goto B27;

    B91:
        if ((w9 & (1UL << 0)) != 0) goto B27;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B33;
        if ((w9 & (1UL << 0)) == 0) goto B21;
        goto B21;

    B30:

    B31:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B32:
        Unity.Collections.NativeArray<__Il2CppFullySharedGenericStructType>.Dispose(/* … */);
        Unity.Collections.NativeArray<__Il2CppFullySharedGenericStructType>.Dispose(/* … */);
        Unity.Collections.NativeArray<__Il2CppFullySharedGenericStructType>.Dispose(/* … */);
        Unity.Collections.NativeArray<__Il2CppFullySharedGenericStructType>.Dispose(/* … */);
        return;

    B33:
        UnresolvedCall();
        goto B73;

    B34:
        UnresolvedCall();
        goto B73;

    B35:
        UnresolvedCall();

    B36:
        UnresolvedCall();
        goto B73;

    B37:
        UnresolvedCall();
        goto B73;

    B38:
        UnresolvedCall();
        goto B73;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B57;
        goto B53;
        goto B57;

    B53:
        // cmp w1, #1
        if (ArmCondition.NE) goto B56;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x23 == 0) goto B89;
        UnresolvedCall();

    B56:
        UnresolvedCall();
        goto B76;

    B57:
        // cmp w1, #1
        if (ArmCondition.NE) goto B75;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 != 0) goto B74;
        _ = UnityEngine.Camera.worldToCameraMatrix;
        Unity.Mathematics.float4x4.op_Implicit(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B61;
        UnresolvedCall();

    B61:
        Unity.Jobs.IJobParallelForExtensions.Schedule<__Il2CppFullySharedGenericStructType>(/* … */);
        Unity.Jobs.JobHandle.Complete(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B62:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B71;
        if ((w9 & (1UL << 0)) != 0) goto B65;
        UnresolvedCall();
        goto B66;

    B65:

    B66:
        if ((w9 & (1UL << 0)) != 0) goto B68;
        UnresolvedCall();

    B68:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B72;
        if ((w9 & (1UL << 0)) == 0) goto B62;
        goto B62;

    B71:
        goto B31;

    B72:
        UnresolvedCall();

    B73:

    B74:
        UnresolvedCall();

    B75:
        UnresolvedCall();

    B76:
        UnresolvedCall();
        goto B77;

    B77:
        goto B79;

    B79:
        // cmp w1, w23
        if (ArmCondition.NE) goto B82;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B32;
        UnresolvedCall();

    B82:
        UnresolvedCall();
        goto B76;
        UnresolvedCall();
    }

    private bool IsCameraDitherTarget(int index, TreeFixtureView treeFixtureView)
    {
        if (x2 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.get_activeInHierarchy);

    B3:
        UnresolvedCall();
    }

    public void OnUpdate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        if (x20 == 0) goto B29;
        if (x9 == 0) goto B31;
        if (x9 == 0) goto B9;
        if (w8 == 0) goto B10;

    B7:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        goto B29;

    B9:
        if (w8 != 0) goto B7;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B29;

    B11:
        if (x21 == 0) goto B31;
        _ = UnityEngine.Camera.worldToCameraMatrix;
        _ = Mysekai.PlayerAvatarPresenter.Position;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B31;
        _ = UnityEngine.Transform.position;
        UnityEngine.Matrix4x4.op_Multiply(/* … */);
        _ = UnityEngine.Camera.nearClipPlane;
        if (x8 == 0) goto B31;
        if (x9 == 0) goto B31;
        if (x0 == 0) goto B31;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B17:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B26;
        if ((w9 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B39:
        if ((w9 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B30;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B30;
        _ = UnityEngine.GameObject.activeInHierarchy;
        goto B17;

    B26:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B27:
        if (x8 == 0) goto B31;
        Mysekai.TreeFixtureDitherCalculation.ExecuteDitherCalculation(/* … */);

    B29:
        return;

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
        goto B34;
        goto B34;
        goto B34;

    B34:
        // cmp w1, #1
        if (ArmCondition.NE) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x23 == 0) goto B27;
        UnresolvedCall();

    B37:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static JobHandle RunCalcViewPositionJob(float4x4 worldToCameraMatrix, NativeArray<float3> worldPositions, NativeArray<float> outViewPositionZs)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Unity.Jobs.IJobParallelForExtensions.Schedule<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

    private static JobHandle RunRaycastJob(Camera camera, PlayerAvatarPresenter avatar, int numObjects, NativeArray<TreeFixtureDitherCalculation.OBB> obbs, NativeArray<bool> outRaycastResults)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x25 == 0) goto B6;
        _ = Mysekai.PlayerAvatarPresenter.Position;
        Unity.Mathematics.float3.op_Implicit(/* … */);
        if (x24 == 0) goto B6;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B6;
        _ = UnityEngine.Transform.forward;
        Unity.Mathematics.float3.op_Implicit(/* … */);
        Unity.Jobs.IJobParallelForExtensions.Schedule<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    public float get_AvatarDepth()
    {
        return Result();
    }

    public float get_DitherStartDistance()
    {
        return Result();
    }

    private FieldCamera get_FieldCamera()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public bool get_IsNeedRaycast()
    {
        return Result();
    }

    private HashSet<TreeFixtureView> get_TreeFixtureViewHashSet()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    private void set_AvatarDepth(float value)
    {
        return;
    }

    private void set_DitherStartDistance(float value)
    {
        return;
    }

}
