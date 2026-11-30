// Sekai.Mysekai.Rendering.MysekaiCommandBufferExtension
namespace Sekai.Mysekai.Rendering;

class MysekaiCommandBufferExtension
{
    public static void SetGlobalColorSafe(CommandBuffer cmd, int nameId, Color value, float zeroValueThreshold = 0.001)
    {
        if (x0 == 0) goto B2;
        // fcmp s5, s4
        // fcmp s6, s4
        // fcmp s6, s4
        // fcmp s6, s4
        TailCall(UnityEngine.Rendering.CommandBuffer.SetGlobalColor);

    B2:
        UnresolvedCall();
    }

    public static void SetGlobalFloatSafe(CommandBuffer cmd, int nameId, float value, float zeroValueThreshold = 0.001)
    {
        if (x0 == 0) goto B2;
        // fcmp s2, s1
        TailCall(UnityEngine.Rendering.CommandBuffer.SetGlobalFloat);

    B2:
        UnresolvedCall();
    }

    public static void SetGlobalVectorSafe(CommandBuffer cmd, int nameId, Vector4 value, float zeroValueThreshold = 0.001)
    {
        if (x0 == 0) goto B2;
        // fcmp s5, s4
        // fcmp s6, s4
        // fcmp s6, s4
        // fcmp s6, s4
        TailCall(UnityEngine.Rendering.CommandBuffer.SetGlobalVector);

    B2:
        UnresolvedCall();
    }

}
