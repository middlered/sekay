// Sekai.TransformUtility
namespace Sekai;

class TransformUtility
{
    public TransformUtility()
    {
        TailCall(System.Object..ctor);
    }

    public static int CompareOrder(Transform compareTransform, Transform[] compareParents, Transform comparedTransform)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B16;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B16;
        if (x20 == 0) goto B17;
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;

    B12:
        return Result();

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;

    B14:
        if (x19 == 0) goto B19;
        UnityEngine.Component.GetComponentsInParent<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Sekai.TransformUtility.CompareOrder);

    B16:
        UnresolvedCall();
        UnresolvedCall();
        goto B18;

    B17:
        UnresolvedCall();
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.NullReferenceException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();

    B19:
        UnresolvedCall();
    }

    public static int CompareOrder(Transform compareTransform, Transform[] compareParents, Transform comparedTransform, Transform[] comparedParents)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B32;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B32;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B32;
        if (x22 == 0) goto B34;
        if (x19 == 0) goto B34;
        if (x21 == 0) goto B33;
        CallIndirect(x9);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        goto B30;

    B14:
        if (ArmCondition.MI) goto B21;

    B16:
        // cmp w26, w8
        if (ArmCondition.HS) goto B31;
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B24;
        // cmp w26, #0
        if (ArmCondition.GT) goto B16;
        if (w8 != 0) goto B22;
        goto B25;

    B21:
        if (w8 == 0) goto B25;

    B22:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B26;

    B23:
        UnityEngine.Transform.IsChildOf(/* … */);
        // cmp w0, #0
        goto B30;

    B24:
        if (w8 != 0) goto B22;

    B25:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B23;

    B26:
        if (ArmCondition.LO) goto B31;
        if (x23 == 0) goto B33;
        UnityEngine.Transform.GetSiblingIndex(/* … */);
        if (x19 == 0) goto B33;
        UnityEngine.Transform.GetSiblingIndex(/* … */);
        // cmp w20, w0

    B30:
        return Result();

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
        goto B35;

    B33:
        UnresolvedCall();

    B34:
        UnresolvedCall();
        UnresolvedCall();

    B35:
        UnresolvedCall();
        CallConstructor<System.NullReferenceException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

}
