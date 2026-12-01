// Sekai.Core.VirtualLive.LockOnModule
namespace Sekai.Core.VirtualLive;

class LockOnModule
{
    static LockOnModule()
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

    B2:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B14;
        if (w8 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #4
        if (ArmCondition.LS) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #5
        if (ArmCondition.LS) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B14;
        if (w8 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
    }

    public LockOnModule()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(System.Object..ctor);
    }

    public bool CheckAndSwapTargetIfSameCharacter(LockOnModule.TargetDescription desc)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #3
        if (ArmCondition.NE) goto B7;
        Core.VirtualLive.LockOnModule.IsSameCharacter(/* … */);
        if (w0 == 0) goto B6;
        Core.VirtualLive.LockOnModule.IsStageOut(/* … */);
        if (w0 == 0) goto B20;
        Core.VirtualLive.LockOnModule.SetupNewTarget(/* … */);

    B6:
        return Result();

    B7:
        return Result();

    B20:
        if (w8 == 0) goto B23;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B24;
        goto B12;

    B23:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;

    B24:
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B12:
        Core.VirtualLive.LockOnModule.SetupNewTarget(/* … */);
        if (x20 == 0) goto B14;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        CallIndirect(x8);

    B14:
        return Result();

    B15:
        Core.VirtualLive.LockOnModule.SetupNewTarget(/* … */);
        if (x20 == 0) goto B17;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        CallIndirect(x8);

    B17:
        if (x8 == 0) goto B19;
        CallIndirect(x9);

