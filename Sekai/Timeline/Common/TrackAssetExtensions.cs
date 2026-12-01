// Sekai.Timeline.Common.TrackAssetExtensions
namespace Sekai.Timeline.Common;

class TrackAssetExtensions
{
    public static ValueTuple<int, int> FindIndex(TrackAsset trackAsset)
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

    B2:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B6;
        goto B64;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B64;

    B6:
        if (x19 == 0) goto B69;
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B11;
        goto B64;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B64;

    B11:
        System.Object.GetType(/* … */);
        if (x21 == 0) goto B69;
        CallIndirect(x9);
        if (x0 == 0) goto B69;
        if (x9 == 0) goto B93;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B95;
        if (ArmCondition.NE) goto B15;

    B93:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B20;
        goto B67;

    B95:
        CallIndirect(x9);
        if (x0 == 0) goto B67;

    B20:
        goto B22;

    B21:
        if (x21 == 0) goto B67;

    B22:
        if (x9 == 0) goto B26;

    B24:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B27;
        if (ArmCondition.NE) goto B24;

    B26:
        UnresolvedCall();
        goto B28;

    B27:

    B28:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B52;
        if (x21 == 0) goto B68;
        if (x9 == 0) goto B34;

    B32:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B35;
        if (ArmCondition.NE) goto B32;

    B34:
        UnresolvedCall();
        goto B36;

    B35:

    B36:
        CallIndirect(x9);
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        _ = UnityEngine.Playables.PlayableBinding.sourceObject;
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        _ = UnityEngine.Playables.PlayableBinding.sourceObject;
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B66;
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:
        _ = UnityEngine.Playables.PlayableBinding.sourceObject;
        if (x0 == 0) goto B71;
        System.Object.GetType(/* … */);
        if (w8 != 0) goto B51;
        UnresolvedCall();

    B51:
        System.Type.op_Equality(/* … */);
        goto B21;

    B52:

    B96:
        if (x19 == 0) goto B100;
        if (x9 == 0) goto B97;

    B56:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B98;
        if (ArmCondition.NE) goto B56;

    B97:
        UnresolvedCall();
        goto B99;

    B98:

    B99:
        CallIndirect(x8);

    B100:
        if (x8 != 0) goto B104;
        // cmp w20, #0xa
        if (ArmCondition.EQ) goto B64;
        if (w20 != 0) goto B103;

    B64:

    B103:
        return Result();

    B66:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B96;

    B67:
        UnresolvedCall();
        goto B72;

    B68:
        UnresolvedCall();
        goto B72;

    B69:
        UnresolvedCall();

    B104:
        UnresolvedCall();

    B71:
        UnresolvedCall();

    B72:
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;

    B88:
        // cmp w1, #1
        if (ArmCondition.NE) goto B91;
        UnresolvedCall();
        UnresolvedCall();
        goto B96;

    B91:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
