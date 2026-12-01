// Sekai.Extensions.ComponentExtensions
namespace Sekai.Extensions;

class ComponentExtensions
{
    public static T AddComponent<T>(GameObject self, T other)
    {
        if (x8 != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B10;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnityEngine.Debug.LogError(/* … */);
        return Result();

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B10:
        TailCall(Sekai.Extensions.ComponentExtensions.CopyFrom<object>);

    B11:
        UnresolvedCall();
    }

    public static T CopyFrom<T>(T self, T other)
    {
        if (x8 != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B5;

    B2:
        if (w8 == 0) goto B6;

    B3:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B9;

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B7:
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B13;

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnityEngine.Debug.LogError(/* … */);
        return Result();

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B9;

    B13:
        if (x21 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        TailCall(Sekai.Extensions.ComponentExtensions.CopyTo<object>);

    B15:
        UnresolvedCall();
    }

    public static T CopyTo<T>(T self, GameObject target)
    {
        if (x8 != 0) goto B3;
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
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x19 == 0) goto B53;
        System.Object.GetType(/* … */);
        Extensions.GameObjectExtensions.GetComponentOrAdd<object>(/* … */);
        if (x21 == 0) goto B53;
        System.Type.GetFields(/* … */);
        if (x0 == 0) goto B53;
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;
        goto B9;

    B8:
        // cmp w24, w8
        if (ArmCondition.GE) goto B12;

    B9:
        if (x23 == 0) goto B53;
        _ = System.Reflection.FieldInfo.IsStatic;
        if ((w0 & (1UL << 0)) != 0) goto B8;
        CallIndirect(x9);
        System.Reflection.FieldInfo.SetValue(/* … */);
        goto B8;

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        System.Type.GetTypeFromHandle(/* … */);
        System.Type.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B18;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        System.Type.GetTypeFromHandle(/* … */);
        System.Type.op_Equality(/* … */);
        if (w0 == 0) goto B38;

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        System.Type.GetTypeFromHandle(/* … */);
        System.Type.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B25;
        // cmp w11, w10
        if (ArmCondition.LO) goto B26;

    B22:
        // cmp x8, x9
        if (w8 != 0) goto B27;

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B28;
        goto B38;

    B25:
        // cmp w11, w10
        if (ArmCondition.HS) goto B22;

    B26:
        if (w8 == 0) goto B23;

    B27:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B38;

    B28:
        if (x22 == 0) goto B53;
        if (x0 == 0) goto B53;
        _ = UnityEngine.Sprite.texture;
        if (x0 == 0) goto B53;
        _ = UnityEngine.Texture2D.format;
        if (w9 == 0) goto B56;
        UnityEngine.Experimental.Rendering.GraphicsFormatUtility.IsCrunchFormat(/* … */);
        if (w0 != 0) goto B35;
        goto B40;

    B56:
        UnresolvedCall();
        UnityEngine.Experimental.Rendering.GraphicsFormatUtility.IsCrunchFormat(/* … */);
        if (w0 == 0) goto B40;

    B35:
        if (x0 == 0) goto B53;
        _ = UnityEngine.Sprite.texture;
        if (x0 == 0) goto B53;
        CallIndirect(x9);
        if ((w0 & (1UL << 0)) == 0) goto B40;

    B38:
        System.Type.GetProperties(/* … */);
        if (x0 != 0) goto B41;
        goto B53;

    B40:
        System.Type.GetProperties(/* … */);
        if (x0 == 0) goto B53;

    B41:
        // cmp w8, #1
        if (ArmCondition.LT) goto B52;
        goto B58;

    B57:
        // cmp w25, w8
        if (ArmCondition.GE) goto B52;

    B58:
        if (x23 == 0) goto B53;
        CallIndirect(x9);
        if (w0 == 0) goto B57;
        CallIndirect(x9);
        if (w0 == 0) goto B57;
        CallIndirect(x9);
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B57;
        if ((w24 & (1UL << 0)) != 0) goto B50;
        CallIndirect(x9);
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B57;

    B50:
        CallIndirect(x9);
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B57;
        CallIndirect(x9);
        CallIndirect(x9);
        goto B57;
        // cmp w1, #1
        if (ArmCondition.NE) goto B65;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B63;
        UnresolvedCall();
        goto B57;

    B52:
        return Result();

    B53:
        UnresolvedCall();

    B63:
        UnresolvedCall();
        UnresolvedCall();
        goto B64;

    B64:
        UnresolvedCall();

    B65:
        UnresolvedCall();
        UnresolvedCall();
    }

}
