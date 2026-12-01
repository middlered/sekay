// Sekai.Core.Streaming.TrolleyMobAvatarAimTarget
namespace Sekai.Core.Streaming;

class TrolleyMobAvatarAimTarget
{
    static TrolleyMobAvatarAimTarget()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public TrolleyMobAvatarAimTarget()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private AimConstraint AttachAimConstraint(GameObject mobAvatarObject)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B5;
        UnityEngine.Animations.AimConstraint.set_constraintActive(/* … */);
        UnityEngine.Animations.AimConstraint.set_rotationAxis(/* … */);
        UnityEngine.Animations.ConstraintSource.set_sourceTransform(/* … */);
        UnityEngine.Animations.ConstraintSource.set_weight(/* … */);
        UnityEngine.Animations.AimConstraint.AddSource(/* … */);
        UnityEngine.Animations.ConstraintSource.set_sourceTransform(/* … */);
        UnityEngine.Animations.ConstraintSource.set_weight(/* … */);
        UnityEngine.Animations.AimConstraint.AddSource(/* … */);
        UnityEngine.Animations.AimConstraint.set_locked(/* … */);
        return Result();

    B5:
        UnresolvedCall();
    }

    private bool BindingRuntime()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        _ = Core.Streaming.TrolleyMobAvatarAimTarget.StreamingLiveController;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B3:

    B24:
        return Result();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = Core.Streaming.TrolleyMobAvatarAimTarget.StreamingLiveController;
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B7:
        if (x20 == 0) goto B22;
        _ = Core.Streaming.StreamingLiveController.MusicManipulator;
        if (x0 == 0) goto B24;
        // cmp w11, w10
        if (ArmCondition.HS) goto B11;
        return Result();

    B11:
        // cmp x9, x8
        if (ArmCondition.EQ) goto B28;
        return Result();

    B28:
        if (w9 != 0) goto B30;
        UnresolvedCall();

    B30:
        Core.Streaming.StreamingLivePerformanceController.GetTimelineTrack<object>(/* … */);
        if (w9 != 0) goto B32;
        UnresolvedCall();

    B32:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        return Result();

    B19:
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        Core.Streaming.StreamingLivePerformanceController.BindTimeline<object>(/* … */);
        return Result();

    B22:
        UnresolvedCall();
    }

    private void ChangeMobAvatarAimNearestTrolleyRuntime(Transform mobAvatarTransform, AimConstraint aimConstraint, float weight)
    {
        if (x1 == 0) goto B3;
        _ = UnityEngine.Transform.position;
        // fcmp s0, #0.0
        UnityEngine.Animations.ConstraintSource.set_sourceTransform(/* … */);
        UnityEngine.Animations.ConstraintSource.set_weight(/* … */);
        if (x19 == 0) goto B3;
        UnityEngine.Animations.AimConstraint.SetSource(/* … */);
        return;

    B3:
        UnresolvedCall();
    }

    private void Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B14:
        return;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;

    B8:
        Core.Streaming.TrolleyMobAvatarAimTarget.SetupMobAvatarAimConstraintRuntime(/* … */);
        if (w0 == 0) goto B14;
        Core.Streaming.TrolleyMobAvatarAimTarget.BindingRuntime(/* … */);
        if (w0 == 0) goto B14;
        return;
    }

    private void LateUpdate()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        Core.Streaming.TrolleyMobAvatarAimTarget.UpdateAimConstraintActive(/* … */);
        Core.Streaming.TrolleyMobAvatarAimTarget.UpdateMobAvatarAimTrolley(/* … */);
        // fcmp s0, s1
        // fcmp s0, #0.0
        TailCall(Sekai.Core.Streaming.TrolleyMobAvatarAimTarget.UpdateMobAvatarAimStageRoot);

    B5:
        return;
    }

    private void OnDestroy()
    {
        Core.Streaming.TrolleyMobAvatarAimTarget.RemoveAimConstraint(/* … */);
        return;
    }

    private void OnDisable()
    {
        Core.Streaming.TrolleyMobAvatarAimTarget.RemoveAimConstraint(/* … */);
        return;
    }

    private void RemoveAimConstraint()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B43;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B6;

    B4:
        if (w8 == 0) goto B17;

    B5:
        UnityEngine.Object.Destroy(/* … */);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        if ((w9 & (1UL << 0)) != 0) goto B63;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B63:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B39;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        goto B4;

    B17:
        UnresolvedCall();
        goto B5;

    B18:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B19:
        if (x0 == 0) goto B43;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B21:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B32;
        if ((w9 & (1UL << 0)) != 0) goto B64;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B26;
        goto B27;

    B64:
        if ((w9 & (1UL << 0)) != 0) goto B27;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B40;
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        if (x21 == 0) goto B41;
        Core.Streaming.MobAvatar.ChangeDirection(/* … */);
        goto B21;

    B32:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B33:
        if (x19 == 0) goto B43;
        UnresolvedCall();
        if (w0 == 0) goto B37;
        // cmp w2, #1
        if (ArmCondition.LT) goto B38;
        System.Array.Clear(/* … */);
        goto B38;

    B37:

    B38:
        return;

    B39:
        UnresolvedCall();
        goto B42;

    B40:
        UnresolvedCall();
        goto B42;

    B41:
        UnresolvedCall();

    B42:

    B43:
        UnresolvedCall();
        goto B69;
        goto B66;
        goto B69;
        goto B66;
        goto B66;
        goto B66;
        goto B69;
        goto B69;
        goto B66;
        goto B69;

    B66:
        // cmp w1, #1
        if (ArmCondition.NE) goto B68;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B33;
        goto B61;

    B68:
        UnresolvedCall();
        goto B62;

    B69:
        // cmp w1, #1
        if (ArmCondition.NE) goto B60;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B19;

    B61:
        UnresolvedCall();

    B60:
        UnresolvedCall();

    B62:
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool SetupMobAvatarAimConstraintRuntime()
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
        _ = Core.Streaming.TrolleyMobAvatarAimTarget.MobAvatarManager;
        UnresolvedCall();
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B24;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;

    B6:
        if (x8 == 0) goto B32;
        if (x0 == 0) goto B32;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B9:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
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
        if (x21 == 0) goto B26;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.TryGetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.gameObject;
        Core.Streaming.TrolleyMobAvatarAimTarget.AttachAimConstraint(/* … */);
        UnresolvedCall();
        CallConstructor<Core.Streaming.TrolleyMobAvatarAimTarget.MobAvatarAimContraintInfo>(/* … */);
        if (x23 == 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B30;
        UnresolvedCall();
        goto B9;

    B23:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B24:
        return Result();

    B25:
        UnresolvedCall();
        goto B31;

    B26:
        UnresolvedCall();
        goto B31;

    B27:
        UnresolvedCall();
        goto B31;

    B28:
        UnresolvedCall();
        goto B31;

    B29:
        UnresolvedCall();
        goto B31;

    B30:
        UnresolvedCall();

    B31:

    B32:
        UnresolvedCall();
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;

    B51:
        // cmp w1, #1
        if (ArmCondition.NE) goto B54;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B24;
        UnresolvedCall();

    B54:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void Update()
    {
        TailCall(Sekai.Core.Streaming.TrolleyMobAvatarAimTarget.Initialize);
    }

    private void UpdateAimConstraintActive()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        if ((w9 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B29:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B18;
        if (x9 == 0) goto B31;

    B31:
        if (x0 == 0) goto B19;
        UnityEngine.Animations.AimConstraint.set_constraintActive(/* … */);
        goto B4;

    B16:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B17:
        return;

    B18:
        UnresolvedCall();
        goto B20;

    B19:
        UnresolvedCall();

    B20:

    B21:
        UnresolvedCall();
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
        if (x19 == 0) goto B17;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void UpdateMobAvatarAimStageRoot(float weight)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B28:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B15;
        UnityEngine.Animations.ConstraintSource.set_sourceTransform(/* … */);
        UnityEngine.Animations.ConstraintSource.set_weight(/* … */);
        if (x20 == 0) goto B16;
        UnityEngine.Animations.AimConstraint.SetSource(/* … */);
        goto B4;

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        return;

    B15:
        UnresolvedCall();
        goto B17;

    B16:
        UnresolvedCall();

    B17:

    B18:
        UnresolvedCall();
        goto B29;
        goto B29;
        goto B29;
        goto B29;
        goto B29;
        goto B29;

    B29:
        // cmp w1, #1
        if (ArmCondition.NE) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B14;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void UpdateMobAvatarAimTrolley(float weight)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B24:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B16;
        if (x9 == 0) goto B4;
        // cmp w10, #1
        if (ArmCondition.NE) goto B4;
        Core.Streaming.TrolleyMobAvatarAimTarget.ChangeMobAvatarAimNearestTrolleyRuntime(/* … */);
        goto B4;

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        return;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        goto B26;
        goto B26;
        goto B26;

    B26:
        // cmp w1, #1
        if (ArmCondition.NE) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B15;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private MobAvatarManager get_MobAvatarManager()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnityEngine.Object.FindObjectOfType<object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private StreamingLiveController get_StreamingLiveController()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnityEngine.Object.FindObjectOfType<object>(/* … */);
        UnresolvedCall();
        return Result();
    }

}
