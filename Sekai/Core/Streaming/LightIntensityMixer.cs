// Sekai.Core.Streaming.LightIntensityMixer
namespace Sekai.Core.Streaming;

class LightIntensityMixer
{
    public LightIntensityMixer()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B72;
        if (w9 == 0) goto B73;

    B71:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B43;

    B72:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w9 != 0) goto B71;

    B73:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B43;

    B6:
        if (x8 == 0) goto B45;
        // cmp w9, #1
        if (ArmCondition.LT) goto B9;
        UnresolvedCall();

    B9:
        if (x8 == 0) goto B45;
        goto B13;

    B11:
        // cmp w8, #1
        if (ArmCondition.GE) goto B82;

    B12:
        if (x8 == 0) goto B45;

    B13:
        // cmp w22, w8
        if (ArmCondition.GE) goto B41;
        UnityEngine.Playables.PlayableExtensions.GetInputWeight<__Il2CppFullySharedGenericStructType>(/* … */);
        // fcmp s0, #0.0
        if (ArmCondition.LS) goto B12;
        UnityEngine.Playables.PlayableExtensions.GetInput<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w9 != 0) goto B77;
        UnresolvedCall();

    B77:
        UnityEngine.Playables.ScriptPlayable<object>.op_Explicit(/* … */);
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        UnityEngine.Playables.PlayableExtensions.GetTime<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x8 == 0) goto B45;
        if (x23 == 0) goto B11;

    B80:
        // cmp x24, x9
        if (ArmCondition.GE) goto B12;
        if (x9 == 0) goto B45;
        Core.Streaming.LightIntensityBehaviour.GetIntensityValue(/* … */);
        if (x8 != 0) goto B80;

    B45:
        UnresolvedCall();

    B41:
        if (x0 == 0) goto B45;
        Core.Streaming.MeshLightGroup.SetIntensity(/* … */);

    B43:
        return;

    B82:
        UnresolvedCall();
    }

    public void SetUp()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x8 == 0) goto B8;
        UnresolvedCall();
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    public TimelineClip[] get_Clips()
    {
        return Result();
    }

    public PlayableDirector get_Director()
    {
        return Result();
    }

    public MeshLightGroup get_MeshLightGroup()
    {
        return Result();
    }

    public void set_Clips(TimelineClip[] value)
    {
        TailCall(Unresolved);
    }

    public void set_Director(PlayableDirector value)
    {
        TailCall(Unresolved);
    }

    public void set_MeshLightGroup(MeshLightGroup value)
    {
        TailCall(Unresolved);
    }

}
