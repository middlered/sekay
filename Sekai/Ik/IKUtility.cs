// Sekai.Ik.IKUtility
namespace Sekai.Ik;

class IKUtility
{
    public static bool ReSetupCharacterLookAtIK(GameObject modelTop, in IKUtility.LookAtIKSetupDescription desc)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B25;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B25;
        _ = UnityEngine.Animations.Rigging.RigBuilder.layers;
        if (x0 == 0) goto B25;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B31:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B24;
        UnityEngine.Animations.Rigging.RigLayer.Reset(/* … */);
        goto B6;

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        _ = UnityEngine.Animations.Rigging.RigBuilder.layers;
        if (x0 == 0) goto B25;
        UnresolvedCall();
        if (w0 == 0) goto B19;
        // cmp w2, #1
        if (ArmCondition.LT) goto B20;
        System.Array.Clear(/* … */);
        goto B20;

    B19:

    B20:
        UTJ.GameObjectExtensions.GameObjectUtil.FindChildByName(/* … */);
        if (x0 == 0) goto B25;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        _ = UnityEngine.Component.gameObject;
        UTJ.GameObjectExtensions.GameObjectUtil.FindChildByName(/* … */);
        if (x0 == 0) goto B25;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        _ = UnityEngine.Component.gameObject;
        UTJ.GameObjectExtensions.GameObjectUtil.FindChildByName(/* … */);
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        Ik.IKUtility.SetupCharacterLookAtIKCore(/* … */);
        return Result();

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        goto B32;
        goto B32;

