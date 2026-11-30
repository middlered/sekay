// Sekai.Mysekai.MoveUtility
namespace Sekai.Mysekai;

class MoveUtility
{
    private static void CalcMove(Transform transform, Vector3 targetPosition, float t, Vector3 startPosition)
    {
        if (w8 != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        // fcmp s1, s0
        if (ArmCondition.LE) goto B7;
        // fcmp s0, #0.0
        if (ArmCondition.EQ) goto B10;
        goto B13;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        // fcmp s0, #0.0
        if (ArmCondition.NE) goto B13;

    B10:
        // fcmp s2, #0.0
        if (ArmCondition.NE) goto B13;
        if (x19 != 0) goto B15;
        goto B16;

    B13:
        UnityEngine.Quaternion.LookRotation(/* … */);
        if (x19 == 0) goto B16;
        UnityEngine.Transform.set_rotation(/* … */);
        _ = UnityEngine.Transform.rotation;
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        UnityEngine.Transform.set_rotation(/* … */);

    B15:
        // fcmp s11, s0
        // fcmp s11, #0.0
        TailCall(UnityEngine.Transform.set_position);

    B16:
        UnresolvedCall();
    }

    private static void CalcMoveLerp(Transform transform, Vector3 targetPosition, float t, Vector3 startPosition)
    {
        if (x0 == 0) goto B14;
        // fcmp s11, s3
        // fcmp s11, #0.0
        _ = UnityEngine.Transform.position;
        if (w8 != 0) goto B3;
        UnresolvedCall();

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B8;
        // fcmp s12, #0.0
        if (ArmCondition.EQ) goto B11;
        goto B12;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        // fcmp s12, #0.0
        if (ArmCondition.NE) goto B12;

    B11:
        // fcmp s13, #0.0
        if (ArmCondition.EQ) goto B13;

    B12:
        _ = UnityEngine.Transform.rotation;
        UnityEngine.Quaternion.LookRotation(/* … */);
        UnityEngine.Quaternion.Lerp(/* … */);
        UnityEngine.Transform.set_rotation(/* … */);
        _ = UnityEngine.Transform.rotation;
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        UnityEngine.Transform.set_rotation(/* … */);

    B13:
        TailCall(UnityEngine.Transform.set_position);

    B14:
        UnresolvedCall();
    }

    public static bool CanNavmeshMoveTargetPosition(Vector3 fromPosition, Vector3 targetPosition, float threshold = 0.01)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UnityEngine.AI.NavMeshPath>(/* … */);
        UnityEngine.AI.NavMesh.CalculatePath(/* … */);
        if (w0 == 0) goto B9;
        if (x19 == 0) goto B12;
        _ = UnityEngine.AI.NavMeshPath.corners;
        ImprovedLinq.Last<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B10;
        if (w8 == 0) goto B11;

    B6:
        // fcmp s0, s8
        if (ArmCondition.MI) goto B8;
        UnityEngine.AI.NavMeshPath.ClearCorners(/* … */);
        goto B9;

    B8:

    B9:
        return Result();

    B10:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B11:
        UnresolvedCall();
        goto B6;

    B12:
        UnresolvedCall();
    }

    public static UniTask<AvatarMoveStatus> NoUseNavmeshMoveAsync(Transform transform, Vector3 targetPosition, float speed, CancellationToken ct)
    {
        // Async MoveNext: 948 bytes, 51 blocks, 15 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.Mysekai.MoveUtility.CalcMove x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Async call: UnityEngine.Time.get_deltaTime x1
        // Async call: UnityEngine.Time.get_time x3
        // Async call: UnityEngine.Transform.get_position x1
        // Async call: UnityEngine.Transform.set_position x1
        // Generated implementations: 2, 1040 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static UniTask<AvatarMoveStatus> NoUseNavmeshMoveLerpAsync(Transform transform, Vector3 targetPosition, float speed, CancellationToken ct)
    {
        // Async MoveNext: 948 bytes, 51 blocks, 15 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.Mysekai.MoveUtility.CalcMoveLerp x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Async call: UnityEngine.Time.get_deltaTime x1
        // Async call: UnityEngine.Time.get_time x3
        // Async call: UnityEngine.Transform.get_position x1
        // Async call: UnityEngine.Transform.set_position x1
        // Generated implementations: 2, 1040 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static Vector3 TryGetCanNavmeshTargetPosition(Vector3 fromPosition, Vector3 targetPosition)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UnityEngine.AI.NavMeshPath>(/* … */);

    B3:
        // cmn w20, #1
        if (ArmCondition.EQ) goto B11;
        UnityEngine.AI.NavMesh.SamplePosition(/* … */);
        _ = UnityEngine.AI.NavMeshHit.hit;
        if (w0 == 0) goto B6;
        _ = UnityEngine.AI.NavMeshHit.position;
        UnityEngine.AI.NavMesh.CalculatePath(/* … */);
        if (w0 != 0) goto B9;

    B6:
        // fcmp s0, s15
        // fcmp s0, #0.0
        // cmp w8, w21
        // ccmp w8, w21, #4, ne
        if (ArmCondition.EQ) goto B11;
        // cmp w8, w21
        if (ArmCondition.NE) goto B3;
        goto B11;

    B9:
        if (x19 == 0) goto B12;
        _ = UnityEngine.AI.NavMeshPath.corners;
        ImprovedLinq.Last<__Il2CppFullySharedGenericType>(/* … */);

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

}
