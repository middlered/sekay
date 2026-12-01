// Sekai.Mysekai.Rendering.MysekaiShaderUtility
namespace Sekai.Mysekai.Rendering;

class MysekaiShaderUtility
{
    public static float CorrectFloatSafe(float value, float zeroValueThreshold = 0.001)
    {
        // fcmp s2, s1
        return Result();
    }

    public static void SetGlobalBool(int nameId, bool value)
    {
        TailCall(UnityEngine.Shader.SetGlobalInt);
    }

    public static void SetGlobalColorSafe(int nameId, Color value, float zeroValueThreshold = 0.001)
    {
        // fcmp s5, s4
        // fcmp s6, s4
        // fcmp s6, s4
        // fcmp s6, s4
        TailCall(UnityEngine.Shader.SetGlobalColor);
    }

    public static void SetGlobalFloatArraySafe(int nameId, float[] values, float zeroValueThreshold = 0.001)
    {
        if (x1 == 0) goto B10;
        // cmp w9, #1
        if (ArmCondition.LT) goto B9;
        // cmp x8, #8
        if (ArmCondition.HS) goto B4;
        goto B12;

    B4:

    B5:
        if (ArmCondition.NE) goto B5;
        if (x10 == 0) goto B9;

    B12:

    B13:
        // fcmp s3, s0
        if (ArmCondition.NE) goto B13;

    B9:
        TailCall(UnityEngine.Shader.SetGlobalFloatArray);

    B10:
        UnresolvedCall();
    }

    public static void SetGlobalFloatSafe(int nameId, float value, float zeroValueThreshold = 0.001)
    {
        // fcmp s2, s1
        TailCall(UnityEngine.Shader.SetGlobalFloat);
    }

    public static void SetGlobalVectorArraySafe(int nameId, Vector4[] values, float zeroValueThreshold = 0.001)
    {
        if (x1 == 0) goto B10;
        // cmp w10, #1
        if (ArmCondition.LT) goto B9;
        // cmp x8, #0xc
        if (ArmCondition.LO) goto B18;
        // cmp x11, x17
        // ccmp x16, x15, #0, hs
        // ccmp x12, x9, #0, hs
        // ccmp x14, x13, #0, hs
        if (ArmCondition.LO) goto B18;

    B15:
        if (ArmCondition.NE) goto B15;
        if (x11 != 0) goto B7;
        goto B9;

    B18:

    B7:

    B8:
        if (ArmCondition.NE) goto B8;

    B9:
        TailCall(UnityEngine.Shader.SetGlobalVectorArray);

    B10:
        UnresolvedCall();
    }

    public static void SetGlobalVectorSafe(int nameId, Vector4 value, float zeroValueThreshold = 0.001)
    {
        // fcmp s5, s4
        // fcmp s6, s4
        // fcmp s6, s4
        // fcmp s6, s4
        TailCall(UnityEngine.Shader.SetGlobalVector);
    }

}
