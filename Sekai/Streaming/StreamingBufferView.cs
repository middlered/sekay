// Sekai.Streaming.StreamingBufferView
namespace Sekai.Streaming;

class StreamingBufferView
{
    public StreamingBufferView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void UpdateGauge(float intensity)
    {
        if (x8 == 0) goto B11;
        // fcmp s0, s8
        // fcmp s0, #0.0
        // fcmp s0, s1
        if (ArmCondition.EQ) goto B7;

    B3:
        // cmp x20, x9
        if (ArmCondition.GE) goto B12;
        if (x0 == 0) goto B11;
        // cmp x20, x21
        CallIndirect(x9);
        if (x8 != 0) goto B3;
        goto B11;

    B7:

    B8:
        // cmp x20, x9
        if (ArmCondition.GE) goto B12;
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        if (x8 != 0) goto B8;

    B11:
        UnresolvedCall();

    B12:
        return;
    }

}
