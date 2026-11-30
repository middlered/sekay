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
        if (w19 == 0) goto B2;
        goto B3;

    B2:

    B3:
        Rendering.ExtraBone.RotationMatrixToEuler(/* … */);
        return Result();
    }

    private Quaternion ConvertEulerToQuaternion(float3 euler, math.RotationOrder rotationOrder)
    {
        Rendering.ExtraBone.EulerToRotationMatrix(/* … */);
        // cmp w19, #5
        if (ArmCondition.HI) goto B6;
        TailJumpIndirect(x10);
        goto B8;
        goto B8;
        goto B8;
        goto B8;

    B6:
        goto B8;

    B8:
        // fcmp s3, #0.0
        // fcmp s5, #0.0
        // fcmp s22, #0.0
        // fcmp s2, #0.0
        // fcmp s0, #0.0
        // fcmp s1, #0.0
        // fcmp s5, #0.0
        Unity.Mathematics.quaternion.op_Implicit(/* … */);
        return Result();
    }

    private ValueTuple<float3x3, float3x3, float3x3> EulerToRotationMatrix(float3 euler)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        if (w8 == 0) goto B8;

    B3:
        if (w8 == 0) goto B9;

    B4:
        if (w8 != 0) goto B11;
        goto B10;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B10:
        UnresolvedCall();
        if (w8 == 0) goto B15;

    B11:
        if (w8 == 0) goto B16;

    B12:
        if (w8 == 0) goto B17;

    B13:
        if (w8 != 0) goto B19;
        goto B18;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B19;

    B18:
        UnresolvedCall();
        if (w8 == 0) goto B23;

    B19:
        if (w8 == 0) goto B24;

    B20:
        if (w8 == 0) goto B25;

    B21:
        if (w8 != 0) goto B27;
        goto B26;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B24:
        UnresolvedCall();
        if (w8 != 0) goto B21;

    B25:
        UnresolvedCall();
        if (w8 != 0) goto B27;

    B26:
        UnresolvedCall();
        if (w8 == 0) goto B31;

    B27:
        if (w8 == 0) goto B32;

    B28:
        if (w8 == 0) goto B33;

    B29:
        if (w8 != 0) goto B35;
        goto B34;

    B31:
        UnresolvedCall();
        if (w8 != 0) goto B28;

    B32:
        UnresolvedCall();
        if (w8 != 0) goto B29;

    B33:
        UnresolvedCall();
        if (w8 != 0) goto B35;

    B34:
        UnresolvedCall();
        if (w8 == 0) goto B39;

    B35:
        if (w8 == 0) goto B40;

    B36:
        if (w8 == 0) goto B41;

    B37:
        if (w8 != 0) goto B43;
        goto B42;

    B39:
        UnresolvedCall();
        if (w8 != 0) goto B36;

    B40:
        UnresolvedCall();
        if (w8 != 0) goto B37;

    B41:
        UnresolvedCall();
        if (w8 != 0) goto B43;

    B42:
        UnresolvedCall();
        if (w8 == 0) goto B48;

    B43:
        if (w8 == 0) goto B49;

    B44:
        if (w8 == 0) goto B50;

    B45:
        if (w8 != 0) goto B47;

    B46:
        UnresolvedCall();

    B47:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B48:
        UnresolvedCall();
        if (w8 != 0) goto B44;

    B49:
        UnresolvedCall();
        if (w8 != 0) goto B45;

    B50:
        UnresolvedCall();
        if (w8 != 0) goto B47;
        goto B46;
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
        if (w8 == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        if (w8 == 0) goto B9;

    B3:
        if (w8 == 0) goto B10;

    B4:
        if (w8 == 0) goto B11;

    B5:
        if (w8 == 0) goto B12;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B10:
        UnresolvedCall();
        if (w8 != 0) goto B5;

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
        goto B13;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = UnityEngine.Application.isPlaying;
        if (w0 == 0) goto B13;

    B6:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B10;
        goto B13;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B13;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnityEngine.Debug.LogError(/* … */);
        UnityEngine.Behaviour.set_enabled(/* … */);

    B13:
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        return;
    }

}
