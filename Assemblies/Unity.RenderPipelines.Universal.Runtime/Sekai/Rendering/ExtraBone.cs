// Sekai.Rendering.ExtraBone
namespace Sekai.Rendering;

class ExtraBone
{
    public ExtraBone()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private float3 ConvertEulerRotationOrder(float3 euler, math.RotationOrder rotationOrder)
    {
        Rendering.ExtraBone.EulerToRotationMatrix(/* … */);
        if (w19 == 0) goto B6;
        goto B7;

    B6:

    B7:
        Rendering.ExtraBone.RotationMatrixToEuler(/* … */);
        return Result();
    }

    private Quaternion ConvertEulerToQuaternion(float3 euler, math.RotationOrder rotationOrder)
    {
        Rendering.ExtraBone.EulerToRotationMatrix(/* … */);
        // cmp w19, #1
        if (ArmCondition.LE) goto B14;
        // cmp w19, #2
        if (ArmCondition.EQ) goto B17;
        // cmp w19, #3
        if (ArmCondition.EQ) goto B18;
        // cmp w19, #5
        if (ArmCondition.NE) goto B20;
        goto B21;

    B14:
        if (w19 == 0) goto B19;
        // cmp w19, #1
        if (ArmCondition.NE) goto B20;
        goto B21;

    B17:
        goto B21;

    B18:
        goto B21;

    B19:
        goto B21;

    B20:

    B21:
        // fcmp s3, #0.0
        // fcmp s1, #0.0
        // fcmp s0, #0.0
        Unity.Mathematics.quaternion.op_Implicit(/* … */);
        return Result();
    }

    private ValueTuple<float3x3, float3x3, float3x3> EulerToRotationMatrix(float3 euler)
    {
        if ((w8 & (1UL << 0)) == 0) goto B74;
        if ((w8 & (1UL << 0)) == 0) goto B6;

    B1:
        if (w8 == 0) goto B75;

    B53:
        if ((w8 & (1UL << 0)) == 0) goto B76;

    B54:
        if (w9 == 0) goto B77;

    B55:
        if ((w8 & (1UL << 0)) == 0) goto B78;

    B56:
        if (w8 == 0) goto B79;

    B57:
        if ((w8 & (1UL << 0)) == 0) goto B80;

    B58:
        if (w9 == 0) goto B81;

    B59:
        if ((w8 & (1UL << 0)) == 0) goto B82;

    B60:
        if (w8 == 0) goto B83;

    B61:
        if ((w8 & (1UL << 0)) == 0) goto B84;

    B62:
        if (w9 == 0) goto B85;

    B63:
        if ((w8 & (1UL << 0)) == 0) goto B86;

    B64:
        if (w8 == 0) goto B87;

    B65:
        if ((w8 & (1UL << 0)) == 0) goto B88;

    B66:
        if (w9 == 0) goto B89;

    B67:
        if ((w8 & (1UL << 0)) == 0) goto B90;

    B68:
        if (w8 == 0) goto B91;

    B69:
        if ((w8 & (1UL << 0)) == 0) goto B92;

    B70:
        if (w9 == 0) goto B93;

    B71:
        if ((w8 & (1UL << 0)) == 0) goto B94;

    B72:
        if (w8 == 0) goto B95;

    B73:
        if ((w8 & (1UL << 0)) == 0) goto B7;

    B2:
        if (w8 == 0) goto B96;

    B47:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B74:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B1;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B53;

    B75:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B54;

    B76:
        UnresolvedCall();
        if (w9 != 0) goto B55;

    B77:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B56;

    B78:
        UnresolvedCall();
        if (w8 != 0) goto B57;

    B79:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B58;

    B80:
        UnresolvedCall();
        if (w9 != 0) goto B59;

    B81:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B60;

    B82:
        UnresolvedCall();
        if (w8 != 0) goto B61;

    B83:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B62;

    B84:
        UnresolvedCall();
        if (w9 != 0) goto B63;

    B85:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B64;

    B86:
        UnresolvedCall();
        if (w8 != 0) goto B65;

    B87:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B66;

    B88:
        UnresolvedCall();
        if (w9 != 0) goto B67;

    B89:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B68;

    B90:
        UnresolvedCall();
        if (w8 != 0) goto B69;

    B91:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B70;

    B92:
        UnresolvedCall();
        if (w9 != 0) goto B71;

    B93:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B72;

    B94:
        UnresolvedCall();
        if (w8 != 0) goto B73;

    B95:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B47;

    B96:
        UnresolvedCall();
        goto B47;
    }

    private void Initialize()
    {
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        return;
    }

    private void LateUpdate()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Transform.localRotation;
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        // cmp w8, #0
        // cmp w8, #0
        // cmp w8, #0
        // fcmp s4, #0.0
        Unity.Mathematics.float3.op_Implicit(/* … */);
        Rendering.ExtraBone.ConvertEulerToQuaternion(/* … */);
        _ = UnityEngine.Component.transform;
        UnityEngine.Quaternion.Lerp(/* … */);
        if (x20 == 0) goto B3;
        TailCall(UnityEngine.Transform.set_localRotation);

    B3:
        UnresolvedCall();
    }

    public static quaternion QuaternionFromMatrix(float3x3 m)
    {
        // fcmp s6, #0.0
        // fcmp s0, #0.0
        // fcmp s2, #0.0
        return Result();
    }

    private float3 RotationMatrixToEuler(float3x3 rotationMatrix)
    {
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if (w8 == 0) goto B16;

    B14:
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B4:
        if (w8 == 0) goto B18;

    B15:
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B5:
        if (w8 == 0) goto B12;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B12:
        UnresolvedCall();
        goto B6;
    }

    private void Start()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = UnityEngine.Application.isPlaying;
        if (w0 != 0) goto B6;
        goto B14;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = UnityEngine.Application.isPlaying;
        if (w0 == 0) goto B14;

    B6:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B10;
        goto B14;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B14;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnityEngine.Debug.LogError(/* … */);
        UnityEngine.Behaviour.set_enabled(/* … */);

    B14:
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        return;
    }

}
