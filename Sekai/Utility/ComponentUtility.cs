// Sekai.Utility.ComponentUtility
namespace Sekai.Utility;

class ComponentUtility
{
    public static T AddComponentCopyFrom<T>(GameObject self, T other)
    {
        if (x8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        TailCall(Sekai.Utility.ComponentUtility.CopyFrom<object>);

    B4:
        UnresolvedCall();
    }

    public static T CopyFrom<T>(T self, T other)
    {
        if (x8 != 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B28;

    B25:
        if (w9 != 0) goto B27;

    B26:
        UnresolvedCall();

    B27:
        System.Type.GetTypeFromHandle(/* … */);
        if (x0 == 0) goto B24;
        System.Type.GetFields(/* … */);
        if (x0 == 0) goto B24;
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;
        goto B9;

    B8:
        // cmp w24, w8
        if (ArmCondition.GE) goto B12;

    B9:
        if (x23 == 0) goto B24;
        _ = System.Reflection.FieldInfo.IsStatic;
        if ((w0 & (1UL << 0)) != 0) goto B8;
        CallIndirect(x9);
        System.Reflection.FieldInfo.SetValue(/* … */);
        goto B8;

    B12:
        System.Type.GetProperties(/* … */);
        if (x0 == 0) goto B24;
        // cmp w8, #1
        if (ArmCondition.LT) goto B21;
        goto B16;

    B15:
        // cmp w23, w8
        if (ArmCondition.GE) goto B21;

    B16:
        if (x22 == 0) goto B24;
        CallIndirect(x9);
        if (w0 == 0) goto B15;
        CallIndirect(x9);
        if (w0 == 0) goto B15;
        CallIndirect(x9);
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;
        System.Reflection.PropertyInfo.GetValue(/* … */);
        System.Reflection.PropertyInfo.SetValue(/* … */);
        goto B15;

    B21:
        return Result();

    B28:
        UnresolvedCall();
        if (w9 != 0) goto B27;
        goto B26;

    B24:
        UnresolvedCall();
    }

    public static T GetOrAddComponentCopyFrom<T>(GameObject self, T other)
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x20 == 0) goto B12;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        goto B11;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;

    B8:
        if (x8 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnityEngine.GameObject.AddComponent<object>(/* … */);

    B11:
        Utility.ComponentUtility.CopyFrom<object>(/* … */);
        return Result();

    B12:
        UnresolvedCall();
    }

}
