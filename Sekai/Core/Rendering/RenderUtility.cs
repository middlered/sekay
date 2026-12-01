// Sekai.Core.Rendering.RenderUtility
namespace Sekai.Core.Rendering;

class RenderUtility
{
    static RenderUtility()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Shader.PropertyToID(/* … */);
        return Result();
    }

    public static ValueTuple<Color, Vector4> GetFlareLightFactor(RenderLightingParameter parameter, Camera camera)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B26;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B26;
        _ = UnityEngine.Transform.position;
        if (x20 == 0) goto B26;
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B30;
        goto B14;

    B30:
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:

    B14:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B26;
        _ = UnityEngine.Transform.forward;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B26;
        UnityEngine.Transform.InverseTransformPoint(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();

    B34:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        // fcmp s2, s3
        if (ArmCondition.LE) goto B36;
        goto B37;

    B36:
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:

    B37:
        // fcmp s0, s9
        // fcmp s0, #0.0
        UnresolvedCall();
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B26:
        UnresolvedCall();
    }

    public static void SetGlobalSpotLightEnabled(bool enabled)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(UnityEngine.Shader.SetGlobalInt);
    }

}
