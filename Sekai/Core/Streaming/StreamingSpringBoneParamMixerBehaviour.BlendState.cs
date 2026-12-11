// Sekai.Core.Streaming.StreamingSpringBoneParamMixerBehaviour.BlendState
namespace Sekai.Core.Streaming;

class StreamingSpringBoneParamMixerBehaviour.BlendState
{
    public bool Equals(StreamingSpringBoneParamMixerBehaviour.BlendState other)
    {
        // fcmp s1, s0
        if (ArmCondition.NE) goto B16;
        // fcmp s1, s0
        if (ArmCondition.NE) goto B16;
        // fcmp s1, s0
        if (ArmCondition.NE) goto B16;
        // fcmp s1, s0
        if (ArmCondition.NE) goto B16;
        // fcmp s1, s0
        if (ArmCondition.NE) goto B16;
        // fcmp s1, s0
        if (ArmCondition.NE) goto B16;
        // fcmp s1, s0
        if (ArmCondition.NE) goto B16;
        // fcmp s1, s0
        if (ArmCondition.NE) goto B16;
        // fcmp s1, s0
        if (ArmCondition.NE) goto B16;
        // fcmp s1, s0
        if (ArmCondition.NE) goto B16;
        // fcmp s1, s0
        if (ArmCondition.NE) goto B16;
        // fcmp s1, s0
        if (ArmCondition.NE) goto B16;
        // fcmp s1, s0
        if (ArmCondition.NE) goto B16;
        // fcmp s0, s1
        if (ArmCondition.PL) goto B16;
        // fcmp s1, s0
        if (ArmCondition.NE) goto B16;
        // fcmp s0, s1
        return Result();

    B16:
        return Result();
    }

    public bool get_HasOverride()
    {
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B2;
        return Result();

    B2:
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B4;
        return Result();

    B4:
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B6;
        return Result();

    B6:
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B8;
        return Result();

    B8:
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B10;
        return Result();

    B10:
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B12;
        return Result();

    B12:
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B14;
        return Result();

    B14:
        // fcmp s0, #0.0
        return Result();
    }

}
