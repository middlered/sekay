// Sekai.Utility.ConstraintUtility
namespace Sekai.Utility;

class ConstraintUtility
{
    public static ParentConstraint AddParentConstraint(GameObject childObject, List<ConstraintSource> constraintSources, float totalWeight = 1, Vector3 transitionOffset, Vector3 rotationOffset, Vector3 translationAtRest, Vector3 rotationAtRest)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B8;

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Debug.LogError(/* … */);
        goto B22;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;

    B8:
        if (x20 == 0) goto B23;
        UnityEngine.GameObject.TryGetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B11:
        UnityEngine.GameObject.AddComponent<object>(/* … */);

    B12:
        if (x0 == 0) goto B23;
        UnityEngine.Animations.ParentConstraint.set_constraintActive(/* … */);
        if (x0 == 0) goto B23;
        UnityEngine.Animations.ParentConstraint.set_locked(/* … */);
        if (x0 == 0) goto B23;
        UnityEngine.Animations.ParentConstraint.set_weight(/* … */);
        if (x0 == 0) goto B23;
        UnityEngine.Animations.ParentConstraint.SetSources(/* … */);
        if (x0 == 0) goto B23;
        UnityEngine.Animations.ParentConstraint.SetTranslationOffset(/* … */);
        if (x0 == 0) goto B23;
        UnityEngine.Animations.ParentConstraint.SetRotationOffset(/* … */);
        if (x0 == 0) goto B23;
        UnityEngine.Animations.ParentConstraint.set_translationAtRest(/* … */);
        if (x0 == 0) goto B23;
        UnityEngine.Animations.ParentConstraint.set_rotationAtRest(/* … */);
        if (x0 == 0) goto B23;
        UnityEngine.Behaviour.set_enabled(/* … */);

    B22:
        return Result();

    B23:
        UnresolvedCall();
    }

    public static ParentConstraint AddParentConstraint(Transform childTransform, List<ConstraintSource> constraintSources, float totalWeight = 1, Vector3 transitionOffset, Vector3 rotationOffset, Vector3 translationAtRest, Vector3 rotationAtRest)
    {
        if (x0 == 0) goto B2;
        _ = UnityEngine.Component.gameObject;
        TailCall(Sekai.Utility.ConstraintUtility.AddParentConstraint);

    B2:
        UnresolvedCall();
    }

    public static void RemoveParentConstraint(GameObject childObject)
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x19 == 0) goto B23;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;
        goto B11;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B11:
        if (x20 == 0) goto B23;
        _ = UnityEngine.Animations.ParentConstraint.sourceCount;
        if (ArmCondition.MI) goto B24;

    B13:
        UnityEngine.Animations.ParentConstraint.RemoveSource(/* … */);
        // cmn w21, #1
        if (ArmCondition.NE) goto B13;

    B24:
        UnityEngine.Animations.ParentConstraint.set_constraintActive(/* … */);
        UnityEngine.Behaviour.set_enabled(/* … */);
        _ = UnityEngine.GameObject.transform;
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        if (x0 == 0) goto B23;
        UnityEngine.Transform.set_localPosition(/* … */);
        _ = UnityEngine.GameObject.transform;
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        if (x0 == 0) goto B23;
        UnityEngine.Transform.set_localRotation(/* … */);
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnityEngine.Object.Destroy(/* … */);
        return;

    B23:
        UnresolvedCall();
    }

    public static void RemoveParentConstraint(Transform childTransform)
    {
        if (x0 == 0) goto B2;
        _ = UnityEngine.Component.gameObject;
        TailCall(Sekai.Utility.ConstraintUtility.RemoveParentConstraint);

    B2:
        UnresolvedCall();
    }

}
