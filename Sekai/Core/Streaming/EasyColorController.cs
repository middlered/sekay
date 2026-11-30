// Sekai.Core.Streaming.EasyColorController
namespace Sekai.Core.Streaming;

class EasyColorController
{
    public EasyColorController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Core.Streaming.EasyColorData>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void ApplyColorData()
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;

    B6:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        goto B16;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;

    B10:
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        goto B16;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;

    B14:
        if (w8 == 0) goto B19;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B20;

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        TailCall(UnityEngine.Debug.LogWarning);

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B16;

    B20:
        if (w8 == 0) goto B25;
        if (x8 == 0) goto B62;
        if (x8 == 0) goto B62;
        if (x9 == 0) goto B62;

    B25:
        if (w8 == 0) goto B30;
        if (x8 == 0) goto B62;
        if (x8 == 0) goto B62;
        if (x9 == 0) goto B62;

    B30:
        if (w8 == 0) goto B63;
        if (x8 == 0) goto B62;

    B33:
        if (x8 == 0) goto B62;
        // cmp w20, w8
        if (ArmCondition.GE) goto B63;
        if (x0 == 0) goto B62;
        // cmp w8, w20
        if (ArmCondition.LE) goto B63;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B62;
        if (x0 == 0) goto B62;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B62;
        if (x21 == 0) goto B62;
        if (x0 == 0) goto B62;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B62;
        if (x0 == 0) goto B62;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B62;
        if (x21 == 0) goto B62;
        if (x0 == 0) goto B62;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B62;
        if (x0 == 0) goto B62;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B62;
        if (x21 == 0) goto B62;
        if (x0 == 0) goto B62;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B62;
        if (x0 == 0) goto B62;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B62;
        if (x21 == 0) goto B62;
        if (x0 == 0) goto B62;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B62;
        if (x0 == 0) goto B62;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B62;
        if (x21 == 0) goto B62;
        Core.Rendering.RenderStagePointLight.set_Position(/* … */);
        if (x8 != 0) goto B33;

    B62:
        UnresolvedCall();

    B63:
        if (w8 == 0) goto B68;
        if (x8 == 0) goto B62;
        if (x8 == 0) goto B62;
        if (x9 == 0) goto B62;

    B68:
        if (w8 == 0) goto B85;
        if (x0 == 0) goto B62;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B71:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B84;
        if ((w9 & (1UL << 0)) != 0) goto B75;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B76;
        goto B77;

    B75:
        if ((w9 & (1UL << 0)) != 0) goto B77;

    B76:
        UnresolvedCall();

    B77:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B79;
        UnresolvedCall();

    B79:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B71;
        if (x8 == 0) goto B92;
        if (x8 == 0) goto B93;
        if (x20 == 0) goto B91;
        goto B71;

    B84:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B85:
        if (w8 == 0) goto B90;
        if (x8 == 0) goto B62;
        if (x8 == 0) goto B62;
        if (x0 == 0) goto B62;
        Core.Rendering.RenderCharacterRimLight.set_Vector(/* … */);

    B90:
        return;

    B91:
        UnresolvedCall();
        goto B94;

    B92:
        UnresolvedCall();
        goto B94;

    B93:
        UnresolvedCall();

    B94:
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;

    B100:
        // cmp w1, #1
        if (ArmCondition.NE) goto B103;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B85;
        UnresolvedCall();

    B103:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetUp()
    {
        // Generated implementations: 2, 56 bytes total.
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
        if (x8 == 0) goto B142;
        if (x20 == 0) goto B142;
        UnresolvedCall();
        if (w0 == 0) goto B9;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);

    B7:
        // cmp w8, #1
        if (ArmCondition.GE) goto B10;
        goto B14;

    B9:
        // cmp w8, #1
        if (ArmCondition.LT) goto B14;

    B10:

    B11:
        if (x8 == 0) goto B142;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B142;
        UnresolvedCall();
        // cmp w22, w8
        if (ArmCondition.LT) goto B11;

    B14:
        if (w8 == 0) goto B20;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B21;

    B16:
        if (w8 == 0) goto B24;

    B17:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B25;

    B18:
        if (x20 != 0) goto B28;
        goto B142;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B16;

    B21:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnityEngine.Object.FindObjectOfType<object>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B24:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B18;

    B25:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnityEngine.Object.FindObjectOfType<object>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B142;

    B28:
        UnresolvedCall();
        if (w0 == 0) goto B31;
        // cmp w2, #1
        if (ArmCondition.LT) goto B32;
        System.Array.Clear(/* … */);
        goto B32;

    B31:

    B32:
        if (w8 == 0) goto B37;
        UnityEngine.Object.FindObjectsOfType<object>(/* … */);
        if (w8 == 0) goto B38;

    B34:
        if (x21 == 0) goto B39;

    B35:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B42;
        goto B142;

    B37:
        UnresolvedCall();
        UnityEngine.Object.FindObjectsOfType<object>(/* … */);
        if (w8 != 0) goto B34;

    B38:
        UnresolvedCall();
        if (x21 != 0) goto B35;

    B39:
        if (w9 != 0) goto B41;
        UnresolvedCall();

    B41:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B142;

    B42:
        if (x9 == 0) goto B46;