    B32:
        // cmp w1, #1
        if (ArmCondition.NE) goto B35;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B15;
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static bool SetupCharacterLookAtIK(GameObject modelTop, in IKUtility.LookAtIKSetupDescription desc)
    {
        // Generated implementations: 2, 192 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B43;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B43;
        UnityEngine.Transform.Find(/* … */);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 != 0) goto B8;
        goto B42;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 == 0) goto B42;

    B8:
        if (x21 == 0) goto B43;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 != 0) goto B13;
        goto B42;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 == 0) goto B42;

    B13:
        if (x21 == 0) goto B43;
        _ = UnityEngine.SkinnedMeshRenderer.bones;
        if (w9 == 0) goto B46;
        if (x1 != 0) goto B50;
        goto B47;

    B46:
        UnresolvedCall();
        if (x1 != 0) goto B50;

    B47:
        if (w10 != 0) goto B49;
        UnresolvedCall();

    B49:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B50:
        System.Array.Find<__Il2CppFullySharedGenericType>(/* … */);
        if (w9 == 0) goto B52;
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 != 0) goto B53;
        goto B42;

    B52:
        UnresolvedCall();
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 == 0) goto B42;

    B53:
        _ = UnityEngine.SkinnedMeshRenderer.bones;
        if (w9 != 0) goto B55;
        UnresolvedCall();

    B55:
        if (x1 != 0) goto B59;
        if (w10 != 0) goto B58;
        UnresolvedCall();

    B58:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B59:
        System.Array.Find<__Il2CppFullySharedGenericType>(/* … */);
        if (w9 == 0) goto B61;
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 != 0) goto B35;
        goto B42;

    B61:
        UnresolvedCall();
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 == 0) goto B42;

    B35:
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x23 == 0) goto B43;
        _ = UnityEngine.GameObject.transform;
        _ = UnityEngine.GameObject.transform;
        if (x22 == 0) goto B43;
        UnityEngine.Transform.SetParent(/* … */);
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x24 == 0) goto B43;
        _ = UnityEngine.GameObject.transform;
        _ = UnityEngine.GameObject.transform;
        if (x25 == 0) goto B43;
        UnityEngine.Transform.SetParent(/* … */);
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x25 == 0) goto B43;
        _ = UnityEngine.GameObject.transform;
        _ = UnityEngine.GameObject.transform;
        if (x26 == 0) goto B43;
        UnityEngine.Transform.SetParent(/* … */);
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        Ik.IKUtility.SetupCharacterLookAtIKCore(/* … */);

    B42:
        return Result();

    B43:
        UnresolvedCall();
    }

    public static bool SetupCharacterLookAtIKCore(GameObject modelTop, in IKUtility.LookAtIKSetupDescription desc, RigBuilder rigBuilder, Rig rig, MultiAimConstraint multiAimConstraint, GameObject lookAtTargetObject, LookAtCore lookAtCore)
    {
        // Generated implementations: 2, 192 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B56;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B56;
        UnityEngine.Transform.Find(/* … */);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 != 0) goto B57;
        goto B55;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 == 0) goto B55;

    B57:
        if (x25 == 0) goto B56;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 != 0) goto B13;
        goto B55;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 == 0) goto B55;

    B13:
        if (x27 == 0) goto B56;
        _ = UnityEngine.SkinnedMeshRenderer.bones;
        if (w9 == 0) goto B60;
        if (x1 != 0) goto B31;
        goto B61;

    B60:
        UnresolvedCall();
        if (x1 != 0) goto B31;

    B61:
        if (w10 != 0) goto B63;
        UnresolvedCall();

    B63:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B31:
        System.Array.Find<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B24;
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 != 0) goto B64;
        goto B55;

    B24:
        UnresolvedCall();
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 == 0) goto B55;

    B64:
        _ = UnityEngine.SkinnedMeshRenderer.bones;
        if (w9 != 0) goto B66;
        UnresolvedCall();

    B66:
        if (x1 != 0) goto B70;
        if (w10 != 0) goto B69;
        UnresolvedCall();

    B69:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B70:
        System.Array.Find<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B72;
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 != 0) goto B73;
        goto B55;

    B72:
        UnresolvedCall();
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 == 0) goto B55;

    B73:
        if (x24 == 0) goto B56;
        _ = UnityEngine.Animations.Rigging.RigBuilder.layers;
        UnresolvedCall();
        CallConstructor<UnityEngine.Animations.Rigging.RigLayer>(/* … */);
        if (x27 == 0) goto B56;
        UnresolvedCall();
        if (x21 == 0) goto B56;
        UnityEngine.Animations.Rigging.RigConstraint<__Il2CppFullySharedGenericStructType, __Il2CppFullySharedGenericStructType, object>.set_weight(/* … */);
        _ = UnityEngine.Animations.Rigging.RigConstraint<__Il2CppFullySharedGenericStructType, __Il2CppFullySharedGenericStructType, object>.data;
        _ = UnityEngine.Animations.Rigging.RigConstraint<__Il2CppFullySharedGenericStructType, __Il2CppFullySharedGenericStructType, object>.data;
        _ = UnityEngine.Animations.Rigging.RigConstraint<__Il2CppFullySharedGenericStructType, __Il2CppFullySharedGenericStructType, object>.data;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B77;
        UnresolvedCall();

    B77:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B79;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        goto B80;

    B79:

    B80:
        if ((w8 & (1UL << 0)) != 0) goto B81;
        UnresolvedCall();

    B81:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B47;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        goto B82;

    B47:

    B82:
        _ = UnityEngine.Animations.Rigging.RigConstraint<__Il2CppFullySharedGenericStructType, __Il2CppFullySharedGenericStructType, object>.data;
        UnityEngine.Animations.Rigging.MultiAimConstraintData.set_limits(/* … */);
        _ = UnityEngine.Animations.Rigging.RigConstraint<__Il2CppFullySharedGenericStructType, __Il2CppFullySharedGenericStructType, object>.data;
        UnityEngine.Animations.Rigging.MultiAimConstraintData.set_constrainedXAxis(/* … */);
        _ = UnityEngine.Animations.Rigging.RigConstraint<__Il2CppFullySharedGenericStructType, __Il2CppFullySharedGenericStructType, object>.data;
        UnityEngine.Animations.Rigging.MultiAimConstraintData.set_constrainedYAxis(/* … */);
        _ = UnityEngine.Animations.Rigging.RigConstraint<__Il2CppFullySharedGenericStructType, __Il2CppFullySharedGenericStructType, object>.data;
        UnityEngine.Animations.Rigging.MultiAimConstraintData.set_constrainedZAxis(/* … */);
        if (x25 == 0) goto B56;
        _ = UnityEngine.GameObject.transform;
        UnresolvedCall();
        if (w8 != 0) goto B84;
        UnresolvedCall();

    B84:
        UnityEngine.Animations.Rigging.WeightedTransformArray.Add(/* … */);
        _ = UnityEngine.Animations.Rigging.RigConstraint<__Il2CppFullySharedGenericStructType, __Il2CppFullySharedGenericStructType, object>.data;
        UnresolvedCall();
        UnityEngine.Animations.Rigging.RigBuilder.Build(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x27 == 0) goto B56;
        _ = UnityEngine.Component.gameObject;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B56;
        _ = UnityEngine.Component.gameObject;
        UnresolvedCall();
        if (x19 == 0) goto B56;
        Ik.LookAtCore.Setup(/* … */);

    B55:
        return Result();

    B56:
        UnresolvedCall();
    }

}
