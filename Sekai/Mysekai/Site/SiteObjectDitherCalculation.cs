// Sekai.Mysekai.Site.SiteObjectDitherCalculation
namespace Sekai.Mysekai.Site;

class SiteObjectDitherCalculation
{
    public SiteObjectDitherCalculation(SiteObjectManagerModel model)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    private void ExecuteDitherCalculation(Camera camera, PlayerAvatarPresenter avatar, int numObjects, HashSet<SiteObjectView> siteObjects)
    {
        if ((w8 & (1UL << 0)) != 0) goto B72;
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

    B72:
        CallConstructor<Unity.Collections.NativeArray<__Il2CppFullySharedGenericStructType>>(/* … */);
        CallConstructor<Unity.Collections.NativeArray<__Il2CppFullySharedGenericStructType>>(/* … */);
        CallConstructor<Unity.Collections.NativeArray<__Il2CppFullySharedGenericStructType>>(/* … */);
        CallConstructor<Unity.Collections.NativeArray<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x19 == 0) goto B58;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B73;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B73:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B29;
        if ((w8 & (1UL << 0)) == 0) goto B4;
        Unity.Mathematics.float3.op_Implicit(/* … */);
        Unity.Mathematics.float3.op_Implicit(/* … */);
        Unity.Mathematics.quaternion.op_Implicit(/* … */);
        Unity.Mathematics.float3.op_Implicit(/* … */);
        goto B4;

    B13:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B58;
        if (w8 == 0) goto B41;
        Mysekai.Site.SiteObjectDitherCalculation.RunRaycastJob(/* … */);
        if (x20 == 0) goto B58;
        _ = UnityEngine.Camera.worldToCameraMatrix;
        Unity.Mathematics.float4x4.op_Implicit(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        Unity.Jobs.IJobParallelForExtensions.Schedule<__Il2CppFullySharedGenericStructType>(/* … */);
        Unity.Jobs.JobHandle.CompleteAll(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B20:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B54;
        if ((w9 & (1UL << 0)) != 0) goto B78;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B78:
        if ((w9 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B30;
        if ((w9 & (1UL << 0)) == 0) goto B20;
        goto B20;

    B29:
        UnresolvedCall();
        goto B57;

    B30:
        UnresolvedCall();
        goto B57;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B39;
        goto B39;
        goto B67;
        goto B67;

    B39:
        // cmp w1, #1
        if (ArmCondition.NE) goto B60;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 != 0) goto B59;

    B41:
        if (x20 == 0) goto B58;
        _ = UnityEngine.Camera.worldToCameraMatrix;
        Unity.Mathematics.float4x4.op_Implicit(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();

    B44:
        Unity.Jobs.IJobParallelForExtensions.Schedule<__Il2CppFullySharedGenericStructType>(/* … */);
        Unity.Jobs.JobHandle.Complete(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B45:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B54;
        if ((w9 & (1UL << 0)) != 0) goto B81;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B50;
        goto B51;

    B81:
        if ((w9 & (1UL << 0)) != 0) goto B51;

    B50:
        UnresolvedCall();

    B51:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B56;
        if ((w9 & (1UL << 0)) == 0) goto B45;
        goto B45;

    B54:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B55:
        Unity.Collections.NativeArray<__Il2CppFullySharedGenericStructType>.Dispose(/* … */);
        Unity.Collections.NativeArray<__Il2CppFullySharedGenericStructType>.Dispose(/* … */);
        Unity.Collections.NativeArray<__Il2CppFullySharedGenericStructType>.Dispose(/* … */);
        Unity.Collections.NativeArray<__Il2CppFullySharedGenericStructType>.Dispose(/* … */);
        return;

    B56:
        UnresolvedCall();

    B57:

    B58:
        UnresolvedCall();

    B59:
        UnresolvedCall();

    B60:
        UnresolvedCall();
        goto B71;
        goto B63;
        goto B63;

    B63:
        // cmp w1, #1
        if (ArmCondition.NE) goto B66;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B55;
        UnresolvedCall();

    B66:
        UnresolvedCall();
        goto B71;

    B67:
        // cmp w1, #1
        if (ArmCondition.NE) goto B70;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x23 == 0) goto B14;
        UnresolvedCall();

    B70:
        UnresolvedCall();

    B71:
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool IsCameraDitherTarget(int index, SiteObjectView siteObjectView)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        _ = UnityEngine.GameObject.activeInHierarchy;
        if (w0 == 0) goto B13;
        if (w8 == 0) goto B8;
        // cmp w21, #2
        if (ArmCondition.GE) goto B9;
        goto B12;

    B8:
        UnresolvedCall();
        // cmp w21, #2
        if (ArmCondition.LT) goto B12;

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = UnityEngine.Time.frameCount;
        // cmp w9, w8
        if (ArmCondition.NE) goto B14;

    B12:

    B13:
        return Result();

    B14:
        return Result();

    B15:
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
        if (x0 == 0) goto B36;
        if (x20 == 0) goto B32;
        if (x9 == 0) goto B36;
        if (x9 == 0) goto B9;
        if (w8 == 0) goto B10;

    B7:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        goto B32;

    B9:
        if (w8 != 0) goto B7;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B32;

    B11:
        if (x21 == 0) goto B36;
        _ = UnityEngine.Camera.worldToCameraMatrix;
        _ = Mysekai.PlayerAvatarPresenter.Position;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B36;
        _ = UnityEngine.Transform.position;
        UnityEngine.Matrix4x4.op_Multiply(/* … */);
        _ = UnityEngine.Camera.nearClipPlane;
        if (x8 == 0) goto B36;
        if (x9 == 0) goto B36;
        if (x0 == 0) goto B36;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B20;

    B17:
        if (x24 == 0) goto B33;

    B19:

    B20:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        if ((w9 & (1UL << 0)) != 0) goto B45;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B45:
        if ((w9 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        Mysekai.Site.SiteObjectDitherCalculation.IsCameraDitherTarget(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        if (x24 == 0) goto B34;
        goto B19;

    B29:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B30:
        if (x8 == 0) goto B36;
        Mysekai.Site.SiteObjectDitherCalculation.ExecuteDitherCalculation(/* … */);

    B32:
        return;

    B33:
        UnresolvedCall();
        goto B35;

    B34:
        UnresolvedCall();

    B35:

    B36:
        UnresolvedCall();
        goto B40;
        goto B40;
        goto B40;
        goto B40;

    B40:
        // cmp w1, #1
        if (ArmCondition.NE) goto B43;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x23 == 0) goto B30;
        UnresolvedCall();

    B43:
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

    private static JobHandle RunRaycastJob(Camera camera, PlayerAvatarPresenter avatar, int numObjects, NativeArray<SiteObjectDitherCalculation.OBB> obbs, NativeArray<bool> outRaycastResults)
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
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B2;
        // cmp w8, #0
        return Result();

    B2:
        UnresolvedCall();
    }

    private HashSet<SiteObjectView> get_SiteObjectViewList()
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