    B44:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B47;
        if (ArmCondition.NE) goto B44;

    B46:
        UnresolvedCall();
        goto B48;

    B47:

    B48:
        CallIndirect(x8);

    B49:
        if (x20 == 0) goto B143;
        if (x9 == 0) goto B54;

    B52:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B55;
        if (ArmCondition.NE) goto B52;

    B54:
        UnresolvedCall();
        goto B56;

    B55:

    B56:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B66;
        if (x20 == 0) goto B144;
        if (x9 == 0) goto B62;

    B60:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B63;
        if (ArmCondition.NE) goto B60;

    B62:
        UnresolvedCall();
        goto B64;

    B63:

    B64:
        CallIndirect(x8);
        if (x0 == 0) goto B145;
        UnresolvedCall();
        goto B49;

    B66:
        if (x21 == 0) goto B74;

    B67:
        if (x9 == 0) goto B71;

    B69:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B72;
        if (ArmCondition.NE) goto B69;

    B71:
        UnresolvedCall();
        goto B73;

    B72:

    B73:
        CallIndirect(x8);

    B74:
        if (x20 != 0) goto B150;
        // cmp w22, #9
        if (ArmCondition.EQ) goto B77;
        if (w22 != 0) goto B141;

    B77:
        if (w8 == 0) goto B81;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B82;

    B79:
        if (x20 != 0) goto B85;
        goto B142;

    B81:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B79;

    B82:
        if (w8 != 0) goto B84;
        UnresolvedCall();

    B84:
        UnityEngine.Object.FindObjectOfType<object>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B142;

    B85:
        UnresolvedCall();
        if (w0 == 0) goto B92;
        // cmp w2, #1
        if (ArmCondition.LT) goto B88;
        System.Array.Clear(/* … */);

    B88:
        if (w8 == 0) goto B93;

    B89:
        UnityEngine.Object.FindObjectsOfType<object>(/* … */);
        if (w8 == 0) goto B94;
        if (x21 != 0) goto B98;
        goto B95;

    B92:
        if (w8 != 0) goto B89;

    B93:
        UnresolvedCall();
        goto B89;

    B94:
        UnresolvedCall();
        if (x21 != 0) goto B98;

    B95:
        if (w9 != 0) goto B97;
        UnresolvedCall();

    B97:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B98:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B142;
        if (x9 == 0) goto B103;

    B101:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B104;
        if (ArmCondition.NE) goto B101;

    B103:
        UnresolvedCall();
        goto B105;

    B104:

    B105:
        CallIndirect(x8);

    B106:
        if (x20 == 0) goto B146;
        if (x9 == 0) goto B111;

    B109:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B112;
        if (ArmCondition.NE) goto B109;

    B111:
        UnresolvedCall();
        goto B113;

    B112:

    B113:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B123;
        if (x20 == 0) goto B147;
        if (x9 == 0) goto B119;

    B117:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B120;
        if (ArmCondition.NE) goto B117;

    B119:
        UnresolvedCall();
        goto B121;

    B120:

    B121:
        CallIndirect(x8);
        if (x0 == 0) goto B148;
        UnresolvedCall();
        goto B106;

    B123:
        if (x21 == 0) goto B131;

    B124:
        if (x9 == 0) goto B128;

    B126:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B129;
        if (ArmCondition.NE) goto B126;

    B128:
        UnresolvedCall();
        goto B130;

    B129:

    B130:
        CallIndirect(x8);

    B131:
        if (x20 != 0) goto B150;
        // cmp w22, #0xe
        if (ArmCondition.EQ) goto B134;
        if (w22 != 0) goto B141;

    B134:
        if (w8 == 0) goto B137;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B138;
        goto B141;

    B137:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B141;

    B138:
        if (w8 != 0) goto B140;
        UnresolvedCall();

    B140:
        UnityEngine.Object.FindObjectOfType<object>(/* … */);
        UnresolvedCall();

    B141:
        return;

    B142:
        UnresolvedCall();

    B143:
        UnresolvedCall();
        goto B149;

    B144:
        UnresolvedCall();
        goto B149;

    B145:
        UnresolvedCall();
        goto B149;

    B146:
        UnresolvedCall();
        goto B149;

    B147:
        UnresolvedCall();
        goto B149;

    B148:
        UnresolvedCall();

    B149:

    B150:
        UnresolvedCall();
        goto B159;
        goto B159;
        goto B159;
        goto B159;
        goto B164;
        goto B164;
        goto B164;
        goto B164;
        goto B159;

    B159:
        // cmp w1, #1
        if (ArmCondition.NE) goto B162;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B124;
        goto B131;

    B162:
        UnresolvedCall();
        goto B168;
        goto B164;

    B164:
        // cmp w1, #1
        if (ArmCondition.NE) goto B167;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B67;
        goto B74;

    B167:
        UnresolvedCall();

    B168:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void Start()
    {
        TailCall(Sekai.Core.Streaming.EasyColorController.SetUp);
    }

    private void Update()
    {
        if (w8 == 0) goto B2;

    B1:
        return;

    B2:
        if (w8 == 0) goto B1;
        TailCall(Sekai.Core.Streaming.EasyColorController.ApplyColorData);
    }

}
