// Sekai.Core.XR.SekaiXRManager
namespace Sekai.Core.XR;

class SekaiXRManager
{
    private SekaiXRManager()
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (w8 == 0) goto B75;
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B4:
        if (w8 == 0) goto B10;

    B5:
        if (w8 == 0) goto B11;

    B6:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        goto B56;

    B75:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B10:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B56;

    B12:
        if (x20 == 0) goto B61;
        if (x8 == 0) goto B61;
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B61;
        if (x9 == 0) goto B77;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B79;
        if (ArmCondition.NE) goto B17;

    B77:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B22;
        goto B46;

    B79:
        CallIndirect(x9);
        if (x0 == 0) goto B46;

    B22:

    B23:
        if (x9 == 0) goto B27;

    B25:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B28;
        if (ArmCondition.NE) goto B25;

    B27:
        UnresolvedCall();
        goto B29;

    B28:

    B29:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B47;
        if (x20 == 0) goto B58;
        if (x9 == 0) goto B35;

    B33:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B36;
        if (ArmCondition.NE) goto B33;

    B35:
        UnresolvedCall();
        goto B37;

    B36:

    B37:
        CallIndirect(x8);
        if (x0 == 0) goto B57;
        if (x9 == 0) goto B42;

    B40:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B43;
        if (ArmCondition.NE) goto B40;

    B42:
        UnresolvedCall();
        goto B44;

    B43:

    B44:
        CallIndirect(x8);
        if (x21 == 0) goto B59;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x20 != 0) goto B23;

    B46:
        UnresolvedCall();
        goto B60;

    B47:
        if (x20 == 0) goto B55;

    B48:
        if (x9 == 0) goto B52;

    B50:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B53;
        if (ArmCondition.NE) goto B50;

    B52:
        UnresolvedCall();
        goto B54;

    B53:

    B54:
        CallIndirect(x8);

    B55:
        if (x19 != 0) goto B62;

    B56:
        return Result();

    B57:
        UnresolvedCall();
        goto B60;

    B58:
        UnresolvedCall();
        goto B60;

    B59:
        UnresolvedCall();

    B60:

    B61:
        UnresolvedCall();

    B62:
        UnresolvedCall();
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;

    B80:
        // cmp w1, #1
        if (ArmCondition.NE) goto B82;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B48;
        goto B55;

    B82:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static Quaternion GetLocalRotation(XRNode xRNode)
    {
        UnityEngine.XR.InputTracking.GetLocalRotation(/* … */);
        _ = UnityEngine.Screen.orientation;
        // cmp w0, #4
        if (ArmCondition.NE) goto B2;
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);

    B2:
        return Result();
    }

    public static void Load(LoaderType type)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x20 != 0) goto B7;
        goto B47;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 != 0) goto B7;

    B47:
        UnresolvedCall();
        CallConstructor<Core.XR.SekaiXRManager>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B46;

    B7:
        if (x0 == 0) goto B46;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B51;
        Core.XR.SekaiXRManager.Unload(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x20 != 0) goto B14;
        UnresolvedCall();
        CallConstructor<Core.XR.SekaiXRManager>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x21 != 0) goto B16;
        UnresolvedCall();
        CallConstructor<Core.XR.SekaiXRManager>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B46;

    B16:
        if (x0 == 0) goto B46;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B46;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        if (x19 != 0) goto B22;
        UnresolvedCall();
        CallConstructor<Core.XR.SekaiXRManager>(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B46;

    B22:
        if (x19 == 0) goto B34;
        if (x9 == 0) goto B27;

    B25:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B25;

    B27:
        UnresolvedCall();
        goto B33;

    B51:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w9 != 0) goto B53;
        UnresolvedCall();

    B53:
        UnityEngine.Debug.LogWarning(/* … */);

    B31:
        return;

    B32:

    B33:
        CallIndirect(x8);

    B34:
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();

    B36:
        if (x19 != 0) goto B38;
        UnresolvedCall();
        CallConstructor<Core.XR.SekaiXRManager>(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B46;

    B38:
        if (x19 == 0) goto B31;
        if (x9 == 0) goto B43;

    B41:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B44;
        if (ArmCondition.NE) goto B41;

    B43:
        UnresolvedCall();
        goto B45;

    B44:

    B45:
        CallIndirect(x8);
        return;

    B46:
        UnresolvedCall();
    }

    public static void Unload()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x19 != 0) goto B7;
        goto B33;

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x19 != 0) goto B7;

    B33:
        UnresolvedCall();
        CallConstructor<Core.XR.SekaiXRManager>(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B32;

    B7:
        if (x19 == 0) goto B15;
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

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x19 != 0) goto B19;
        UnresolvedCall();
        CallConstructor<Core.XR.SekaiXRManager>(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B32;

    B19:
        if (x19 == 0) goto B27;
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        goto B26;

    B25:

    B26:
        CallIndirect(x8);

    B27:
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();

    B35:
        if (x0 != 0) goto B36;
        UnresolvedCall();
        CallConstructor<Core.XR.SekaiXRManager>(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B32;

    B36:
        TailCall(Unresolved);

    B32:
        UnresolvedCall();
    }

    private static SekaiXRManager get_Instance()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (x19 == 0) goto B5;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (x19 != 0) goto B2;

    B5:
        UnresolvedCall();
        CallConstructor<Core.XR.SekaiXRManager>(/* … */);
        UnresolvedCall();
        return Result();
    }

}