    B19:
        return Result();
    }

    public bool ClearTarget(LockOnModule.ClearTargetType type)
    {
        if (w19 == 0) goto B2;
        Core.VirtualLive.LockOnModule.ClearTargetImpl(/* … */);

    B2:
        // cmp w19, #0
        return Result();
    }

    private void ClearTargetImpl(LockOnModule.ClearTargetType type)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B13;
        // cmp w20, #3
        if (ArmCondition.NE) goto B17;
        // cmp w9, #1
        if (ArmCondition.HI) goto B12;
        // cmp w8, #1
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x8 == 0) goto B9;
        CallIndirect(x9);

    B9:
        if (x8 == 0) goto B11;
        CallIndirect(x9);

    B11:

    B12:
        return;

    B13:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B23;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B12;
        // cmp w8, #4
        if (ArmCondition.NE) goto B22;
        UnresolvedCall();
        return;

    B17:
        if (x8 == 0) goto B19;
        CallIndirect(x9);

    B19:
        UnresolvedCall();
        if (x8 == 0) goto B21;
        CallIndirect(x9);

    B21:
        return;

    B22:

    B23:
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        if (x8 == 0) goto B27;
        CallIndirect(x9);

    B27:
        if (x8 == 0) goto B12;
        CallIndirect(x9);
        return;
    }

    public bool ForceLockOnCenter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.HI) goto B11;
        if (x0 == 0) goto B21;
        System.WeakReference<object>.TryGetTarget(/* … */);
        if (w0 == 0) goto B12;
        if (w8 == 0) goto B23;
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;

    B7:
        if (x0 == 0) goto B21;
        if (x0 == 0) goto B21;
        _ = UnityEngine.GameObject.transform;
        if (x0 != 0) goto B16;
        goto B21;

    B11:

    B12:
        return Result();

    B23:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.EQ) goto B7;

    B14:
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B21;

    B16:
        _ = UnityEngine.Transform.rotation;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x8 == 0) goto B20;
        CallIndirect(x9);

    B20:
        return Result();

    B21:
        UnresolvedCall();
    }

    public bool GetTargetPosition(float zoomRate, out Vector3 pos)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B27;
        System.WeakReference<object>.TryGetTarget(/* … */);
        if (w0 == 0) goto B27;
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        // cmp w9, #1
        if (ArmCondition.NE) goto B30;
        if (w9 == 0) goto B29;
        // cmp w8, #1
        if (ArmCondition.NE) goto B30;

    B9:
        UnityEngine.Quaternion.op_Multiply(/* … */);
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B23;
        _ = UnityEngine.Transform.position;
        goto B21;

    B27:
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();

    B28:
        goto B22;

    B29:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.EQ) goto B9;

    B30:
        UnityEngine.Quaternion.op_Multiply(/* … */);
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B23;
        _ = UnityEngine.Transform.position;

    B21:

    B22:
        return Result();

    B23:
        UnresolvedCall();
    }

    public bool HasTarget()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        System.WeakReference<object>.TryGetTarget(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return Result();

    B5:
        return Result();
    }

    public bool IsLockOnMode()
    {
        // cmp w8, #0
        return Result();
    }

    private bool IsSameCharacter(CharacterModel characterModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x19 == 0) goto B8;
        // cmp w8, w9
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public bool IsStageOut(CharacterModel characterModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B4;
        return Result();

    B4:
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B6:
        return Result();

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B8:
        if (x19 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B13;
        _ = UnityEngine.Transform.position;
        if (x20 == 0) goto B13;
        SekaiGlobalSpotLight.CheckInsideOnHorizontal(/* … */);
        return Result();

    B13:
        UnresolvedCall();
    }

    private bool IsTargetVisible(Rect rect, List<LockOnModule.CameraCheckJointParam> list)
    {
        if ((w8 & (1UL << 0)) != 0) goto B75;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B75:
        if (x8 == 0) goto B80;
        if (x0 == 0) goto B47;
        System.WeakReference<object>.TryGetTarget(/* … */);
        if (w0 == 0) goto B80;
        if (x8 == 0) goto B47;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) == 0) goto B82;

    B80:
        if (w8 == 0) goto B62;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B63;
        goto B46;

    B62:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B46;

    B63:
        if (x20 == 0) goto B46;
        if (x0 == 0) goto B47;
        System.WeakReference<object>.TryGetTarget(/* … */);
        if (w0 == 0) goto B84;
        if (x8 == 0) goto B47;
        if (x0 == 0) goto B47;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B47;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B47;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B47;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B65;
        UnresolvedCall();

    B65:
        if (w8 != 0) goto B66;
        UnresolvedCall();

    B66:
        // cmp w8, #1
        if (ArmCondition.NE) goto B67;
        // fcmp s11, s0
        if (ArmCondition.MI) goto B85;

    B67:
        if ((w8 & (1UL << 0)) == 0) goto B25;
        if (w8 == 0) goto B26;

    B22:
        // fcmp s11, s0
        if (ArmCondition.LE) goto B68;

    B23:
        goto B30;

    B82:
        Core.VirtualLive.LockOnModule.TrySwitchToAlternativeTarget(/* … */);
        goto B46;

    B25:
        UnresolvedCall();
        if (w8 != 0) goto B22;

    B26:
        UnresolvedCall();
        // fcmp s11, s0
        if (ArmCondition.GT) goto B23;

    B68:
        if ((w8 & (1UL << 0)) != 0) goto B69;
        UnresolvedCall();

    B69:

    B30:
        // fcmp s0, #0.0
        if (ArmCondition.EQ) goto B84;
        if (x0 == 0) goto B47;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B47;
        _ = UnityEngine.Transform.forward;
        // fcmp s0, #0.0
        if (ArmCondition.PL) goto B70;

    B84:

    B46:
        return Result();

    B85:
        goto B46;

    B70:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B35:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B44;
        if ((w9 & (1UL << 0)) != 0) goto B71;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B40;
        goto B41;

    B71:
        if ((w9 & (1UL << 0)) != 0) goto B41;

    B40:
        UnresolvedCall();

    B41:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B48;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Transform.rotation;
        UnityEngine.Quaternion.op_Multiply(/* … */);
        if (x0 == 0) goto B49;
        UnityEngine.Camera.WorldToViewportPoint(/* … */);
        // fcmp s0, s2
        if (ArmCondition.PL) goto B35;

    B44:
        UnresolvedCall();
        goto B46;

    B47:
        UnresolvedCall();

    B48:
        UnresolvedCall();
        goto B50;

    B49:
        UnresolvedCall();

    B50:
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;

    B57:
        // cmp w1, #1
        if (ArmCondition.NE) goto B60;
        UnresolvedCall();
        UnresolvedCall();
        goto B44;

    B60:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool IsTargeting(CharacterModel characterModel)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B3:

    B4:
        return Result();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B7:
        if (x0 == 0) goto B4;
        System.WeakReference<object>.TryGetTarget(/* … */);
        if (w0 == 0) goto B4;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnityEngine.Object.op_Equality(/* … */);
        return Result();
    }

    public void RequestClearTarget(LockOnModule.ClearTargetType type)
    {
        return;
    }

    public void SetLockOnDisableFlag(LockOnModule.LOCK_ON_DISABLE_BIT_FLAG type, bool flag)
    {
        // cmp w2, #0
        return;
    }

    public void SetTarget(LockOnModule.TargetDescription desc)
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
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (w8 != 0) goto B9;
        if (x8 == 0) goto B9;
        CallIndirect(x9);

    B9:
        if (x0 == 0) goto B16;
        System.WeakReference<object>.TryGetTarget(/* … */);
        if (w0 == 0) goto B16;
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B16;

    B13:
        if (x8 == 0) goto B18;
        CallIndirect(x9);
        goto B18;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B13;

    B16:
        Core.VirtualLive.LockOnModule.SetupNewTarget(/* … */);
        if (x20 == 0) goto B18;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        CallIndirect(x8);

    B18:
        return;
    }

    private void SetupNewTarget(LockOnModule.TargetDescription desc)
    {
        // Generated implementations: 3, 168 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B78;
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

    B78:
        UnresolvedCall();
        CallConstructor<System.WeakReference<object>>(/* … */);
        UnresolvedCall();
        if (x25 == 0) goto B124;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 != 0) goto B7;
        goto B61;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 == 0) goto B61;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x21 == 0) goto B124;
        // cmp w8, #1
        if (x22 == 0) goto B93;
        if (ArmCondition.LT) goto B92;
        goto B84;

    B83:
        // cmp x19, x8
        if (ArmCondition.GE) goto B92;

    B84:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        // cmp x19, x8
        if (ArmCondition.HS) goto B122;
        if (x25 == 0) goto B124;
        UnresolvedCall();
        _ = UnityEngine.SkinnedMeshRenderer.bones;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        System.Array.Find<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B89;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B83;
        goto B90;

    B89:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B83;

    B90:
        UnresolvedCall();
        UnresolvedCall();
        if (x26 == 0) goto B124;
        UnresolvedCall();
        goto B83;

    B92:
        goto B25;

    B93:
        if (ArmCondition.GE) goto B71;

    B25:
        if (w8 == 0) goto B96;
        if (x20 != 0) goto B97;
        goto B29;

    B96:
        UnresolvedCall();
        if (x20 == 0) goto B29;

    B97:
        if (w8 != 0) goto B99;
        UnresolvedCall();
        if (x20 == 0) goto B124;

    B99:
        // cmp w8, #1
        if (x22 == 0) goto B106;
        if (ArmCondition.LT) goto B23;
        goto B15;

    B13:
        UnresolvedCall();

    B14:
        // cmp x19, x8
        if (ArmCondition.GE) goto B23;

    B15:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        // cmp x19, x8
        if (ArmCondition.HS) goto B122;
        if (x25 == 0) goto B124;
        UnresolvedCall();
        _ = UnityEngine.SkinnedMeshRenderer.bones;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        System.Array.Find<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B20;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;
        goto B104;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B104:
        UnresolvedCall();
        UnresolvedCall();
        if (x26 != 0) goto B13;
        goto B124;

    B23:
        goto B29;

    B106:
        if (ArmCondition.GE) goto B121;

    B29:
        if (w8 != 0) goto B108;
        UnresolvedCall();

    B108:
        if (x21 == 0) goto B124;
        // cmp w8, #1
        if (x22 == 0) goto B117;
        if (ArmCondition.LT) goto B61;
        goto B113;

    B112:
        // cmp x27, x8
        if (ArmCondition.GE) goto B61;

    B113:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        // cmp x27, x8
        if (ArmCondition.HS) goto B122;
        if (x24 == 0) goto B124;
        UnresolvedCall();
        _ = UnityEngine.SkinnedMeshRenderer.bones;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        System.Array.Find<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B40;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B112;
        goto B116;

    B40:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B112;

    B116:
        UnresolvedCall();
        UnresolvedCall();
        if (x25 == 0) goto B124;
        UnresolvedCall();
        goto B112;

    B117:
        if (ArmCondition.GE) goto B73;

    B61:
        if (w8 == 0) goto B119;
        // cmp w8, #1
        if (ArmCondition.NE) goto B67;

    B63:
        if (x0 == 0) goto B124;
        _ = UnityEngine.GameObject.transform;
        if (x0 != 0) goto B68;
        goto B124;

    B119:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.EQ) goto B63;

    B67:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B124;

    B68:
        _ = UnityEngine.Transform.rotation;
        if (w8 != 0) goto B70;
        UnresolvedCall();

    B70:
        return;

    B71:
        goto B120;

    B73:

    B120:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (w8 == 0) goto B122;
        if (x19 == 0) goto B124;
        UnresolvedCall();
        UnresolvedCall();

    B121:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (w8 != 0) goto B123;

    B122:
        UnresolvedCall();

    B123:
        if (x19 != 0) goto B125;

    B124:
        UnresolvedCall();

    B125:
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool TryClearIfCharacterIdMismatch(CharacterModel model)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        if (x20 == 0) goto B11;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        // cmp w20, w8
        if (ArmCondition.NE) goto B8;

    B7:
        return Result();

    B8:
        if (w8 == 0) goto B10;
        Core.VirtualLive.LockOnModule.ClearTargetImpl(/* … */);

    B10:
        return Result();

    B11:
        UnresolvedCall();
    }

    public bool TryClearTarget(CharacterModel characterModel, LockOnModule.ClearTargetType type)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        System.WeakReference<object>.TryGetTarget(/* … */);
        if (w0 == 0) goto B7;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B7;
        Core.VirtualLive.LockOnModule.ClearTargetImpl(/* … */);

    B7:
        return Result();
    }

    private bool TrySwitchToAlternativeTarget(CharacterModel currentModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        CallIndirect(x9);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B9;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B7:
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;

    B9:

    B10:
        return Result();

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B12:
        if (x21 == 0) goto B23;
        if (x20 == 0) goto B23;
        UnresolvedCall();
        Core.VirtualLive.LockOnModule.SetupNewTarget(/* … */);
        // cmp w22, #1
        if (ArmCondition.NE) goto B18;
        // cmp w23, w20
        if (ArmCondition.NE) goto B18;
        if (x21 != 0) goto B21;
        goto B22;

    B18:
        // cmp w22, #2
        if (ArmCondition.NE) goto B20;
        goto B22;

    B20:
        if (x21 == 0) goto B22;

    B21:
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        CallIndirect(x8);

    B22:
        goto B10;

    B23:
        UnresolvedCall();
    }

    public void Update()
    {
        if ((w8 & (1UL << 0)) == 0) goto B118;
        // cmp w8, #1
        if (ArmCondition.NE) goto B119;

    B3:
        if (w8 == 0) goto B114;
        Core.VirtualLive.LockOnModule.ClearTargetImpl(/* … */);

    B114:
        // cmp w8, #2
        if (ArmCondition.LE) goto B120;

    B115:
        // cmp w8, #3
        if (ArmCondition.EQ) goto B124;
        // cmp w8, #4
        if (ArmCondition.NE) goto B110;
        if (x0 == 0) goto B111;
        System.WeakReference<object>.TryGetTarget(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B165;
        Core.VirtualLive.LockOnModule.IsStageOut(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B110;
        if (w8 != 0) goto B117;
        UnresolvedCall();

    B117:
        // cmp w8, #1
        if (ArmCondition.NE) goto B139;
        if (x0 == 0) goto B111;
        if (x0 == 0) goto B111;
        _ = UnityEngine.GameObject.transform;
        if (x0 != 0) goto B62;
        goto B111;

    B118:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.EQ) goto B3;

    B119:
        // cmp w8, #2
        if (ArmCondition.GT) goto B115;

    B120:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B126;
        // cmp w8, #2
        if (ArmCondition.NE) goto B110;
        if (x0 == 0) goto B111;
        System.WeakReference<object>.TryGetTarget(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B132;
        Core.VirtualLive.LockOnModule.TryClearIfCharacterIdMismatch(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B110;
        Core.VirtualLive.LockOnModule.IsStageOut(/* … */);
        if (w0 != 0) goto B128;
        // fcmp s8, #0.0
        if (ArmCondition.GT) goto B125;
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        Core.VirtualLive.LockOnModule.IsTargetVisible(/* … */);
        if (w0 == 0) goto B146;
        _ = UnityEngine.Time.deltaTime;
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        // fcmp s8, s0
        if (ArmCondition.LT) goto B110;
        if (x0 == 0) goto B111;
        System.WeakReference<object>.TryGetTarget(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B165;
        if (w8 != 0) goto B155;
        UnresolvedCall();

    B155:
        // cmp w8, #1
        if (ArmCondition.NE) goto B99;
        if (x0 == 0) goto B111;
        if (x0 == 0) goto B111;
        _ = UnityEngine.GameObject.transform;
        if (x0 != 0) goto B169;
        goto B111;

    B124:
        // fcmp s8, #0.0
        if (ArmCondition.LE) goto B110;

    B125:
        _ = UnityEngine.Time.deltaTime;
        goto B110;

    B126:
        if (x0 == 0) goto B111;
        System.WeakReference<object>.TryGetTarget(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B165;
        Core.VirtualLive.LockOnModule.TryClearIfCharacterIdMismatch(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B110;
        Core.VirtualLive.LockOnModule.IsStageOut(/* … */);
        if (w0 == 0) goto B158;

    B128:
        if (w8 == 0) goto B110;
        goto B167;

    B132:
        if (w8 == 0) goto B37;
        Core.VirtualLive.LockOnModule.ClearTargetImpl(/* … */);

    B37:
        UnresolvedCall();
        goto B110;

    B139:
        if (x0 == 0) goto B111;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B111;

    B62:
        _ = UnityEngine.Transform.rotation;
        if (w8 != 0) goto B142;
        UnresolvedCall();

    B142:
        // cmp w8, #1
        if (ArmCondition.NE) goto B66;
        if ((w8 & (1UL << 0)) == 0) goto B85;

    B66:
        if (x20 == 0) goto B68;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        CallIndirect(x8);

    B68:
        goto B110;

    B158:
        if (w8 != 0) goto B136;
        UnresolvedCall();

    B136:
        // cmp w9, #1
        if (ArmCondition.NE) goto B52;
        // fcmp s8, #0.0
        if (ArmCondition.LE) goto B69;
        _ = UnityEngine.Time.deltaTime;
        goto B163;

    B52:
        if (w9 != 0) goto B54;
        UnresolvedCall();

    B54:
        Core.VirtualLive.LockOnModule.IsTargetVisible(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B72;
        _ = UnityEngine.Time.deltaTime;
        if (w8 != 0) goto B57;
        UnresolvedCall();

    B57:
        // fcmp s8, s0
        if (ArmCondition.LT) goto B163;
        if (w8 == 0) goto B146;
        Core.VirtualLive.LockOnModule.ClearTargetImpl(/* … */);

    B146:
        goto B110;

    B85:
        if (x20 == 0) goto B162;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        CallIndirect(x8);

    B162:
        if (x8 == 0) goto B110;
        CallIndirect(x9);
        goto B110;

    B69:
        if (w9 != 0) goto B71;
        UnresolvedCall();

    B71:
        Core.VirtualLive.LockOnModule.IsTargetVisible(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B89;

    B72:

    B163:
        if (x0 == 0) goto B111;
        System.WeakReference<object>.TryGetTarget(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B165;
        if (w8 != 0) goto B147;
        UnresolvedCall();

    B147:
        // cmp w8, #1
        if (ArmCondition.NE) goto B80;
        if (x0 == 0) goto B111;
        if (x0 == 0) goto B111;
        _ = UnityEngine.GameObject.transform;
        if (x0 != 0) goto B82;
        goto B111;

    B165:
        if (w8 == 0) goto B110;

    B167:
        Core.VirtualLive.LockOnModule.ClearTargetImpl(/* … */);

    B110:
        return;

    B80:
        if (x0 == 0) goto B111;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B111;

    B82:
        _ = UnityEngine.Transform.rotation;
        if (w8 != 0) goto B168;
        UnresolvedCall();

    B168:
        UnityEngine.Quaternion.Slerp(/* … */);
        goto B110;

    B89:
        _ = UnityEngine.Time.deltaTime;
        if (w8 != 0) goto B91;
        UnresolvedCall();

    B91:
        // fcmp s8, s0
        if (ArmCondition.LT) goto B163;
        if (x8 == 0) goto B94;
        CallIndirect(x9);

    B94:
        if (x8 == 0) goto B96;
        CallIndirect(x9);

    B96:
        if (w8 != 0) goto B98;
        UnresolvedCall();

    B98:
        goto B149;

    B99:
        if (x0 == 0) goto B111;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B111;

    B169:
        _ = UnityEngine.Transform.rotation;
        if (x20 == 0) goto B103;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        CallIndirect(x8);

    B103:
        if (x8 == 0) goto B105;
        CallIndirect(x9);

    B105:
        if (w8 != 0) goto B107;
        UnresolvedCall();

    B107:

    B149:
        goto B110;

    B111:
        UnresolvedCall();
    }

    private SekaiGlobalSpotLight get_GlobalSpotLight()
    {
        return Result();
    }

    public bool get_IsLockOnDisableFlag()
    {
        // cmp w8, #0
        return Result();
    }

    public void set_GlobalSpotLight(SekaiGlobalSpotLight value)
    {
        TailCall(Unresolved);
    }

}
