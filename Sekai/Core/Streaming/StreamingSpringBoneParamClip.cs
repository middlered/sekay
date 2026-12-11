// Sekai.Core.Streaming.StreamingSpringBoneParamClip
namespace Sekai.Core.Streaming;

class StreamingSpringBoneParamClip
{
    public StreamingSpringBoneParamClip()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(Sekai.Core.Live.CharacterClip..ctor);
    }

    public float get_GlobalDrag()
    {
        return Result();
    }

    public float get_GlobalStiffness()
    {
        return Result();
    }

    public float get_GlobalWindInfluence()
    {
        return Result();
    }

    public Vector3 get_Gravity()
    {
        return Result();
    }

    public float get_HipDrag()
    {
        return Result();
    }

    public Vector3 get_HipGravity()
    {
        return Result();
    }

    public float get_HipStiffness()
    {
        return Result();
    }

    public float get_HipWindInfluence()
    {
        return Result();
    }

    public StreamingSpringBoneParamMode get_Mode()
    {
        return Result();
    }

    public float get_NeckDrag()
    {
        return Result();
    }

    public Vector3 get_NeckGravity()
    {
        return Result();
    }

    public float get_NeckStiffness()
    {
        return Result();
    }

    public float get_NeckWindInfluence()
    {
        return Result();
    }

    public bool get_OverrideGlobalDrag()
    {
        return Result();
    }

    public bool get_OverrideGlobalStiffness()
    {
        return Result();
    }

    public bool get_OverrideGlobalWindInfluence()
    {
        return Result();
    }

    public bool get_OverrideGravity()
    {
        return Result();
    }

    public bool get_OverrideHipDrag()
    {
        return Result();
    }

    public bool get_OverrideHipGravity()
    {
        return Result();
    }

    public bool get_OverrideHipStiffness()
    {
        return Result();
    }

    public bool get_OverrideHipWindInfluence()
    {
        return Result();
    }

    public bool get_OverrideNeckDrag()
    {
        return Result();
    }

    public bool get_OverrideNeckGravity()
    {
        return Result();
    }

    public bool get_OverrideNeckStiffness()
    {
        return Result();
    }

    public bool get_OverrideNeckWindInfluence()
    {
        return Result();
    }

    public StreamingSpringWindPreset get_Preset()
    {
        return Result();
    }

    public ClipCaps get_clipCaps()
    {
        return Result();
    }

}
