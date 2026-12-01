// Sekai.Extensions.SerializableKeyPairHelper
namespace Sekai.Extensions;

class SerializableKeyPairHelper
{
    public static Dictionary<TKey, TValue> ToDictionary<TKey, TValue>(IEnumerable<SerializableKeyPair<TKey, TValue>> pairs)
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B57;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x9 == 0) goto B12;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B10;

    B12:
        UnresolvedCall();
        goto B14;

    B13:

    B14:
        CallIndirect(x8);
        if (x0 == 0) goto B55;
        goto B18;

    B16:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B17:
        if (x23 == 0) goto B55;

    B18:
        if (x9 == 0) goto B22;

    B20:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B20;

    B22:
        UnresolvedCall();
        goto B24;

    B23:

    B24:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B43;
        if (x23 == 0) goto B56;
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();

    B28:
        if (x9 == 0) goto B32;

    B30:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B30;

    B32:
        UnresolvedCall();
        goto B34;

    B33:

    B34:
        CallIndirect(x8);
        if (x23 == 0) goto B54;
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B54;
        if ((w9 & (1UL << 31)) != 0) goto B38;

    B38:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 != 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 31)) != 0) goto B41;

    B41:
        if ((w9 & (1UL << 31)) != 0) goto B16;
        goto B16;

    B43:
        if (x21 == 0) goto B51;

    B44:
        if (x9 == 0) goto B48;

    B46:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B49;
        if (ArmCondition.NE) goto B46;

    B48:
        UnresolvedCall();
        goto B50;

    B49:

    B50:
        CallIndirect(x8);

    B51:
        if (x20 != 0) goto B58;
        // cmp x9, x8
        if (ArmCondition.NE) goto B60;
        return Result();

    B54:
        UnresolvedCall();
        goto B59;

    B55:
        UnresolvedCall();
        goto B59;

    B56:
        UnresolvedCall();
        goto B59;

    B57:
        UnresolvedCall();

    B58:
        UnresolvedCall();

    B59:

    B60:
        UnresolvedCall();

    B61:
        UnresolvedCall();
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;

    B76:
        // cmp w1, #1
        if (ArmCondition.NE) goto B78;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B44;
        goto B51;

    B78:
        UnresolvedCall();
        goto B61;
        if (w1 == 0) goto B61;
        UnresolvedCall();
    }

}
