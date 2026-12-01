// Sekai.Extensions.GameObjectExtensions
namespace Sekai.Extensions;

class GameObjectExtensions
{
    Il2CppObject* Sekai_Extensions_GameObjectExtensions__GetComponentOrAdd_object_ (UnityEngine_GameObject_o* obj, System_Type_o* type, const MethodInfo_4682990* method) // Native signature
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x21 == 0) goto B23;
        UnityEngine.GameObject.GetComponent(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x23 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B24;
        if (w8 == 0) goto B14;

    B11:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B15;

    B12:
        return Result();

    B13:
        if (w8 != 0) goto B11;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B12;

    B15:
        UnityEngine.GameObject.AddComponent(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        if (x20 == 0) goto B22;
        UnresolvedCall();
        if (x0 != 0) goto B12;
        UnresolvedCall();

    B22:
        return Result();

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
    }

    Il2CppObject* Sekai_Extensions_GameObjectExtensions__GetComponentOrAdd_object_ (UnityEngine_GameObject_o* obj, const MethodInfo_46828B8* method) // Native signature
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x19 == 0) goto B9;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B8;

    B6:
        TailCall(UnityEngine.GameObject.AddComponent<object>);

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    public static void RemoveComponentIfExists<T>(GameObject obj)
    {
        if (x8 != 0) goto B15;
        UnresolvedCall();
        if (x8 != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B6:
        if (w8 == 0) goto B10;
        TailCall(UnityEngine.Object.Destroy);

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B9:
        return;

    B10:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);

    B11:
        UnresolvedCall();
    }

    public static void SetLayer(GameObject gameObject, int layer, bool needSetChildren = true)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B39;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B39;

    B6:
        if (x20 == 0) goto B45;
        UnityEngine.GameObject.set_layer(/* … */);
        if (w21 == 0) goto B39;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B45;
        UnityEngine.Transform.GetEnumerator(/* … */);

    B10:
        if (x20 == 0) goto B41;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B17;

    B16:

    B17:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        if (x20 == 0) goto B42;
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        CallIndirect(x8);
        if (x0 == 0) goto B43;
        // cmp w10, w9
        if (ArmCondition.LO) goto B40;
        // cmp x8, x1
        if (ArmCondition.NE) goto B40;
        _ = UnityEngine.Component.gameObject;
        Extensions.GameObjectExtensions.SetLayer(/* … */);
        goto B10;

    B29:

    B30:
        UnresolvedCall();
        if (x0 == 0) goto B38;
        if (x9 == 0) goto B57;

    B33:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B36;
        if (ArmCondition.NE) goto B33;

    B57:
        UnresolvedCall();
        goto B58;

    B36:

    B58:
        CallIndirect(x9);

    B38:
        if (x19 != 0) goto B46;

    B39:
        return;

    B40:
        UnresolvedCall();
        goto B44;

    B41:
        UnresolvedCall();
        goto B44;

    B42:
        UnresolvedCall();
        goto B44;

    B43:
        UnresolvedCall();

    B44:

    B45:
        UnresolvedCall();

    B46:
        UnresolvedCall();
        goto B52;
        goto B52;
        goto B52;
        goto B52;
        goto B52;
        goto B52;

    B52:
        // cmp w1, #1
        if (ArmCondition.NE) goto B55;
        UnresolvedCall();
        UnresolvedCall();
        goto B30;

    B55:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
