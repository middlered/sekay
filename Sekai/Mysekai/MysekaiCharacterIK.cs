// Sekai.Mysekai.MysekaiCharacterIK
namespace Sekai.Mysekai;

class MysekaiCharacterIK
{
    static MysekaiCharacterIK()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public MysekaiCharacterIK()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private Vector3 CalculateDirection(Vector3 targetPos)
    {
        if (x0 == 0) goto B11;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B11;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        // fcmp s2, s0
        if (ArmCondition.LE) goto B14;
        return Result();

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        return Result();

    B11:
        UnresolvedCall();
    }

    private void ClampBoneAngle()
    {
        if (x0 == 0) goto B5;
        UnityEngine.Animator.GetBoneTransform(/* … */);
        if (x0 == 0) goto B5;
        _ = UnityEngine.Transform.localEulerAngles;
        if (x0 == 0) goto B5;
        UnityEngine.Animator.GetBoneTransform(/* … */);
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Transform.set_localEulerAngles);

    B5:
        UnresolvedCall();
    }

    private void CullDeadZone(Vector3 characterForward, Vector3 toCurrentLookAt)
    {
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        // fcmp s0, s2
        if (ArmCondition.MI) goto B8;
        // fcmp s0, s1
        // fcmp s0, s2
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();

    B8:
        // fcmp s1, s0
        if (ArmCondition.LE) goto B16;
        // fcmp s0, s1
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        UnityEngine.Quaternion.AngleAxis(/* … */);
        UnityEngine.Quaternion.op_Multiply(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:

    B16:
        return;

    B19:
        UnresolvedCall();
    }

    public void DisableIK()
    {
        TailCall(Unresolved);
    }

    private float EaseOutCubic(float t)
    {
        // fcmp s0, s1
        // fcmp s0, #0.0
        return Result();
    }

    public void EnableIK()
    {
        return;
    }

    private List<Vector3> GenerateComplementPositions(Vector3 nextTargetPosition, Vector3 queueLastPosition)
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.position;
        UnresolvedCall();
        UnresolvedCall();
        // fcmp s0, s1
        if (ArmCondition.GE) goto B34;
        if (x21 == 0) goto B27;
        UnresolvedCall();
        goto B24;

    B34:
        if ((w8 & (1UL << 0)) == 0) goto B40;
        if (w8 == 0) goto B26;

    B9:
        if (x21 == 0) goto B27;

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B12;

    B35:

    B36:
        if (w8 == 0) goto B21;

    B11:
        Mysekai.MysekaiUtility.DrawRay(/* … */);

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B22;
        if ((w9 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B17;
        goto B38;

    B37:
        if ((w9 & (1UL << 0)) != 0) goto B38;

    B17:
        UnresolvedCall();

    B38:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();
        goto B35;

    B21:
        UnresolvedCall();
        goto B11;

    B22:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B23:

    B24:
        return Result();

    B40:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B26:
        UnresolvedCall();
        if (x21 != 0) goto B10;

    B27:
        UnresolvedCall();
        goto B30;
        goto B30;
        goto B30;

    B30:
        // cmp w1, #1
        if (ArmCondition.NE) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B23;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private CharacterIKWeightData GetCharacterIKWeightData(float current)
    {
        return Result();
    }

    private Vector3 GetStartPos()
    {
        if (x0 == 0) goto B4;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B4;
        _ = UnityEngine.Transform.forward;
        if (x0 == 0) goto B4;
        _ = UnityEngine.Transform.position;
        return Result();

    B4:
        UnresolvedCall();
    }

    private void LookForward()
    {
        if ((w8 & (1UL << 0)) == 0) goto B2;
        return;

    B2:
        if (x0 == 0) goto B6;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B6;
        _ = UnityEngine.Transform.forward;
        if (x0 == 0) goto B6;
        _ = UnityEngine.Transform.position;
        TailCall(Sekai.Mysekai.MysekaiCharacterIK.SetLookAtPosition);

    B6:
        UnresolvedCall();
    }

    private void NotTargetAnimatorIK()
    {
        TailCall(Sekai.Mysekai.MysekaiCharacterIK.LookForward);
    }

    private void OnAnimatorIK(int layerIndex)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B22;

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

    B22:
        // cmp w8, #1
        if (ArmCondition.NE) goto B23;
        if (x0 == 0) goto B21;
        UnityEngine.Animator.SetLookAtPosition(/* … */);

    B23:
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        Mysekai.MysekaiUtility.DrawRay(/* … */);
        // fcmp s0, s8
        // fcmp s0, #0.0
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;
        if (w8 == 0) goto B18;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B19;

    B16:
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, s8
        // fcmp s0, #0.0
        if (x0 == 0) goto B21;
        // fcmp s0, #0.0
        UnityEngine.Animator.SetLookAtWeight(/* … */);
        TailCall(Sekai.Mysekai.MysekaiCharacterIK.LookForward);

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B16;

    B19:
        _ = UnityEngine.Time.deltaTime;
        // fcmp s1, s0
        // fcmp s1, #0.0
        if (x0 == 0) goto B21;
        // fcmp s1, #0.0
        UnityEngine.Animator.SetLookAtWeight(/* … */);
        Mysekai.MysekaiCharacterIK.TargetAnimatorIK(/* … */);
        TailCall(Sekai.Mysekai.MysekaiCharacterIK.ClampBoneAngle);

    B21:
        UnresolvedCall();
    }

    public void ResetIK()
    {
        TailCall(Unresolved);
    }

    private Vector3 RotateAroundYAxis(float radius, Vector3 direction)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B3;
        _ = UnityEngine.Transform.position;
        return Result();

    B3:
        UnresolvedCall();
    }

    public void SetCharacterUnitID(int characterUnitID)
    {
        return;
    }

    public void SetIKTarget(Transform target)
    {
        Extensions.CancellationTokenSourceExtensions.SafeCreate(/* … */);
        TailCall(Unresolved);
    }

    public UniTask<bool> SetIKTargetAsync(Transform target, CancellationToken ct)
    {
        // Async MoveNext: 3020 bytes, 193 blocks, 86 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Timeout x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose x1
        // Async call: Sekai.Mysekai.MysekaiCharacterIK.LookForward x2
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x3
        // Async call: System.TimeSpan.FromSeconds x1
        // Generated implementations: 3, 3272 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void SetLookAtPosition(Vector3 targetPos)
    {
        if ((w8 & (1UL << 0)) != 0) goto B106;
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

    B106:
        if ((w8 & (1UL << 0)) != 0) goto B100;
        if (x0 == 0) goto B103;
        // cmp w8, #1
        if (ArmCondition.LT) goto B30;
        System.Linq.Enumerable.LastOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        Mysekai.MysekaiCharacterIK.GenerateComplementPositions(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B109;
        UnresolvedCall();

    B109:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        // fcmp s0, s1
        if (ArmCondition.LT) goto B31;
        if (x8 == 0) goto B103;
        // cmp w8, #0xa
        if (ArmCondition.LT) goto B11;
        Mysekai.MysekaiCharacterIK.LookForward(/* … */);

    B11:
        if (x20 == 0) goto B103;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        if ((w9 & (1UL << 0)) != 0) goto B111;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B111:
        if ((w9 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B24;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Enqueue(/* … */);
        goto B13;

    B21:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        goto B31;

    B24:
        UnresolvedCall();
        goto B27;
        goto B27;
        goto B27;

    B27:
        // cmp w1, #1
        if (ArmCondition.NE) goto B105;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 != 0) goto B104;
        if (x0 == 0) goto B103;

    B30:
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Enqueue(/* … */);

    B31:
        if (x0 == 0) goto B103;
        // cmp w8, #1
        if (ArmCondition.LT) goto B34;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Dequeue(/* … */);

    B34:
        if (x0 == 0) goto B103;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B114;
        UnresolvedCall();

    B114:
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        // fcmp s0, s1
        if (ArmCondition.NE) goto B42;
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B54;

    B39:
        System.Linq.Enumerable.LastOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        goto B55;

    B42:
        if (x0 == 0) goto B103;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B45;
        UnresolvedCall();

    B45:
        if (w8 != 0) goto B47;
        UnresolvedCall();

    B47:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B117;
        goto B52;

    B117:
        if ((w8 & (1UL << 0)) != 0) goto B118;
        UnresolvedCall();

    B118:

    B52:
        if (x0 == 0) goto B103;
        _ = UnityEngine.Transform.position;
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 != 0) goto B39;

    B54:

    B55:
        _ = UnityEngine.Time.deltaTime;
        if (w8 != 0) goto B119;
        UnresolvedCall();

    B119:
        // fcmp s0, s1
        // fcmp s0, #0.0
        // fcmp s0, s1
        // fcmp s0, #0.0
        if (x0 == 0) goto B103;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) == 0) goto B62;
        if (w8 == 0) goto B63;

    B60:
        if (x0 != 0) goto B64;
        goto B103;

    B62:
        UnresolvedCall();
        if (w8 != 0) goto B60;

    B63:
        UnresolvedCall();
        if (x0 == 0) goto B103;

    B64:
        _ = UnityEngine.Transform.forward;
        if (x0 == 0) goto B103;
        _ = UnityEngine.Transform.forward;
        if ((w8 & (1UL << 0)) != 0) goto B123;
        UnresolvedCall();

    B123:
        if (w8 != 0) goto B67;
        UnresolvedCall();

    B67:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B125;
        goto B72;

    B125:
        if ((w8 & (1UL << 0)) != 0) goto B71;
        UnresolvedCall();

    B71:

    B72:
        if (x0 == 0) goto B103;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B75;
        UnresolvedCall();

    B75:
        if (w8 != 0) goto B77;
        UnresolvedCall();

    B77:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B127;
        goto B128;

    B127:
        if ((w8 & (1UL << 0)) != 0) goto B81;
        UnresolvedCall();

    B81:

    B128:
        Mysekai.MysekaiCharacterIK.CullDeadZone(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B129;
        UnresolvedCall();

    B129:
        // fcmp s0, s2
        // fcmp s1, s0
        if (ArmCondition.MI) goto B97;
        if (x0 == 0) goto B103;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B132;
        UnresolvedCall();

    B132:
        if (w8 != 0) goto B88;
        UnresolvedCall();

    B88:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B134;
        goto B95;

    B134:
        if ((w8 & (1UL << 0)) != 0) goto B94;
        UnresolvedCall();

    B94:

    B95:
        if (x0 == 0) goto B103;
        _ = UnityEngine.Transform.position;

    B97:
        if (x0 == 0) goto B103;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B103;
        UnityEngine.Animator.SetLookAtPosition(/* … */);

    B100:
        return;

    B103:
        UnresolvedCall();

    B104:
        UnresolvedCall();

    B105:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetModelHipTransform(Transform modelTransform)
    {
        TailCall(Unresolved);
    }

    private void Start()
    {
        // Generated implementations: 1, 12 bytes total.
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

    B2:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B24;
        UnityEngine.Animator.GetBoneTransform(/* … */);
        UnresolvedCall();
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B14;

    B5:
        if (x8 == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B7:
        if (w8 == 0) goto B22;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        CP.LogUtility.LogError(/* … */);
        return;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B5;

    B14:
        if (x21 == 0) goto B24;
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.transform;
        UnresolvedCall();
        if (x0 == 0) goto B24;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B24;
        _ = UnityEngine.Transform.forward;
        if (x0 == 0) goto B24;
        _ = UnityEngine.Transform.position;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        CP.SystemUtility.DelayCall(/* … */);
        return;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B24:
        UnresolvedCall();
    }

    private void TargetAnimatorIK()
    {
        if (x0 == 0) goto B8;
        _ = UnityEngine.Transform.position;
        Mysekai.MysekaiCharacterIK.CalculateDirection(/* … */);
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B8;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B8;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B8;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B8;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B8;
        _ = UnityEngine.Transform.position;
        // fcmp s0, s1
        // fcmp s0, s2
        TailCall(Sekai.Mysekai.MysekaiCharacterIK.SetLookAtPosition);

    B8:
        UnresolvedCall();
    }

    public bool get_IsEnabledIK()
    {
        return Result();
    }

    public bool get_IsMovingAsync()
    {
        return Result();
    }

    public Transform get_Target()
    {
        return Result();
    }

    private void set_Target(Transform value)
    {
        TailCall(Unresolved);
    }

}
