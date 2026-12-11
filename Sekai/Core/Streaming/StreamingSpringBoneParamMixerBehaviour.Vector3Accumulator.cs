// Sekai.Core.Streaming.StreamingSpringBoneParamMixerBehaviour.Vector3Accumulator
namespace Sekai.Core.Streaming;

class StreamingSpringBoneParamMixerBehaviour.Vector3Accumulator
{
    public void Add(float weight, Vector3 value)
    {
        return;
    }

    public bool Equals(StreamingSpringBoneParamMixerBehaviour.Vector3Accumulator other)
    {
        // fcmp s4, s0
        if (ArmCondition.NE) goto B2;
        // fcmp s0, s1
        return Result();

    B2:
        return Result();
    }

    public Vector3 Evaluate(Vector3 original)
    {
        // fcmp s3, #0.0
        if (ArmCondition.LS) goto B3;
        // fcmp s3, s1
        if (ArmCondition.GE) goto B4;

    B3:
        return Result();

    B4:
        return Result();
    }

}
