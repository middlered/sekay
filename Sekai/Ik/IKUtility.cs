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
        if ((w9 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B10:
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
        goto B27;
        goto B27;

    B27:
        // cmp w1, #1
        if (ArmCondition.NE) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B15;
        UnresolvedCall();

    B30:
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
        if (w8 == 0) goto B17;
        if (x23 != 0) goto B21;
        goto B18;

    B17:
        UnresolvedCall();
        if (x23 != 0) goto B21;

    B18:
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B21:
        System.Array.Find<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B24;
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 != 0) goto B25;
        goto B42;

    B24:
        UnresolvedCall();
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 == 0) goto B42;

    B25:
        _ = UnityEngine.SkinnedMeshRenderer.bones;
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        if (x22 != 0) goto B31;
        if (w9 != 0) goto B30;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B31:
        System.Array.Find<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B34;
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 != 0) goto B35;
        goto B42;

    B34:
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
        if (w0 != 0) goto B8;
        goto B55;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 == 0) goto B55;

    B8:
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
        if (w8 == 0) goto B17;
        if (x28 != 0) goto B21;
        goto B18;

    B17:
        UnresolvedCall();
        if (x28 != 0) goto B21;

    B18:
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B21:
        System.Array.Find<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B24;
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 != 0) goto B25;
        goto B55;

    B24:
        UnresolvedCall();
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 == 0) goto B55;

    B25:
        _ = UnityEngine.SkinnedMeshRenderer.bones;
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        if (x28 != 0) goto B31;
        if (w9 != 0) goto B30;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B31:
        System.Array.Find<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B34;
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 != 0) goto B35;
        goto B55;

    B34:
        UnresolvedCall();
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 == 0) goto B55;

    B35:
        if (x8 == 0) goto B56;
        _ = UnityEngine.Animations.Rigging.RigBuilder.layers;
        UnresolvedCall();
        CallConstructor<UnityEngine.Animations.Rigging.RigLayer>(/* … */);
        if (x28 == 0) goto B56;
        UnresolvedCall();
        if (x21 == 0) goto B56;
        UnityEngine.Animations.Rigging.RigConstraint<__Il2CppFullySharedGenericStructType, __Il2CppFullySharedGenericStructType, object>.set_weight(/* … */);
        _ = UnityEngine.Animations.Rigging.RigConstraint<__Il2CppFullySharedGenericStructType, __Il2CppFullySharedGenericStructType, object>.data;
        _ = UnityEngine.Animations.Rigging.RigConstraint<__Il2CppFullySharedGenericStructType, __Il2CppFullySharedGenericStructType, object>.data;
        _ = UnityEngine.Animations.Rigging.RigConstraint<__Il2CppFullySharedGenericStructType, __Il2CppFullySharedGenericStructType, object>.data;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();

    B40:
        UnresolvedCall();
        if (w8 == 0) goto B45;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if ((w8 & (1UL << 0)) != 0) goto B43;

    B42:
        UnresolvedCall();

    B43:
        UnresolvedCall();
        if (w8 == 0) goto B47;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        goto B48;

    B45:
        if ((w8 & (1UL << 0)) == 0) goto B42;
        goto B43;

    B47:

    B48:
        _ = UnityEngine.Animations.Rigging.RigConstraint<__Il2CppFullySharedGenericStructType, __Il2CppFullySharedGenericStructType, object>.data;
        UnityEngine.Animations.Rigging.MultiAimConstraintData.set_limits(/* … */);
        _ = UnityEngine.Animations.Rigging.RigConstraint<__Il2CppFullySharedGenericStructType, __Il2CppFullySharedGenericStructType, object>.data;
        UnityEngine.Animations.Rigging.MultiAimConstraintData.set_constrainedXAxis(/* … */);
        _ = UnityEngine.Animations.Rigging.RigConstraint<__Il2CppFullySharedGenericStructType, __Il2CppFullySharedGenericStructType, object>.data;
        UnityEngine.Animations.Rigging.MultiAimConstraintData.set_constrainedYAxis(/* … */);
        _ = UnityEngine.Animations.Rigging.RigConstraint<__Il2CppFullySharedGenericStructType, __Il2CppFullySharedGenericStructType, object>.data;
        UnityEngine.Animations.Rigging.MultiAimConstraintData.set_constrainedZAxis(/* … */);
        if (x23 == 0) goto B56;
        _ = UnityEngine.GameObject.transform;
        UnresolvedCall();
        if (w8 != 0) goto B51;
        UnresolvedCall();

    B51:
        UnityEngine.Animations.Rigging.WeightedTransformArray.Add(/* … */);
        _ = UnityEngine.Animations.Rigging.RigConstraint<__Il2CppFullySharedGenericStructType, __Il2CppFullySharedGenericStructType, object>.data;
        UnresolvedCall();
        UnityEngine.Animations.Rigging.RigBuilder.Build(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x25 == 0) goto B56;
        _ = UnityEngine.Component.gameObject;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B56;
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
